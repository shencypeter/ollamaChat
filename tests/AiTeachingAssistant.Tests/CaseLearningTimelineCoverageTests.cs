using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using System.Text.Json;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact]
    public async Task LearningTimelineCoverageUsesExactIdsAndCanonicalVersionsAcrossAllStagesAndPages()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var at=new DateTimeOffset(2026,11,1,0,0,0,TimeSpan.Zero);var session=Guid.NewGuid();
        var first=await SeedLearningRound(f,scope.First,"合成同時刻第一版",at,session:session,sequence:1);
        var second=await SeedLearningRound(f,scope.First,"合成同時刻第二版",at,session:session,sequence:3);
        var third=await SeedLearningRound(f,scope.First,"合成第三版",at.AddMinutes(1),session:session,sequence:5);
        var b=await SeedLearningRound(f,scope.First,"合成 B 版本",at.AddHours(1),stage:"illnessCourse");
        var c=await SeedLearningRound(f,scope.First,"合成 C 版本",at.AddHours(2),stage:"functionalAssessment");
        var d=await SeedLearningRound(f,scope.First,"合成 D 版本",at.AddHours(3),stage:"psychosocial");
        await SeedLearningRound(f,scope.Second,"合成其他作業",at.AddDays(-1));
        await SeedLearningRound(f,null,"合成未指定作業",at.AddDays(1));
        await SeedLearningRound(f,scope.First,"合成其他學生",at,student:f.Peer);
        await SeedLearningRound(f,scope.First,"合成練習",at,practice:true);
        var externalSession=Guid.NewGuid();
        await SeedLearningRound(f,scope.External,"合成外課",at,course:f.Other,session:externalSession);
        CaseLearningHistory start,last,other;
        try{
            start=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,1,default);
            last=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",3,1,default);
            other=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"psychosocial",9,1,default);
        }finally{await f.Sql("DELETE FROM case_analysis_messages WHERE session_id=$1",externalSession);await f.Sql("DELETE FROM case_analysis_sessions WHERE id=$1",externalSession);}
        var attempts=Assert.IsAssignableFrom<IReadOnlyList<CaseLearningTimelineAttempt>>(start.Timeline!.Attempts);
        Assert.Equal(new[]{first,second,third,b,c,d},attempts.Select(a=>a.MessageId));Assert.Equal(6,attempts.Select(a=>a.MessageId).Distinct().Count());
        Assert.Equal(new[]{1,2,3,1,1,1},attempts.Select(a=>a.Number));Assert.Equal(at,attempts[0].CreatedAt);Assert.Equal(at,attempts[1].CreatedAt);
        Assert.Equal(JsonSerializer.Serialize(start.Timeline),JsonSerializer.Serialize(last.Timeline));Assert.Equal(JsonSerializer.Serialize(start.Timeline),JsonSerializer.Serialize(other.Timeline));
        Assert.Equal(start.Analyses[0].Coverage,attempts[0].Coverage);Assert.Equal(last.Analyses[0].Coverage,attempts[2].Coverage);
        Assert.Equal(at,start.Timeline.FirstAttemptAt);Assert.Equal(at.AddHours(3),start.Timeline.LastAttemptAt);
        Assert.Equal(6,start.Timeline.Buckets.Sum(bucket=>bucket.Count));AssertNoLearningContent(JsonSerializer.SerializeToElement(start.Timeline));
        Assert.DoesNotContain("合成同時刻",JsonSerializer.Serialize(start.Timeline));Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningTimelineCoveragePreservesSnapshotsZeroUnknownExpiredAndTrashedAttempts()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var at=DateTimeOffset.UtcNow.AddHours(-1);
        CaseClassificationRuleDefinition[] rules=[LearningRule("A1"),LearningRule("A1a"),LearningRule("A1b"),LearningRule("A2c"),LearningRule("A3",false)];
        CaseTextAnnotation[] evidence=[new("tag",0,2,"合成",["A1","A1a","A1a","A2c","A3"],"合成不可外洩註解","unverified")];
        var identified=await SeedLearningRound(f,scope.First,"合成辨識原文",at,rules:rules,annotations:evidence,assistantLegacy:true);
        var zero=await SeedLearningRound(f,scope.First,"合成無效標記",at.AddSeconds(1),rules:rules,annotations:[new("invalid",0,2,"合成",["A1","unknown"],"合成註解","unverified")]);
        var disabled=await SeedLearningRound(f,scope.First,"合成停用分類",at.AddSeconds(2),rules:rules,assistantRules:[LearningRule("A1",false)]);
        var failed=await SeedLearningRound(f,scope.First,"合成失敗",at.AddSeconds(3),status:"failed",paired:false);
        var pending=await SeedLearningRound(f,scope.First,"合成等待",at.AddSeconds(4),status:"pending",paired:false);
        var expired=await SeedLearningRound(f,scope.First,"合成過期等待",at.AddDays(-3),status:"pending",paired:false);
        var missing=await SeedLearningRound(f,scope.First,"合成缺少回饋",at.AddSeconds(5),paired:false);
        var trashed=await SeedLearningRound(f,scope.First,"合成刪除版本",at.AddSeconds(6),rules:rules,annotations:evidence);
        await workflow.SetAttemptTrashed(f.Course,f.Student,"premorbid",trashed,true,default);
        var legacy=Guid.NewGuid();var legacySession=Guid.NewGuid();
        await ScopeSql(f,"INSERT INTO case_analysis_sessions(id,course_id,student_id,stage,status,assignment_id,started_at,last_activity_at,next_sequence) VALUES($1,$2,$3,'premorbid','closed',$4,$5,$5,3)",legacySession,f.Course,f.Student,scope.First,at.AddSeconds(7));
        await f.Sql("INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,created_at) VALUES($1,$2,'user','合成舊版缺快照',1,'completed','mock-model','synthetic-timeline-v1',$3)",legacy,legacySession,at.AddSeconds(7));
        await f.Sql("INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,created_at,in_reply_to) VALUES($1,$2,'assistant','合成舊版回饋',2,'completed','mock-model','synthetic-timeline-v1',$3,$4)",Guid.NewGuid(),legacySession,at.AddSeconds(7).AddMilliseconds(1),legacy);
        var history=await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,50,default);
        var attempts=Assert.IsAssignableFrom<IReadOnlyList<CaseLearningTimelineAttempt>>(history.Timeline!.Attempts).ToDictionary(a=>a.MessageId);
        Assert.Equal(9,attempts.Count);Assert.Equal(new CaseLearningCoverage(2,3,66.7m),attempts[identified].Coverage);
        Assert.Equal(new CaseLearningCoverage(0,3,0m),attempts[zero].Coverage);Assert.Equal(new CaseLearningCoverage(0,0,null),attempts[disabled].Coverage);
        Assert.Equal("failed",attempts[failed].Status);Assert.Equal("pending",attempts[pending].Status);Assert.Equal("failed",attempts[expired].Status);
        foreach(var id in new[]{failed,pending,expired,missing})Assert.Null(attempts[id].Coverage);
        Assert.NotNull(attempts[trashed].TrashedAt);Assert.Equal(new CaseLearningCoverage(2,3,66.7m),attempts[trashed].Coverage);
        Assert.NotNull(attempts[legacy].Coverage);Assert.True(attempts[legacy].Coverage!.Total>0);Assert.Equal(0,attempts[legacy].Coverage!.Identified);
        Assert.All(history.Analyses,a=>{Assert.Equal(a.Number,attempts[a.Id].Number);Assert.Equal(a.Status,attempts[a.Id].Status);Assert.Equal(a.Coverage,attempts[a.Id].Coverage);});
        AssertNoLearningContent(JsonSerializer.SerializeToElement(history.Timeline));Assert.DoesNotContain("不可外洩",JsonSerializer.Serialize(history.Timeline));Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningTimelineCoverageKeepsEmptySingleAndAllDenseAttemptsWithoutChangingBucketLimit()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;var workflow=f.Workflow.WithAssignment(scope.First);
        var empty=(await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"premorbid",1,1,default)).Timeline!;
        Assert.Empty(Assert.IsAssignableFrom<IReadOnlyList<CaseLearningTimelineAttempt>>(empty.Attempts));Assert.Empty(empty.Buckets);Assert.Null(empty.FirstAttemptAt);Assert.Null(empty.LastAttemptAt);
        var at=new DateTimeOffset(2026,11,1,0,0,0,TimeSpan.Zero);
        foreach(var stage in WholePackageStages){
            var session=Guid.NewGuid();var id=await SeedLearningRound(f,scope.First,"合成密集首筆",at,stage:stage,session:session,status:"failed",paired:false);
            if(stage=="premorbid"){
                var single=(await workflow.LearningHistory(f.Course,f.Teacher,f.Student,stage,1,1,default)).Timeline!;
                Assert.Equal(id,Assert.Single(single.Attempts!).MessageId);Assert.Equal(at,single.FirstAttemptAt);Assert.Equal(at,single.LastAttemptAt);Assert.Single(single.Buckets);
            }
            await f.Sql("""
                INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,created_at)
                SELECT gen_random_uuid(),$1,'user','合成密集版本',n+1,'failed','mock-model','synthetic-timeline-v1',$2+n*interval '1 second'
                FROM generate_series(1,1000) n
                """,session,at);
        }
        var timeline=(await workflow.LearningHistory(f.Course,f.Teacher,f.Student,"psychosocial",99,1,default)).Timeline!;
        Assert.Equal(4004,timeline.Attempts!.Count);Assert.Equal(4004,timeline.Attempts.Select(a=>a.MessageId).Distinct().Count());
        Assert.Equal(400,timeline.Buckets.Count);Assert.Equal(4004,timeline.Buckets.Sum(b=>b.Count));Assert.Equal(4004,timeline.Buckets.Sum(b=>b.AttemptTimes!.Count));
        Assert.Equal(at,timeline.FirstAttemptAt);Assert.Equal(at.AddSeconds(1000),timeline.LastAttemptAt);
        foreach(var stage in WholePackageStages)Assert.Equal(Enumerable.Range(1,1001),timeline.Attempts.Where(a=>a.Stage==stage).Select(a=>a.Number));
        Assert.All(timeline.Attempts,a=>{Assert.Equal("failed",a.Status);Assert.Null(a.Coverage);});Assert.Empty(f.Provider.Requests);
    }
}
