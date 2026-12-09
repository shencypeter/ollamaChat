using AiTeachingAssistant.Models;
using Npgsql;
using NpgsqlTypes;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public async Task<CaseLearningExportReport> LearningExport(Guid course,Guid actor,Guid? studentId,string? search,string? status,CancellationToken ct)
    {
        var filters=LearningFilters(search,status);
        if(studentId==Guid.Empty)throw new CaseChatException(400,"請指定有效的學生。");
        if(studentId.HasValue&&(filters.Search.Length>0||filters.Status!="all"))throw new CaseChatException(400,"個別學習歷程匯出包含該學生全部階段與版本，不能套用全班名單篩選。");
        await using var conn=await source.OpenConnectionAsync(ct);
        await using var tx=await conn.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
        await RequireLearningTeacher(conn,course,actor,ct);
        if(studentId is {} student)await LearningPerson(conn,course,student,ct);
        var assignmentTitle=await LearningAssignmentTitle(conn,course,ct);
        string courseTitle;DateTimeOffset generatedAt;
        await using(var cmd=new NpgsqlCommand("SELECT title,transaction_timestamp() FROM courses WHERE id=$1",conn)){
            Add(cmd,course);await using var row=await cmd.ExecuteReaderAsync(ct);await row.ReadAsync(ct);
            courseTitle=row.GetString(0);generatedAt=row.GetFieldValue<DateTimeOffset>(1);
        }
        // Count before fetching any report rows or answer snapshots. These are the
        // same filtered roster/count CTEs used by the on-screen statistics.
        await using(var cmd=new NpgsqlCommand(LearningScopeCtes+LearningFilterCtes+"""
            SELECT count(*)::bigint,COALESCE(sum(versions),0)::bigint,
              (SELECT count(*) FROM scoped_packages p JOIN filtered f ON f.id=p.student_id)
              +(SELECT count(*) FROM scoped_packages p JOIN filtered f ON f.id=p.student_id
                JOIN case_formal_package_reviews e ON e.package_id=p.id WHERE e.action IN ('accepted','returned'))
            FROM filtered
            """,conn)){
            BindLearningFilter(cmd,course,filters.Search,filters.Status,studentId);
            await using var row=await cmd.ExecuteReaderAsync(ct);await row.ReadAsync(ct);
            if(row.GetInt64(0)>CaseLearningExportLimits.Students||row.GetInt64(1)>CaseLearningExportLimits.Versions||row.GetInt64(2)>CaseLearningExportLimits.Events)
                throw new CaseChatException(413,"匯出資料超過上限（1,000 名學生、20,000 個版本或 20,000 筆正式事件），請縮小篩選範圍或改為個別學生匯出。");
        }
        var stats=await ReadLearningStatistics(conn,course,filters.Search,filters.Status,studentId,CaseLearningExportLimits.Students,0,ct);
        var ids=stats.Students.Select(s=>s.Summary.Id).ToArray();
        var versions=ids.Length==0?[]:await ReadLearningAnalyses(conn,course,ids,null,CaseLearningExportLimits.Versions,0,generatedAt,ct);
        var events=ids.Length==0?[]:await ReadLearningEvents(conn,course,ids,false,ct);
        var mappings=new Dictionary<(Guid,string),CaseLearningExportStageVersion>();
        var versionMap=versions.ToDictionary(v=>v.Analysis.Id);
        if(events.Count>0){
            await using var cmd=new NpgsqlCommand("""
                SELECT p.id,p.student_id,ps.stage,ps.analysis_message_id
                FROM case_formal_packages p JOIN case_formal_package_stages ps ON ps.package_id=p.id
                WHERE p.course_id=$1 AND p.assignment_id IS NOT DISTINCT FROM $2::uuid AND p.student_id=ANY($3)
                """,conn);
            BindLearningScope(cmd,course);Add(cmd,ids);await using var row=await cmd.ExecuteReaderAsync(ct);
            while(await row.ReadAsync(ct)){
                var stage=row.GetString(2);var message=row.GetGuid(3);
                var number=versionMap.TryGetValue(message,out var version)&&version.StudentId==row.GetGuid(1)&&version.Analysis.Stage==stage?version.Analysis.Number:(int?)null;
                mappings[(row.GetGuid(0),stage)]=new(stage,message,number);
            }
        }
        var exportedEvents=events.Select(value=>new CaseLearningExportEvent(value.StudentId,value.Event.Id,value.Event.Kind,
            value.Event.PackageId,value.Event.FormalVersion,value.Event.At,value.SubmittedAt,
            PackageStages.Select(stage=>mappings.GetValueOrDefault((value.Event.PackageId,stage))??new(stage,null,null)).ToArray())).ToArray();
        var assessments=await ReadLearningAssessmentRecords(conn,course,ids,ct);
        await tx.CommitAsync(ct);await RecheckLearningTeacher(course,actor,ct);
        return new(course,courseTitle,AssignmentId,assignmentTitle,studentId,filters.Search,filters.Status,generatedAt,stats.Summary,stats.Students,versions,exportedEvents)
        {QuizRecords=assessments.QuizRecords,AssignmentRecords=assessments.AssignmentRecords};
    }

    // Called only after the workbook has been generated successfully. A fresh
    // transaction rechecks and locks authorization while recording the download.
    public async Task CompleteLearningExport(Guid course,Guid actor,CaseLearningExportReport report,CancellationToken ct)
    {
        if(report.CourseId!=course||report.AssignmentId!=AssignmentId)throw new CaseChatException(400,"匯出範圍不一致。");
        await RecheckLearningTeacher(course,actor,ct);
        await using var conn=await source.OpenConnectionAsync(ct);await using var tx=await conn.BeginTransactionAsync(ct);
        await RequireLearningTeacher(conn,course,actor,ct);
        await using(var cmd=new NpgsqlCommand("""
            INSERT INTO audit_events(actor_user_id,entity_type,entity_id,action,metadata)
            VALUES($1,'courses',$2,'case_learning.exported',jsonb_build_object('assignmentId',$3::uuid,
              'scope',$4::text,'studentCount',$5::int,'versionCount',$6::int,'eventCount',$7::int,'hasSearch',$8::boolean,'status',$9::text,
              'quizRecordCount',$10::int,'assignmentRecordCount',$11::int))
            """,conn)){
            Add(cmd,actor,course);cmd.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Uuid,Value=(object?)AssignmentId??DBNull.Value});
            Add(cmd,report.StudentId.HasValue?"student":"class",report.Students.Count,report.Versions.Count,report.Events.Count,report.Search.Length>0,report.Status,report.QuizRecords.Count,report.AssignmentRecords.Count);
            await cmd.ExecuteNonQueryAsync(ct);
        }
        await tx.CommitAsync(ct);
    }
}
