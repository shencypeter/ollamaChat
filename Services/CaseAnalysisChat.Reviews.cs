using AiTeachingAssistant.Models;
using Npgsql;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public async Task<CaseFormalEnvelope> ReviewFormal(Guid course,Guid actor,Guid id,CaseFormalReviewInput input,bool accept,CancellationToken ct)
    {
        RequireLegacyScope();
        var comment=input.Comment?.Trim()??"";var action=accept?"accepted":"comment";
        if(input.RequestId==Guid.Empty||input.Comment?.Length>2000||!accept&&comment.Length==0)throw new CaseChatException(400,"請提供有效的審閱識別碼；評語最多 2,000 字，儲存評語時不可空白。");
        await using(var conn=await source.OpenConnectionAsync(ct))await using(var tx=await conn.BeginTransactionAsync(ct))
        {
            var access=await Access(conn,course,actor,true,true,ct);if(!CanReadFormal(access))throw new CaseChatException(403,"你沒有本課正式作業的審閱權限。");
            Guid student;string stage;
            await using(var find=new NpgsqlCommand("SELECT student_id,stage FROM case_formal_submissions WHERE id=$1 AND course_id=$2",conn)){Add(find,id,course);await using var row=await find.ExecuteReaderAsync(ct);if(!await row.ReadAsync(ct))throw new CaseChatException(404,"找不到本課正式繳交。");student=row.GetGuid(0);stage=row.GetString(1);}
            await using(var gate=new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended($1,741026044))",conn)){Add(gate,"case-review:"+input.RequestId);await gate.ExecuteNonQueryAsync(ct);}
            await Lock(conn,course,student,stage,false,ct);
            var replay=false;
            await using(var read=new NpgsqlCommand("SELECT submission_id,reviewer_id,action,comment FROM case_formal_review_events WHERE id=$1",conn)){
                Add(read,input.RequestId);await using var row=await read.ExecuteReaderAsync(ct);
                if(await row.ReadAsync(ct)){if(row.GetGuid(0)!=id||row.GetGuid(1)!=actor||row.GetString(2)!=action||row.GetString(3)!=comment)throw new CaseChatException(409,"此審閱識別碼已用於其他操作。");replay=true;}
            }
            if(!replay){
                string status;int version;
                await using(var latest=new NpgsqlCommand("SELECT id,status,version FROM case_formal_submissions WHERE course_id=$1 AND student_id=$2 AND stage=$3 ORDER BY version DESC LIMIT 1 FOR UPDATE",conn)){
                    Add(latest,course,student,stage);await using var row=await latest.ExecuteReaderAsync(ct);await row.ReadAsync(ct);if(row.GetGuid(0)!=id)throw new CaseChatException(409,"只能審閱最新正式繳交版本。");status=row.GetString(1);version=row.GetInt32(2);
                }
                if(accept){
                    if(status!="submitted")throw new CaseChatException(409,"只能將待審閱的繳交版本標為已確認完成；已確認完成的版本可補充評語，已退回的版本請等待學生重新繳交。");
                    await using var update=new NpgsqlCommand("UPDATE case_formal_submissions SET status='accepted' WHERE id=$1",conn);Add(update,id);await update.ExecuteNonQueryAsync(ct);
                }
                await AddFormalReview(conn,input.RequestId,id,actor,action,comment,clock.GetUtcNow(),ct);
                await FormalAudit(conn,course,actor,id,accept?"case_formal.accepted":"case_formal.comment_saved",version,ct);
            }
            await tx.CommitAsync(ct);
        }
        return await FormalSubmissions(course,actor,ct);
    }
    private static async Task AddFormalReview(NpgsqlConnection conn,Guid eventId,Guid submission,Guid actor,string action,string comment,DateTimeOffset at,CancellationToken ct)
    {
        await using var cmd=new NpgsqlCommand("INSERT INTO case_formal_review_events(id,submission_id,reviewer_id,action,comment,created_at) VALUES($1,$2,$3,$4,$5,$6)",conn);Add(cmd,eventId,submission,actor,action,comment,at);await cmd.ExecuteNonQueryAsync(ct);
    }
}
