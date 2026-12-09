using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using AiTeachingAssistant.Options;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Text.Json;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact]
    public async Task LearningExportIncludesAllMatchedRosterPagesAndPreservesScopedStatistics()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        await f.Sql("INSERT INTO app_users(id,display_name,student_number) SELECT gen_random_uuid(),'合成匯出名單 '||n,'00'||n FROM generate_series(1,55) n");
        await f.Sql("INSERT INTO course_members(course_id,user_id,course_role) SELECT $1,id,'student' FROM app_users WHERE display_name LIKE '合成匯出名單 %'",f.Course);
        var at=DateTimeOffset.UtcNow.AddHours(-1);
        var own=await SeedLearningRound(f,scope.First,"合成禁止外洩原文",at,stage:"psychosocial");
        await SeedLearningRound(f,scope.Second,"合成另一作業不應匯出",at);
        await SeedLearningRound(f,null,"合成舊範圍不應匯出",at);
        await SeedLearningRound(f,scope.First,"合成練習不應匯出",at,practice:true);
        var foreignSession=Guid.NewGuid();
        await SeedLearningRound(f,scope.External,"合成外課不應匯出",at,course:f.Other,session:foreignSession);
        var ui=await workflow.LearningStatistics(f.Course,f.Teacher,1,50,null,"all",default);
        CaseLearningExportReport report;
        try{report=await workflow.LearningExport(f.Course,f.Teacher,null,null,"all",default);}
        finally{await f.Sql("DELETE FROM case_analysis_messages WHERE session_id=$1",foreignSession);await f.Sql("DELETE FROM case_analysis_sessions WHERE id=$1",foreignSession);}
        Assert.Equal(57,report.Students.Count);Assert.Equal(ui.Summary,report.Summary);
        Assert.Equal(ui.Students.Select(s=>JsonSerializer.Serialize(s)),report.Students.Take(50).Select(s=>JsonSerializer.Serialize(s.Summary)));
        Assert.Equal(own,Assert.Single(report.Versions).Analysis.Id);Assert.Empty(report.Events);
        Assert.Equal(at.ToUnixTimeMilliseconds(),report.Students.Single(s=>s.Summary.Id==f.Student).LatestAttemptAt!.Value.ToUnixTimeMilliseconds());
        Assert.All(report.Students.Where(s=>s.Summary.Id!=f.Student),s=>{Assert.Equal(0,s.Summary.TotalVersionCount);Assert.Null(s.LatestAttemptAt);});
        var filtered=await workflow.LearningExport(f.Course,f.Teacher,null,"合成匯出名單","missing",default);
        Assert.Equal(55,filtered.Students.Count);Assert.Empty(filtered.Versions);Assert.Equal(report.Summary,filtered.Summary);
        Assert.DoesNotContain("禁止外洩原文",JsonSerializer.Serialize(report));AssertNoLearningContent(JsonSerializer.SerializeToElement(report));
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningExportReusesCoverageAndHistoryRelationsWithHonestSnapshotBasis()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var at=DateTimeOffset.UtcNow.AddHours(-1);CaseClassificationRuleDefinition[] rules=[LearningRule("A1"),LearningRule("A1a"),LearningRule("A1b"),LearningRule("A3",false),LearningRule("A2c")];
        CaseTextAnnotation[] annotations=[new("tag",0,2,"合成",["A1","A1","A1a"],"合成解釋","unverified")];
        var one=await SeedLearningRound(f,scope.First,"合成原文禁止匯出",at,rules:rules,annotations:annotations,ruleVersion:8);
        var repeat=await SeedLearningRound(f,scope.First,"合成原文禁止匯出",at.AddSeconds(1),rules:rules,model:"different-model");
        var empty=await SeedLearningRound(f,scope.First,"合成無有效分類",at.AddSeconds(2),rules:[LearningRule("A1",false)]);
        var fallback=Guid.NewGuid();var legacySession=Guid.NewGuid();
        await ScopeSql(f,"INSERT INTO case_analysis_sessions(id,course_id,student_id,stage,status,assignment_id,started_at,last_activity_at,next_sequence) VALUES($1,$2,$3,'premorbid','closed',$4,$5,$5,3)",legacySession,f.Course,f.Student,scope.First,at.AddSeconds(3));
        await f.Sql("INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,created_at) VALUES($1,$2,'user','合成缺快照',1,'completed','legacy-model','legacy-prompt',$3)",fallback,legacySession,at.AddSeconds(3));
        await f.Sql("INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,created_at,in_reply_to) VALUES($1,$2,'assistant','合成缺快照回饋',2,'completed','legacy-model','legacy-prompt',$3,$4)",Guid.NewGuid(),legacySession,at.AddSeconds(3).AddMilliseconds(1),fallback);
        var failed=await SeedLearningRound(f,scope.First,"合成失敗",at.AddSeconds(4),status:"failed",paired:false);
        await SeedLearningRound(f,scope.First,"合成原文禁止匯出",at,student:f.Peer);
        var report=await workflow.LearningExport(f.Course,f.Teacher,f.Student,null,null,default);
        var ui=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,50,default);
        Assert.Equal(ui.Analyses.Select(a=>JsonSerializer.Serialize(a)),report.Versions.Select(v=>JsonSerializer.Serialize(v.Analysis)));
        var identified=report.Versions.Single(v=>v.Analysis.Id==one);Assert.Equal(new CaseLearningCoverage(2,3,66.7m),identified.Analysis.Coverage);
        Assert.Equal("snapshot",identified.Classification!.Basis);Assert.Equal(new[]{"A1","A1a"},identified.Classification.Identified.Select(t=>t.Code));
        Assert.Equal("A1b",Assert.Single(identified.Classification.Missing).Code);Assert.All(identified.Classification.Identified,t=>Assert.StartsWith("合成分類",t.Label));
        Assert.Equal("repeated",report.Versions.Single(v=>v.Analysis.Id==repeat).Analysis.ContentRelation);
        var zero=report.Versions.Single(v=>v.Analysis.Id==empty);Assert.Equal(new CaseLearningCoverage(0,0,null),zero.Analysis.Coverage);Assert.Equal("snapshot",zero.Classification!.Basis);
        Assert.Equal("defaults-fallback",report.Versions.Single(v=>v.Analysis.Id==fallback).Classification!.Basis);
        Assert.Null(report.Versions.Single(v=>v.Analysis.Id==failed).Classification);Assert.Null(report.Versions.Single(v=>v.Analysis.Id==failed).Analysis.Coverage);
        Assert.DoesNotContain("原文禁止匯出",JsonSerializer.Serialize(report));Assert.DoesNotContain("合成解釋",JsonSerializer.Serialize(report));Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningExportMapsPublishedPackageEventsToExactStageVersionsAndIncludesFormerStudent()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var first=await PackageScope(f,workflow,"合成第一包");
        await workflow.ReturnPackage(f.Course,f.Teacher,first.Id,"合成私人評語不匯出",default);
        var next=await AnalyzeScope(f,workflow,answer:"合成第二版");var second=Guid.NewGuid();
        await workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=second,ExpectedPreviousId=first.Id},default);
        await workflow.SavePackageDraft(f.Course,f.Teacher,second,new(){ExpectedVersion=0,Comment="合成評閱草稿不匯出"},default);
        await SeedLearningRound(f,scope.First,"合成第三版未正式繳交",DateTimeOffset.UtcNow.AddMinutes(1));
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Student);
        var report=await workflow.LearningExport(f.Course,f.Teacher,f.Student,null,null,default);
        Assert.False(Assert.Single(report.Students).IsEnrolled);Assert.Equal(2,report.Students[0].Summary.FormalSubmissionCount);
        Assert.Equal(new[]{"submitted","returned","resubmitted"},report.Events.Select(e=>e.Kind));
        Assert.Equal(new[]{1,1,2},report.Events.Select(e=>e.FormalVersion));
        Assert.All(report.Events.Take(2),e=>Assert.All(e.StageVersions,v=>Assert.Equal(1,v.Number)));
        var mapped=report.Events[2].StageVersions.Single(s=>s.Stage=="premorbid");Assert.Equal(next,mapped.MessageId);Assert.Equal(2,mapped.Number);
        Assert.Equal(report.Events[0].At,report.Events[1].SubmittedAt);Assert.Equal(report.Events[2].At,report.Students[0].LatestFormalSubmissionAt);
        Assert.Equal(5,report.Versions.Count(v=>v.IncludedInFormalPackage));Assert.False(report.Versions.Last(v=>v.Analysis.Stage=="premorbid").IncludedInFormalPackage);
        var classReport=await workflow.LearningExport(f.Course,f.Teacher,null,null,null,default);Assert.DoesNotContain(classReport.Students,s=>s.Summary.Id==f.Student);
        Assert.DoesNotContain("私人評語",JsonSerializer.Serialize(report));Assert.DoesNotContain("評閱草稿",JsonSerializer.Serialize(report));
    }

    [FormativeDatabaseFact]
    public async Task LearningExportRequiresTeacherAndRechecksBeforeMetadataOnlyAudit()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        foreach(var actor in new[]{f.Student,f.Ta})Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningExport(f.Course,actor,null,null,null,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.WithAssignment(scope.External).LearningExport(f.Course,f.Teacher,null,null,null,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningExport(f.Course,f.Teacher,Guid.NewGuid(),null,null,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningExport(f.Course,f.Teacher,Guid.Empty,null,null,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningExport(f.Course,f.Teacher,f.Student,"ignored?","all",default))).StatusCode);
        var report=await workflow.LearningExport(f.Course,f.Teacher,null,"unused search",null,default);
        await workflow.CompleteLearningExport(f.Course,f.Teacher,report,default);
        var audit=Assert.IsType<string>(await f.Sql("SELECT metadata::text FROM audit_events WHERE entity_id=$1 AND action='case_learning.exported'",f.Course));
        Assert.DoesNotContain("unused search",audit);Assert.DoesNotContain("displayName",audit);Assert.Contains("studentCount",audit);
        await f.Sql("UPDATE course_members SET status='inactive' WHERE course_id=$1 AND user_id=$2",f.Course,f.Teacher);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.CompleteLearningExport(f.Course,f.Teacher,report,default))).StatusCode);
        Assert.Equal(1L,await f.Sql("SELECT count(*) FROM audit_events WHERE entity_id=$1 AND action='case_learning.exported'",f.Course));
    }

    [FormativeDatabaseFact]
    public async Task LearningExportRejectsOversizedRosterExplicitlyWithoutTruncation()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        await f.Sql("INSERT INTO app_users(id,display_name) SELECT gen_random_uuid(),'合成超限匯出 '||n FROM generate_series(1,999) n");
        await f.Sql("INSERT INTO course_members(course_id,user_id,course_role) SELECT $1,id,'student' FROM app_users WHERE display_name LIKE '合成超限匯出 %'",f.Course);
        var error=await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningExport(f.Course,f.Teacher,null,null,null,default));Assert.Equal(413,error.StatusCode);
        var narrowed=await workflow.LearningExport(f.Course,f.Teacher,null,"合成超限匯出 999",null,default);Assert.Single(narrowed.Students);
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningExportRejectsOversizedVersionSetBeforeReturningPartialHistory()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var at=DateTimeOffset.UtcNow.AddDays(-1);var session=Guid.NewGuid();
        await SeedLearningRound(f,scope.First,"合成超限首筆",at,session:session,paired:false,status:"failed");
        await f.Sql("""
            INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,created_at)
            SELECT gen_random_uuid(),$1,'user','合成超限版本',n+1,'failed','mock-model','synthetic-export-v1',$2+n*interval '1 second'
            FROM generate_series(1,20000) n
            """,session,at);
        Assert.Equal(413,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.LearningExport(f.Course,f.Teacher,f.Student,null,null,default))).StatusCode);
        Assert.Empty((await workflow.LearningExport(f.Course,f.Teacher,f.Peer,null,null,default)).Versions);Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningExportUsesOneSnapshotWhenAnotherAttemptArrivesDuringRead()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var at=DateTimeOffset.UtcNow.AddHours(-1);
        var original=await SeedLearningRound(f,scope.First,"合成快照首筆",at);
        var application="learning-export-snapshot-"+Guid.NewGuid().ToString("N");
        var connection=new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("FORMATIVE_TEST_CONNECTION")){ApplicationName=application};
        await using var db=NpgsqlDataSource.Create(connection.ConnectionString);
        var workflow=new CaseAnalysisChat(db,f.Provider,Microsoft.Extensions.Options.Options.Create(new OllamaOptions()),Microsoft.Extensions.Options.Options.Create(new CaseChatOptions()),TimeProvider.System).WithAssignment(scope.First);
        await using var holder=await f.Db.OpenConnectionAsync();await using var held=await holder.BeginTransactionAsync();
        await ScopeSql(holder,"LOCK TABLE case_formal_package_stages IN ACCESS EXCLUSIVE MODE");
        var pending=workflow.LearningExport(f.Course,f.Teacher,f.Student,null,null,default);var blocked=false;
        try{
            for(var poll=0;poll<100;poll++){
                blocked=Equals(await f.Sql("SELECT count(*) FROM pg_stat_activity WHERE application_name=$1 AND wait_event_type='Lock'",application),1L);
                if(blocked)break;await Task.Delay(25);
            }
            if(blocked)await SeedLearningRound(f,scope.First,"合成快照後新增",at.AddSeconds(1));
        }finally{await held.CommitAsync();}
        var report=await pending.WaitAsync(TimeSpan.FromSeconds(30));Assert.True(blocked,"Export must have reached the controlled read gate.");
        Assert.Equal(1,Assert.Single(report.Students).Summary.TotalVersionCount);Assert.Equal(original,Assert.Single(report.Versions).Analysis.Id);
        Assert.Equal(2,(await workflow.LearningExport(f.Course,f.Teacher,f.Student,null,null,default)).Versions.Count);
    }

    [FormativeDatabaseFact]
    public async Task LearningExportControllerReturnsXlsxWithNoStoreAndRejectsStudentPreview()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        using(var preview=new InspectionHarness(f,f.Teacher,"teacher",preview:true,engineering:false)){
            preview.Controller.HttpContext.Request.QueryString=new($"?assignmentId={scope.First}");
            Assert.Equal(403,Assert.IsType<ObjectResult>(await preview.Controller.LearningExport(f.Course,default)).StatusCode);
            Assert.Equal("no-store",preview.Controller.Response.Headers.CacheControl.ToString());Assert.Equal(0,preview.Transport.Calls);
        }
        using var teacher=new InspectionHarness(f,f.Teacher,"teacher",engineering:false);
        teacher.Controller.HttpContext.Request.QueryString=new($"?assignmentId={scope.First}");
        var file=Assert.IsType<FileContentResult>(await teacher.Controller.LearningExport(f.Course,default));
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",file.ContentType);Assert.EndsWith(".xlsx",file.FileDownloadName);
        Assert.Equal("no-store",teacher.Controller.Response.Headers.CacheControl.ToString());Assert.Equal("no-cache",teacher.Controller.Response.Headers.Pragma.ToString());
        Assert.Equal(new byte[]{0x50,0x4b},file.FileContents.Take(2));Assert.Equal(0,teacher.Transport.Calls);
        Assert.Equal(1L,await f.Sql("SELECT count(*) FROM audit_events WHERE entity_id=$1 AND action='case_learning.exported'",f.Course));
    }
}
