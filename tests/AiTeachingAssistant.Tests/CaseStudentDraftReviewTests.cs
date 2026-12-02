using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Xunit;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact] public async Task TeacherReadsCourseStudentDraftsWithoutRequiringFormalSubmission()
    {
        await using var f=await Fixture.Create();
        await Analyze(f,answer:"合成學生版本一");await f.Workflow.Restart(f.Course,f.Student,"premorbid",default);
        await Analyze(f,answer:"合成學生版本二");await Analyze(f,f.Peer,answer:"另一位合成學員");await Analyze(f,f.Teacher,answer:"教師本人練習");
        var result=await f.Workflow.ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default);
        Assert.Equal(2,result.Sessions.Count);Assert.Equal(2,result.Sessions.SelectMany(s=>s.Messages).Count(m=>m.Role=="user"));
        Assert.DoesNotContain(result.Sessions.SelectMany(s=>s.Messages),m=>m.Content.Contains("另一位")||m.Content.Contains("教師本人"));
        Assert.Empty((await f.Workflow.FormalSubmissions(f.Course,f.Teacher,default)).Submissions);
    }

    [FormativeDatabaseFact] public async Task TeacherDraftReadingRemainsBoundToCourseMembershipAndNonPracticeStudents()
    {
        await using var f=await Fixture.Create();await Analyze(f);await Analyze(f,f.Teacher);
        foreach(var actor in new[]{f.Student,f.Peer,f.Ta})Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewHistory(f.Course,actor,f.Student,"premorbid",default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewHistory(f.Other,f.Teacher,f.Student,"premorbid",default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewHistory(f.Course,f.Teacher,f.Teacher,"premorbid",default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewHistory(f.Course,f.Teacher,Guid.NewGuid(),"premorbid",default))).StatusCode);
    }

    [FormativeDatabaseFact] public async Task TeacherDraftPagesKeepFivePairsAndCannotMutateAnotherStudentsWork()
    {
        await using var f=await Fixture.Create();Guid first=Guid.Empty;
        for(var i=0;i<7;i++){var id=await Analyze(f,answer:$"合成查閱 {i}");if(i==0)first=id;}
        var foreign=await Analyze(f,f.Peer);
        var page=await f.Workflow.ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default,new(){Paged=true});
        Assert.Equal(7,page.Pagination!.TotalCount);Assert.Equal(5,page.Sessions.SelectMany(s=>s.Messages).Count(m=>m.Role=="user"));
        var older=await f.Workflow.ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default,new(){Paged=true,Before=page.Pagination.NextCursor});
        Assert.Equal(2,older.Sessions.SelectMany(s=>s.Messages).Count(m=>m.Role=="user"));
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default,new(){Paged=true,Target=foreign}))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SetAttemptTrashed(f.Course,f.Teacher,"premorbid",first,true,default))).StatusCode);
        await f.Workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",first,true,default);
        var deleted=await f.Workflow.ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default,new(){Paged=true,Trashed=true});
        Assert.Single(deleted.Sessions.SelectMany(s=>s.Messages).Where(m=>m.Role=="user"));
    }
}
