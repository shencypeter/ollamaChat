using AiTeachingAssistant.Models;
using Npgsql;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public async Task<CaseFormalPackageEnvelope> SavePackageDraft(Guid course,Guid actor,Guid id,CaseFormalPackageDraftInput input,CancellationToken ct)
    {
        if(input.Comment is null||input.Comment.Length>2000||input.ExpectedVersion<0)throw new CaseChatException(400,"評語最多 2,000 字，請提供有效草稿版本。");
        await using(var conn=await source.OpenConnectionAsync(ct))await using(var tx=await conn.BeginTransactionAsync(ct)){
            if(!CanReadFormal(await Access(conn,course,actor,true,true,ct)))throw new CaseChatException(403,"你沒有本課作業的審閱權限。");
            Guid student;
            await using(var cmd=new NpgsqlCommand("SELECT student_id FROM case_formal_packages WHERE id=$1 AND course_id=$2 AND assignment_id IS NOT DISTINCT FROM @caseAssignment",conn)){
                Scoped(cmd,id,course);if(await cmd.ExecuteScalarAsync(ct) is not Guid found)throw new CaseChatException(404,"找不到本課繳交。");student=found;
            }
            await LockPackage(conn,course,student,ct);
            int version;
            await using(var cmd=new NpgsqlCommand("SELECT id,status,version FROM case_formal_packages WHERE course_id=$1 AND student_id=$2 AND assignment_id IS NOT DISTINCT FROM @caseAssignment ORDER BY version DESC LIMIT 1 FOR UPDATE",conn)){
                Scoped(cmd,course,student);await using var row=await cmd.ExecuteReaderAsync(ct);await row.ReadAsync(ct);
                if(row.GetGuid(0)!=id||row.GetString(1)!="submitted")throw new CaseChatException(409,"只能暫存最新待審閱作業的評語。");version=row.GetInt32(2);
            }
            await CheckPackageDraftVersion(conn,id,input.ExpectedVersion,ct);
            await using(var cmd=new NpgsqlCommand("""
                INSERT INTO case_formal_package_review_drafts(package_id,comment,version,updated_at,updated_by) VALUES($1,$2,1,$3,$4)
                ON CONFLICT(package_id) DO UPDATE SET comment=EXCLUDED.comment,version=case_formal_package_review_drafts.version+1,
                  updated_at=EXCLUDED.updated_at,updated_by=EXCLUDED.updated_by
                """,conn)){
                Add(cmd,id,input.Comment,clock.GetUtcNow(),actor);await cmd.ExecuteNonQueryAsync(ct);
            }
            // Audit metadata contains no private text and is not a published review/activity event.
            await PackageAudit(conn,course,actor,id,"case_package.draft_saved",version,ct);
            await tx.CommitAsync(ct);
        }
        return await FormalPackages(course,actor,ct);
    }

    private static async Task CheckPackageDraftVersion(NpgsqlConnection conn,Guid id,int? expected,CancellationToken ct)
    {
        await using var cmd=new NpgsqlCommand("SELECT version FROM case_formal_package_review_drafts WHERE package_id=$1",conn);Add(cmd,id);
        var version=await cmd.ExecuteScalarAsync(ct) is int found?found:0;
        // Old clients may omit the token only when no private draft can be overwritten or removed.
        if(expected.HasValue?version!=expected.Value:version>0)throw new CaseChatException(409,"評語草稿已被更新，請重新載入後確認；目前輸入尚未發布。");
    }
}
