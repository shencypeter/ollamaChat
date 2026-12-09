using System.Security.Claims;
using System.Text.Json;
using AiTeachingAssistant.Controllers;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Options;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiTeachingAssistant.Tests;

public partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact] public async Task TeachingFieldsShareCourseVersionPreserveCatalogAndSurviveOldSavePayloads()
    {
        await using var f=await Fixture.Create();var original=await f.Workflow.Rules(f.Course,f.Teacher,default);
        Assert.Equal(4,original.TeachingGuidance.Count);Assert.All(original.TeachingGuidance.Values,v=>Assert.Equal(new CaseTeachingGuidance("",""),v));
        var first=await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){FeedbackGuidance="合成回饋補充"},default);
        Assert.Equal(1,first.Version);Assert.Equal(0,first.CatalogVersion);Assert.Equal(f.Teacher,first.UpdatedBy);Assert.NotNull(first.UpdatedAt);
        Assert.Equal(JsonSerializer.Serialize(original.Definitions),JsonSerializer.Serialize(first.Definitions));
        var second=await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"illnessCourse",new(){ExpectedVersion=1,ClassificationGuidance="合成標註補充"},default);
        Assert.Equal("合成回饋補充",second.TeachingGuidance["premorbid"].FeedbackGuidance);Assert.Equal("",second.TeachingGuidance["illnessCourse"].FeedbackGuidance);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveRules(f.Course,f.Teacher,new(){ExpectedVersion=1,Definitions=original.Definitions},default))).StatusCode);
        var third=await f.Workflow.SaveRules(f.Course,f.Teacher,new(){ExpectedVersion=2,Definitions=original.Definitions},default);
        Assert.Equal(JsonSerializer.Serialize(second.TeachingGuidance),JsonSerializer.Serialize(third.TeachingGuidance));Assert.Equal(3,third.CatalogVersion);
        var cleared=await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=3},default);
        Assert.Equal(new CaseTeachingGuidance("",""),cleared.TeachingGuidance["premorbid"]);Assert.Equal("合成標註補充",cleared.TeachingGuidance["illnessCourse"].ClassificationGuidance);Assert.Equal(3,cleared.CatalogVersion);
        Assert.Equal(0L,await f.Sql("SELECT count(*) FROM case_classification_rule_versions WHERE course_id=$1",f.Other));
        var audit=(string)(await f.Sql("SELECT metadata::text FROM audit_events WHERE entity_id=$1 AND action='course.case_teaching_guidance' LIMIT 1",f.Course))!;
        Assert.DoesNotContain("合成",audit);Assert.DoesNotContain("feedbackGuidance",audit);
        await Assert.ThrowsAsync<Npgsql.PostgresException>(()=>f.Sql("UPDATE case_classification_rule_versions SET teaching_guidance='{}' WHERE course_id=$1",f.Course));
    }
    [FormativeDatabaseFact] public async Task LegacySavedDefaultCatalogKeepsExactPromptWhenTeachingVersionsAdvanceOrClear()
    {
        await using var f=await Fixture.Create();
        // Model a pre-046 row: NULL catalog_version must retain the old versioned
        // default catalog, rather than reinterpret it as an unconfigured course.
        await f.Sql("INSERT INTO case_classification_rule_versions(course_id,version,definitions,updated_at,updated_by) VALUES($1,5,$2::jsonb,now(),$3)",f.Course,JsonSerializer.Serialize(CaseClassificationRules.Defaults,new JsonSerializerOptions(JsonSerializerDefaults.Web)),f.Teacher);
        var legacy=await f.Workflow.Rules(f.Course,f.Teacher,default);Assert.Equal(5,legacy.CatalogVersion);
        await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="合成舊分類預設作答"},default);
        var original=f.Provider.Requests.Last()[0].Content;Assert.Equal(CaseClassificationRules.Prompt(AnalysisStage.IllnessCourse,5,legacy.Definitions),original);
        Assert.NotEqual(CaseChatPrompts.Get(AnalysisStage.IllnessCourse),original);
        var teaching=await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=5,FeedbackGuidance="其他階段合成補充"},default);
        Assert.Equal(6,teaching.Version);Assert.Equal(5,teaching.CatalogVersion);
        await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="合成舊分類預設作答"},default);
        Assert.Equal(original,f.Provider.Requests.Last()[0].Content);
        var cleared=await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=6},default);Assert.Equal(5,cleared.CatalogVersion);
        await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="合成舊分類預設作答"},default);
        Assert.Equal(original,f.Provider.Requests.Last()[0].Content);
        var catalog=await f.Workflow.SaveRules(f.Course,f.Teacher,new(){ExpectedVersion=7,Definitions=legacy.Definitions},default);Assert.Equal(8,catalog.CatalogVersion);
        await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="合成舊分類預設作答"},default);
        Assert.Equal(CaseClassificationRules.Prompt(AnalysisStage.IllnessCourse,8,catalog.Definitions),f.Provider.Requests.Last()[0].Content);
        Assert.Equal(true,await f.Sql("SELECT catalog_version IS NULL FROM case_classification_rule_versions WHERE course_id=$1 AND version=5",f.Course));
    }
    [FormativeDatabaseFact] public async Task TeachingWritesRequireRealTeacherFixedPhaseActiveCourseAndSharedConcurrency()
    {
        await using var f=await Fixture.Create();
        foreach(var actor in new[]{f.Student,f.Ta})Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveTeachingGuidance(f.Course,actor,"premorbid",new(),default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveTeachingGuidance(f.Other,f.Teacher,"premorbid",new(),default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"generalChat",new(),default))).StatusCode);
        var writes=await Task.WhenAll(Enumerable.Range(0,2).Select(async i=>{
            try{return i==0?(await f.Workflow.SaveRules(f.Course,f.Teacher,new(){Definitions=CaseClassificationRules.Defaults},default)).Version:(await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(),default)).Version;}
            catch(CaseChatException e){return e.StatusCode;}
        }));Assert.Equal(new[]{1,409},writes.Order().ToArray());
        await f.Sql("UPDATE courses SET status='archived' WHERE id=$1",f.Course);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=1},default))).StatusCode);
        Assert.Equal(1,(await f.Workflow.Rules(f.Course,f.Ta,default)).Version);
    }
    [FormativeDatabaseFact] public async Task SupplementalPromptIsPhaseScopedAndRetryUsesExactOldVersionSnapshot()
    {
        await using var f=await Fixture.Create();
        await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"illnessCourse",new(){FeedbackGuidance="FIRST_FEEDBACK",ClassificationGuidance="FIRST_CLASSIFICATION"},default);
        var id=Guid.NewGuid();f.Provider.Fail=true;
        await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=id,Content="合成病程"},default));
        var first=f.Provider.Requests.Single()[0].Content;Assert.Contains("FIRST_FEEDBACK",first);Assert.Contains("FIRST_CLASSIFICATION",first);
        Assert.Equal(first,await f.Sql("SELECT prompt_snapshot FROM case_analysis_messages WHERE id=$1",id));
        await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"illnessCourse",new(){ExpectedVersion=1,FeedbackGuidance="SECOND_FEEDBACK"},default);
        f.Provider.Fail=false;var retry=await f.Workflow.Retry(f.Course,f.Student,"illnessCourse",id,default);
        Assert.Equal(first,f.Provider.Requests.Last()[0].Content);Assert.All(retry.Sessions.Single().Messages,m=>Assert.Equal(1,m.RuleVersion));
        await f.Workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=Guid.NewGuid(),Content="合成病前"},default);
        Assert.Equal(CaseClassificationRules.Prompt(AnalysisStage.Premorbid,0,CaseClassificationRules.Defaults,includeDefaultDescriptions:true),f.Provider.Requests.Last()[0].Content);
        await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="第二次合成病程"},default);
        Assert.Contains("SECOND_FEEDBACK",f.Provider.Requests.Last()[0].Content);Assert.DoesNotContain("FIRST_CLASSIFICATION",f.Provider.Requests.Last()[0].Content);
        await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"illnessCourse",new(){ExpectedVersion=2},default);
        await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="恢復原提示"},default);
        Assert.Equal(CaseClassificationRules.Prompt(AnalysisStage.IllnessCourse,0,CaseClassificationRules.Defaults,includeDefaultDescriptions:true),f.Provider.Requests.Last()[0].Content);
    }
    [FormativeDatabaseFact] public async Task EngineeringCaptureRequiresAdministratorExplicitModeAndActualCourseStaff()
    {
        await using var f=await Fixture.Create();
        foreach(var (actor,role,admin,engineering,allowed) in new[]{(f.Teacher,"teacher",false,false,false),(f.Teacher,"teacher",false,true,false),(f.Teacher,"teacher",true,false,false),(f.Teacher,"teacher",true,true,true),(f.Ta,"ta",true,true,true),(f.Ta,"ta",false,false,false),(f.Student,"student",true,true,false),(f.Student,"student",false,false,false)})
        {
            using var h=new TeachingEngineeringHarness(f,actor,role,admin,engineering);
            var config=CaseJson(await h.Controller.Configuration(f.Course,default));Assert.Equal(allowed,config.GetProperty("canInspectRequests").GetBoolean());
            Assert.Equal(role!="student",config.GetProperty("canUseTesting").GetBoolean());
            var sent=CaseJson(await h.Controller.Send(f.Course,"premorbid",new(){RequestId=Guid.NewGuid(),Content="合成工程授權作答"},default));
            Assert.Equal(allowed,sent.TryGetProperty("requestInspection",out _));Assert.Equal(allowed,h.Inspection.Current is not null);
            var created=Assert.IsAssignableFrom<ObjectResult>(await h.Controller.CreateRaw(f.Course,default));Assert.Equal(role!="student"?200:403,created.StatusCode);
            h.Transport.Status=503;
            var failed=CaseJson(await h.Controller.Send(f.Course,"psychosocial",new(){RequestId=Guid.NewGuid(),Content="合成工程失敗作答"},default));
            Assert.Equal(role!="student",failed.TryGetProperty("diagnostic",out var diagnostic));Assert.Equal(allowed,failed.TryGetProperty("requestInspection",out _));
            if(role!="student"){Assert.Equal("provider_http",diagnostic.GetProperty("code").GetString());Assert.Equal(503,diagnostic.GetProperty("upstreamStatus").GetInt32());}
            Assert.DoesNotContain("SENSITIVE",failed.ToString());Assert.Equal(allowed,h.Inspection.Current is not null);
            // A request scope is not shared with later requests in production.
        }
        foreach(var engineering in new[]{false,true}){
            using var outsider=new TeachingEngineeringHarness(f,f.Teacher,"teacher",engineering,engineering);
            Assert.Equal(404,Assert.IsAssignableFrom<ObjectResult>(await outsider.Controller.CreateRaw(f.Other,default)).StatusCode);
            var failed=CaseJson(await outsider.Controller.Send(f.Other,"premorbid",new(){RequestId=Guid.NewGuid(),Content="合成跨課失敗診斷"},default));
            Assert.False(failed.TryGetProperty("diagnostic",out _));Assert.False(failed.TryGetProperty("requestInspection",out _));Assert.Null(outsider.Inspection.Current);
        }
    }
    private sealed class TeachingEngineeringHarness:IDisposable
    {
        public InspectionTransport Transport=new();public OllamaRequestInspection Inspection;public CaseAnalysisChatController Controller;private readonly HttpClient http;private readonly RawChatSessions raw;
        public TeachingEngineeringHarness(Fixture fixture,Guid actor,string role,bool admin,bool engineering)
        {
            var context=new DefaultHttpContext{User=new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,actor.ToString()),new Claim(ClaimTypes.Role,admin?PortalRoles.Administrator:PortalRoles.Member)],"test"))};
            if(engineering)context.Request.QueryString=new("?engineering=true");
            var accessor=new HttpContextAccessor{HttpContext=context};var experience=new LearnerExperience(accessor){CourseRole=role};Inspection=new(accessor,experience);
            var options=Microsoft.Extensions.Options.Options.Create(CaseTestBudget.Deployed(new CaseChatOptions()));var model=Microsoft.Extensions.Options.Options.Create(CaseTestBudget.Deployed(new OllamaOptions{Model="mock-model"}));
            http=new(Transport){BaseAddress=new("http://model.test/")};var provider=new OllamaClient(http,model,Microsoft.Extensions.Logging.Abstractions.NullLogger<OllamaClient>.Instance,inspection:Inspection);
            raw=new(TimeProvider.System,options,model);var workflow=new CaseAnalysisChat(fixture.Db,provider,model,options,TimeProvider.System);
            Controller=new(workflow,raw,provider,model,options,experience,Inspection){ControllerContext=new(){HttpContext=context}};
        }
        public void Dispose(){raw.Dispose();http.Dispose();}
    }
}
