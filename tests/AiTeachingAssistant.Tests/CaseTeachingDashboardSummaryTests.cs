using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    private static async Task<TeachingDashboardSummary> TeachingSummary(Fixture f,Guid actor,Guid? course=null,string? term=null,bool preview=false)
        =>Assert.IsType<TeachingDashboardSummary>(Assert.IsType<OkObjectResult>(await Dashboard(f,actor,preview).TeachingSummary(default,course,term)).Value);

    [FormativeDatabaseFact] public async Task TeachingSummarySeparatesQueuesAndTracksOnlyUnresolvedPackageDecisions()
    {
        await using var f=await Fixture.Create();
        var assignment=Guid.NewGuid();var submission=Guid.NewGuid();var snapshot=Guid.NewGuid();var report=Guid.NewGuid();
        await f.Sql("INSERT INTO assignments(id,course_id,title,status) VALUES($1,$2,'合成一般作業','published')",assignment,f.Course);
        await f.Sql("INSERT INTO submissions(id,assignment_id,student_user_id,attempt_no,status,submitted_at) VALUES($1,$2,$3,1,'submitted',now())",submission,assignment,f.Student);
        await f.Sql("INSERT INTO submission_revisions(id,submission_id,revision_no,author_user_id,answers) VALUES($1,$2,1,$3,'[]')",snapshot,submission,f.Student);
        await f.Sql("INSERT INTO report_assignments(id,course_id,title,max_score,status,created_by) VALUES($1,$2,'合成檔案作業',100,'published',$3)",report,f.Course,f.Teacher);
        await f.Sql("INSERT INTO report_submissions(id,report_id,student_id,file_name,content) VALUES($1,$2,$3,'synthetic.pdf',decode('255044462d','hex'))",Guid.NewGuid(),report,f.Student);
        var open=Guid.NewGuid();var answered=Guid.NewGuid();var replied=Guid.NewGuid();
        await f.Sql("INSERT INTO course_questions(id,course_id,author_id,title,question) VALUES($1,$4,$5,'合成待回覆','合成問題'),($2,$4,$5,'合成已回覆','合成問題'),($3,$4,$5,'合成有回應','合成問題')",open,answered,replied,f.Course,f.Student);
        await f.Sql("UPDATE course_questions SET answered_at=now(),answered_by=$2,response='合成回覆' WHERE id=$1",answered,f.Teacher);
        await f.Sql("INSERT INTO course_question_replies(id,question_id,author_id,body) VALUES($1,$2,$3,'合成討論回覆')",Guid.NewGuid(),replied,f.Teacher);
        var summary=await TeachingSummary(f,f.Teacher);Assert.Equal(2,summary.OrdinaryPending);Assert.Equal(0,summary.CasePending);Assert.Equal(1,summary.UnansweredQuestions);Assert.Null(summary.CaseReviewUrl);
        var hidden=await TeachingSummary(f,f.Student);Assert.Equal(0,hidden.OrdinaryPending);Assert.Equal(0,hidden.UnansweredQuestions);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);
        var limited=await TeachingSummary(f,f.Ta);Assert.Equal(0,limited.OrdinaryPending);Assert.Equal(1,limited.UnansweredQuestions);
        var first=await DashboardPackage(f);summary=await TeachingSummary(f,f.Teacher);
        Assert.Equal(2,summary.OrdinaryPending);Assert.Equal(1,summary.CasePending);Assert.Contains($"package={first.Id}",summary.CaseReviewUrl!);
        await f.Workflow.SavePackageDraft(f.Course,f.Teacher,first.Id,new(){ExpectedVersion=0,Comment="合成私人草稿"},default);
        summary=await TeachingSummary(f,f.Teacher);Assert.Equal(1,summary.CasePending);Assert.Equal(1,summary.UnansweredQuestions);
        Assert.Single(DashboardItems(await Dashboard(f,f.Teacher).Activities(default)));
        await f.Workflow.ReturnPackage(f.Course,f.Teacher,first.Id,"合成退回原因",default,expectedDraftVersion:1);Assert.Equal(0,(await TeachingSummary(f,f.Teacher)).CasePending);
        var second=await DashboardPackage(f,previous:first.Id);summary=await TeachingSummary(f,f.Teacher);Assert.Equal(1,summary.CasePending);Assert.Contains($"package={second.Id}",summary.CaseReviewUrl!);
        await f.Workflow.ReviewPackage(f.Course,f.Teacher,second.Id,new(){RequestId=Guid.NewGuid(),Comment="合成正式評語"},true,default);
        Assert.Equal(0,(await TeachingSummary(f,f.Teacher)).CasePending);
        await f.Sql("INSERT INTO grades(id,submission_revision_id,grader_user_id,score) VALUES($1,$2,$3,80)",Guid.NewGuid(),snapshot,f.Teacher);
        await f.Sql("UPDATE report_submissions SET returned=true WHERE report_id=$1",report);
        Assert.Equal(0,(await TeachingSummary(f,f.Teacher)).OrdinaryPending);
        await f.Sql("UPDATE course_questions SET locked=true WHERE id=$1",open);Assert.Equal(0,(await TeachingSummary(f,f.Teacher)).UnansweredQuestions);
    }

    [FormativeDatabaseFact] public async Task TeachingSummaryScopesRolesCoursesTermsAndPreviewOnServer()
    {
        await using var f=await Fixture.Create();await DashboardPackage(f);
        Assert.Equal(1,(await TeachingSummary(f,f.Teacher)).CasePending);
        Assert.Equal(0,(await TeachingSummary(f,f.Student)).CasePending);
        Assert.Equal(0,(await TeachingSummary(f,f.Teacher,preview:true)).CasePending);
        Assert.Equal(0,(await TeachingSummary(f,f.Teacher,f.Other)).CasePending);
        Assert.Equal(0,(await TeachingSummary(f,f.Teacher,term:"000-1")).CasePending);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);
        Assert.Equal(0,(await TeachingSummary(f,f.Ta)).CasePending);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['statistics'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);
        Assert.Equal(1,(await TeachingSummary(f,f.Ta)).CasePending);
        await f.Sql("UPDATE courses SET status='archived' WHERE id=$1",f.Course);Assert.Equal(0,(await TeachingSummary(f,f.Teacher)).CasePending);
    }
}
