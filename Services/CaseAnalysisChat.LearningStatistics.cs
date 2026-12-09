using AiTeachingAssistant.Models;
using Npgsql;
using NpgsqlTypes;
using System.Text.Json;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    // $1 course, $2 nullable assignment, $5 optional individually authorized student.
    // Aggregate independent relations before joining;
    // a package's four stages and multiple review events must never multiply its count.
    private const string LearningScopeCtes="""
        WITH scoped_packages AS (
          SELECT * FROM case_formal_packages WHERE course_id=$1 AND assignment_id IS NOT DISTINCT FROM $2::uuid
        ), latest_packages AS (
          SELECT DISTINCT ON(student_id) student_id,id,status FROM scoped_packages ORDER BY student_id,version DESC
        ), package_counts AS (
          SELECT student_id,count(*)::int submission_count,max(submitted_at) updated_at FROM scoped_packages GROUP BY student_id
        ), review_counts AS (
          SELECT p.student_id,count(*) FILTER(WHERE e.action='returned')::int return_count,max(e.created_at) updated_at
          FROM scoped_packages p JOIN case_formal_package_reviews e ON e.package_id=p.id
          WHERE e.action IN ('accepted','returned') GROUP BY p.student_id
        ), rounds AS (
          SELECT s.student_id,s.stage,m.id,m.created_at,m.trashed_at,
            m.response_status='completed' AND a.id IS NOT NULL AS analyzed,
            greatest(m.created_at,a.created_at,s.last_activity_at,m.trashed_at) updated_at,
            NOT EXISTS(SELECT 1 FROM case_formal_package_stages ps JOIN scoped_packages p ON p.id=ps.package_id WHERE ps.analysis_message_id=m.id)
              AND NOT EXISTS(SELECT 1 FROM case_formal_submissions f WHERE f.analysis_message_id=m.id AND f.course_id=$1) AS draft
          FROM case_analysis_sessions s JOIN case_analysis_messages m ON m.session_id=s.id AND m.role='user'
          LEFT JOIN case_analysis_messages a ON a.in_reply_to=m.id AND a.session_id=s.id AND a.role='assistant' AND a.response_status='completed'
          WHERE s.course_id=$1 AND s.assignment_id IS NOT DISTINCT FROM $2::uuid AND NOT s.is_practice
        ), stage_counts AS (
          SELECT student_id,stage,count(*)::int versions,count(*) FILTER(WHERE analyzed)::int analyzed,
            count(*) FILTER(WHERE draft)::int drafts,max(updated_at) updated_at,max(created_at) latest_attempt_at
          FROM rounds GROUP BY student_id,stage
        ), round_counts AS (
          SELECT student_id,sum(versions)::int versions,sum(analyzed)::int analyzed,sum(drafts)::int drafts,max(updated_at) updated_at,max(latest_attempt_at) latest_attempt_at
          FROM stage_counts GROUP BY student_id
        ), attempt_activity AS (
          SELECT s.student_id,max(e.occurred_at) updated_at
          FROM audit_events e JOIN case_analysis_messages m ON m.id::text=e.metadata->>'messageId' AND m.role='user'
          JOIN case_analysis_sessions s ON s.id=m.session_id
          WHERE e.entity_type='courses' AND e.entity_id=$1 AND e.action IN ('case_chat.attempt_trashed','case_chat.attempt_restored')
            AND s.course_id=$1 AND s.assignment_id IS NOT DISTINCT FROM $2::uuid AND NOT s.is_practice
            AND e.actor_user_id=s.student_id AND e.metadata->>'sessionId'=s.id::text
          GROUP BY s.student_id
        ), students AS (
          SELECT u.id,u.display_name,u.student_number,COALESCE(p.status,'missing') status,p.id package_id,
            COALESCE(pc.submission_count,0) submission_count,COALESCE(rc.return_count,0) return_count,
            COALESCE(ac.versions,0) versions,COALESCE(ac.analyzed,0) analyzed,COALESCE(ac.drafts,0) drafts,
            greatest(ac.updated_at,pc.updated_at,rc.updated_at,activity.updated_at) updated_at,
            ac.latest_attempt_at,pc.updated_at latest_submission_at,
            EXISTS(SELECT 1 FROM course_members cm WHERE cm.course_id=$1 AND cm.user_id=u.id AND cm.course_role='student' AND cm.status='active') is_enrolled
          FROM app_users u
          LEFT JOIN latest_packages p ON p.student_id=u.id LEFT JOIN package_counts pc ON pc.student_id=u.id
          LEFT JOIN review_counts rc ON rc.student_id=u.id LEFT JOIN round_counts ac ON ac.student_id=u.id
          LEFT JOIN attempt_activity activity ON activity.student_id=u.id
          WHERE EXISTS(SELECT 1 FROM course_members cm WHERE cm.course_id=$1 AND cm.user_id=u.id AND cm.course_role='student' AND cm.status='active') OR u.id=$5::uuid
        )
        """;

    private const string LearningFilterCtes="""
        , filtered AS (
          SELECT * FROM students WHERE ($5::uuid IS NULL AND is_enrolled OR id=$5::uuid)
            AND ($3='' OR strpos(lower(display_name||' '||COALESCE(student_number,'')),lower($3))>0)
            AND ($4='all' OR ($4='hasSubmission' AND submission_count>0) OR status=$4)
        )
        """;

    private void BindLearningFilter(NpgsqlCommand cmd,Guid course,string search,string status,Guid? student)
    {
        BindLearningScope(cmd,course);Add(cmd,search,status);
        cmd.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Uuid,Value=(object?)student??DBNull.Value});
    }

    private static (string Search,string Status) LearningFilters(string? search,string? status)
    {
        search=search?.Trim()??"";status=string.IsNullOrEmpty(status)?"all":status;
        if(search.Length>100||status is not ("all" or "hasSubmission" or "missing" or "submitted" or "returned" or "accepted"))throw new CaseChatException(400,"學習歷程篩選條件無效。");
        return(search,status);
    }

    private void BindLearningScope(NpgsqlCommand cmd,Guid course)
    {
        Add(cmd,course);
        cmd.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Uuid,Value=(object?)AssignmentId??DBNull.Value});
    }
    private async Task RequireLearningTeacher(NpgsqlConnection conn,Guid course,Guid actor,CancellationToken ct)
    {
        if((await Access(conn,course,actor,false,true,ct)).Role!="teacher")throw new CaseChatException(403,"只有本課教師可查看學生學習歷程。");
    }
    private async Task RecheckLearningTeacher(Guid course,Guid actor,CancellationToken ct)
    {
        if((await Access(course,actor,false,ct)).Role!="teacher")throw new CaseChatException(403,"教師查閱權限已變更，請重新載入。");
    }
    private static void ValidateLearningPage(int page,int pageSize)
    {
        if(page<1||page>100000||pageSize<1||pageSize>50)throw new CaseChatException(400,"學習歷程分頁參數無效。");
    }

    public async Task<CaseLearningStatistics> LearningStatistics(Guid course,Guid actor,int page,int pageSize,string? search,string? status,CancellationToken ct)
    {
        ValidateLearningPage(page,pageSize);var filters=LearningFilters(search,status);
        await using var conn=await source.OpenConnectionAsync(ct);
        await using var tx=await conn.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
        await RequireLearningTeacher(conn,course,actor,ct);
        var title=await LearningAssignmentTitle(conn,course,ct);
        var result=await ReadLearningStatistics(conn,course,filters.Search,filters.Status,null,pageSize,(page-1)*pageSize,ct);
        await tx.CommitAsync(ct);await RecheckLearningTeacher(course,actor,ct);
        return new(AssignmentId,title,result.Summary,result.Students.Select(s=>s.Summary).ToArray(),page,pageSize,result.Total,(long)page*pageSize<result.Total);
    }

    private async Task<(CaseLearningSummary Summary,List<CaseLearningExportStudent> Students,int Total)> ReadLearningStatistics(
        NpgsqlConnection conn,Guid course,string search,string status,Guid? student,int limit,int offset,CancellationToken ct)
    {
        CaseLearningSummary summary;List<CaseLearningExportStudent> students;int total;
        await using(var cmd=new NpgsqlCommand(LearningScopeCtes+LearningFilterCtes+"""
            , page_rows AS (SELECT * FROM filtered ORDER BY student_number NULLS LAST,display_name,id LIMIT $6 OFFSET $7)
            SELECT jsonb_build_object('enrolled',count(*),'missing',count(*) FILTER(WHERE status='missing'),
              'handed',count(*) FILTER(WHERE status IN ('submitted','accepted')),'pendingReview',count(*) FILTER(WHERE status='submitted'),
              'returned',count(*) FILTER(WHERE status='returned'),'completed',count(*) FILTER(WHERE status='accepted')),
              (SELECT count(*)::int FROM filtered),
              COALESCE((SELECT jsonb_agg(jsonb_build_object('isEnrolled',p.is_enrolled,'latestAttemptAt',p.latest_attempt_at,'latestFormalSubmissionAt',p.latest_submission_at,
                'summary',jsonb_build_object('id',p.id,'displayName',p.display_name,'studentNumber',p.student_number,'status',p.status,
                'formalSubmissionCount',p.submission_count,'returnCount',p.return_count,'totalVersionCount',p.versions,
                'analyzedVersionCount',p.analyzed,'draftVersionCount',p.drafts,'lastUpdatedAt',p.updated_at,'latestPackageId',p.package_id,
                'stages',COALESCE((SELECT jsonb_agg(jsonb_build_object('stage',sc.stage,'versionCount',sc.versions,'analyzedVersionCount',sc.analyzed))
                  FROM stage_counts sc WHERE sc.student_id=p.id),'[]'::jsonb))) ORDER BY p.student_number NULLS LAST,p.display_name,p.id) FROM page_rows p),'[]'::jsonb)
            FROM students WHERE is_enrolled
            """,conn))
        {
            BindLearningFilter(cmd,course,search,status,student);Add(cmd,limit,offset);
            await using var row=await cmd.ExecuteReaderAsync(ct);await row.ReadAsync(ct);
            summary=JsonSerializer.Deserialize<CaseLearningSummary>(row.GetString(0),PerformanceJson)!;total=row.GetInt32(1);
            students=JsonSerializer.Deserialize<List<CaseLearningExportStudent>>(row.GetString(2),PerformanceJson)!;
        }
        // One bounded batch of up to limit * 4 answer snapshots supplies coverage.
        var latest=new Dictionary<(Guid,string),CaseLearningLatest>();
        if(students.Count>0)
        {
            await using var cmd=new NpgsqlCommand(LearningHistoryRanks+"""
                SELECT DISTINCT ON(student_id,stage) student_id,stage,id,n,created_at,model_name,rule_version,content,annotations,rule_snapshot
                FROM ranked WHERE response_status='completed' AND assistant_id IS NOT NULL AND trashed_at IS NULL ORDER BY student_id,stage,n DESC
                """,conn);
            BindLearningScope(cmd,course);Add(cmd,students.Select(s=>s.Summary.Id).ToArray());
            await using var row=await cmd.ExecuteReaderAsync(ct);
            while(await row.ReadAsync(ct))
            {
                var coverage=ReadLearningCoverage(row.GetString(7),row.IsDBNull(8)?null:row.GetString(8),row.IsDBNull(9)?null:row.GetString(9),row.GetString(1));
                latest[(row.GetGuid(0),row.GetString(1))]=new(row.GetGuid(2),row.GetInt32(3),row.GetFieldValue<DateTimeOffset>(4),row.IsDBNull(5)?null:row.GetString(5),row.IsDBNull(6)?null:row.GetInt32(6),coverage.Identified,coverage.Total,coverage.Percentage);
            }
        }
        students=students.Select(s=>s with{Summary=s.Summary with{Stages=PackageStages.Select(stage=>{
            var counts=s.Summary.Stages.FirstOrDefault(value=>value.Stage==stage)??new(stage,0,0);
            return counts with{LatestAnalysis=latest.GetValueOrDefault((s.Summary.Id,stage))};
        }).ToArray()}}).ToList();
        return(summary,students,total);
    }

    private static CaseLearningCoverage ReadLearningCoverage(string content,string? annotations,string? snapshot,string stage)
    {
        var result=ReadLearningCoverageDetails(content,annotations,snapshot,stage).Coverage;
        return new(result.Identified,result.Total,result.Percentage);
    }

    private static CaseClassificationCoverageDetails ReadLearningCoverageDetails(string content,string? annotations,string? snapshot,string stage)
    {
        var rules=snapshot is null?CaseClassificationRules.Defaults:JsonSerializer.Deserialize<CaseClassificationRuleDefinition[]>(snapshot,PerformanceJson)??[];
        var values=annotations is null?[]:JsonSerializer.Deserialize<CaseTextAnnotation[]>(annotations,PerformanceJson)??[];
        return CaseClassificationCoverage.Describe(content,values,rules,stage);
    }
}
