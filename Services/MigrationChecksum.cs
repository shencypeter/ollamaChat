using System.Security.Cryptography;
using System.Text;

namespace AiTeachingAssistant.Services;

/// <summary>Checks content integrity while tolerating audited source-control newline conversions.</summary>
public static class MigrationChecksum
{
    // Audited 2026-12-02: each working-tree file's LF-normalized text matched HEAD.
    // These historical files had one CRLF among LF lines. A legacy checksum is
    // accepted only for its original filename AND this exact canonical content.
    // Do not add unknown ledger values here without independently comparing SQL.
    private static readonly IReadOnlyDictionary<string,(string Canonical,string Legacy)> MixedNewlineHistory=
        new Dictionary<string,(string Canonical,string Legacy)>(StringComparer.Ordinal)
    {
        ["001_elearning.sql"]=("7CE6A57AA2EECEE2DDB0AD56370E98FA879364882BE317ACBDD645B04F1C541A","C9504B66B76E941EF00D103A419D1A16DDB594D5FF13FE626AF022CC1E6B4350"),
        ["002_portal_auth.sql"]=("8F78C9537FE7D043DBAD59419168CFF21B34841EA394CE469D687834D38540B3","8CF022BA5EFD6861E1219B3409EEB0D0906D4529320E35DA22BD5A6A87DE0CD6"),
        ["010_course_sections.sql"]=("8765AC2A9D750EA98B197B2FA7BDE4B4A556DAB7C6C996ACF12A78A765F8EE31","985A6A43D1B07B44BC004EEAF6967BC281A1145489100B8BF4956E668B497ADA"),
        ["015_platform_permissions.sql"]=("AA708A4812444696F91B19F72063E48EA57C222556DFD9A032825A080A2166A8","0F13A6C09587A8959EC6239EBC37EA5BE886D1F65A4FB2D856E9D136F6806283"),
        ["016_retire_course_sections.sql"]=("486C74CE82E068D2F41CC27299ACB450B39200C069D0552CE69A00137BB60412","2E9FC103A18731306BF8F14602FD9FC59F7D8DEC9A8E031E88A5041013922BF0"),
    };

    public static string Compute(string sql)=>Hash(Normalize(sql));

    public static bool Matches(string version,string sql,string recordedChecksum)
    {
        // Preserve exact historical files, then allow only LF/CRLF conversion.
        if(string.Equals(recordedChecksum,Hash(sql),StringComparison.Ordinal))return true;
        var lf=Normalize(sql);var canonical=Hash(lf);
        if(string.Equals(recordedChecksum,canonical,StringComparison.Ordinal)
            ||string.Equals(recordedChecksum,Hash(lf.Replace("\n","\r\n",StringComparison.Ordinal)),StringComparison.Ordinal))return true;
        return MixedNewlineHistory.TryGetValue(version,out var known)
            &&string.Equals(canonical,known.Canonical,StringComparison.Ordinal)
            &&string.Equals(recordedChecksum,known.Legacy,StringComparison.Ordinal);
    }

    private static string Normalize(string sql)=>sql.Replace("\r\n","\n",StringComparison.Ordinal);
    private static string Hash(string sql)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(sql)));
}
