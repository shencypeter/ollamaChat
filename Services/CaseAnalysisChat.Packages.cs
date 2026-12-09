using AiTeachingAssistant.Models;
using Npgsql;
using System.Text.Json;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    private static readonly string[] PackageStages=["premorbid","illnessCourse","functionalAssessment","psychosocial"];
    private static CaseFormalPackageStage PackageStage(NpgsqlDataReader row,int offset=0)=>new(row.GetString(offset),row.GetGuid(offset+1),row.GetString(offset+2),row.GetString(offset+3),
        JsonSerializer.Deserialize<CaseTextAnnotation[]>(row.GetString(offset+4),PerformanceJson)??[],row.GetString(offset+5),row.GetString(offset+6),
        row.IsDBNull(offset+7)?null:row.GetInt32(offset+7),row.IsDBNull(offset+8)?null:JsonSerializer.Deserialize<JsonElement>(row.GetString(offset+8)));

    public async Task<CaseFormalPackageEnvelope> FormalPackages(Guid course,Guid actor,CancellationToken ct)
    {
        await using var conn=await source.OpenConnectionAsync(ct);await using var tx=await conn.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
        var access=await Access(conn,course,actor,false,true,ct);var staff=CanReadFormal(access);
        if(access.Role!="student"&&!staff)throw new CaseChatException(403,"你沒有本課作業的審閱權限。");
        var packages=new List<CaseFormalPackage>();
        await using(var cmd=new NpgsqlCommand("""
            SELECT p.id,p.student_id,u.display_name,p.version,p.status,p.submitted_at,p.returned_at,p.return_reason
            FROM case_formal_packages p JOIN app_users u ON u.id=p.student_id
            WHERE p.course_id=$1 AND ($2 OR p.student_id=$3) AND p.assignment_id IS NOT DISTINCT FROM @caseAssignment ORDER BY p.submitted_at DESC,p.version DESC,p.id
            """,conn))
        {Scoped(cmd,course,staff,actor);await using var row=await cmd.ExecuteReaderAsync(ct);while(await row.ReadAsync(ct))packages.Add(new(row.GetGuid(0),course,row.GetGuid(1),row.GetString(2),row.GetInt32(3),row.GetString(4),row.GetFieldValue<DateTimeOffset>(5),row.IsDBNull(6)?null:row.GetFieldValue<DateTimeOffset>(6),row.IsDBNull(7)?null:row.GetString(7),[],[]));}
        var stages=new Dictionary<Guid,List<CaseFormalPackageStage>>();var reviews=new Dictionary<Guid,List<CaseFormalReviewEvent>>();
        if(packages.Count>0){
            var ids=packages.Select(p=>p.Id).ToArray();
            await using(var cmd=new NpgsqlCommand("SELECT package_id,stage,analysis_message_id,answer_text,feedback_text,annotations,model_name,prompt_version,rule_version,rule_snapshot FROM case_formal_package_stages WHERE package_id=ANY($1)",conn))
            {Add(cmd,ids);await using var row=await cmd.ExecuteReaderAsync(ct);while(await row.ReadAsync(ct)){var id=row.GetGuid(0);if(!stages.TryGetValue(id,out var list))stages[id]=list=[];list.Add(PackageStage(row,1));}}
            await using(var cmd=new NpgsqlCommand("SELECT e.package_id,e.id,e.action,e.comment,e.created_at,e.reviewer_id,u.display_name FROM case_formal_package_reviews e JOIN app_users u ON u.id=e.reviewer_id WHERE e.package_id=ANY($1) ORDER BY e.sequence_no DESC",conn))
            {Add(cmd,ids);await using var row=await cmd.ExecuteReaderAsync(ct);while(await row.ReadAsync(ct)){var id=row.GetGuid(0);if(!reviews.TryGetValue(id,out var list))reviews[id]=list=[];list.Add(new(row.GetGuid(1),row.GetString(2),row.GetString(3),row.GetFieldValue<DateTimeOffset>(4),row.GetGuid(5),row.GetString(6)));}}
            for(var i=0;i<packages.Count;i++){
                var package=packages[i];var events=reviews.GetValueOrDefault(package.Id)??[];
                // Old "comment" saves made before any formal decision are editing drafts,
                // not published feedback. Keep their immutable rows, but never expose them
                // as a student-visible history or as repeated teacher messages.
                var published=new List<CaseFormalReviewEvent>();var decided=false;
                foreach(var entry in events.AsEnumerable().Reverse()){
                    if(entry.Action!="comment"||decided)published.Add(entry);
                    if(entry.Action is "accepted" or "returned")decided=true;
                }
                published.Reverse();
                var legacyDraft=staff&&package.Status=="submitted"?events.FirstOrDefault(entry=>entry.Action=="comment"):null;
                packages[i]=package with{Stages=stages[package.Id].OrderBy(s=>Array.IndexOf(PackageStages,s.Stage)).ToArray(),Reviews=published,
                    ReviewDraft=legacyDraft is null?null:new(legacyDraft.Comment,0,legacyDraft.CreatedAt,legacyDraft.ReviewerId)};
            }
            // Private drafts are fetched only after server-side grading authorization. Student JSON omits the property.
            if(staff){
                var drafts=new Dictionary<Guid,CaseFormalPackageDraft>();
                await using var cmd=new NpgsqlCommand("SELECT package_id,comment,version,updated_at,updated_by FROM case_formal_package_review_drafts WHERE package_id=ANY($1)",conn);
                Add(cmd,ids);await using(var row=await cmd.ExecuteReaderAsync(ct)){while(await row.ReadAsync(ct))drafts[row.GetGuid(0)]=new(row.GetString(1),row.GetInt32(2),row.GetFieldValue<DateTimeOffset>(3),row.GetGuid(4));}
                for(var i=0;i<packages.Count;i++)packages[i]=packages[i] with{ReviewDraft=drafts.GetValueOrDefault(packages[i].Id)??packages[i].ReviewDraft};
            }
        }
        var students=new List<CaseFormalStudent>();IReadOnlyList<CaseFormalPackageLatest> latest=[];
        if(staff){
            await using var cmd=new NpgsqlCommand("""
                SELECT u.id,u.display_name,u.student_number,
                  EXISTS(SELECT 1 FROM course_members m WHERE m.course_id=$1 AND m.user_id=u.id AND m.course_role='student' AND m.status='active') AS enrolled
                FROM app_users u WHERE EXISTS(SELECT 1 FROM course_members m WHERE m.course_id=$1 AND m.user_id=u.id AND m.course_role='student' AND m.status='active')
                  OR EXISTS(SELECT 1 FROM case_formal_packages p WHERE p.course_id=$1 AND p.student_id=u.id AND p.assignment_id IS NOT DISTINCT FROM @caseAssignment)
                  OR EXISTS(SELECT 1 FROM case_formal_submissions f WHERE f.course_id=$1 AND f.student_id=u.id AND @caseAssignment IS NULL)
                ORDER BY enrolled DESC,u.student_number NULLS LAST,u.display_name,u.id
                """,conn);
            Scoped(cmd,course);await using var row=await cmd.ExecuteReaderAsync(ct);while(await row.ReadAsync(ct))students.Add(new(row.GetGuid(0),row.GetString(1),row.IsDBNull(2)?null:row.GetString(2),row.GetBoolean(3)));
        }else latest=await LatestPackageSources(conn,course,actor,ct);
        await tx.CommitAsync(ct);return new(packages,students,[],latest);
    }

    // The rank is identical to stage history: rank all original attempts first, then skip trash.
    // Eligibility is checked AFTER choosing the newest visible attempt; failed/pending never fall back silently.
    private async Task<IReadOnlyList<CaseFormalPackageLatest>> LatestPackageSources(NpgsqlConnection conn,Guid course,Guid student,CancellationToken ct)
    {
        var result=new List<CaseFormalPackageLatest>();
        await using var cmd=new NpgsqlCommand("""
            WITH ranked AS (
              SELECT s.stage,m.id,m.session_id,m.created_at,m.content,m.response_status,m.trashed_at,
                row_number() OVER(PARTITION BY s.stage ORDER BY m.created_at,s.started_at,s.id DESC,m.sequence_number,m.id)::int AS n
              FROM case_analysis_sessions s JOIN case_analysis_messages m ON m.session_id=s.id AND m.role='user'
              WHERE s.course_id=$1 AND s.student_id=$2 AND NOT s.is_practice AND s.stage=ANY($3) AND s.assignment_id IS NOT DISTINCT FROM @caseAssignment
            ), latest AS (
              SELECT DISTINCT ON(stage) * FROM ranked WHERE trashed_at IS NULL ORDER BY stage,n DESC
            )
            SELECT stage,id,n,created_at,content,response_status,response_status='completed'
              AND EXISTS(SELECT 1 FROM case_analysis_messages a WHERE a.in_reply_to=r.id AND a.session_id=r.session_id AND a.role='assistant')
            FROM latest r
            """,conn);
        Scoped(cmd,course,student,PackageStages);await using var row=await cmd.ExecuteReaderAsync(ct);
        while(await row.ReadAsync(ct))result.Add(new(row.GetString(0),row.GetGuid(1),row.GetInt32(2),row.GetFieldValue<DateTimeOffset>(3),row.GetString(4),row.GetString(5),row.GetBoolean(6)));
        return result.OrderBy(s=>Array.IndexOf(PackageStages,s.Stage)).ToArray();
    }

    public async Task<CaseFormalPackageStage> PackageChoice(Guid course,Guid actor,Guid message,CancellationToken ct)
    {
        await using var conn=await source.OpenConnectionAsync(ct);await using var tx=await conn.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
        if((await Access(conn,course,actor,false,true,ct)).Role!="student")throw new CaseChatException(403,"只有學生可預覽本人的繳交作答。");
        if(!(await LatestPackageSources(conn,course,actor,ct)).Any(s=>s.MessageId==message&&s.IsEligible))throw new CaseChatException(404,"找不到目前可繳交的最新作答，請重新載入預覽。");
        await using var cmd=new NpgsqlCommand("""
            SELECT s.stage,m.id,m.content,a.content,COALESCE(a.annotations,'[]'::jsonb),a.model_name,a.prompt_version,
              COALESCE(a.rule_version,0),COALESCE(a.rule_snapshot,$4::jsonb)
            FROM case_analysis_messages m JOIN case_analysis_sessions s ON s.id=m.session_id
              JOIN case_analysis_messages a ON a.in_reply_to=m.id AND a.session_id=s.id AND a.role='assistant'
            WHERE m.id=$1 AND s.course_id=$2 AND s.student_id=$3 AND NOT s.is_practice AND s.assignment_id IS NOT DISTINCT FROM @caseAssignment
              AND m.role='user' AND m.response_status='completed' AND m.trashed_at IS NULL
            """,conn);
        Scoped(cmd,message,course,actor,JsonSerializer.Serialize(CaseClassificationRules.Defaults,PerformanceJson));
        CaseFormalPackageStage result;await using(var row=await cmd.ExecuteReaderAsync(ct)){if(!await row.ReadAsync(ct))throw new CaseChatException(404,"找不到可選擇的本人已完成作答。");result=PackageStage(row);}
        await tx.CommitAsync(ct);return result;
    }
    private async Task LockPackage(NpgsqlConnection conn,Guid course,Guid student,CancellationToken ct)
    {await using var cmd=new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended($1,741027045))",conn);Add(cmd,ScopeLock($"case-package:{course}:{student}"));await cmd.ExecuteNonQueryAsync(ct);}
    private static async Task PackageAudit(NpgsqlConnection conn,Guid course,Guid actor,Guid id,string action,int version,CancellationToken ct)
    {await using var cmd=new NpgsqlCommand("INSERT INTO audit_events(actor_user_id,entity_type,entity_id,action,metadata) VALUES($1,'courses',$2,$3,jsonb_build_object('packageId',$4::text,'version',$5::int))",conn);Add(cmd,actor,course,action,id.ToString(),version);await cmd.ExecuteNonQueryAsync(ct);}
}
