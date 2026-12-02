using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Xunit;
using System.Text.Json;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact] public async Task PackageSubmitResolvesLatestSourcesWithoutClientSelections()
    {
        await using var f=await Fixture.Create();await PackageInput(f);
        var newest=await Analyze(f,stage:"premorbid",answer:"合成最新 A");
        var result=await f.Workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid()},default);
        Assert.Equal(newest,result.Packages.Single().Stages.Single(s=>s.Stage=="premorbid").AnalysisMessageId);
    }

    [FormativeDatabaseFact] public async Task PackageClientCannotSubmitAnOlderCompletedSelection()
    {
        await using var f=await Fixture.Create();var older=await PackageInput(f);
        older.Selections=new(older.ExpectedLatest!);
        await Analyze(f,stage:"premorbid",answer:"合成更新 A");
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,older,default))).StatusCode);
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages);
    }

    [FormativeDatabaseFact] public async Task PackageLegacyCommentEndpointCannotPublishAnUnfinishedReview()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);
        var package=(await f.Workflow.SubmitPackage(f.Course,f.Student,input,default)).Packages.Single();
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewPackage(f.Course,f.Teacher,package.Id,new(){RequestId=Guid.NewGuid(),Comment="合成未完成評語"},false,default))).StatusCode);
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single().Reviews);
    }

    [FormativeDatabaseFact] public async Task PackageLatestFailedOrPendingBlocksSubmissionInsteadOfFallingBackAndTrashRestoresPreviousRank()
    {
        await using var f=await Fixture.Create();var original=await PackageInput(f);
        f.Provider.Fail=true;var failed=Guid.NewGuid();
        await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=failed,Content="合成最新失敗"},default));
        var latest=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Latest!.Single(s=>s.Stage=="premorbid");
        Assert.Equal(failed,latest.MessageId);Assert.Equal(2,latest.Number);Assert.Equal("failed",latest.Status);Assert.False(latest.IsEligible);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid()},default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.PackageChoice(f.Course,f.Student,original.ExpectedLatest!["premorbid"],default))).StatusCode);
        await f.Workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",failed,true,default);
        latest=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Latest!.Single(s=>s.Stage=="premorbid");Assert.Equal(1,latest.Number);Assert.True(latest.IsEligible);
        f.Provider.Fail=false;
        var started=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        f.Provider.Wait=async ct=>{started.TrySetResult();await release.Task.WaitAsync(ct);};var pending=Guid.NewGuid();
        var send=f.Workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=pending,Content="合成最新等待中"},default);
        try{
            await started.Task.WaitAsync(TimeSpan.FromSeconds(10));
            latest=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Latest!.Single(s=>s.Stage=="premorbid");Assert.Equal(pending,latest.MessageId);Assert.Equal(3,latest.Number);Assert.Equal("pending",latest.Status);Assert.False(latest.IsEligible);
            Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid()},default))).StatusCode);
            Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages);
        }finally{release.TrySetResult();await send;}
    }

    [FormativeDatabaseFact] public async Task PackagePreviewCannotSelectOldRevisionAndFreshnessConflictDoesNotCreateSubmission()
    {
        await using var f=await Fixture.Create();var preview=await PackageInput(f);var original=preview.ExpectedLatest!["premorbid"];
        var newest=Guid.NewGuid();await f.Workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=newest,Content="合成引用修訂",RevisesMessageId=original},default);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.PackageChoice(f.Course,f.Student,original,default))).StatusCode);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,preview,default))).StatusCode);
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages);
        var current=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Latest!;Assert.Equal(newest,current.Single(s=>s.Stage=="premorbid").MessageId);
        preview.ExpectedLatest=current.ToDictionary(s=>s.Stage,s=>s.MessageId);
        var saved=(await f.Workflow.SubmitPackage(f.Course,f.Student,preview,default)).Packages.Single();
        await Analyze(f,stage:"premorbid",answer:"合成繳交後新作答");
        var replay=(await f.Workflow.SubmitPackage(f.Course,f.Student,preview,default)).Packages.Single();Assert.Equal(saved.Id,replay.Id);
        Assert.Equal(newest,replay.Stages.Single(s=>s.Stage=="premorbid").AnalysisMessageId);
    }

    [FormativeDatabaseFact] public async Task PackageMissingStageAndPracticeOrOtherStudentCannotSatisfyLatestRequirements()
    {
        await using var f=await Fixture.Create();
        foreach(var stage in WholePackageStages.Take(3))await Analyze(f,stage:stage);
        await Analyze(f,f.Teacher,"psychosocial");await Analyze(f,f.Peer,"psychosocial");
        Assert.Equal(3,(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Latest!.Count);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid()},default))).StatusCode);
        Assert.Empty((await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages);
    }

    [FormativeDatabaseFact] public async Task PackageDraftIsSinglePrivateMutableRowSharedByAuthorizedGradersWithoutPublishing()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var package=(await f.Workflow.SubmitPackage(f.Course,f.Student,input,default)).Packages.Single();
        var first=(await f.Workflow.SavePackageDraft(f.Course,f.Teacher,package.Id,new(){ExpectedVersion=0,Comment="合成私人草稿一"},default)).Packages.Single();
        Assert.Equal("submitted",first.Status);Assert.Empty(first.Reviews);Assert.Equal(1,first.ReviewDraft!.Version);Assert.Equal(f.Teacher,first.ReviewDraft.UpdatedBy);
        var loaded=(await f.Workflow.FormalPackages(f.Course,f.Ta,default)).Packages.Single();Assert.Equal("合成私人草稿一",loaded.ReviewDraft!.Comment);
        var second=(await f.Workflow.SavePackageDraft(f.Course,f.Ta,package.Id,new(){ExpectedVersion=1,Comment="合成私人草稿二"},default)).Packages.Single();Assert.Equal(2,second.ReviewDraft!.Version);Assert.Equal(f.Ta,second.ReviewDraft.UpdatedBy);
        Assert.Equal(1L,await f.Sql("SELECT count(*) FROM case_formal_package_review_drafts WHERE package_id=$1",package.Id));
        Assert.Equal(0L,await f.Sql("SELECT count(*) FROM case_formal_package_reviews WHERE package_id=$1",package.Id));
        var student=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single();Assert.Null(student.ReviewDraft);Assert.Empty(student.Reviews);
        var json=JsonSerializer.SerializeToElement(student,new JsonSerializerOptions(JsonSerializerDefaults.Web));Assert.False(json.TryGetProperty("reviewDraft",out _));Assert.DoesNotContain("合成私人草稿",json.ToString());
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SavePackageDraft(f.Course,f.Teacher,package.Id,new(){ExpectedVersion=1,Comment="過期不能覆寫"},default))).StatusCode);
        Assert.Equal("合成私人草稿二",(await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages.Single().ReviewDraft!.Comment);
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SavePackageDraft(f.Course,f.Student,package.Id,new(){Comment="學生不能寫"},default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SavePackageDraft(f.Other,f.Teacher,package.Id,new(){Comment="跨課不能寫"},default))).StatusCode);
        await f.Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",f.Course,f.Ta);
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SavePackageDraft(f.Course,f.Ta,package.Id,new(){ExpectedVersion=2},default))).StatusCode);
    }

    [FormativeDatabaseFact] public async Task PackageFinalDecisionsPublishCurrentTextAndClearDraftWithOptimisticConcurrency()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var first=(await f.Workflow.SubmitPackage(f.Course,f.Student,input,default)).Packages.Single();
        await f.Workflow.SavePackageDraft(f.Course,f.Teacher,first.Id,new(){Comment="合成未完成草稿",ExpectedVersion=0},default);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReturnPackage(f.Course,f.Teacher,first.Id,"合成過期操作",default,0))).StatusCode);
        Assert.Equal("submitted",(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single().Status);
        await f.Workflow.ReturnPackage(f.Course,f.Teacher,first.Id,"合成最終退回文字",default,1);
        var published=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single();Assert.Equal("合成最終退回文字",Assert.Single(published.Reviews).Comment);Assert.Null(published.ReviewDraft);
        Assert.Equal(0L,await f.Sql("SELECT count(*) FROM case_formal_package_review_drafts WHERE package_id=$1",first.Id));
        var oldSources=first.Stages.ToDictionary(s=>s.Stage,s=>s.AnalysisMessageId);var revised=await Analyze(f,stage:"premorbid",answer:"合成退回後僅修 A");
        var second=(await f.Workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),ExpectedPreviousId=first.Id},default)).Packages.First();
        Assert.Equal(revised,second.Stages.Single(s=>s.Stage=="premorbid").AnalysisMessageId);Assert.All(second.Stages.Where(s=>s.Stage!="premorbid"),s=>Assert.Equal(oldSources[s.Stage],s.AnalysisMessageId));
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SavePackageDraft(f.Course,f.Teacher,first.Id,new(){Comment="不能改舊版"},default))).StatusCode);
        var decision=new CaseFormalReviewInput{RequestId=Guid.NewGuid(),Comment="合成未先暫存的最終確認"};await f.Workflow.ReviewPackage(f.Course,f.Teacher,second.Id,decision,true,default,0);await f.Workflow.ReviewPackage(f.Course,f.Teacher,second.Id,decision,true,default,0);
        var versions=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages;Assert.Equal("accepted",versions[0].Status);Assert.Equal(decision.Comment,Assert.Single(versions[0].Reviews).Comment);Assert.Equal("合成最終退回文字",Assert.Single(versions[1].Reviews).Comment);
        Assert.Null(versions[0].ReviewDraft);Assert.Null(versions[1].ReviewDraft);
    }

    [FormativeDatabaseFact] public async Task PackageConcurrentDraftSavesAllowOneVersionAndDecisionConflictsCannotEraseAnotherGradersText()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var package=(await f.Workflow.SubmitPackage(f.Course,f.Student,input,default)).Packages.Single();
        async Task<int> Save(Guid actor,string text){try{await f.Workflow.SavePackageDraft(f.Course,actor,package.Id,new(){ExpectedVersion=0,Comment=text},default);return 200;}catch(CaseChatException e){return e.StatusCode;}}
        Assert.Equal(new[]{200,409},(await Task.WhenAll(Save(f.Teacher,"合成甲"),Save(f.Ta,"合成乙"))).Order());
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewPackage(f.Course,f.Teacher,package.Id,new(){RequestId=Guid.NewGuid(),Comment="未見新草稿"},true,default,0))).StatusCode);
        Assert.Equal(1,(await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages.Single().ReviewDraft!.Version);
        Assert.Equal("submitted",(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single().Status);
    }

    [FormativeDatabaseFact] public async Task PackageFinalDecisionWithoutDraftVersionCannotEraseAnotherGradersSavedDraft()
    {
        await using var f=await Fixture.Create();var input=await PackageInput(f);var package=(await f.Workflow.SubmitPackage(f.Course,f.Student,input,default)).Packages.Single();
        await f.Workflow.SavePackageDraft(f.Course,f.Ta,package.Id,new(){ExpectedVersion=0,Comment="合成另一位審閱者草稿"},default);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReviewPackage(f.Course,f.Teacher,package.Id,new(){RequestId=Guid.NewGuid(),Comment="未載入草稿的確認"},true,default))).StatusCode);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReturnPackage(f.Course,f.Teacher,package.Id,"未載入草稿的退回",default))).StatusCode);
        var preserved=(await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages.Single();Assert.Equal("submitted",preserved.Status);Assert.Empty(preserved.Reviews);Assert.Equal("合成另一位審閱者草稿",preserved.ReviewDraft!.Comment);Assert.Equal(1,preserved.ReviewDraft.Version);
        var accepted=(await f.Workflow.ReviewPackage(f.Course,f.Teacher,package.Id,new(){RequestId=Guid.NewGuid(),Comment="載入草稿後的正式評語"},true,default,1)).Packages.Single();
        Assert.Equal("accepted",accepted.Status);Assert.Null(accepted.ReviewDraft);Assert.Equal("載入草稿後的正式評語",Assert.Single(accepted.Reviews).Comment);
    }

    [FormativeDatabaseFact] public async Task PackageLegacyPendingCommentsOnlyPrefillTeacherDraftAndNeverBecomeStudentHistory()
    {
        await using var f=await Fixture.Create();var package=(await f.Workflow.SubmitPackage(f.Course,f.Student,await PackageInput(f),default)).Packages.Single();
        foreach(var text in new[]{"LEGACY_PRIVATE_ONE","LEGACY_PRIVATE_TWO"})await f.Sql("INSERT INTO case_formal_package_reviews(id,package_id,reviewer_id,action,comment,created_at) VALUES($1,$2,$3,'comment',$4,$5)",Guid.NewGuid(),package.Id,f.Teacher,text,package.SubmittedAt);
        var student=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single();Assert.Empty(student.Reviews);Assert.Null(student.ReviewDraft);
        var teacher=(await f.Workflow.FormalPackages(f.Course,f.Teacher,default)).Packages.Single();Assert.Empty(teacher.Reviews);Assert.Equal("LEGACY_PRIVATE_TWO",teacher.ReviewDraft!.Comment);Assert.Equal(0,teacher.ReviewDraft.Version);
        var first=(await f.Workflow.SavePackageDraft(f.Course,f.Teacher,package.Id,new(){Comment="PRIVATE_REPLACEMENT_ONE",ExpectedVersion=0},default)).Packages.Single();
        var second=(await f.Workflow.SavePackageDraft(f.Course,f.Teacher,package.Id,new(){Comment="PRIVATE_REPLACEMENT_TWO",ExpectedVersion=1},default)).Packages.Single();Assert.Equal(2,second.ReviewDraft!.Version);Assert.Equal("PRIVATE_REPLACEMENT_TWO",second.ReviewDraft.Comment);
        Assert.Equal(1L,await f.Sql("SELECT count(*) FROM case_formal_package_review_drafts WHERE package_id=$1",package.Id));Assert.Equal(2L,await f.Sql("SELECT count(*) FROM case_formal_package_reviews WHERE package_id=$1",package.Id));
        student=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single();var json=JsonSerializer.Serialize(student,new JsonSerializerOptions(JsonSerializerDefaults.Web));Assert.DoesNotContain("LEGACY_PRIVATE",json);Assert.DoesNotContain("PRIVATE_REPLACEMENT",json);
        await f.Workflow.ReviewPackage(f.Course,f.Teacher,package.Id,new(){RequestId=Guid.NewGuid(),Comment="PUBLISHED_FINAL"},true,default,2);
        student=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single();Assert.Equal("PUBLISHED_FINAL",Assert.Single(student.Reviews).Comment);Assert.Null(student.ReviewDraft);Assert.Equal(3L,await f.Sql("SELECT count(*) FROM case_formal_package_reviews WHERE package_id=$1",package.Id));
        // Already-published legacy comments written after a real decision remain historical.
        await f.Sql("INSERT INTO case_formal_package_reviews(id,package_id,reviewer_id,action,comment,created_at) VALUES($1,$2,$3,'comment','OLD_PUBLISHED_NOTE',$4)",Guid.NewGuid(),package.Id,f.Teacher,package.SubmittedAt);
        student=(await f.Workflow.FormalPackages(f.Course,f.Student,default)).Packages.Single();Assert.Equal(new[]{"OLD_PUBLISHED_NOTE","PUBLISHED_FINAL"},student.Reviews.Select(e=>e.Comment));
    }
}
