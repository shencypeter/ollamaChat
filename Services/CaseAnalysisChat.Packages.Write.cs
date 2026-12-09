using AiTeachingAssistant.Models;
using Npgsql;
using NpgsqlTypes;
using System.Text.Json;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public async Task<CaseFormalPackageEnvelope> SubmitPackage(Guid course,Guid actor,CaseFormalPackageInput input,CancellationToken ct)
    {
        if(input.RequestId==Guid.Empty||input.ExpectedPreviousId==Guid.Empty||input.Selections is {Count:>0})
            throw new CaseChatException(400,"繳交由系統採用各階段最新作答，不能指定歷史版本；請重新載入繳交預覽。");
        if(input.ExpectedLatest is {} expected&&(expected.Count!=4||PackageStages.Any(s=>!expected.TryGetValue(s,out var id)||id==Guid.Empty)))
            throw new CaseChatException(400,"預覽版本資料不完整，請重新載入繳交預覽。");
        await using(var conn=await source.OpenConnectionAsync(ct))await using(var tx=await conn.BeginTransactionAsync(ct)){
            if((await Access(conn,course,actor,true,true,ct)).Role!="student")throw new CaseChatException(403,"只有本課學生可繳交作業。");
            await using(var gate=new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended($1,741027045))",conn)){Add(gate,"case-package-request:"+input.RequestId);await gate.ExecuteNonQueryAsync(ct);}
            await LockPackage(conn,course,actor,ct);
            var replay=false;
            await using(var cmd=new NpgsqlCommand("SELECT course_id,student_id,previous_id,assignment_id FROM case_formal_packages WHERE id=$1",conn)){
                Add(cmd,input.RequestId);await using var row=await cmd.ExecuteReaderAsync(ct);
                if(await row.ReadAsync(ct)){
                    if(row.GetGuid(0)!=course||row.GetGuid(1)!=actor||(row.IsDBNull(2)?null:(Guid?)row.GetGuid(2))!=input.ExpectedPreviousId||(row.IsDBNull(3)?(Guid?)null:row.GetGuid(3))!=assignmentId)throw new CaseChatException(409,"此繳交識別碼已用於其他作業。");replay=true;
                }
            }
            if(replay){
                await using var cmd=new NpgsqlCommand("SELECT stage,analysis_message_id FROM case_formal_package_stages WHERE package_id=$1",conn);Add(cmd,input.RequestId);await using var row=await cmd.ExecuteReaderAsync(ct);var count=0;
                while(await row.ReadAsync(ct)){count++;if(input.ExpectedLatest is {} preview&&(!preview.TryGetValue(row.GetString(0),out var id)||id!=row.GetGuid(1)))throw new CaseChatException(409,"此繳交識別碼已用於其他作答快照。");}
                if(count!=4)throw new CaseChatException(409,"此作業資料不完整，請重新載入。");
            }else{
                Guid? previous=null;var version=1;string? status=null;
                await using(var cmd=new NpgsqlCommand("SELECT id,version,status FROM case_formal_packages WHERE course_id=$1 AND student_id=$2 AND assignment_id IS NOT DISTINCT FROM @caseAssignment ORDER BY version DESC LIMIT 1 FOR UPDATE",conn)){
                    Scoped(cmd,course,actor);await using var row=await cmd.ExecuteReaderAsync(ct);if(await row.ReadAsync(ct)){previous=row.GetGuid(0);version=row.GetInt32(1)+1;status=row.GetString(2);}
                }
                if(previous!=input.ExpectedPreviousId)throw new CaseChatException(409,"繳交版本已變更，請重新載入後確認。");
                if(status is "submitted" or "accepted")throw new CaseChatException(409,"已有正式版本；教師退回後才能重新繳交。");
                // Every source uses the same stage lock as completion/trash. The fixed order prevents cross-stage deadlocks.
                foreach(var stage in PackageStages)await Lock(conn,course,actor,stage,false,ct);
                var latest=await LatestPackageSources(conn,course,actor,ct);
                if(latest.Count!=4||latest.Any(s=>!s.IsEligible))throw new CaseChatException(409,"四階段最新作答皆須完成 AI 分析且未刪除，請返回對應階段完成後再繳交。");
                var sources=latest.ToDictionary(s=>s.Stage,s=>s.MessageId);
                if(input.ExpectedLatest is {} shown&&PackageStages.Any(s=>shown[s]!=sources[s]))throw new CaseChatException(409,"最新作答已變更，請重新載入繳交預覽並確認內容。");
                await using(var save=new NpgsqlCommand("INSERT INTO case_formal_packages(id,course_id,student_id,version,previous_id,submitted_at,assignment_id) VALUES($1,$2,$3,$4,$5,$6,@caseAssignment)",conn)){
                    Add(save,input.RequestId,course,actor,version);save.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Uuid,Value=(object?)previous??DBNull.Value});Scoped(save,clock.GetUtcNow());await save.ExecuteNonQueryAsync(ct);
                }
                foreach(var stage in PackageStages){
                    Guid session;
                    await using(var find=new NpgsqlCommand("SELECT s.id FROM case_analysis_messages m JOIN case_analysis_sessions s ON s.id=m.session_id WHERE m.id=$1 AND m.role='user' AND s.course_id=$2 AND s.student_id=$3 AND s.stage=$4 AND NOT s.is_practice AND s.assignment_id IS NOT DISTINCT FROM @caseAssignment",conn)){
                        Scoped(find,sources[stage],course,actor,stage);if(await find.ExecuteScalarAsync(ct) is not Guid found)throw new CaseChatException(404,"找不到同課、本人最新階段作答。");session=found;
                    }
                    await using(var gate=new NpgsqlCommand("SELECT id FROM case_analysis_sessions WHERE id=$1 FOR UPDATE",conn)){Add(gate,session);await gate.ExecuteScalarAsync(ct);}
                    await using var save=new NpgsqlCommand("""
                        INSERT INTO case_formal_package_stages(package_id,stage,analysis_message_id,answer_text,feedback_text,annotations,model_name,prompt_version,rule_version,rule_snapshot)
                        SELECT $1,$2,m.id,m.content,a.content,COALESCE(a.annotations,'[]'::jsonb),a.model_name,a.prompt_version,
                          COALESCE(a.rule_version,0),COALESCE(a.rule_snapshot,$4::jsonb)
                        FROM case_analysis_messages m JOIN case_analysis_messages a ON a.in_reply_to=m.id AND a.session_id=m.session_id AND a.role='assistant'
                        WHERE m.id=$3 AND m.role='user' AND m.response_status='completed' AND m.trashed_at IS NULL
                        """,conn);
                    Add(save,input.RequestId,stage,sources[stage],JsonSerializer.Serialize(CaseClassificationRules.Defaults,PerformanceJson));if(await save.ExecuteNonQueryAsync(ct)!=1)throw new CaseChatException(409,"四階段最新作答皆須完成 AI 分析且未刪除。");
                }
                await PackageAudit(conn,course,actor,input.RequestId,"case_package.submitted",version,ct);
            }
            await tx.CommitAsync(ct);
        }
        return await FormalPackages(course,actor,ct);
    }

    public Task<CaseFormalPackageEnvelope> ReviewPackage(Guid course,Guid actor,Guid id,CaseFormalReviewInput input,bool accept,CancellationToken ct,int? expectedDraftVersion=null)
        =>accept?WritePackageReview(course,actor,id,input.RequestId,"accepted",input.Comment,ct,expectedDraftVersion)
          :throw new CaseChatException(409,"評語請使用暫存評語功能；僅確認完成或退回會正式發布評語。");
    public Task<CaseFormalPackageEnvelope> ReturnPackage(Guid course,Guid actor,Guid id,string reason,CancellationToken ct,int? expectedDraftVersion=null)
        =>WritePackageReview(course,actor,id,null,"returned",reason,ct,expectedDraftVersion);

    private async Task<CaseFormalPackageEnvelope> WritePackageReview(Guid course,Guid actor,Guid id,Guid? request,string action,string? text,CancellationToken ct,int? expectedDraftVersion)
    {
        var comment=text?.Trim()??"";
        if(request==Guid.Empty||text?.Length>2000||expectedDraftVersion<0||(action!="accepted"&&comment.Length==0))throw new CaseChatException(400,"請提供有效審閱識別碼及草稿版本；評語最多 2,000 字，退回原因不可空白。");
        await using(var conn=await source.OpenConnectionAsync(ct))await using(var tx=await conn.BeginTransactionAsync(ct)){
            if(!CanReadFormal(await Access(conn,course,actor,true,true,ct)))throw new CaseChatException(403,"你沒有本課作業的審閱權限。");
            Guid student;
            await using(var cmd=new NpgsqlCommand("SELECT student_id FROM case_formal_packages WHERE id=$1 AND course_id=$2 AND assignment_id IS NOT DISTINCT FROM @caseAssignment",conn)){Scoped(cmd,id,course);if(await cmd.ExecuteScalarAsync(ct) is not Guid found)throw new CaseChatException(404,"找不到本課繳交。");student=found;}
            if(request.HasValue){await using var gate=new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended($1,741027045))",conn);Add(gate,"case-package-review:"+request);await gate.ExecuteNonQueryAsync(ct);}
            await LockPackage(conn,course,student,ct);var replay=false;
            if(request.HasValue){
                await using var cmd=new NpgsqlCommand("SELECT package_id,reviewer_id,action,comment FROM case_formal_package_reviews WHERE id=$1",conn);Add(cmd,request.Value);await using var row=await cmd.ExecuteReaderAsync(ct);
                if(await row.ReadAsync(ct)){if(row.GetGuid(0)!=id||row.GetGuid(1)!=actor||row.GetString(2)!=action||row.GetString(3)!=comment)throw new CaseChatException(409,"此審閱識別碼已用於其他操作。");replay=true;}
            }
            if(!replay){
                int version;string status;string? reason;
                await using(var cmd=new NpgsqlCommand("SELECT id,version,status,return_reason FROM case_formal_packages WHERE course_id=$1 AND student_id=$2 AND assignment_id IS NOT DISTINCT FROM @caseAssignment ORDER BY version DESC LIMIT 1 FOR UPDATE",conn)){
                    Scoped(cmd,course,student);await using var row=await cmd.ExecuteReaderAsync(ct);await row.ReadAsync(ct);if(row.GetGuid(0)!=id)throw new CaseChatException(409,"只能審閱最新繳交版本。");version=row.GetInt32(1);status=row.GetString(2);reason=row.IsDBNull(3)?null:row.GetString(3);
                }
                if(action=="returned"&&status=="returned"){
                    if(reason!=comment)throw new CaseChatException(409,"此版本已退回，既有退回原因不可覆寫。");
                }else{
                    if(action=="accepted"&&status!="submitted")throw new CaseChatException(409,"只能將待審閱的版本確認完成；已退回者請等待學生重新繳交。");
                    await CheckPackageDraftVersion(conn,id,expectedDraftVersion,ct);
                    if(action=="accepted"){
                        await using var cmd=new NpgsqlCommand("UPDATE case_formal_packages SET status='accepted' WHERE id=$1",conn);Add(cmd,id);await cmd.ExecuteNonQueryAsync(ct);
                    }else if(action=="returned"){
                        await using var cmd=new NpgsqlCommand("UPDATE case_formal_packages SET status='returned',returned_at=$2,returned_by=$3,return_reason=$4 WHERE id=$1",conn);Add(cmd,id,clock.GetUtcNow(),actor,comment);await cmd.ExecuteNonQueryAsync(ct);
                    }
                    await using(var cmd=new NpgsqlCommand("INSERT INTO case_formal_package_reviews(id,package_id,reviewer_id,action,comment,created_at) VALUES($1,$2,$3,$4,$5,$6)",conn)){Add(cmd,request??Guid.NewGuid(),id,actor,action,comment,clock.GetUtcNow());await cmd.ExecuteNonQueryAsync(ct);}
                    await using(var cmd=new NpgsqlCommand("DELETE FROM case_formal_package_review_drafts WHERE package_id=$1",conn)){Add(cmd,id);await cmd.ExecuteNonQueryAsync(ct);}
                    await PackageAudit(conn,course,actor,id,"case_package."+action,version,ct);
                }
            }
            await tx.CommitAsync(ct);
        }
        return await FormalPackages(course,actor,ct);
    }
}
