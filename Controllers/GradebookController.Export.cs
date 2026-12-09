using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace AiTeachingAssistant.Controllers;

public sealed partial class GradebookController
{
    [HttpPost("export")]
    public async Task<IActionResult> Export(Guid course,GradebookExportRequest input,CancellationToken ct)
    {
        Response.Headers.CacheControl="no-store";Response.Headers.Pragma="no-cache";
        try
        {
            if(experience.IsPractice)throw new AssignmentWorkflowException(403,"學生視角不能匯出課程成績。");
            if(input?.ItemIds is not {} requested)throw new AssignmentWorkflowException(400,"請明確指定要匯出的評分項目；空陣列表示只匯出學生與總分。");
            if(requested.Length>GradebookExportLimits.Items)throw new AssignmentWorkflowException(413,"匯出項目超過上限，請縮小篩選範圍。");
            var itemIds=requested.ToArray();
            if(itemIds.Any(id=>id==Guid.Empty)||itemIds.Distinct().Count()!=itemIds.Length)throw new AssignmentWorkflowException(400,"匯出項目識別碼無效或重複。");
            GradebookExportReport report;
            await using(var conn=await source.OpenConnectionAsync(ct))
            {
                await using var tx=await conn.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead,ct);
                await RequireExportStaff(conn,course,ct);
                await using(var selected=new NpgsqlCommand("SELECT count(*) FROM course_grade_items WHERE course_id=$1 AND id=ANY($2)",conn))
                {
                    selected.Parameters.AddWithValue(course);selected.Parameters.AddWithValue(itemIds);
                    if((long)(await selected.ExecuteScalarAsync(ct))! != itemIds.Length)throw new AssignmentWorkflowException(400,"匯出項目已變更或不屬於本課程，請重新載入。");
                }
                string title;DateTimeOffset generatedAt;
                await using(var info=new NpgsqlCommand("""
                    SELECT c.title,transaction_timestamp(),
                      (SELECT count(*) FROM course_members m JOIN app_users u ON u.id=m.user_id
                       WHERE m.course_id=c.id AND m.course_role='student' AND m.status='active' AND u.status='active')
                    FROM courses c WHERE c.id=$1
                    """,conn))
                {
                    info.Parameters.AddWithValue(course);await using var row=await info.ExecuteReaderAsync(ct);await row.ReadAsync(ct);
                    title=row.GetString(0);generatedAt=row.GetFieldValue<DateTimeOffset>(1);var students=row.GetInt64(2);
                    if(students>int.MaxValue)throw new AssignmentWorkflowException(413,"匯出學生超過容量上限，未截斷資料。");
                    GradebookExcelWriter.ValidateLimits((int)students,itemIds.Length);
                }
                // Keep all items and scores for the existing whole-course averages.
                // Item selection affects only the exported assessment columns.
                var snapshot=await ReadSnapshot(conn,course,ct);
                report=new(course,title,generatedAt,snapshot,itemIds);
                await tx.CommitAsync(ct);
            }
            var bytes=GradebookExcelWriter.Write(report,ct);
            // Workbook generation may take time. A new transaction sees current
            // membership and holds it stable until the counts-only audit commits.
            await using(var conn=await source.OpenConnectionAsync(ct))
            {
                await using var tx=await conn.BeginTransactionAsync(ct);
                await RequireExportStaff(conn,course,ct,true);
                await using var audit=new NpgsqlCommand("""
                    INSERT INTO audit_events(actor_user_id,entity_type,entity_id,action,metadata)
                    VALUES($1,'courses',$2,'gradebook.exported',jsonb_build_object(
                      'studentCount',$3::int,'itemCount',$4::int,'cellCount',$5::bigint))
                    """,conn);
                audit.Parameters.AddWithValue(Actor);audit.Parameters.AddWithValue(course);audit.Parameters.AddWithValue(report.Snapshot.Students.Count);
                audit.Parameters.AddWithValue(itemIds.Length);audit.Parameters.AddWithValue((report.Snapshot.Students.Count+1L)*(5L+2L*itemIds.Length));
                await audit.ExecuteNonQueryAsync(ct);await tx.CommitAsync(ct);
            }
            ct.ThrowIfCancellationRequested();
            return File(bytes,GradebookExcelWriter.ContentType,GradebookExcelWriter.FileName(report));
        }
        catch(AssignmentWorkflowException error){return StatusCode(error.StatusCode,new{error=error.Message});}
    }
    private async Task RequireExportStaff(NpgsqlConnection conn,Guid course,CancellationToken ct,bool lockRead=false)
    {
        if(experience.IsPractice||!AssignmentPolicy.IsStaff(await Access(conn,course,false,ct,lockRead)))
            throw new AssignmentWorkflowException(403,"只有本課程的教師或助教可匯出課程成績。");
    }
}
