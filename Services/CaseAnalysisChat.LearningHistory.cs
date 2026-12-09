using AiTeachingAssistant.Models;
using Npgsql;
using NpgsqlTypes;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    // Same global stage numbering as ReadHistoryPage: filtering/paging follows ranking.
    private const string LearningHistoryRanks="""
        WITH ranked AS (
          SELECT m.id,m.content,m.created_at,m.response_status,m.lease_until,m.trashed_at,m.revises_message_id,s.stage,s.student_id,
            a.id assistant_id,a.created_at completed_at,COALESCE(NULLIF(btrim(a.model_name),''),NULLIF(btrim(m.model_name),'')) model_name,
            COALESCE(a.model_profile,m.model_profile) model_profile,COALESCE(a.prompt_version,m.prompt_version) prompt_version,
            COALESCE(a.rule_version,m.rule_version) rule_version,COALESCE(a.rule_snapshot,m.rule_snapshot) rule_snapshot,a.annotations,
            row_number() OVER(PARTITION BY s.student_id,s.stage ORDER BY m.created_at,s.started_at,s.id DESC,m.sequence_number,m.id)::int n
          FROM case_analysis_sessions s JOIN case_analysis_messages m ON m.session_id=s.id AND m.role='user'
          LEFT JOIN case_analysis_messages a ON a.in_reply_to=m.id AND a.session_id=s.id AND a.role='assistant' AND a.response_status='completed'
          WHERE s.course_id=$1 AND s.assignment_id IS NOT DISTINCT FROM $2::uuid AND s.student_id=ANY($3) AND NOT s.is_practice
        )
        """;

    private async Task<CaseLearningPerson> LearningPerson(NpgsqlConnection conn,Guid course,Guid student,CancellationToken ct)
    {
        await using var cmd=new NpgsqlCommand("""
            SELECT u.id,u.display_name,u.student_number,
              EXISTS(SELECT 1 FROM course_members cm WHERE cm.course_id=$1 AND cm.user_id=u.id AND cm.course_role='student' AND cm.status='active') enrolled
            FROM app_users u WHERE u.id=$3 AND (
              EXISTS(SELECT 1 FROM course_members cm WHERE cm.course_id=$1 AND cm.user_id=u.id AND cm.course_role='student' AND cm.status='active')
              OR EXISTS(SELECT 1 FROM case_analysis_sessions s WHERE s.course_id=$1 AND s.assignment_id IS NOT DISTINCT FROM $2::uuid AND s.student_id=u.id AND NOT s.is_practice)
              OR EXISTS(SELECT 1 FROM case_formal_packages p WHERE p.course_id=$1 AND p.assignment_id IS NOT DISTINCT FROM $2::uuid AND p.student_id=u.id))
            """,conn);
        BindLearningScope(cmd,course);Add(cmd,student);await using var row=await cmd.ExecuteReaderAsync(ct);
        if(!await row.ReadAsync(ct))throw new CaseChatException(404,"找不到本課指定學生的學習歷程。");
        return new(row.GetGuid(0),row.GetString(1),row.IsDBNull(2)?null:row.GetString(2),row.GetBoolean(3));
    }

    private async Task<CaseLearningTimeline> LearningTimeline(NpgsqlConnection conn,Guid course,Guid student,DateTimeOffset at,CancellationToken ct)
    {
        // One full-scope ranked batch, independent of the selected stage/page.
        // Original text is used transiently by the existing annotation validator;
        // only exact version metadata and its computed coverage leave this reader.
        await using var cmd=new NpgsqlCommand(LearningHistoryRanks+"""
            SELECT id,stage,n,created_at,
              CASE WHEN response_status='pending' AND lease_until<=$4 THEN 'failed' ELSE response_status END,
              trashed_at,assistant_id,content,annotations,rule_snapshot
            FROM ranked
            ORDER BY CASE stage WHEN 'premorbid' THEN 0 WHEN 'illnessCourse' THEN 1 WHEN 'functionalAssessment' THEN 2 ELSE 3 END,n
            """,conn);
        BindLearningScope(cmd,course);Add(cmd,new[]{student},at);
        var attempts=new List<CaseLearningTimelineAttempt>();
        await using var row=await cmd.ExecuteReaderAsync(ct);
        while(await row.ReadAsync(ct)){
            var stage=row.GetString(1);var status=row.GetString(4);
            var coverage=status=="completed"&&!row.IsDBNull(6)
                ?ReadLearningCoverage(row.GetString(7),row.IsDBNull(8)?null:row.GetString(8),row.IsDBNull(9)?null:row.GetString(9),stage):null;
            attempts.Add(new(row.GetGuid(0),stage,row.GetInt32(2),row.GetFieldValue<DateTimeOffset>(3),status,
                row.IsDBNull(5)?null:row.GetFieldValue<DateTimeOffset>(5),coverage));
        }
        if(attempts.Count==0)return new(null,null,[],attempts);
        var first=attempts.Min(a=>a.CreatedAt);var last=attempts.Max(a=>a.CreatedAt);
        var span=last.UtcDateTime.Ticks-first.UtcDateTime.Ticks;
        // Preserve the former SQL's floor-ratio bins (including duplicate times)
        // for clients that still render buckets, without rereading answer bodies.
        var buckets=attempts.GroupBy(a=>(a.Stage,Bin:span==0?0:(int)Math.Min(99m,decimal.Floor((a.CreatedAt.UtcDateTime.Ticks-first.UtcDateTime.Ticks)*100m/span))))
            .Select(group=>{
                var times=group.Select(a=>a.CreatedAt).OrderBy(value=>value).ToArray();
                return new CaseLearningTimelineBucket(group.Key.Stage,times[0],times[^1],times.Length,times);
            }).OrderBy(bucket=>bucket.Stage,StringComparer.Ordinal).ThenBy(bucket=>bucket.FirstAttemptAt).ToArray();
        return new(first,last,buckets,attempts);
    }

    public async Task<CaseLearningHistory> LearningHistory(Guid course,Guid actor,Guid student,string stage,int page,int pageSize,CancellationToken ct)
    {
        ValidateLearningPage(page,pageSize);stage=AnalysisStageCatalog.Get(Stage(stage)).Key;
        await using var conn=await source.OpenConnectionAsync(ct);
        await using var tx=await conn.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
        await RequireLearningTeacher(conn,course,actor,ct);
        var person=await LearningPerson(conn,course,student,ct);var title=await LearningAssignmentTitle(conn,course,ct);
        var counts=new Dictionary<string,CaseLearningStage>();
        await using(var cmd=new NpgsqlCommand(LearningHistoryRanks+"SELECT stage,count(*)::int,count(*) FILTER(WHERE response_status='completed' AND assistant_id IS NOT NULL)::int FROM ranked GROUP BY stage",conn))
        {
            BindLearningScope(cmd,course);Add(cmd,new[]{student});await using var row=await cmd.ExecuteReaderAsync(ct);
            while(await row.ReadAsync(ct))counts[row.GetString(0)]=new(row.GetString(0),row.GetInt32(1),row.GetInt32(2));
        }
        var events=await ReadLearningEvents(conn,course,[student],true,ct);
        var observedAt=clock.GetUtcNow();
        var analyses=await ReadLearningAnalyses(conn,course,[student],stage,pageSize,(page-1)*pageSize,observedAt,ct);
        var total=counts.GetValueOrDefault(stage)?.VersionCount??0;
        var timeline=await LearningTimeline(conn,course,student,observedAt,ct);
        await tx.CommitAsync(ct);await RecheckLearningTeacher(course,actor,ct);
        return new(person,AssignmentId,title,PackageStages.Select(key=>counts.GetValueOrDefault(key)??new(key,0,0)).ToArray(),events.Select(e=>e.Event).ToArray(),analyses.Select(a=>a.Analysis).ToArray(),page,pageSize,total,(long)page*pageSize<total,timeline);
    }

    private sealed record LearningEventRow(Guid StudentId,CaseLearningEvent Event,DateTimeOffset SubmittedAt);

    private async Task<List<LearningEventRow>> ReadLearningEvents(NpgsqlConnection conn,Guid course,Guid[] students,bool includeComments,CancellationToken ct)
    {
        var events=new List<LearningEventRow>();
        await using(var cmd=new NpgsqlCommand("""
            WITH packages AS (SELECT * FROM case_formal_packages WHERE course_id=$1 AND assignment_id IS NOT DISTINCT FROM $2::uuid AND student_id=ANY($3)),
            events AS (
              SELECT 'submission:'||p.id event_id,CASE WHEN p.version=1 THEN 'submitted' ELSE 'resubmitted' END kind,
                p.id package_id,p.version,p.submitted_at occurred_at,NULL::text reviewer,NULL::text comment,0::bigint sequence_no,p.student_id,p.submitted_at
              FROM packages p
              UNION ALL
              SELECT 'review:'||e.id,e.action,p.id,p.version,e.created_at,CASE WHEN $4 THEN u.display_name END,CASE WHEN $4 THEN e.comment END,e.sequence_no,p.student_id,p.submitted_at
              FROM packages p JOIN case_formal_package_reviews e ON e.package_id=p.id JOIN app_users u ON u.id=e.reviewer_id
              WHERE e.action IN ('accepted','returned')
            ) SELECT event_id,kind,package_id,version,occurred_at,reviewer,comment,student_id,submitted_at FROM events ORDER BY occurred_at,version,sequence_no,event_id
            """,conn))
        {
            BindLearningScope(cmd,course);Add(cmd,students,includeComments);await using var row=await cmd.ExecuteReaderAsync(ct);
            while(await row.ReadAsync(ct))events.Add(new(row.GetGuid(7),new(row.GetString(0),row.GetString(1),row.GetGuid(2),row.GetInt32(3),row.GetFieldValue<DateTimeOffset>(4),row.IsDBNull(5)?null:row.GetString(5),row.IsDBNull(6)?null:row.GetString(6)),row.GetFieldValue<DateTimeOffset>(8)));
        }
        return events;
    }

    private async Task<List<CaseLearningExportVersion>> ReadLearningAnalyses(NpgsqlConnection conn,Guid course,Guid[] students,string? stage,int limit,int offset,DateTimeOffset at,CancellationToken ct)
    {
        var analyses=new List<CaseLearningExportVersion>();
        await using(var cmd=new NpgsqlCommand(LearningHistoryRanks+"""
            , related AS (
              SELECT ranked.*,lag(id) OVER(PARTITION BY student_id,stage,content ORDER BY n) repeated_id,
                lag(id) OVER(PARTITION BY student_id,stage ORDER BY n) previous_id FROM ranked
            ), page_rows AS (SELECT * FROM related WHERE ($4::text IS NULL OR stage=$4) ORDER BY student_id,stage,n LIMIT $5 OFFSET $6)
            SELECT r.id,r.stage,r.n,r.created_at,r.completed_at,
              CASE WHEN r.response_status='pending' AND r.lease_until<=$7 THEN 'failed' ELSE r.response_status END,
              r.trashed_at,r.model_name,r.model_profile,r.prompt_version,r.rule_version,r.content,r.annotations,r.rule_snapshot,r.assistant_id,
              CASE WHEN parent.id IS NOT NULL THEN CASE WHEN parent.content=r.content THEN 'unchanged' ELSE 'revised' END
                WHEN repeated.id IS NOT NULL THEN 'repeated' WHEN previous.id IS NOT NULL THEN 'different' ELSE 'initial' END relation,
              COALESCE(parent.id,repeated.id,previous.id) compared_id,COALESCE(parent.n,repeated.n,previous.n) compared_n,
              COALESCE(parent.model_name,repeated.model_name,previous.model_name) compared_model,
              COALESCE(parent.model_profile,repeated.model_profile,previous.model_profile) compared_profile,r.student_id,
              EXISTS(SELECT 1 FROM case_formal_package_stages ps JOIN case_formal_packages p ON p.id=ps.package_id
                WHERE ps.analysis_message_id=r.id AND ps.stage=r.stage AND p.course_id=$1 AND p.assignment_id IS NOT DISTINCT FROM $2::uuid AND p.student_id=r.student_id) in_package
            FROM page_rows r
            LEFT JOIN ranked parent ON parent.id=r.revises_message_id AND parent.stage=r.stage AND parent.student_id=r.student_id
            LEFT JOIN ranked repeated ON repeated.id=r.repeated_id AND parent.id IS NULL
            LEFT JOIN ranked previous ON previous.id=r.previous_id AND parent.id IS NULL AND repeated.id IS NULL
            ORDER BY r.student_id,CASE r.stage WHEN 'premorbid' THEN 0 WHEN 'illnessCourse' THEN 1 WHEN 'functionalAssessment' THEN 2 ELSE 3 END,r.n
            """,conn))
        {
            BindLearningScope(cmd,course);Add(cmd,students);
            cmd.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Text,Value=(object?)stage??DBNull.Value});Add(cmd,limit,offset,at);
            await using var row=await cmd.ExecuteReaderAsync(ct);
            while(await row.ReadAsync(ct))
            {
                var status=row.GetString(5);var model=row.IsDBNull(7)?null:row.GetString(7);var profile=row.IsDBNull(8)?null:row.GetString(8);
                var comparedModel=row.IsDBNull(18)?null:row.GetString(18);var comparedProfile=row.IsDBNull(19)?null:row.GetString(19);
                bool? modelChanged=model is null||comparedModel is null?null:model!=comparedModel?true:
                    profile is null||comparedProfile is null?null:profile!=comparedProfile;
                var snapshot=row.IsDBNull(13)?null:row.GetString(13);
                var details=status=="completed"&&!row.IsDBNull(14)?ReadLearningCoverageDetails(row.GetString(11),row.IsDBNull(12)?null:row.GetString(12),snapshot,row.GetString(1)):null;
                var coverage=details is null?null:new CaseLearningCoverage(details.Coverage.Identified,details.Coverage.Total,details.Coverage.Percentage);
                var analysis=new CaseLearningAnalysis(row.GetGuid(0),row.GetString(1),row.GetInt32(2),row.GetFieldValue<DateTimeOffset>(3),row.IsDBNull(4)?null:row.GetFieldValue<DateTimeOffset>(4),status,
                    row.IsDBNull(6)?null:row.GetFieldValue<DateTimeOffset>(6),model,profile,row.GetString(9),row.IsDBNull(10)?null:row.GetInt32(10),coverage,row.GetString(15),
                    row.IsDBNull(16)?null:row.GetGuid(16),row.IsDBNull(17)?null:row.GetInt32(17),modelChanged);
                analyses.Add(new(row.GetGuid(20),analysis,details is null?null:new(snapshot is null?"defaults-fallback":"snapshot",details.Identified,details.Missing),row.GetBoolean(21)));
            }
        }
        return analyses;
    }

    public async Task<IReadOnlyList<CaseLearningRevision>> LearningCompare(Guid course,Guid actor,Guid student,string stage,Guid left,Guid right,CancellationToken ct)
    {
        if(left==Guid.Empty||right==Guid.Empty||left==right)throw new CaseChatException(400,"請選擇兩個不同的作答版本。");
        stage=AnalysisStageCatalog.Get(Stage(stage)).Key;
        await using var conn=await source.OpenConnectionAsync(ct);
        await using var tx=await conn.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
        await RequireLearningTeacher(conn,course,actor,ct);await LearningPerson(conn,course,student,ct);
        var revisions=new Dictionary<Guid,CaseLearningRevision>();
        await using(var cmd=new NpgsqlCommand(LearningHistoryRanks+"SELECT id,n,content FROM ranked WHERE stage=$4 AND id=ANY($5)",conn))
        {
            BindLearningScope(cmd,course);Add(cmd,new[]{student},stage,new[]{left,right});await using var row=await cmd.ExecuteReaderAsync(ct);
            while(await row.ReadAsync(ct))revisions[row.GetGuid(0)]=new(row.GetGuid(0),$"作答 #{row.GetInt32(1)}",row.GetString(2));
        }
        if(revisions.Count!=2)throw new CaseChatException(404,"找不到同作業、學生與階段的兩個作答版本。");
        await tx.CommitAsync(ct);await RecheckLearningTeacher(course,actor,ct);
        return new[]{revisions[left],revisions[right]};
    }
}
