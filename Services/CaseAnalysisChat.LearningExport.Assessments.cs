using AiTeachingAssistant.Models;
using Npgsql;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    // Assignment scopes and ordinary activities share a catalog, but their
    // submissions are independent. Only the already-authorized roster is reused.
    private const string LearningAssessmentRows="""
        WITH selected AS (SELECT DISTINCT unnest($2::uuid[]) AS student_id),
        online AS (
          SELECT a.id,a.title,a.status,a.max_score,
            EXISTS(SELECT 1 FROM course_grade_items i WHERE i.source_assignment_id=a.id) AS is_quiz
          FROM assignments a WHERE a.course_id=$1 AND a.submission_mode='individual'
        ), reports AS (
          SELECT id,title,status,max_score,submission_mode FROM report_assignments WHERE course_id=$1
        ), report_owners AS (
          SELECT m.submission_id,m.report_id,m.student_id,m.override_score,m.published_score
          FROM report_snapshot m JOIN report_submissions s ON s.id=m.submission_id AND s.report_id=m.report_id AND NOT s.is_practice
          JOIN reports a ON a.id=m.report_id JOIN selected p ON p.student_id=m.student_id
        ), assessment_rows AS (
          SELECT p.student_id,a.id AS assessment_id,a.title,
            CASE WHEN a.is_quiz THEN 'quiz' ELSE 'assignment' END AS kind,a.status AS activity_status,
            CASE WHEN r.id IS NOT NULL THEN 'formal_revision' WHEN s.id IS NOT NULL OR start.started_at IS NOT NULL THEN 'current' ELSE 'not_started' END AS record_kind,
            COALESCE(s.status,CASE WHEN start.started_at IS NOT NULL THEN 'started' ELSE 'not_started' END) AS submission_status,
            s.id AS submission_id,r.id AS revision_id,r.revision_no AS revision_number,
            CASE WHEN r.id IS NOT NULL THEN count(r.id) OVER(PARTITION BY s.id)::int
                 WHEN s.status IN ('submitted','withdrawn') THEN NULL ELSE 0 END AS submission_count,
            COALESCE(r.submitted_at,s.submitted_at) AS submitted_at,GREATEST(s.created_at,start.started_at) AS saved_at,
            NULL::numeric AS current_score,NULL::numeric AS published_score,a.max_score,NULL::timestamptz AS graded_at,NULL::text AS group_name
          FROM online a CROSS JOIN selected p
          LEFT JOIN submissions s ON s.assignment_id=a.id AND s.student_user_id=p.student_id AND NOT s.is_practice
          LEFT JOIN submission_revisions r ON r.submission_id=s.id
          LEFT JOIN quiz_learning_starts start ON start.assignment_id=a.id AND start.user_id=p.student_id AND NOT start.is_practice
          UNION ALL
          SELECT p.student_id,a.id,a.title,'exam',a.status,
            CASE WHEN s.id IS NULL THEN 'not_started' ELSE 'current' END,
            CASE WHEN s.id IS NULL THEN 'not_started' WHEN s.submitted_at IS NULL THEN 'draft' ELSE 'submitted' END,
            s.id,NULL::uuid,NULL::int,CASE WHEN s.submitted_at IS NULL THEN 0 ELSE 1 END,s.submitted_at,NULL::timestamptz,
            s.score,s.score,100::numeric,NULL::timestamptz,NULL::text
          FROM exams a CROSS JOIN selected p LEFT JOIN exam_attempts s ON s.exam_id=a.id AND s.student_id=p.student_id
          WHERE a.course_id=$1
          UNION ALL
          SELECT p.student_id,a.id,a.title,CASE WHEN a.submission_mode='group' THEN 'report_group' ELSE 'report_individual' END,a.status,
            CASE WHEN s.id IS NULL THEN 'not_started' ELSE 'current' END,
            CASE WHEN s.id IS NULL THEN 'not_started' WHEN s.returned THEN 'returned' ELSE 'submitted' END,
            s.id,NULL::uuid,s.revision,NULL::int,s.submitted_at,NULL::timestamptz,
            CASE WHEN s.id IS NOT NULL THEN COALESCE(own.override_score,s.score) END,
            CASE WHEN s.group_id IS NULL THEN s.published_score ELSE own.published_score END,
            a.max_score,s.graded_at,NULLIF(s.group_name,'')
          FROM reports a CROSS JOIN selected p
          LEFT JOIN report_owners own ON own.report_id=a.id AND own.student_id=p.student_id
          LEFT JOIN report_submissions s ON s.report_id=a.id AND NOT s.is_practice
            AND (s.id=own.submission_id OR s.group_id IS NULL AND s.student_id=p.student_id)
          WHERE a.submission_mode='individual' OR own.submission_id IS NOT NULL OR EXISTS(
            SELECT 1 FROM report_groups rg JOIN course_group_members gm ON gm.group_id=rg.group_id AND gm.left_at IS NULL
            WHERE rg.report_id=a.id AND gm.user_id=p.student_id)
        )
        """;

    private static async Task<(IReadOnlyList<CaseLearningAssessmentRecord> QuizRecords,IReadOnlyList<CaseLearningAssessmentRecord> AssignmentRecords)> ReadLearningAssessmentRecords(
        NpgsqlConnection conn,Guid course,Guid[] ids,CancellationToken ct)
    {
        if(ids.Length==0)return ([],[]);
        NpgsqlCommand Query(string suffix)
        {
            var command=new NpgsqlCommand(LearningAssessmentRows+suffix,conn);
            command.Parameters.AddWithValue(course);command.Parameters.AddWithValue(ids);return command;
        }
        static CaseChatException TooMany()=>new(413,"測驗或一般作業匯出資料超過每表 20,000 筆上限，請縮小學生篩選範圍或改為個別學生匯出。");
        // Count the same row identities before selecting grades. No answer JSON,
        // question text, files, comments, or peer-review bodies enter this reader.
        await using(var count=Query("""
            SELECT count(*) FILTER(WHERE kind IN ('quiz','exam')),count(*) FILTER(WHERE kind NOT IN ('quiz','exam')) FROM assessment_rows
            """))
        await using(var row=await count.ExecuteReaderAsync(ct)){
            await row.ReadAsync(ct);
            if(row.GetInt64(0)>CaseLearningExportLimits.AssessmentRecords||row.GetInt64(1)>CaseLearningExportLimits.AssessmentRecords)throw TooMany();
        }
        var quizzes=new List<CaseLearningAssessmentRecord>();var assignments=new List<CaseLearningAssessmentRecord>();
        await using var command=Query("""
            SELECT a.student_id,a.assessment_id,a.title,a.kind,a.activity_status,a.record_kind,a.submission_status,
              a.submission_id,a.revision_id,a.revision_number,a.submission_count,a.submitted_at,
              GREATEST(a.saved_at,a.submitted_at,a.graded_at,g.graded_at,published.released_at,modified.at),
              CASE WHEN a.kind IN ('quiz','assignment') THEN
                CASE WHEN g.released_at IS NOT NULL THEN 'released'
                     WHEN g.id IS NOT NULL AND published.id IS NOT NULL THEN 'released_with_draft'
                     WHEN g.id IS NOT NULL AND g.grader_user_id IS NULL THEN 'auto_scored'
                     WHEN g.id IS NOT NULL THEN 'draft'
                     WHEN q.snapshot_id IS NOT NULL THEN 'pending_essay' ELSE 'ungraded' END
                ELSE CASE WHEN a.published_score IS NOT NULL AND a.current_score IS DISTINCT FROM a.published_score AND a.current_score IS NOT NULL THEN 'released_with_draft'
                          WHEN a.published_score IS NOT NULL THEN 'released'
                          WHEN a.current_score IS NOT NULL THEN 'draft' ELSE 'ungraded' END END,
              CASE WHEN a.kind IN ('quiz','assignment') THEN g.score ELSE a.current_score END,
              CASE WHEN a.kind IN ('quiz','assignment') THEN published.score ELSE a.published_score END,
              a.max_score,COALESCE(g.graded_at,a.graded_at),published.released_at,a.group_name
            FROM assessment_rows a
            LEFT JOIN LATERAL (
              SELECT id,score,graded_at,released_at,grader_user_id FROM grades WHERE submission_revision_id=a.revision_id ORDER BY graded_at DESC,id DESC LIMIT 1
            ) g ON true
            LEFT JOIN LATERAL (
              SELECT id,score,released_at FROM grades WHERE submission_revision_id=a.revision_id AND released_at IS NOT NULL ORDER BY graded_at DESC,id DESC LIMIT 1
            ) published ON true
            LEFT JOIN quiz_grading q ON q.snapshot_id=a.revision_id
            LEFT JOIN LATERAL (
              SELECT max(r.created_at) AS at FROM submission_answers sa JOIN answer_revisions r ON r.answer_id=sa.id
              WHERE a.kind IN ('quiz','assignment') AND a.revision_id IS NULL AND sa.submission_id=a.submission_id
            ) modified ON true
            ORDER BY a.student_id,a.kind,a.title,a.assessment_id,a.submission_id,a.revision_number NULLS FIRST,a.revision_id
            LIMIT $3
            """);
        command.Parameters.AddWithValue(CaseLearningExportLimits.AssessmentRecords*2+1);
        await using var reader=await command.ExecuteReaderAsync(ct);
        DateTimeOffset? At(int index)=>reader.IsDBNull(index)?null:reader.GetFieldValue<DateTimeOffset>(index);
        decimal? Score(int index)=>reader.IsDBNull(index)?null:reader.GetDecimal(index);
        while(await reader.ReadAsync(ct)){
            var record=new CaseLearningAssessmentRecord(reader.GetGuid(0),reader.GetGuid(1),reader.GetString(2),reader.GetString(3),reader.GetString(4),
                reader.GetString(5),reader.GetString(6),reader.IsDBNull(7)?null:reader.GetGuid(7),reader.IsDBNull(8)?null:reader.GetGuid(8),
                reader.IsDBNull(9)?null:reader.GetInt32(9),reader.IsDBNull(10)?null:reader.GetInt32(10),At(11),At(12),reader.GetString(13),
                Score(14),Score(15),Score(16),At(17),At(18),reader.IsDBNull(19)?null:reader.GetString(19));
            var destination=record.Kind is "quiz" or "exam"?quizzes:assignments;
            if(destination.Count>=CaseLearningExportLimits.AssessmentRecords)throw TooMany();
            destination.Add(record);
        }
        return (quizzes,assignments);
    }
}
