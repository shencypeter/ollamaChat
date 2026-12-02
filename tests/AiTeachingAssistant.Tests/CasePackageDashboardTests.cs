using AiTeachingAssistant.Controllers;
using AiTeachingAssistant.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Xunit;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    private static async Task<CaseFormalPackage> DashboardPackage(Fixture f,Guid? actor=null,Guid? previous=null)
    {
        var selections=new Dictionary<string,Guid>();
        foreach(var stage in new[]{"premorbid","illnessCourse","functionalAssessment","psychosocial"})
            selections[stage]=await Analyze(f,actor,stage,"合成整份儀表板作答 "+stage);
        return (await f.Workflow.SubmitPackage(f.Course,actor??f.Student,new(){RequestId=Guid.NewGuid(),ExpectedLatest=selections,ExpectedPreviousId=previous},default)).Packages.First();
    }

    [FormativeDatabaseFact] public async Task PackageDashboardProjectsOneEventPerWholeDecisionAndOnlyLatestWholeTask()
    {
        await using var f=await Fixture.Create();var learner=Dashboard(f,f.Student);var teacher=Dashboard(f,f.Teacher);
        var legacy=await Formal(f);
        Assert.Empty(DashboardItems(await teacher.Tasks(default)));
        var first=await DashboardPackage(f);
        var task=Assert.Single(DashboardItems(await teacher.Tasks(default)));
        Assert.Equal("all",task.GetProperty("stage").GetString());Assert.Equal(first.Id,task.GetProperty("packageId").GetGuid());Assert.Empty(DashboardItems(await learner.Tasks(default)));
        await f.Workflow.SavePackageDraft(f.Course,f.Teacher,first.Id,new(){ExpectedVersion=0,Comment="合成整份評語"},default);
        Assert.Equal(2,DashboardItems(await teacher.Activities(default)).Length);Assert.Single(DashboardItems(await teacher.Tasks(default)));
        await f.Workflow.ReviewPackage(f.Course,f.Teacher,first.Id,new(){RequestId=Guid.NewGuid()},true,default,1);
        Assert.Empty(DashboardItems(await teacher.Tasks(default)));
        await f.Workflow.ReturnPackage(f.Course,f.Teacher,first.Id,"合成整份修正原因",default);
        task=Assert.Single(DashboardItems(await learner.Tasks(default)));
        Assert.Equal("revise",task.GetProperty("eventType").GetString());Assert.Equal(first.Id,task.GetProperty("packageId").GetGuid());Assert.Equal("合成整份修正原因",task.GetProperty("returnReason").GetString());
        var second=await DashboardPackage(f,previous:first.Id);
        Assert.Empty(DashboardItems(await learner.Tasks(default)));
        task=Assert.Single(DashboardItems(await teacher.Tasks(default)));Assert.Equal(second.Id,task.GetProperty("packageId").GetGuid());Assert.Equal("resubmitted",task.GetProperty("eventType").GetString());
        await f.Workflow.ReviewPackage(f.Course,f.Teacher,second.Id,new(){RequestId=Guid.NewGuid()},true,default);
        Assert.Empty(DashboardItems(await teacher.Tasks(default)));Assert.Empty(DashboardItems(await learner.Tasks(default)));
        foreach(var reader in new[]{learner,teacher}){
            var events=DashboardItems(await reader.Activities(default,1,50));var packages=events.Where(e=>e.GetProperty("isPackage").GetBoolean()).ToArray();
            Assert.Equal(6,events.Length);Assert.Equal(5,packages.Length);Assert.Equal(new[]{"accepted","resubmitted","returned","accepted","submitted"},packages.Select(e=>e.GetProperty("eventType").GetString()));
            Assert.Equal(3,packages.Count(e=>e.GetProperty("packageId").GetGuid()==first.Id));
            Assert.All(packages,e=>{var id=e.GetProperty("packageId").GetGuid();Assert.Equal(id,e.GetProperty("submissionId").GetGuid());Assert.Equal("all",e.GetProperty("stage").GetString());Assert.Equal($"/courses/{f.Course}?section=case-analysis&view=teaching&caseView=package&student={f.Student}&package={id}",e.GetProperty("url").GetString());});
            Assert.Equal(legacy.Id,Assert.Single(events.Where(e=>!e.GetProperty("isPackage").GetBoolean())).GetProperty("submissionId").GetGuid());
        }
        var page1=DashboardItems(await teacher.Activities(default,1,3));var page2=DashboardItems(await teacher.Activities(default,2,3));Assert.Empty(page1.Select(e=>e.GetProperty("id").GetString()).Intersect(page2.Select(e=>e.GetProperty("id").GetString())));
        var(context,experience)=DashboardContext(f.Student);var feed=new PortalFeedController(f.Db,experience){ControllerContext=new(){HttpContext=context}};
        var feedEvents=DashboardItems(await feed.Feed(default,1,50,"student")).Where(e=>e.GetProperty("kind").GetString()!.StartsWith("case_")).ToArray();Assert.Equal(6,feedEvents.Length);Assert.Equal(5,feedEvents.Count(e=>e.GetProperty("caseActivity").GetProperty("isPackage").GetBoolean()));
    }

    [FormativeDatabaseFact] public async Task PackageDashboardRetainsRoleCourseArchivedAndStudentIsolation()
    {
        await using var f=await Fixture.Create();await DashboardPackage(f);await DashboardPackage(f,f.Peer);
        Assert.Single(DashboardItems(await Dashboard(f,f.Student).Activities(default)));Assert.Equal(2,DashboardItems(await Dashboard(f,f.Teacher).Tasks(default)).Length);
        Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher,true).Activities(default)));Assert.Empty(DashboardItems(await Dashboard(f,f.Student).Activities(default,view:"teaching")));Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Activities(default,courseId:f.Other)));
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);Assert.Empty(DashboardItems(await Dashboard(f,f.Ta).Activities(default)));Assert.Empty(DashboardItems(await Dashboard(f,f.Ta).Tasks(default)));
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['statistics'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);Assert.Equal(2,DashboardItems(await Dashboard(f,f.Ta).Tasks(default)).Length);
        await f.Sql("UPDATE courses SET status='archived',term_code='114-1' WHERE id=$1",f.Course);Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Tasks(default)));Assert.Equal(2,DashboardItems(await Dashboard(f,f.Teacher).Activities(default)).Length);Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Activities(default,term:"115-1")));
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Teacher);Assert.Empty(DashboardItems(await Dashboard(f,f.Teacher).Activities(default)));
    }
}

