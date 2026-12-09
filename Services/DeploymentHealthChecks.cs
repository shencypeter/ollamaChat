using Npgsql;

namespace AiTeachingAssistant.Services;

public sealed class DeploymentReadinessCheck
{
    private readonly IReadOnlyDictionary<string,string> migrations;
    private readonly Func<CancellationToken,Task<IReadOnlyDictionary<string,string>>> readApplied;
    private readonly TimeSpan timeout;

    public DeploymentReadinessCheck(NpgsqlDataSource source,IHostEnvironment environment)
        :this(ReadImageMigrations(environment.ContentRootPath),async ct=>
        {
            await using var connection=await source.OpenConnectionAsync(ct);
            await using var command=new NpgsqlCommand("SELECT version,checksum FROM portal_schema_migrations",connection){CommandTimeout=3};
            var applied=new Dictionary<string,string>(StringComparer.Ordinal);
            await using var rows=await command.ExecuteReaderAsync(ct);
            while(await rows.ReadAsync(ct))applied.Add(rows.GetString(0),rows.GetString(1));
            return applied;
        }) { }

    public DeploymentReadinessCheck(IReadOnlyDictionary<string,string> migrations,Func<CancellationToken,Task<IReadOnlyDictionary<string,string>>> readApplied,TimeSpan? timeout=null)
    {
        this.migrations=migrations;this.readApplied=readApplied;this.timeout=timeout??TimeSpan.FromSeconds(3);
    }

    public async Task<bool> CheckAsync(CancellationToken cancellationToken)
    {
        if(migrations.Count==0)return false;
        using var bounded=CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        bounded.CancelAfter(timeout);
        try
        {
            var applied=await readApplied(bounded.Token).WaitAsync(bounded.Token);
            // A stale image must not claim readiness against a newer or unrelated schema.
            return applied.Count==migrations.Count&&migrations.All(migration=>applied.TryGetValue(migration.Key,out var checksum)&&MigrationChecksum.Matches(migration.Key,migration.Value,checksum));
        }
        catch(Exception)
        {
            // Probes intentionally expose neither connection metadata nor SQL/provider errors.
            return false;
        }
    }

    private static IReadOnlyDictionary<string,string> ReadImageMigrations(string contentRoot)
    {
        try
        {
            return Directory.GetFiles(Path.Combine(contentRoot,"Database"),"*.sql")
                .ToDictionary(path=>Path.GetFileName(path),File.ReadAllText,StringComparer.Ordinal);
        }
        catch(Exception) {return new Dictionary<string,string>();}
    }
}

public static class DeploymentHealthChecks
{
    public static IApplicationBuilder UseDeploymentHealthChecks(this IApplicationBuilder app)=>app.Use(async(context,next)=>
    {
        var live=context.Request.Path.Equals(new PathString("/health/live"));
        var ready=context.Request.Path.Equals(new PathString("/health/ready"));
        if((!live&&!ready)||(!HttpMethods.IsGet(context.Request.Method)&&!HttpMethods.IsHead(context.Request.Method)))
        {
            await next();return;
        }
        var available=live||await context.RequestServices.GetRequiredService<DeploymentReadinessCheck>().CheckAsync(context.RequestAborted);
        context.Response.StatusCode=available?StatusCodes.Status200OK:StatusCodes.Status503ServiceUnavailable;
        context.Response.ContentType="text/plain; charset=utf-8";
        context.Response.Headers.CacheControl="no-store";
        if(!HttpMethods.IsHead(context.Request.Method))await context.Response.WriteAsync(live?"live":available?"ready":"not_ready",context.RequestAborted);
    });
}
