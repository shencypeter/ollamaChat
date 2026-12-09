using Npgsql;
using NpgsqlTypes;

namespace AiTeachingAssistant.Services;

public sealed record TeachingDashboardSummary(long OrdinaryPending,long CasePending,long UnansweredQuestions,string? CaseReviewUrl);

// Read projections only: formal snapshots and append-only review events remain the source of truth.
public static class CaseDashboardProjection
{
    // The ordinary queue intentionally reads only E-learning tables. A case package is
    // one review task regardless of the number of stage revisions or saved review drafts.
    public const string TeachingSummary = """
        , teaching_courses AS (
          SELECT c.id,m.course_role,m.ta_restrictions FROM courses c
          JOIN course_members m ON m.course_id=c.id JOIN app_users u ON u.id=m.user_id
          WHERE m.user_id=$1 AND m.status='active' AND u.status='active' AND c.status='active'
            AND m.course_role IN ('teacher','ta') AND NOT $3
            AND ($4::uuid IS NULL OR c.id=$4)
            AND ($5='' OR c.term_code=$5) AND ($6='' OR split_part(c.term_code,'-',1)=$6)
            AND ($7='' OR split_part(c.term_code,'-',2)=$7)
        ), grading_courses AS (
          SELECT id FROM teaching_courses WHERE course_role='teacher' OR NOT ('grading'=ANY(ta_restrictions))
        ), ordinary_pending AS (
          SELECT s.id FROM grading_courses c JOIN assignments a ON a.course_id=c.id
          JOIN submissions s ON s.assignment_id=a.id JOIN app_users u ON u.id=s.student_user_id
          WHERE a.status<>'draft' AND s.status='submitted' AND NOT s.is_practice
            AND NOT EXISTS(SELECT 1 FROM grades g WHERE g.submission_revision_id=(
              SELECT r.id FROM submission_revisions r WHERE r.submission_id=s.id ORDER BY r.revision_no DESC LIMIT 1))
          UNION ALL
          SELECT s.id FROM grading_courses c JOIN report_assignments a ON a.course_id=c.id
          JOIN report_submissions s ON s.report_id=a.id
          WHERE a.status<>'draft' AND NOT s.is_practice AND NOT s.returned AND s.score IS NULL
        ), unanswered_questions AS (
          SELECT q.id FROM teaching_courses c JOIN course_questions q ON q.course_id=c.id
          WHERE NOT q.locked AND q.answered_at IS NULL
            AND NOT EXISTS(SELECT 1 FROM course_question_replies r WHERE r.question_id=q.id)
        )
        """;
    public const string Eligible = """
        case_eligible AS (
          SELECT c.id,c.title,c.status,m.course_role FROM courses c
          JOIN course_members m ON m.course_id=c.id JOIN app_users u ON u.id=m.user_id
          WHERE m.user_id=$1 AND m.status='active' AND u.status='active' AND c.case_analysis_enabled
            AND c.status IN ('active','archived')
            AND (m.course_role='student' OR m.course_role='teacher' OR m.course_role='ta' AND NOT ('grading'=ANY(m.ta_restrictions)))
            AND ($2='all' OR $2='student' AND m.course_role='student' OR $2='teaching' AND m.course_role IN ('teacher','ta'))
            AND (NOT $3 OR m.course_role='student') AND ($4::uuid IS NULL OR c.id=$4)
            AND ($5='' OR c.term_code=$5) AND ($6='' OR split_part(c.term_code,'-',1)=$6)
            AND ($7='' OR split_part(c.term_code,'-',2)=$7)
        ), case_formals AS (
          SELECT f.id,f.course_id,f.student_id,f.stage,f.version,f.status,f.submitted_at,f.returned_at,f.returned_by,f.return_reason,c.title course_title,c.status course_status,c.course_role,u.display_name student_name,u.student_number,NULL::uuid assignment_id
          FROM case_eligible c JOIN case_formal_submissions f ON f.course_id=c.id JOIN app_users u ON u.id=f.student_id
          WHERE c.course_role<>'student' OR f.student_id=$1
        ), case_packages AS (
          SELECT f.id,f.course_id,f.student_id,f.version,f.status,f.submitted_at,f.returned_at,f.returned_by,f.return_reason,c.title course_title,c.status course_status,c.course_role,u.display_name student_name,u.student_number,f.assignment_id
          FROM case_eligible c JOIN case_formal_packages f ON f.course_id=c.id JOIN app_users u ON u.id=f.student_id
          WHERE c.course_role<>'student' OR f.student_id=$1
        )
        """;
    public const string Events = """
        , case_events AS (
          SELECT 'submission:'||f.id event_key,f.id source_id,f.id submission_id,f.course_id,f.course_title,
            f.student_id,f.student_name,f.student_number,f.stage,f.version,f.course_role,
            CASE WHEN f.version=1 THEN 'submitted' ELSE 'resubmitted' END event_type,
            'submitted' status,f.submitted_at occurred_at,NULL::text reviewer_name,NULL::text return_reason,false is_package,f.assignment_id
          FROM case_formals f
          UNION ALL
          SELECT 'review:'||e.id,e.id,f.id,f.course_id,f.course_title,f.student_id,f.student_name,f.student_number,
            f.stage,f.version,f.course_role,e.action,e.action,e.created_at,r.display_name,
            CASE WHEN e.action='returned' THEN e.comment ELSE NULL END,false,f.assignment_id
          FROM case_formals f JOIN case_formal_review_events e ON e.submission_id=f.id
          JOIN app_users r ON r.id=e.reviewer_id WHERE e.action IN ('accepted','returned')
          UNION ALL
          SELECT 'legacy-return:'||f.id,f.id,f.id,f.course_id,f.course_title,f.student_id,f.student_name,f.student_number,
            f.stage,f.version,f.course_role,'returned','returned',f.returned_at,r.display_name,f.return_reason,false,f.assignment_id
          FROM case_formals f JOIN app_users r ON r.id=f.returned_by
          WHERE f.returned_at IS NOT NULL AND NOT EXISTS(
            SELECT 1 FROM case_formal_review_events e WHERE e.submission_id=f.id AND e.action='returned')
          UNION ALL
          SELECT 'package-submission:'||f.id,f.id,f.id,f.course_id,f.course_title,
            f.student_id,f.student_name,f.student_number,'all',f.version,f.course_role,
            CASE WHEN f.version=1 THEN 'submitted' ELSE 'resubmitted' END,
            'submitted',f.submitted_at,NULL::text,NULL::text,true,f.assignment_id
          FROM case_packages f
          UNION ALL
          SELECT 'package-review:'||e.id,e.id,f.id,f.course_id,f.course_title,
            f.student_id,f.student_name,f.student_number,'all',f.version,f.course_role,
            e.action,e.action,e.created_at,r.display_name,
            CASE WHEN e.action='returned' THEN e.comment ELSE NULL END,true,f.assignment_id
          FROM case_packages f JOIN case_formal_package_reviews e ON e.package_id=f.id
          JOIN app_users r ON r.id=e.reviewer_id WHERE e.action IN ('accepted','returned')
        )
        """;
    public const string Tasks = """
        , case_tasks AS (
          SELECT 'package-task:'||f.id event_key,f.id source_id,f.id submission_id,f.course_id,f.course_title,
            f.student_id,f.student_name,f.student_number,'all'::text stage,f.version,f.course_role,
            CASE WHEN f.course_role='student' THEN 'revise' WHEN f.version=1 THEN 'submitted' ELSE 'resubmitted' END event_type,
            f.status,COALESCE(f.returned_at,f.submitted_at) occurred_at,r.display_name reviewer_name,f.return_reason,true is_package,f.assignment_id
          FROM case_packages f LEFT JOIN app_users r ON r.id=f.returned_by
          WHERE f.course_status='active' AND (f.course_role='student' AND f.status='returned' OR f.course_role<>'student' AND f.status='submitted')
            AND NOT EXISTS(SELECT 1 FROM case_formal_packages n WHERE n.course_id=f.course_id AND n.student_id=f.student_id AND n.assignment_id IS NOT DISTINCT FROM f.assignment_id AND n.version>f.version)
        )
        """;
    // Alias x is shared by the standalone history, current tasks, and existing mixed portal feed.
    public const string Payload = """
        jsonb_build_object('id',x.event_key,'submissionId',x.submission_id,'eventType',x.event_type,'status',x.status,
          'assignmentId',x.assignment_id,'courseId',x.course_id,'courseTitle',x.course_title,'studentId',x.student_id,'studentName',x.student_name,
          'studentNumber',x.student_number,'stage',x.stage,'version',x.version,'occurredAt',x.occurred_at,
          'reviewerName',x.reviewer_name,'returnReason',x.return_reason,
          'isPackage',x.is_package,'packageId',CASE WHEN x.is_package THEN x.submission_id ELSE NULL END,'readOnly',NOT x.is_package,
          'url',CASE WHEN x.is_package THEN
            '/courses/'||x.course_id||'?section=case-analysis&view=teaching&caseView=package&student='||x.student_id||'&package='||x.submission_id||CASE WHEN x.assignment_id IS NULL THEN '' ELSE '&assignment='||x.assignment_id END
          ELSE '/courses/'||x.course_id||'?section=case-analysis&view=teaching&caseView='||
            CASE WHEN x.course_role<>'student' THEN 'review' WHEN x.event_type='revise' THEN 'write' ELSE 'formal' END||
            '&student='||x.student_id||'&stage='||x.stage||'&submission='||x.submission_id END)
        """;
    public static void Bind(NpgsqlCommand cmd,Guid actor,string view,bool preview,Guid? course,string? term,string? year,string? semester)
    {
        cmd.Parameters.AddWithValue(actor);cmd.Parameters.AddWithValue(view);cmd.Parameters.AddWithValue(preview);
        cmd.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Uuid,Value=(object?)course??DBNull.Value});
        cmd.Parameters.AddWithValue(term??"");cmd.Parameters.AddWithValue(year??"");cmd.Parameters.AddWithValue(semester??"");
    }
}
