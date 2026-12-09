using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact]
    public async Task LearningStatisticsIsolatesAssignmentsCoursesAndLegacyAndIncludesUnstartedRoster()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        var first=f.Workflow.WithAssignment(scope.First);var second=f.Workflow.WithAssignment(scope.Second);
        var a=await PackageScope(f,first,"甲");var b=await PackageScope(f,second,"乙");
        var legacy=await PackageScope(f,f.Workflow,"未指定");
        await AnalyzeScope(f,first,answer:"合成甲額外版本");
        await f.Sql("INSERT INTO course_members(course_id,user_id,course_role) VALUES($1,$2,'teacher'),($1,$3,'student')",f.Other,f.Teacher,f.Student);
        var outside=f.Workflow.WithAssignment(scope.External);
        foreach(var stage in WholePackageStages)
            await outside.Send(f.Other,f.Student,stage,new(){RequestId=Guid.NewGuid(),Content="合成外課隔離作答"},default);
        await outside.SubmitPackage(f.Other,f.Student,new(){RequestId=Guid.NewGuid()},default);
        var inactive=Guid.NewGuid();
        await f.Sql("INSERT INTO app_users(id,display_name) VALUES($1,'合成退選學生')",inactive);
        await f.Sql("INSERT INTO course_members(course_id,user_id,course_role,status) VALUES($1,$2,'student','inactive')",f.Course,inactive);

        var result=await LearningStats(f,first);var student=result.Students.Single(s=>s.Id==f.Student);
        Assert.Equal(scope.First,result.AssignmentId);Assert.Equal(new CaseLearningSummary(2,1,1,1,0,0),result.Summary);
        Assert.Equal(2,result.Total);Assert.Equal(a.Id,student.LatestPackageId);
        Assert.Equal(1,student.FormalSubmissionCount);Assert.Equal(5,student.TotalVersionCount);
        Assert.Equal(5,student.AnalyzedVersionCount);Assert.Equal(1,student.DraftVersionCount);
        Assert.Equal(WholePackageStages,student.Stages.Select(s=>s.Stage));
        var unstarted=result.Students.Single(s=>s.Id==f.Peer);
        Assert.Equal("missing",unstarted.Status);Assert.Equal(0,unstarted.TotalVersionCount);Assert.Null(unstarted.LastUpdatedAt);
        Assert.All(unstarted.Stages,s=>{Assert.Equal(0,s.VersionCount);Assert.Null(s.LatestAnalysis);});
        Assert.DoesNotContain(result.Students,s=>s.Id==inactive);
        foreach(var (workflow,package) in new[]{(second,b),(f.Workflow,legacy)}){
            var own=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student);
            Assert.Equal(package.Id,own.LatestPackageId);Assert.Equal(4,own.TotalVersionCount);Assert.Equal(0,own.DraftVersionCount);
        }
        var ownHistory=await first.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,50,default);
        Assert.Equal(2,ownHistory.Analyses.Count);Assert.Equal(a.Id,Assert.Single(ownHistory.Events).PackageId);
        Assert.DoesNotContain(ownHistory.Events,e=>e.PackageId==b.Id||e.PackageId==legacy.Id);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>outside.LearningStatistics(f.Course,f.Teacher,1,20,null,null,default))).StatusCode);
    }

    [FormativeDatabaseFact]
    public async Task LearningStatisticsCountsAttemptsOnceAndSelectsLatestCompletedNontrashedAnalysis()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        await AnalyzeScope(f,workflow);
        f.Provider.Fail=true;var retried=Guid.NewGuid();
        await Assert.ThrowsAsync<CaseChatException>(()=>workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=retried,Content="合成待重試版本"},default));
        var before=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student);
        Assert.Equal(2,before.TotalVersionCount);Assert.Equal(1,before.AnalyzedVersionCount);
        f.Provider.Fail=false;await workflow.Retry(f.Course,f.Student,"premorbid",retried,default);
        var trashed=await AnalyzeScope(f,workflow,answer:"合成刪除的完成版本");
        await workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",trashed,true,default);
        f.Provider.Fail=true;
        await Assert.ThrowsAsync<CaseChatException>(()=>workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=Guid.NewGuid(),Content="合成最新失敗版本"},default));
        var future=DateTimeOffset.UtcNow.AddMinutes(1);
        await SeedLearningRound(f,scope.First,"合成等待版本",future,status:"pending",paired:false);
        await SeedLearningRound(f,scope.First,"合成缺少回饋的舊資料",future.AddSeconds(1),paired:false);

        var student=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student);
        Assert.Equal(6,student.TotalVersionCount);Assert.Equal(3,student.AnalyzedVersionCount);Assert.Equal(6,student.DraftVersionCount);
        var stage=student.Stages.Single(s=>s.Stage=="premorbid");
        Assert.Equal(6,stage.VersionCount);Assert.Equal(3,stage.AnalyzedVersionCount);
        Assert.Equal(retried,stage.LatestAnalysis!.MessageId);Assert.Equal(2,stage.LatestAnalysis.Number);
        Assert.Equal(0,stage.LatestAnalysis.Identified);Assert.True(stage.LatestAnalysis.Total>0);Assert.Equal(0m,stage.LatestAnalysis.Percentage);
        Assert.True(student.LastUpdatedAt>=future);
        var history=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,50,default);
        Assert.Equal(6,history.Total);Assert.Single(history.Analyses.Where(a=>a.Id==retried));
        Assert.NotNull(history.Analyses.Single(a=>a.Id==trashed).TrashedAt);
        Assert.All(history.Analyses.Where(a=>a.Status!="completed"||a.CompletedAt is null),a=>Assert.Null(a.Coverage));
    }

    [FormativeDatabaseFact]
    public async Task LearningFormalCountsAndTimelineKeepPublishedDecisionsWithoutDraftOrCommentEvents()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var first=await PackageScope(f,workflow,"初交");
        await workflow.SavePackageDraft(f.Course,f.Teacher,first.Id,new(){ExpectedVersion=0,Comment="合成尚未發布草稿"},default);
        await workflow.SavePackageDraft(f.Course,f.Teacher,first.Id,new(){ExpectedVersion=1,Comment="合成第二次暫存"},default);
        await f.Sql("INSERT INTO case_formal_package_reviews(id,package_id,reviewer_id,action,comment,created_at) VALUES($1,$2,$3,'comment','合成舊版評語',$4)",Guid.NewGuid(),first.Id,f.Teacher,DateTimeOffset.UtcNow);
        var draft=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student);
        Assert.Equal(1,draft.FormalSubmissionCount);Assert.Equal(0,draft.ReturnCount);Assert.Equal(0,draft.DraftVersionCount);
        Assert.Equal("submitted",draft.Status);
        var initial=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,20,default);
        Assert.Equal("submitted",Assert.Single(initial.Events).Kind);
        Assert.DoesNotContain("合成尚未發布草稿",JsonSerializer.Serialize(initial));
        Assert.DoesNotContain("合成第二次暫存",JsonSerializer.Serialize(initial));
        var accepted=new CaseFormalReviewInput{RequestId=Guid.NewGuid(),Comment="合成正式完成評語"};
        await workflow.ReviewPackage(f.Course,f.Teacher,first.Id,accepted,true,default,2);
        await workflow.ReviewPackage(f.Course,f.Teacher,first.Id,accepted,true,default,2);
        Assert.Equal(new CaseLearningSummary(2,1,1,0,0,1),(await LearningStats(f,workflow)).Summary);
        await workflow.ReturnPackage(f.Course,f.Teacher,first.Id,"合成正式退回",default);
        await workflow.ReturnPackage(f.Course,f.Teacher,first.Id,"合成正式退回",default);
        Assert.Equal(new CaseLearningSummary(2,1,0,0,1,0),(await LearningStats(f,workflow)).Summary);
        await AnalyzeScope(f,workflow,answer:"合成重新繳交修訂");
        Assert.Equal(1,(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student).DraftVersionCount);
        var nextId=Guid.NewGuid();await workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=nextId,ExpectedPreviousId=first.Id},default);
        var final=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student);
        Assert.Equal("submitted",final.Status);Assert.Equal(nextId,final.LatestPackageId);
        Assert.Equal(2,final.FormalSubmissionCount);Assert.Equal(1,final.ReturnCount);Assert.Equal(0,final.DraftVersionCount);
        var history=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,20,default);
        Assert.Equal(new[]{"submitted","accepted","returned","resubmitted"},history.Events.Select(e=>e.Kind));
        Assert.Equal(new[]{1,1,1,2},history.Events.Select(e=>e.FormalVersion));
        Assert.Equal("合成正式完成評語",history.Events[1].Comment);Assert.Equal("合成正式退回",history.Events[2].Comment);
        Assert.All(history.Events.Skip(1).Take(2),e=>Assert.NotNull(e.ReviewerName));
        Assert.Equal(5,history.Stages.Sum(s=>s.VersionCount));
    }

    [FormativeDatabaseFact]
    public async Task LearningHistoryPagesCanonicalStageVersionsAndSeparatesRepeatedFromExplicitRevision()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var at=DateTimeOffset.UtcNow.AddHours(-1);var session=Guid.NewGuid();
        var first=await SeedLearningRound(f,scope.First,"合成第一內容",at,session:session,sequence:1);
        var changed=await SeedLearningRound(f,scope.First,"合成另一內容",at,session:session,sequence:3);
        var repeated=await SeedLearningRound(f,scope.First,"合成第一內容",at,session:session,sequence:5,model:"other-model",profile:"qwen");
        var unchanged=await SeedLearningRound(f,scope.First,"合成第一內容",at.AddSeconds(1),parent:repeated,model:"other-model",profile:"qwen");
        var revised=await SeedLearningRound(f,scope.First,"合成明確修改內容",at.AddSeconds(2),parent:unchanged,model:"other-model",profile:"qwen25-omni");
        await SeedLearningRound(f,scope.First,"合成其他階段",at.AddSeconds(3),stage:"psychosocial");
        await SeedLearningRound(f,scope.Second,"合成其他作業",at);
        await SeedLearningRound(f,null,"合成舊範圍",at);
        await workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",changed,true,default);
        var pages=new List<CaseLearningHistory>();
        for(var page=1;page<=3;page++)pages.Add(await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",page,2,default));
        var all=pages.SelectMany(p=>p.Analyses).ToArray();
        Assert.Equal(new[]{first,changed,repeated,unchanged,revised},all.Select(a=>a.Id));
        Assert.Equal(new[]{1,2,3,4,5},all.Select(a=>a.Number));
        Assert.Equal(new[]{"initial","different","repeated","unchanged","revised"},all.Select(a=>a.ContentRelation));
        Assert.Null(all[0].ComparedMessageId);Assert.Null(all[0].ModelChanged);
        Assert.Equal(first,all[2].ComparedMessageId);Assert.Equal(1,all[2].ComparedNumber);Assert.True(all[2].ModelChanged);
        Assert.Equal(repeated,all[3].ComparedMessageId);Assert.False(all[3].ModelChanged);
        Assert.Equal(unchanged,all[4].ComparedMessageId);Assert.True(all[4].ModelChanged);
        Assert.Equal("other-model",all[4].ModelName);Assert.Equal("qwen25-omni",all[4].ModelProfile);
        Assert.All(pages,p=>{Assert.Equal(5,p.Total);Assert.Equal(WholePackageStages,p.Stages.Select(s=>s.Stage));});
        Assert.True(pages[0].HasMore);Assert.True(pages[1].HasMore);Assert.False(pages[2].HasMore);
        Assert.Equal(1,pages[0].Stages.Single(s=>s.Stage=="psychosocial").VersionCount);
        var viewer=await workflow.ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default,new(){Paged=true,Trashed=true});
        Assert.Equal(2,Assert.Single(viewer.Sessions.SelectMany(s=>s.Messages).Where(m=>m.Role=="user")).HistoryNumber);
    }

    [FormativeDatabaseFact]
    public async Task LearningCoverageUsesEachPairedSnapshotAndDistinguishesZeroFromNoAnalysis()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var at=DateTimeOffset.UtcNow.AddHours(-1);
        CaseClassificationRuleDefinition[] rules=[LearningRule("A1"),LearningRule("A1a"),LearningRule("A1b"),LearningRule("A2c"),LearningRule("A3",false),LearningRule("B1")];
        CaseTextAnnotation[] evidence=[new("one",0,2,"合成",["A1a","A1a","A2c","A3","B1"],"合成證據","unverified"),new("repeat",0,2,"合成",["A1a"],"合成證據","unverified")];
        var first=await SeedLearningRound(f,scope.First,"合成辨識原文",at,rules:rules,annotations:evidence,ruleVersion:7,assistantLegacy:true);
        var legacyLatest=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student).Stages.Single(s=>s.Stage=="premorbid").LatestAnalysis!;
        Assert.Equal("mock-model",legacyLatest.ModelName);Assert.Equal(7,legacyLatest.RuleVersion);
        Assert.Equal(1,legacyLatest.Identified);Assert.Equal(3,legacyLatest.Total);Assert.Equal(33.3m,legacyLatest.Percentage);
        await SeedLearningRound(f,scope.First,"合成零辨識原文",at.AddSeconds(1),rules:rules);
        var noEligible=await SeedLearningRound(f,scope.First,"合成全停用原文",at.AddSeconds(2),rules:rules,assistantRules:[LearningRule("A1",false)],ruleVersion:8);
        await SeedLearningRound(f,scope.First,"合成失敗原文",at.AddSeconds(3),rules:rules,status:"failed",paired:false);
        var history=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,20,default);
        Assert.Equal(new CaseLearningCoverage(1,3,33.3m),history.Analyses[0].Coverage);
        Assert.Equal(first,history.Analyses[0].Id);Assert.Equal(7,history.Analyses[0].RuleVersion);
        Assert.Equal("mock-model",history.Analyses[0].ModelName);Assert.Equal("llama3",history.Analyses[0].ModelProfile);
        Assert.Equal(new CaseLearningCoverage(0,3,0m),history.Analyses[1].Coverage);
        Assert.Equal(new CaseLearningCoverage(0,0,null),history.Analyses[2].Coverage);Assert.Null(history.Analyses[3].Coverage);
        var latest=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student).Stages.Single(s=>s.Stage=="premorbid").LatestAnalysis!;
        Assert.Equal(noEligible,latest.MessageId);Assert.Equal(8,latest.RuleVersion);Assert.Equal(0,latest.Total);Assert.Null(latest.Percentage);
        // Statistics and history carry no answer, feedback, prompt snapshot, or annotation text.
        AssertNoLearningContent(JsonSerializer.SerializeToElement(history));
        AssertNoLearningContent(JsonSerializer.SerializeToElement(await LearningStats(f,workflow)));
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningCompareAllowsTrashedOriginalsButRejectsEveryForeignDimension()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var at=DateTimeOffset.UtcNow.AddHours(-1);
        var left=await SeedLearningRound(f,scope.First,"合成左版原文",at);
        var right=await SeedLearningRound(f,scope.First,"合成右版原文",at.AddSeconds(1));
        await workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",left,true,default);
        var revisions=await workflow.LearningCompare(f.Course,f.Teacher,f.Student,"premorbid",right,left,default);
        Assert.Equal(new[]{right,left},revisions.Select(r=>r.Id));Assert.Equal(new[]{"合成右版原文","合成左版原文"},revisions.Select(r=>r.Content));
        Assert.Equal(new[]{"作答 #2","作答 #1"},revisions.Select(r=>r.Label));
        var foreign=new[]{
            await SeedLearningRound(f,scope.Second,"合成跨作業",at),
            await SeedLearningRound(f,null,"合成舊版範圍",at),
            await SeedLearningRound(f,scope.First,"合成跨學生",at,student:f.Peer),
            await SeedLearningRound(f,scope.First,"合成跨階段",at,stage:"psychosocial")};
        foreach(var id in foreign)
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningCompare(f.Course,f.Teacher,f.Student,"premorbid",left,id,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningCompare(f.Other,f.Teacher,f.Student,"premorbid",left,right,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningCompare(f.Course,f.Teacher,f.Student,"premorbid",left,left,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningHistory(f.Course,f.Teacher,Guid.NewGuid(),"premorbid",1,20,default))).StatusCode);
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Student);
        Assert.False((await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,20,default)).Student.IsEnrolled);
        Assert.DoesNotContain((await LearningStats(f,workflow)).Students,s=>s.Id==f.Student);
    }

    [FormativeDatabaseFact]
    public async Task LearningEndpointsRequireCurrentCourseTeacherEvenForTheirOwnOrKnownVersions()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var left=await AnalyzeScope(f,workflow);var right=await AnalyzeScope(f,workflow,answer:"合成另一版");
        foreach(var actor in new[]{f.Student,f.Peer,f.Ta})
            await AssertLearningDenied(f,workflow,actor,left,right,403);
        await AssertLearningDenied(f,workflow,Guid.NewGuid(),left,right,404);
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Teacher);
        await AssertLearningDenied(f,workflow,f.Teacher,left,right,404);
        await f.Sql("UPDATE course_members SET status='active',course_role='ta' WHERE course_id=$1 AND user_id=$2",f.Course,f.Teacher);
        await AssertLearningDenied(f,workflow,f.Teacher,left,right,403);
    }

    [FormativeDatabaseFact]
    public async Task LearningStatisticsFiltersAndPagesTheRosterWithoutChangingCourseSummary()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        await f.Sql("UPDATE app_users SET display_name='合成甲_%',student_number='SYN-001' WHERE id=$1",f.Student);
        await f.Sql("UPDATE app_users SET display_name='合成乙',student_number='SYN-002' WHERE id=$1",f.Peer);
        var first=await workflow.LearningStatistics(f.Course,f.Teacher,1,1,null,null,default);
        var second=await workflow.LearningStatistics(f.Course,f.Teacher,2,1,null,null,default);
        Assert.Equal(f.Student,Assert.Single(first.Students).Id);Assert.Equal(f.Peer,Assert.Single(second.Students).Id);
        Assert.Equal(2,first.Total);Assert.True(first.HasMore);Assert.False(second.HasMore);
        Assert.Equal(first.Summary,second.Summary);Assert.Equal(new CaseLearningSummary(2,2,0,0,0,0),first.Summary);
        foreach(var search in new[]{"_%","syn-001"}){
            var filtered=await workflow.LearningStatistics(f.Course,f.Teacher,1,20,search,"missing",default);
            Assert.Equal(f.Student,Assert.Single(filtered.Students).Id);Assert.Equal(1,filtered.Total);Assert.Equal(first.Summary,filtered.Summary);
        }
        var none=await workflow.LearningStatistics(f.Course,f.Teacher,1,20,null,"accepted",default);
        Assert.Empty(none.Students);Assert.Equal(0,none.Total);Assert.Equal(first.Summary,none.Summary);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningStatistics(f.Course,f.Teacher,0,20,null,null,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,51,default))).StatusCode);
    }

    [FormativeDatabaseFact]
    public async Task LearningSubmissionGroupsUseFormalHistoryBeforePagingAndKeepReturnedStudentsInSubmittedGroup()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var draftOnly=Guid.NewGuid();var otherAssignmentOnly=Guid.NewGuid();var pending=Guid.NewGuid();
        foreach(var (id,number,name) in new[]{(draftOnly,"GROUP-001","合成只有草稿"),(otherAssignmentOnly,"GROUP-002","合成只交其他作業"),
            (pending,"GROUP-005","合成待審閱")}){
            await f.Sql("INSERT INTO app_users(id,display_name,student_number) VALUES($1,$2,$3)",id,name,number);
            await f.Sql("INSERT INTO course_members(course_id,user_id,course_role) VALUES($1,$2,'student')",f.Course,id);
        }
        await f.Sql("UPDATE app_users SET display_name='合成已退回',student_number='GROUP-003' WHERE id=$1",f.Student);
        await f.Sql("UPDATE app_users SET display_name='合成已完成',student_number='GROUP-004' WHERE id=$1",f.Peer);
        var at=DateTimeOffset.UtcNow.AddMinutes(-1);
        await SeedLearningRound(f,scope.First,"合成已分析但未正式繳交",at,student:draftOnly);
        foreach(var (actor,assignment) in new[]{(f.Student,scope.First),(f.Peer,scope.First),(pending,scope.First),(otherAssignmentOnly,scope.Second)}){
            foreach(var stage in WholePackageStages)
                await SeedLearningRound(f,assignment,"合成分組作答",at,stage:stage,student:actor);
            var id=Guid.NewGuid();var writer=f.Workflow.WithAssignment(assignment);
            await writer.SubmitPackage(f.Course,actor,new(){RequestId=id},default);
            if(actor==f.Student)await writer.ReturnPackage(f.Course,f.Teacher,id,"合成退回原因",default);
            if(actor==f.Peer)await writer.ReviewPackage(f.Course,f.Teacher,id,new(){RequestId=Guid.NewGuid()},true,default);
        }
        var expectedSummary=new CaseLearningSummary(5,2,2,1,1,1);
        var submitted=new List<CaseLearningStudent>();
        for(var page=1;page<=3;page++){
            var result=await workflow.LearningStatistics(f.Course,f.Teacher,page,1,null,"hasSubmission",default);
            submitted.Add(Assert.Single(result.Students));
            Assert.Equal(3,result.Total);Assert.Equal(page<3,result.HasMore);Assert.Equal(expectedSummary,result.Summary);
        }
        Assert.Equal(new[]{f.Student,f.Peer,pending},submitted.Select(s=>s.Id));
        Assert.Equal(new[]{"returned","accepted","submitted"},submitted.Select(s=>s.Status));
        Assert.All(submitted,s=>Assert.Equal(1,s.FormalSubmissionCount));
        Assert.Equal(1,submitted[0].ReturnCount);
        var firstMissing=await workflow.LearningStatistics(f.Course,f.Teacher,1,1,null,"missing",default);
        var secondMissing=await workflow.LearningStatistics(f.Course,f.Teacher,2,1,null,"missing",default);
        var draft=Assert.Single(firstMissing.Students);var foreignOnly=Assert.Single(secondMissing.Students);
        Assert.Equal(draftOnly,draft.Id);Assert.Equal(otherAssignmentOnly,foreignOnly.Id);
        Assert.Equal(0,draft.FormalSubmissionCount);Assert.Equal(1,draft.AnalyzedVersionCount);Assert.Equal(1,draft.DraftVersionCount);
        Assert.Equal(0,foreignOnly.FormalSubmissionCount);Assert.Equal(0,foreignOnly.TotalVersionCount);
        Assert.Equal(2,firstMissing.Total);Assert.True(firstMissing.HasMore);Assert.False(secondMissing.HasMore);
        Assert.Equal(expectedSummary,firstMissing.Summary);Assert.Equal(expectedSummary,secondMissing.Summary);
        var found=await workflow.LearningStatistics(f.Course,f.Teacher,1,20," group-003 ","hasSubmission",default);
        Assert.Equal(f.Student,Assert.Single(found.Students).Id);Assert.Equal(1,found.Total);Assert.Equal(expectedSummary,found.Summary);
        var noMatch=await workflow.LearningStatistics(f.Course,f.Teacher,1,20,"GROUP-001","hasSubmission",default);
        Assert.Empty(noMatch.Students);Assert.Equal(0,noMatch.Total);Assert.Equal(expectedSummary,noMatch.Summary);
        var other=f.Workflow.WithAssignment(scope.Second);
        Assert.Equal(otherAssignmentOnly,Assert.Single((await other.LearningStatistics(f.Course,f.Teacher,1,20,null,"hasSubmission",default)).Students).Id);
        Assert.Empty((await f.Workflow.LearningStatistics(f.Course,f.Teacher,1,20,null,"hasSubmission",default)).Students);
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningTimelineKeepsFullScopedBoundsAcrossStagesAndPages()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var start=new DateTimeOffset(2026,11,1,0,0,0,TimeSpan.Zero);var end=start.AddDays(30);
        await SeedLearningRound(f,scope.First,"合成首次作答",start);
        await SeedLearningRound(f,scope.First,"合成第二版",start.AddHours(2));
        await SeedLearningRound(f,scope.First,"合成失敗作答",start.AddDays(10),stage:"illnessCourse",status:"failed",paired:false);
        await SeedLearningRound(f,scope.First,"合成等待作答",start.AddDays(20),stage:"functionalAssessment",status:"pending",paired:false);
        var deleted=await SeedLearningRound(f,scope.First,"合成已刪作答",end,stage:"psychosocial");
        await f.Sql("UPDATE case_analysis_messages SET trashed_at=$1 WHERE id=$2",end.AddDays(1),deleted);
        await SeedLearningRound(f,scope.Second,"合成其他作業",start.AddDays(-10));
        await SeedLearningRound(f,null,"合成舊版範圍",end.AddDays(10));
        await SeedLearningRound(f,scope.First,"合成其他學生",start.AddDays(-20),student:f.Peer);
        await SeedLearningRound(f,scope.First,"合成練習範圍",end.AddDays(20),practice:true);
        var foreignSession=Guid.NewGuid();
        try {
            await SeedLearningRound(f,scope.External,"合成其他課程",start.AddDays(-30),session:foreignSession,course:f.Other);
            string? previousTimeline=null;
            foreach(var (stage,page) in new[]{("premorbid",1),("premorbid",2),("illnessCourse",1),("functionalAssessment",1),("psychosocial",1)}){
                var result=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,stage,page,1,default);
                var timeline=LearningTimelineJson(result);
                Assert.Equal(start,timeline.GetProperty("firstAttemptAt").GetDateTimeOffset());
                Assert.Equal(end,timeline.GetProperty("lastAttemptAt").GetDateTimeOffset());
                var buckets=timeline.GetProperty("buckets").EnumerateArray().ToArray();
                Assert.Equal(5,buckets.Sum(bucket=>bucket.GetProperty("count").GetInt32()));
                Assert.Equal(4,buckets.Select(bucket=>bucket.GetProperty("stage").GetString()).Distinct().Count());
                Assert.Equal(result.Stages.Sum(item=>item.VersionCount),buckets.Sum(bucket=>bucket.GetProperty("count").GetInt32()));
                Assert.All(buckets,AssertExactTimelineTimes);
                Assert.Single(result.Analyses);
                if(previousTimeline is not null)Assert.Equal(previousTimeline,timeline.GetRawText());
                previousTimeline=timeline.GetRawText();
                AssertNoLearningContent(timeline);
                Assert.DoesNotContain("model",timeline.GetRawText(),StringComparison.OrdinalIgnoreCase);
            }
            Assert.Empty(f.Provider.Requests);
        } finally {
            await f.Sql("DELETE FROM case_analysis_messages WHERE session_id=$1",foreignSession);
            await f.Sql("DELETE FROM case_analysis_sessions WHERE id=$1",foreignSession);
        }
    }

    [FormativeDatabaseFact]
    public async Task LearningTimelineHandlesEmptySingleAndEqualTimestampAttemptsWithoutInventedRange()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var empty=LearningTimelineJson(await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,20,default));
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("firstAttemptAt").ValueKind);
        Assert.Equal(JsonValueKind.Null,empty.GetProperty("lastAttemptAt").ValueKind);Assert.Empty(empty.GetProperty("buckets").EnumerateArray());
        var at=new DateTimeOffset(2026,11,1,0,0,0,TimeSpan.Zero);
        await SeedLearningRound(f,scope.First,"合成唯一作答",at);
        var single=LearningTimelineJson(await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,20,default));
        Assert.Equal(at,single.GetProperty("firstAttemptAt").GetDateTimeOffset());Assert.Equal(at,single.GetProperty("lastAttemptAt").GetDateTimeOffset());
        Assert.Equal(1,Assert.Single(single.GetProperty("buckets").EnumerateArray()).GetProperty("count").GetInt32());
        AssertExactTimelineTimes(Assert.Single(single.GetProperty("buckets").EnumerateArray()));
        await SeedLearningRound(f,scope.First,"合成同秒另一作答",at);
        await SeedLearningRound(f,scope.First,"合成同秒不同階段",at,stage:"psychosocial");
        var same=LearningTimelineJson(await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"illnessCourse",1,20,default));
        Assert.Equal(at,same.GetProperty("firstAttemptAt").GetDateTimeOffset());Assert.Equal(at,same.GetProperty("lastAttemptAt").GetDateTimeOffset());
        var buckets=same.GetProperty("buckets").EnumerateArray().ToArray();Assert.Equal(2,buckets.Length);
        Assert.Equal(2,buckets.Single(bucket=>bucket.GetProperty("stage").GetString()=="premorbid").GetProperty("count").GetInt32());
        Assert.All(buckets,bucket=>{Assert.Equal(at,bucket.GetProperty("firstAttemptAt").GetDateTimeOffset());Assert.Equal(at,bucket.GetProperty("lastAttemptAt").GetDateTimeOffset());AssertExactTimelineTimes(bucket);});
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningTimelinePreservesEachTimestampWhenOneBucketCrossesLocalDays()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var start=new DateTimeOffset(2026,1,1,0,0,0,TimeSpan.Zero);
        var beforeMidnight=start.AddHours(15).AddMinutes(59);var afterMidnight=start.AddHours(16).AddMinutes(1);
        await SeedLearningRound(f,scope.First,"合成範圍首端",start,stage:"psychosocial");
        await SeedLearningRound(f,scope.First,"合成範圍末端",start.AddDays(400),stage:"illnessCourse");
        // Insert out of order and repeat a timestamp: neither sorting nor aggregation
        // may lose the middle attempt or move it to the neighbouring local day.
        await SeedLearningRound(f,scope.First,"合成次日第一筆",afterMidnight);
        await SeedLearningRound(f,scope.First,"合成前日末筆",beforeMidnight);
        await SeedLearningRound(f,scope.First,"合成次日同秒第二筆",afterMidnight);
        await SeedLearningRound(f,scope.Second,"合成其他作業同時間",beforeMidnight);
        var result=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"functionalAssessment",1,20,default);
        Assert.Empty(result.Analyses);
        var timeline=LearningTimelineJson(result);var buckets=timeline.GetProperty("buckets").EnumerateArray().ToArray();
        var a=Assert.Single(buckets.Where(bucket=>bucket.GetProperty("stage").GetString()=="premorbid"));
        var times=a.GetProperty("attemptTimes").EnumerateArray().Select(item=>item.GetDateTimeOffset()).ToArray();
        Assert.Equal(new[]{beforeMidnight,afterMidnight,afterMidnight},times);
        Assert.Equal(new[]{new DateTime(2026,1,1),new DateTime(2026,1,2),new DateTime(2026,1,2)},times.Select(at=>at.ToOffset(TimeSpan.FromHours(8)).Date));
        Assert.All(buckets,AssertExactTimelineTimes);Assert.Equal(5,buckets.Sum(bucket=>bucket.GetProperty("attemptTimes").GetArrayLength()));
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningTimelineBoundsDenseHistoryToOneHundredIntervalsPerStageWithoutLosingAttempts()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var start=new DateTimeOffset(2026,11,1,0,0,0,TimeSpan.Zero);
        foreach(var stage in WholePackageStages){
            var session=Guid.NewGuid();await SeedLearningRound(f,scope.First,"合成密集時間序列首筆",start,stage:stage,session:session,paired:false,status:"failed");
            await f.Sql("""
                INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,created_at)
                SELECT gen_random_uuid(),$1,'user','合成密集時間序列',n+1,'failed','mock-model','synthetic-timeline-v1',$2+n*interval '1 second'
                FROM generate_series(1,1000) n
                """,session,start);
        }
        var result=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",7,20,default);
        var timeline=LearningTimelineJson(result);var buckets=timeline.GetProperty("buckets").EnumerateArray().ToArray();
        Assert.Equal(start,timeline.GetProperty("firstAttemptAt").GetDateTimeOffset());Assert.Equal(start.AddSeconds(1000),timeline.GetProperty("lastAttemptAt").GetDateTimeOffset());
        Assert.Equal(400,buckets.Length);Assert.Equal(4004,buckets.Sum(bucket=>bucket.GetProperty("count").GetInt32()));
        Assert.All(buckets,AssertExactTimelineTimes);Assert.Equal(4004,buckets.Sum(bucket=>bucket.GetProperty("attemptTimes").GetArrayLength()));
        foreach(var stage in WholePackageStages){
            var stageBuckets=buckets.Where(bucket=>bucket.GetProperty("stage").GetString()==stage).ToArray();
            Assert.Equal(100,stageBuckets.Length);Assert.Equal(1001,stageBuckets.Sum(bucket=>bucket.GetProperty("count").GetInt32()));
            Assert.Equal(start,stageBuckets.First().GetProperty("firstAttemptAt").GetDateTimeOffset());
            Assert.Equal(start.AddSeconds(1000),stageBuckets.Last().GetProperty("lastAttemptAt").GetDateTimeOffset());
            Assert.Equal(Enumerable.Range(0,1001).Select(second=>start.AddSeconds(second)),stageBuckets.SelectMany(bucket=>bucket.GetProperty("attemptTimes").EnumerateArray()).Select(item=>item.GetDateTimeOffset()));
        }
        Assert.Equal(20,result.Analyses.Count);Assert.Equal(1001,result.Total);Assert.Empty(f.Provider.Requests);
    }

    private static JsonElement LearningTimelineJson(CaseLearningHistory history)
        =>JsonSerializer.SerializeToElement(history,new JsonSerializerOptions(JsonSerializerDefaults.Web)).GetProperty("timeline");

    private static void AssertExactTimelineTimes(JsonElement bucket)
    {
        var times=bucket.GetProperty("attemptTimes").EnumerateArray().Select(item=>item.GetDateTimeOffset()).ToArray();
        Assert.Equal(bucket.GetProperty("count").GetInt32(),times.Length);
        Assert.Equal(times.OrderBy(value=>value),times);
        Assert.Equal(bucket.GetProperty("firstAttemptAt").GetDateTimeOffset(),times.First());
        Assert.Equal(bucket.GetProperty("lastAttemptAt").GetDateTimeOffset(),times.Last());
    }

    [FormativeDatabaseFact]
    public async Task LearningAssignmentsKeepEachLatestDashboardTaskAndTeachingSummaryWithScopedLinks()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        var first=f.Workflow.WithAssignment(scope.First);var second=f.Workflow.WithAssignment(scope.Second);
        var a=await PackageScope(f,first,"甲第一版");var b=await PackageScope(f,second,"乙第一版");
        var legacy=await PackageScope(f,f.Workflow,"未指定");
        await first.ReturnPackage(f.Course,f.Teacher,a.Id,"合成甲修正",default);
        var a2Id=Guid.NewGuid();await first.SubmitPackage(f.Course,f.Student,new(){RequestId=a2Id,ExpectedPreviousId=a.Id},default);
        var tasks=DashboardItems(await Dashboard(f,f.Teacher).Tasks(default));
        Assert.Equal(3,tasks.Length);Assert.Equal(3,(await TeachingSummary(f,f.Teacher)).CasePending);
        foreach(var (id,assignment) in new[]{(a2Id,scope.First),(b.Id,scope.Second)}){
            var item=Assert.Single(tasks.Where(t=>t.GetProperty("packageId").GetGuid()==id));
            Assert.Contains($"assignment={assignment}",item.GetProperty("url").GetString());
        }
        Assert.DoesNotContain("assignment=",tasks.Single(t=>t.GetProperty("packageId").GetGuid()==legacy.Id).GetProperty("url").GetString());
        Assert.DoesNotContain(tasks,t=>t.GetProperty("packageId").GetGuid()==a.Id);
        await first.ReviewPackage(f.Course,f.Teacher,a2Id,new(){RequestId=Guid.NewGuid()},true,default);
        Assert.Equal(2,DashboardItems(await Dashboard(f,f.Teacher).Tasks(default)).Length);
        Assert.Equal(2,(await TeachingSummary(f,f.Teacher)).CasePending);
    }

    [FormativeDatabaseFact]
    public async Task LearningControllerRejectsStudentPreviewAndMalformedAssignmentWithoutLegacyFallback()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        var left=await AnalyzeScope(f,f.Workflow);var right=await AnalyzeScope(f,f.Workflow,answer:"合成未指定第二版本");
        using(var preview=new InspectionHarness(f,f.Teacher,"teacher",preview:true,engineering:false)){
            preview.Controller.HttpContext.Request.QueryString=new($"?assignmentId={scope.First}");
            await AssertLearningControllerStatus(preview,f,left,right,403);
            Assert.Equal(0,preview.Transport.Calls);
        }
        using var teacher=new InspectionHarness(f,f.Teacher,"teacher",engineering:false);
        var legacy=Assert.IsType<CaseLearningStatistics>(Assert.IsType<OkObjectResult>(await teacher.Controller.LearningStatistics(f.Course,default)).Value);
        Assert.Equal(2,legacy.Students.Single(s=>s.Id==f.Student).TotalVersionCount);
        foreach(var query in new[]{"?assignmentId=","?assignmentId=invalid","?assignmentId="+Guid.Empty,
            $"?assignmentId={scope.First}&assignmentId={scope.Second}"}){
            teacher.Controller.HttpContext.Request.QueryString=new(query);
            await AssertLearningControllerStatus(teacher,f,left,right,400);
        }
        teacher.Controller.HttpContext.Request.QueryString=new($"?assignmentId={scope.First}");
        var scoped=Assert.IsType<CaseLearningStatistics>(Assert.IsType<OkObjectResult>(await teacher.Controller.LearningStatistics(f.Course,default)).Value);
        Assert.Equal(scope.First,scoped.AssignmentId);Assert.Equal(0,scoped.Students.Single(s=>s.Id==f.Student).TotalVersionCount);
        Assert.Equal(0,teacher.Transport.Calls);
    }

    [FormativeDatabaseFact]
    public async Task LearningLastUpdatedRetainsRestorationAuditTimeAfterTrashTimestampIsCleared()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var message=await AnalyzeScope(f,workflow);
        await workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",message,true,default);
        var deleted=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student).LastUpdatedAt;
        await workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",message,false,default);
        var restored=(await LearningStats(f,workflow)).Students.Single(s=>s.Id==f.Student).LastUpdatedAt;
        var audit=Assert.IsType<DateTime>(await f.Sql("SELECT occurred_at FROM audit_events WHERE entity_id=$1 AND action='case_chat.attempt_restored' AND metadata->>'messageId'=$2",f.Course,message.ToString()));
        Assert.NotNull(deleted);Assert.NotNull(restored);
        Assert.True(restored>=deleted,$"Synthetic timestamps: deleted={deleted:O}; restored={restored:O}; restoreAudit={audit:O}");
        Assert.Equal(new DateTimeOffset(audit),restored);
        Assert.Equal(DBNull.Value,await f.Sql("SELECT trashed_at FROM case_analysis_messages WHERE id=$1",message));
    }

    private static Task<CaseLearningStatistics> LearningStats(Fixture f,CaseAnalysisChat workflow)
        =>workflow.LearningStatistics(f.Course,f.Teacher,1,20,null,null,default);

    private static CaseClassificationRuleDefinition LearningRule(string code,bool enabled=true)
        =>new(code,"合成分類 "+code,code[..1],"合成規則",[],enabled);

    private static async Task<Guid> SeedLearningRound(Fixture f,Guid? assignment,string content,DateTimeOffset at,
        string stage="premorbid",Guid? student=null,string status="completed",bool paired=true,Guid? session=null,int sequence=1,
        Guid? parent=null,string model="mock-model",string profile="llama3",CaseClassificationRuleDefinition[]? rules=null,
        CaseClassificationRuleDefinition[]? assistantRules=null,CaseTextAnnotation[]? annotations=null,int ruleVersion=1,bool assistantLegacy=false,
        Guid? course=null,bool practice=false)
    {
        var sessionId=session??Guid.NewGuid();var id=Guid.NewGuid();var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var snapshot=JsonSerializer.Serialize(rules??[LearningRule("A1")],json);
        await ScopeSql(f,"""
            INSERT INTO case_analysis_sessions(id,course_id,student_id,stage,status,assignment_id,started_at,last_activity_at,next_sequence,is_practice)
            VALUES($1,$2,$3,$4,'closed',$5,$6,$6,100,$7) ON CONFLICT(id) DO NOTHING
            """,sessionId,course??f.Course,student??f.Student,stage,assignment,at,practice);
        await ScopeSql(f,"""
            INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,
              created_at,revises_message_id,model_profile,rule_version,rule_snapshot,prompt_snapshot,lease_until)
            VALUES($1,$2,'user',$3,$4,$5,$6,'synthetic-learning-v1',$7,$8,$9,$10,$11::jsonb,'合成不可外洩提示詞',$7+interval '1 day')
            """,id,sessionId,content,sequence,status,model,at,parent,profile,ruleVersion,snapshot);
        if(paired){
            if(assistantLegacy){
                await ScopeSql(f,"""
                    INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,in_reply_to,model_name,prompt_version,created_at,annotations)
                    VALUES($1,$2,'assistant','合成舊版回饋',$3,'completed',$4,' ','synthetic-learning-v1',$5,$6::jsonb)
                    """,Guid.NewGuid(),sessionId,sequence+1,id,at.AddMilliseconds(1),JsonSerializer.Serialize(annotations??[],json));
                return id;
            }
            var feedbackSnapshot=JsonSerializer.Serialize(assistantRules??rules??[LearningRule("A1")],json);
            await ScopeSql(f,"""
                INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,in_reply_to,model_name,prompt_version,
                  created_at,model_profile,rule_version,rule_snapshot,prompt_snapshot,annotations)
                VALUES($1,$2,'assistant','合成不可外洩回饋',$3,'completed',$4,$5,'synthetic-learning-v1',$6,$7,$8,$9::jsonb,'合成不可外洩提示詞',$10::jsonb)
                """,Guid.NewGuid(),sessionId,sequence+1,id,model,at.AddMilliseconds(1),profile,ruleVersion,feedbackSnapshot,JsonSerializer.Serialize(annotations??[],json));
        }
        return id;
    }

    private static async Task AssertLearningDenied(Fixture f,CaseAnalysisChat workflow,Guid actor,Guid left,Guid right,int status)
    {
        Assert.Equal(status,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningStatistics(f.Course,actor,1,20,null,null,default))).StatusCode);
        Assert.Equal(status,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningHistory(f.Course,actor,f.Student,"premorbid",1,20,default))).StatusCode);
        Assert.Equal(status,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningCompare(f.Course,actor,f.Student,"premorbid",left,right,default))).StatusCode);
    }

    private static async Task AssertLearningControllerStatus(InspectionHarness harness,Fixture f,Guid left,Guid right,int status)
    {
        Assert.Equal(status,Assert.IsAssignableFrom<ObjectResult>(await harness.Controller.LearningStatistics(f.Course,default)).StatusCode);
        Assert.Equal(status,Assert.IsAssignableFrom<ObjectResult>(await harness.Controller.LearningHistory(f.Course,f.Student,default)).StatusCode);
        Assert.Equal(status,Assert.IsAssignableFrom<ObjectResult>(await harness.Controller.LearningCompare(f.Course,f.Student,default,left:left,right:right)).StatusCode);
    }

    private static void AssertNoLearningContent(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Array){foreach(var item in value.EnumerateArray())AssertNoLearningContent(item);return;}
        if(value.ValueKind!=JsonValueKind.Object)return;
        foreach(var property in value.EnumerateObject()){
            Assert.DoesNotContain(property.Name.ToLowerInvariant(),new[]{"content","answer","answertext","feedback","feedbacktext","annotations","rulesnapshot","promptsnapshot"});
            AssertNoLearningContent(property.Value);
        }
    }
}
