using System.Security.Cryptography;
using System.Text;
using AiTeachingAssistant.Services;
using Npgsql;

namespace AiTeachingAssistant.Tests;

public sealed class MigrationChecksumTests
{
    private static string RawHash(string sql)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql)));

    [Fact]
    public void CanonicalHashKeepsContentButNormalizesCrlfForNewLedgerRows()
    {
        const string lf="CREATE TABLE synthetic(id int);\nINSERT INTO synthetic VALUES(1);\n";
        Assert.Equal(RawHash(lf),MigrationChecksum.Compute(lf));
        Assert.Equal(RawHash(lf),MigrationChecksum.Compute(lf.Replace("\n","\r\n")));
        Assert.NotEqual(MigrationChecksum.Compute(lf),MigrationChecksum.Compute(lf+"SELECT 2;\n"));
    }

    [Theory]
    [InlineData("\n","\r\n")]
    [InlineData("\r\n","\n")]
    [InlineData("\n","\n")]
    public void ExistingLfAndCrlfChecksumsMatchEitherCheckout(string originalEnding,string checkoutEnding)
    {
        const string text="CREATE TABLE synthetic(id int);\nINSERT INTO synthetic VALUES(1);\n";
        var recorded=RawHash(text.Replace("\n",originalEnding));
        var checkout=text.Replace("\n",checkoutEnding);
        Assert.True(MigrationChecksum.Matches("001_synthetic.sql",checkout,recorded));
        Assert.False(MigrationChecksum.Matches("001_synthetic.sql",checkout+"SELECT 2;",recorded));
    }

    [Theory]
    [InlineData("001_elearning.sql","C9504B66B76E941EF00D103A419D1A16DDB594D5FF13FE626AF022CC1E6B4350")]
    [InlineData("002_portal_auth.sql","8CF022BA5EFD6861E1219B3409EEB0D0906D4529320E35DA22BD5A6A87DE0CD6")]
    [InlineData("010_course_sections.sql","985A6A43D1B07B44BC004EEAF6967BC281A1145489100B8BF4956E668B497ADA")]
    [InlineData("015_platform_permissions.sql","0F13A6C09587A8959EC6239EBC37EA5BE886D1F65A4FB2D856E9D136F6806283")]
    [InlineData("016_retire_course_sections.sql","2E9FC103A18731306BF8F14602FD9FC59F7D8DEC9A8E031E88A5041013922BF0")]
    public async Task AuditedMixedCheckoutsAreBoundToExactMigrationNameAndCanonicalContent(string version,string recorded)
    {
        var sql=(await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory,"Database",version))).Replace("\r\n","\n",StringComparison.Ordinal);
        Assert.True(MigrationChecksum.Matches(version,sql,recorded));
        Assert.True(MigrationChecksum.Matches(version,sql.Replace("\n","\r\n"),recorded));
        Assert.False(MigrationChecksum.Matches("renamed.sql",sql,recorded));
        Assert.False(MigrationChecksum.Matches(version,sql+"\nSELECT 2;",recorded));
    }

    [Fact]
    public void UnrecognizedMixedChecksumCannotBypassContentVerification()
    {
        const string mixed="CREATE TABLE synthetic(id int);\r\nINSERT INTO synthetic VALUES(1);\nSELECT 1;\n";
        var recorded=RawHash(mixed);
        Assert.True(MigrationChecksum.Matches("001_synthetic.sql",mixed,recorded)); // Exact old file stays valid.
        Assert.False(MigrationChecksum.Matches("001_synthetic.sql",mixed.Replace("\r\n","\n"),recorded));
        Assert.False(MigrationChecksum.Matches("001_synthetic.sql",mixed,new string('0',64)));
        Assert.False(MigrationChecksum.Matches("001_synthetic.sql",mixed,""));
    }

    [FormativeDatabaseFact]
    public async Task RunnerPreservesLegacyLedgerOnLfRerunAndRejectsChangedSqlTransactionally()
    {
        var settings=new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("FORMATIVE_TEST_CONNECTION")!);
        Assert.StartsWith("group_test_",settings.SearchPath); // Never exercise this fixture against public.
        var schema="group_test_"+Guid.NewGuid().ToString("N");
        var directory=Path.Combine(Path.GetTempPath(),"csmu-migration-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        await using var admin=new NpgsqlConnection(settings.ConnectionString);await admin.OpenAsync();
        await using(var create=new NpgsqlCommand($"CREATE SCHEMA \"{schema}\"",admin))await create.ExecuteNonQueryAsync();
        settings.SearchPath=schema;
        try
        {
            await using var source=NpgsqlDataSource.Create(settings.ConnectionString);
            const string lf="CREATE TABLE migration_probe(value int);\nINSERT INTO migration_probe VALUES(1);\n";
            var path=Path.Combine(directory,"001_initial.sql");
            await File.WriteAllTextAsync(path,lf.Replace("\n","\r\n"));
            await DatabaseMigrator.RunAsync(source,directory,true);
            await using(var first=source.CreateCommand("SELECT checksum FROM portal_schema_migrations WHERE version='001_initial.sql'"))
                Assert.Equal(MigrationChecksum.Compute(lf),await first.ExecuteScalarAsync());
            var old=RawHash(lf.Replace("\n","\r\n"));
            await using(var legacy=source.CreateCommand("UPDATE portal_schema_migrations SET checksum=$1 WHERE version='001_initial.sql'")){
                legacy.Parameters.AddWithValue(old);await legacy.ExecuteNonQueryAsync();
            }
            object? originalLedger;
            await using(var snapshot=source.CreateCommand("SELECT row_to_json(m)::text FROM portal_schema_migrations m WHERE version='001_initial.sql'"))originalLedger=await snapshot.ExecuteScalarAsync();
            await File.WriteAllTextAsync(path,lf);
            await DatabaseMigrator.RunAsync(source,directory,true);
            await using(var preserved=source.CreateCommand("SELECT row_to_json(m)::text FROM portal_schema_migrations m WHERE version='001_initial.sql'"))Assert.Equal(originalLedger,await preserved.ExecuteScalarAsync());
            await using(var unchanged=source.CreateCommand("SELECT checksum FROM portal_schema_migrations WHERE version='001_initial.sql'"))
                Assert.Equal(old,await unchanged.ExecuteScalarAsync());
            await File.WriteAllTextAsync(Path.Combine(directory,"002_valid.sql"),"CREATE TABLE migration_must_rollback(id int);");
            await File.WriteAllTextAsync(Path.Combine(directory,"003_invalid.sql"),"THIS IS INVALID SQL;");
            await Assert.ThrowsAsync<PostgresException>(()=>DatabaseMigrator.RunAsync(source,directory,true));
            await using(var rolledBack=source.CreateCommand("SELECT count(*) FROM portal_schema_migrations"))Assert.Equal(1L,await rolledBack.ExecuteScalarAsync());
            await using(var absent=source.CreateCommand("SELECT to_regclass('migration_must_rollback') IS NULL"))Assert.Equal(true,await absent.ExecuteScalarAsync());
            await File.WriteAllTextAsync(path,lf.Replace("VALUES(1)","VALUES(2)"));
            var changed=await Assert.ThrowsAsync<InvalidOperationException>(()=>DatabaseMigrator.RunAsync(source,directory,true));
            Assert.Equal("Applied migration checksum differs: 001_initial.sql",changed.Message);
            await using(var kept=source.CreateCommand("SELECT value FROM migration_probe"))Assert.Equal(1,await kept.ExecuteScalarAsync());
            await using(var ledger=source.CreateCommand("SELECT checksum FROM portal_schema_migrations WHERE version='001_initial.sql'"))Assert.Equal(old,await ledger.ExecuteScalarAsync());
        }
        finally
        {
            // Schema name is generated locally, never supplied by a connection string or user.
            await using var drop=new NpgsqlCommand($"DROP SCHEMA \"{schema}\" CASCADE",admin);await drop.ExecuteNonQueryAsync();
            foreach(var file in Directory.EnumerateFiles(directory))File.Delete(file);
            Directory.Delete(directory);
        }
    }
}
