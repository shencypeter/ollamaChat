using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using Xunit;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    private static readonly string[] WholePackageStages=["premorbid","illnessCourse","functionalAssessment","psychosocial"];
    private static async Task<CaseFormalPackageInput> PackageInput(Fixture f,Guid? actor=null)
    {
        var input=new CaseFormalPackageInput{RequestId=Guid.NewGuid(),ExpectedLatest=[]};
        foreach(var stage in WholePackageStages)input.ExpectedLatest![stage]=await Analyze(f,actor,stage,"合成整份 "+stage);
        return input;
    }

    [FormativeDatabaseFact] public async Task PackageRequiresAllFourStagesAndCopiesImmutableCompletedSnapshotsExactlyOnce()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);
        var incomplete=new CaseFormalPackageInput{RequestId=Guid.NewGuid(),ExpectedLatest=input.ExpectedLatest!.Where(p=>p.Key!="psychosocial").ToDictionary(p=>p.Key,p=>p.Value)};
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,incomplete,default))).StatusCode);
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages);
        var result=await Task.WhenAll(f.Workflow.SubmitPackage(f.Course,f.Student,input,default),f.Workflow.SubmitPackage(f.Course,f.Student,input,default));
        Assert.All(result,r=>Assert.Single(r.Packages));var package=result[0].Packages.Single();
        Assert.Equal(1,package.Version);Assert.Equal(input.RequestId,package.Id);Assert.Equal("submitted",package.Status);Assert.Empty(package.Reviews);
        Assert.Equal(WholePackageStages,package.Stages.Select(s=>s.Stage));
        foreach(var stage in package.Stages){Assert.Equal(input.ExpectedLatest![stage.Stage],stage.AnalysisMessageId);Assert.Equal("合成整份 "+stage.Stage,stage.Answer);Assert.Equal("mock-model",stage.ModelName);Assert.NotNull(stage.RuleSnapshot);}
        Assert.Equal(1L,await f.Sql("SELECT count(*) FROM audit_events WHERE entity_id=$1 AND action='case_package.submitted'",f.Course));
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Choices);
        Assert.Equal(4,(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Latest!.Count);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",input.ExpectedLatest!["premorbid"],true,default))).StatusCode);
        await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("UPDATE case_formal_package_stages SET answer_text='overwrite' WHERE package_id=$1",package.Id));
        await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("DELETE FROM case_formal_package_stages WHERE package_id=$1",package.Id));
        await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("DELETE FROM case_formal_packages WHERE id=$1",package.Id));
        await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("UPDATE case_formal_packages SET status='accepted' WHERE id=$1",package.Id));
        var changed=new CaseFormalPackageInput{RequestId=input.RequestId,ExpectedLatest=new(input.ExpectedLatest!)};changed.ExpectedLatest["premorbid"]=await Analyze(f);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,changed,default))).StatusCode);
    }

    [FormativeDatabaseFact] public async Task PackageReviewAndReturnApplyOnceToWholeSubmissionAndResubmissionRetainsFourSnapshots()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var initial=(await f.Workflow.SubmitPackage(f.Course,f.Student,input,default)).Packages.Single();
        var saved=(await f.Workflow.SavePackageDraft(f.Course,f.Teacher,initial.Id,new(){Comment="合成評語草稿",ExpectedVersion=0},default)).Packages.Single();Assert.Equal("submitted",saved.Status);Assert.Empty(saved.Reviews);Assert.Equal("合成評語草稿",saved.ReviewDraft!.Comment);
        var accept=new CaseFormalReviewInput{RequestId=Guid.NewGuid()};await f.Workflow.ReviewPackage(f.Course,f.Teacher,initial.Id,accept,true,default,1);await f.Workflow.ReviewPackage(f.Course,f.Teacher,initial.Id,accept,true,default,1);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),ExpectedLatest=new(input.ExpectedLatest!),ExpectedPreviousId=initial.Id},default))).StatusCode);
        saved=(await f.Workflow.ReturnPackage(f.Course,f.Teacher,initial.Id,"合成整份修正",default)).Packages.Single();await f.Workflow.ReturnPackage(f.Course,f.Teacher,initial.Id,"合成整份修正",default);
        Assert.Equal("returned",saved.Status);Assert.Equal(2,saved.Reviews.Count);Assert.Equal(4,saved.Stages.Count);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewPackage(f.Course,f.Teacher,initial.Id,new(){RequestId=Guid.NewGuid()},true,default))).StatusCode);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReturnPackage(f.Course,f.Teacher,initial.Id,"覆寫",default))).StatusCode);
        var revised=new CaseFormalPackageInput{RequestId=Guid.NewGuid(),ExpectedPreviousId=initial.Id,ExpectedLatest=new(input.ExpectedLatest!)};revised.ExpectedLatest["psychosocial"]=await Analyze(f,stage:"psychosocial",answer:"合成修訂 D");
        var versions=(await f.Workflow.SubmitPackage(f.Course,f.Student,revised,default)).Packages;Assert.Equal(new[]{2,1},versions.Select(p=>p.Version));Assert.Equal("合成整份 psychosocial",versions[1].Stages.Single(s=>s.Stage=="psychosocial").Answer);Assert.Equal(2,versions[1].Reviews.Count);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewPackage(f.Course,f.Teacher,initial.Id,new(){RequestId=Guid.NewGuid(),Comment="舊版不能更動"},false,default))).StatusCode);
        await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("UPDATE case_formal_package_reviews SET comment='overwrite' WHERE id=$1",accept.RequestId));
        await Assert.ThrowsAsync<PostgresException>(()=>f.Sql("DELETE FROM case_formal_package_reviews WHERE id=$1",accept.RequestId));
    }

    [FormativeDatabaseFact] public async Task PackageChoicesAndSubmissionsRejectPeersWrongStageFailedTrashedAndPracticeSources()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var original=input.ExpectedLatest!["premorbid"];
        input.ExpectedLatest!["premorbid"]=await Analyze(f,f.Peer);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,input,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.PackageChoice(f.Course,f.Student,input.ExpectedLatest!["premorbid"],default))).StatusCode);
        input.ExpectedLatest!["premorbid"]=input.ExpectedLatest!["illnessCourse"];
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,input,default))).StatusCode);
        input.ExpectedLatest!["premorbid"]=await Analyze(f,f.Teacher);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,input,default))).StatusCode);
        input.ExpectedLatest!["premorbid"]=original;await f.Workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",original,true,default);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,input,default))).StatusCode);
        Assert.DoesNotContain((await f.Workflow.FormalPackages(f.Course,f.Student,default)).Latest!,c=>c.MessageId==original);
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages);
        await f.Workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",original,false,default);
        var preview=await f.Workflow.PackageChoice(f.Course,f.Student,original,default);Assert.Equal(original,preview.AnalysisMessageId);
        f.Provider.Fail=true;var failed=Guid.NewGuid();await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=failed,Content="合成失敗"},default));input.ExpectedLatest!["premorbid"]=failed;
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,input,default))).StatusCode);
    }

    [FormativeDatabaseFact] public async Task PackageAuthorityUsesGradingPermissionAndStudentsOnlyReadTheirOwnHistory()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var saved=(await f.Workflow.SubmitPackage(f.Course,f.Student,input,default)).Packages.Single();
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Peer,default)).Packages);Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Student,default)).Students);
        Assert.Equal(2,(await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Students.Count);
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReturnPackage(f.Course,f.Student,saved.Id,"不能代閱",default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.FormalPackages(f.Other,f.Student,default))).StatusCode);
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Teacher,input,default))).StatusCode);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.FormalPackages(f.Course,f.Ta,default))).StatusCode);
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewPackage(f.Course,f.Ta,saved.Id,new(){RequestId=Guid.NewGuid()},true,default))).StatusCode);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['statistics'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);
        Assert.Equal(2,(await f.Workflow.FormalPackages(f.Course,f.Ta,default)).Students.Count);
        await f.Workflow.ReviewPackage(f.Course,f.Ta,saved.Id,new(){RequestId=Guid.NewGuid()},true,default);
        await f.Sql("UPDATE courses SET status='archived' WHERE id=$1",f.Course);Assert.Equal("accepted",(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single().Status);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReturnPackage(f.Course,f.Teacher,saved.Id,"封存不可改",default))).StatusCode);
    }

    [FormativeDatabaseFact] public async Task PackageCompetingFirstSubmissionsSerializeAndLegacyControllerWritesCannotBypassFourStages()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var competitor=new CaseFormalPackageInput{RequestId=Guid.NewGuid(),ExpectedLatest=new(input.ExpectedLatest!)};
        async Task<int> Submit(CaseFormalPackageInput request){try{await f.Workflow.SubmitPackage(f.Course,f.Student,request,default);return 200;}catch(CaseChatException e){return e.StatusCode;}}
        Assert.Equal(new[]{200,409},(await Task.WhenAll(Submit(input),Submit(competitor))).Order());
        using var harness=new InspectionHarness(f,f.Student,"student");
        Assert.Equal(409,Assert.IsAssignableFrom<ObjectResult>(await harness.Controller.SubmitFormal(f.Course,new(){RequestId=Guid.NewGuid(),MessageId=input.ExpectedLatest!["premorbid"]},default)).StatusCode);
        Assert.Equal(409,Assert.IsAssignableFrom<ObjectResult>(await harness.Controller.AcceptFormal(f.Course,Guid.NewGuid(),new(){RequestId=Guid.NewGuid()},default)).StatusCode);
        Assert.Equal(409,Assert.IsAssignableFrom<ObjectResult>(await harness.Controller.CommentFormal(f.Course,Guid.NewGuid(),new(){RequestId=Guid.NewGuid(),Comment="舊API"},default)).StatusCode);
        Assert.Equal(409,Assert.IsAssignableFrom<ObjectResult>(await harness.Controller.ReturnFormal(f.Course,Guid.NewGuid(),new(){Reason="舊API"},default)).StatusCode);
    }
}

