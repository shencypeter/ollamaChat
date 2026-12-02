using AiTeachingAssistant.Controllers;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using Xunit;

namespace AiTeachingAssistant.Tests;
public sealed partial class CaseAnalysisChatTests
{
    private static (DefaultHttpContext,LearnerExperience) DashboardContext(Guid actor,bool preview=false){var c=new DefaultHttpContext{User=new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,actor.ToString())],"test"))};if(preview)c.Request.Headers[LearnerExperience.Header]="student";return(c,new LearnerExperience(new HttpContextAccessor{HttpContext=c}));}
    private static CaseDashboardController Dashboard(Fixture f,Guid actor,bool preview=false){var(c,e)=DashboardContext(actor,preview);return new(f.Db,e){ControllerContext=new(){HttpContext=c}};}
    private static JsonElement[] DashboardItems(IActionResult result)=>JsonSerializer.SerializeToElement(Assert.IsType<OkObjectResult>(result).Value).GetProperty("items").EnumerateArray().ToArray();
    [FormativeDatabaseFact] public async Task DashboardPreservesFourHistoricalPhaseEventsWithoutLegacyActionableTasks()
    {
        await using var f=await Fixture.Create();var learner=Dashboard(f,f.Student);var teacher=Dashboard(f,f.Teacher);
        await Analyze(f);Assert.Empty(DashboardItems(await learner.Activities(default)));Assert.Empty(DashboardItems(await teacher.Tasks(default)));
        var first=await Formal(f);Assert.Empty(DashboardItems(await teacher.Tasks(default)));Assert.Empty(DashboardItems(await learner.Tasks(default)));
        await f.Workflow.FormalSubmissions(f.Course,f.Teacher,default);Assert.Empty(DashboardItems(await teacher.Tasks(default)));
        await f.Workflow.ReviewFormal(f.Course,f.Teacher,first.Id,new(){RequestId=Guid.NewGuid(),Comment="合成獨立評語"},false,default);Assert.Single(DashboardItems(await teacher.Activities(default)));
        await f.Workflow.ReturnFormal(f.Course,f.Teacher,first.Id,"合成修正原因",default);Assert.Empty(DashboardItems(await teacher.Tasks(default)));Assert.Empty(DashboardItems(await learner.Tasks(default)));
        var revised=await Analyze(f,answer:"合成修正第二版");var second=(await f.Workflow.SubmitFormal(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),MessageId=revised,ExpectedPreviousId=first.Id},default)).Submissions.First();Assert.Empty(DashboardItems(await learner.Tasks(default)));Assert.Empty(DashboardItems(await teacher.Tasks(default)));
        await f.Workflow.ReviewFormal(f.Course,f.Teacher,second.Id,new(){RequestId=Guid.NewGuid()},true,default);Assert.Empty(DashboardItems(await teacher.Tasks(default)));Assert.Empty(DashboardItems(await learner.Tasks(default)));
        foreach(var reader in new[]{learner,teacher}){var events=DashboardItems(await reader.Activities(default,1,50));Assert.Equal(4,events.Length);Assert.Equal(new[]{"accepted","resubmitted","returned","submitted"},events.Select(e=>e.GetProperty("eventType").GetString()));Assert.All(events,e=>{Assert.True(e.GetProperty("readOnly").GetBoolean());Assert.False(e.GetProperty("isPackage").GetBoolean());Assert.Equal($"/courses/{f.Course}?section=case-analysis&view=teaching&caseView={(reader==teacher?"review":"formal")}&student={f.Student}&stage=premorbid&submission={e.GetProperty("submissionId").GetGuid()}",e.GetProperty("url").GetString());});Assert.Equal(2,events.Count(e=>e.GetProperty("submissionId").GetGuid()==first.Id));Assert.Equal("合成修正原因",events.Single(e=>e.GetProperty("eventType").GetString()=="returned").GetProperty("returnReason").GetString());}
        var page1=DashboardItems(await teacher.Activities(default,1,2));var page2=DashboardItems(await teacher.Activities(default,2,2));Assert.Empty(page1.Select(e=>e.GetProperty("id").GetString()).Intersect(page2.Select(e=>e.GetProperty("id").GetString())));
        var(c,experience)=DashboardContext(f.Student);var feed=new PortalFeedController(f.Db,experience){ControllerContext=new(){HttpContext=c}};Assert.Equal(4,DashboardItems(await feed.Feed(default,1,50,"student")).Count(e=>e.GetProperty("kind").GetString()!.StartsWith("case_")));
    }
    [FormativeDatabaseFact] public async Task DashboardFiltersCurrentRolesStudentsCoursesPreviewAndArchivedActions()
    {
        await using var f=await Fixture.Create();var first=await Formal(f);var peer=await Analyze(f,f.Peer);await f.Workflow.SubmitFormal(f.Course,f.Peer,new(){RequestId=Guid.NewGuid(),MessageId=peer},default);
        Assert.Single(DashboardItems(await Dashboard(f,f.Student).Activities(default)));Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Tasks(default)));Assert.Empty(DashboardItems(await Dashboard(f,f.Student).Activities(default,view:"teaching")));Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher,true).Activities(default)));Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Activities(default,courseId:f.Other)));
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);Assert.Empty(DashboardItems(await Dashboard(f,f.Ta).Activities(default)));await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['statistics'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);Assert.Equal(2,DashboardItems(await Dashboard(f,f.Ta).Activities(default)).Length);Assert.Empty(DashboardItems(await Dashboard(f,f.Ta).Tasks(default)));
        await f.Sql("UPDATE courses SET status='archived',term_code='114-1' WHERE id=$1",f.Course);Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Tasks(default)));Assert.Equal(2,DashboardItems(await Dashboard(f,f.Teacher).Activities(default)).Length);Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Activities(default,term:"115-1")));
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Teacher);Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Activities(default)));
    }
    [FormativeDatabaseFact] public async Task DashboardReadsRecordedLegacyReturnOnceWithoutInventingReviewEvents()
    {
        await using var f=await Fixture.Create();var first=await Formal(f);await f.Sql("UPDATE case_formal_submissions SET status='returned',returned_at=now(),returned_by=$2,return_reason='合成舊退回' WHERE id=$1",first.Id,f.Teacher);
        var items=DashboardItems(await Dashboard(f,f.Student).Activities(default));Assert.Equal(2,items.Length);Assert.Single(items.Where(e=>e.GetProperty("eventType").GetString()=="returned"));Assert.Equal(0L,await f.Sql("SELECT count(*) FROM case_formal_review_events WHERE submission_id=$1",first.Id));Assert.Empty(DashboardItems(await Dashboard(f,f.Student).Tasks(default)));
        Assert.IsType<BadRequestResult>(await Dashboard(f,f.Student).Activities(default,0));Assert.IsType<BadRequestResult>(await Dashboard(f,f.Student).Tasks(default,pageSize:51));
    }
}
