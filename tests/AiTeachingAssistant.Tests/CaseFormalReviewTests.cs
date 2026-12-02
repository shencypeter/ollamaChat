using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Npgsql;
using Xunit;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    private static async Task<CaseFormalSubmission> Formal(Fixture f){var message=await Analyze(f);return (await f.Workflow.SubmitFormal(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),MessageId=message},default)).Submissions.Single();}
    [FormativeDatabaseFact] public async Task FormalCommentsAndAcceptanceAreIndependentAndRemainVisibleAfterReturn()
    {
        await using var f=await Fixture.Create();var original=await Formal(f);
        var comment=new CaseFormalReviewInput{RequestId=Guid.NewGuid(),Comment="合成肯定評語"};
        var saved=(await f.Workflow.ReviewFormal(f.Course,f.Teacher,original.Id,comment,false,default)).Submissions.Single();Assert.Equal("submitted",saved.Status);Assert.Single(saved.Reviews!);
        await f.Workflow.ReviewFormal(f.Course,f.Teacher,original.Id,comment,false,default);
        var accept=new CaseFormalReviewInput{RequestId=Guid.NewGuid()};saved=(await f.Workflow.ReviewFormal(f.Course,f.Teacher,original.Id,accept,true,default)).Submissions.Single();Assert.Equal("accepted",saved.Status);Assert.Equal(2,saved.Reviews!.Count);Assert.Equal(original.Answer,saved.Answer);
        await f.Workflow.ReviewFormal(f.Course,f.Teacher,original.Id,accept,true,default);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitFormal(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),MessageId=original.AnalysisMessageId,ExpectedPreviousId=original.Id},default))).StatusCode);
        var student=(await f.Workflow.FormalSubmissions(f.Course,f.Student,default)).Submissions.Single();Assert.Equal("accepted",student.Status);Assert.Contains(student.Reviews!,e=>e.Comment=="合成肯定評語");
        saved=(await f.Workflow.ReturnFormal(f.Course,f.Teacher,original.Id,"合成後續修正",default)).Submissions.Single();Assert.Equal("returned",saved.Status);Assert.Equal(3,saved.Reviews!.Count);Assert.Contains(saved.Reviews!,e=>e.Action=="accepted");
        await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("UPDATE case_formal_review_events SET comment='overwrite' WHERE id=$1",comment.RequestId));await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("DELETE FROM case_formal_review_events WHERE id=$1",accept.RequestId));
        var revised=await Analyze(f,answer:"合成第二版");var versions=await f.Workflow.SubmitFormal(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),MessageId=revised,ExpectedPreviousId=original.Id},default);Assert.Equal(2,versions.Submissions.Count);Assert.Equal(3,versions.Submissions.Single(s=>s.Id==original.Id).Reviews!.Count);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Course,f.Teacher,original.Id,new(){RequestId=Guid.NewGuid(),Comment="舊版不可再改"},false,default))).StatusCode);
    }
    [FormativeDatabaseFact] public async Task FormalReviewUsesGradingAuthorityAndRejectsConflictingOrInvalidRequests()
    {
        await using var f=await Fixture.Create();var formal=await Formal(f);var request=new CaseFormalReviewInput{RequestId=Guid.NewGuid(),Comment="合成審閱"};
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Course,f.Student,formal.Id,request,true,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Other,f.Teacher,formal.Id,request,true,default))).StatusCode);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Course,f.Ta,formal.Id,request,true,default))).StatusCode);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['statistics'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);await f.Workflow.ReviewFormal(f.Course,f.Ta,formal.Id,request,false,default);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Course,f.Ta,formal.Id,new(){RequestId=request.RequestId,Comment="不能覆寫舊評語"},false,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Course,f.Teacher,formal.Id,new(){RequestId=Guid.NewGuid(),Comment=" "},false,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Course,f.Teacher,formal.Id,new(){RequestId=Guid.NewGuid(),Comment=new string('x',2001)},true,default))).StatusCode);
        await f.Sql("UPDATE courses SET status='archived' WHERE id=$1",f.Course);Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewFormal(f.Course,f.Teacher,formal.Id,new(){RequestId=Guid.NewGuid()},true,default))).StatusCode);
    }
    [FormativeDatabaseFact] public async Task FormalRosterIncludesMissingEnrolledStudentsAndPreservesHistoricalSubmittersWithoutPeerLeakage()
    {
        await using var f=await Fixture.Create();
        var empty=await f.Workflow.FormalSubmissions(f.Course,f.Teacher,default);
        Assert.Empty(empty.Submissions);Assert.Equal(new[]{f.Student,f.Peer}.Order(),empty.Students!.Select(s=>s.Id).Order());Assert.All(empty.Students!,s=>Assert.True(s.IsEnrolled));
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['statistics'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);
        Assert.Equal(2,(await f.Workflow.FormalSubmissions(f.Course,f.Ta,default)).Students!.Count);
        Assert.Empty((await f.Workflow.FormalSubmissions(f.Course,f.Student,default)).Students!);
        var formal=await Formal(f);await Analyze(f,f.Teacher);
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Student);
        var history=await f.Workflow.FormalSubmissions(f.Course,f.Teacher,default);Assert.False(history.Students!.Single(s=>s.Id==f.Student).IsEnrolled);Assert.True(history.Students!.Single(s=>s.Id==f.Peer).IsEnrolled);Assert.DoesNotContain(history.Students!,s=>s.Id==f.Teacher||s.Id==f.Ta);Assert.Equal(formal.Answer,history.Submissions.Single().Answer);
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Peer);
        await f.Sql("INSERT INTO course_members(course_id,user_id,course_role) VALUES($1,$2,'student'),($1,$3,'teacher')",f.Other,f.Peer,f.Teacher);
        try{
            var onlyHistory=await f.Workflow.FormalSubmissions(f.Course,f.Teacher,default);Assert.Single(onlyHistory.Students!);Assert.DoesNotContain(onlyHistory.Students!,s=>s.Id==f.Peer);
            Assert.DoesNotContain((await f.Workflow.FormalSubmissions(f.Other,f.Teacher,default)).Students!,s=>s.Id==f.Student);
        }finally{await f.Sql("DELETE FROM course_members WHERE course_id=$1",f.Other);}
    }

}
