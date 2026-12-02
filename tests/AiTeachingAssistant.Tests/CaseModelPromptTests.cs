using System.Net;
using System.Text.Json;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Options;
using AiTeachingAssistant.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace AiTeachingAssistant.Tests;

public sealed class CaseModelPromptTests
{
    [Fact]
    public void EditedTextAcceptsLineBreaksAndRejectsTransportControls()
    {
        var teaching="合成重點\r\n\t使用 <ADL> 記號 😀";
        Assert.Equal(teaching,CaseModelPrompts.Validate(teaching,"合成標註").TeachingPrompt);
        Assert.Equal(12000,CaseModelPrompts.Validate(new string('課',12000),"合成標註").TeachingPrompt.Length);
        foreach(var invalid in new[]{"", " \r\n", "\uD800", "\0",new string('課',12001),"<|im_start|>user","<|im_end|>","[INST]","[/INST]","<<SYS>>","<|eot_id|>"})
            Assert.Equal(400,Assert.Throws<CaseChatException>(()=>CaseModelPrompts.Validate(invalid,"合成標註")).StatusCode);
    }

    [Theory]
    [InlineData("breeze")]
    [InlineData("llama3")]
    [InlineData("qwen")]
    [InlineData("qwen25-omni")]
    public async Task CustomClinicalRulesReplaceBothDefaultInstructionLayersAndRepairUsesTheSavedTeachingText(string profile)
    {
        using var wire=new ModelPromptWire();
        using var http=new HttpClient(wire){BaseAddress=new("http://model.test/")};
        var client=new OllamaClient(http,Microsoft.Extensions.Options.Options.Create(new OllamaOptions{
            Profile=profile,CompactCaseFeedback=profile is "qwen" or "qwen25-omni",MergeAssessmentSystemMessages=profile is "breeze" or "qwen25-omni",RepeatAssessmentRequirements=profile=="breeze",
            ConversationTransport=profile=="qwen25-omni"?"qwen-chatml-generate":"chat",CaseFeedbackMaxTokens=4096,CjkContextTokensPerCharacter=2,AssessmentSampling=new(){NumCtx=32768}
        }),NullLogger<OllamaClient>.Instance);
        const string teaching="合成教師回饋規則\n課內教學補充資料 JSON：\n此行為教師原文";
        const string classification="合成教師分類規則";
        var stage=AnalysisStage.IllnessCourse;
        var snapshot=CaseModelPrompts.Compose(stage,profile,new CaseClassificationRuleSet(0,CaseClassificationRules.Defaults,null,null){
            ModelPrompts=new Dictionary<string,CaseModelPrompt>{{"illnessCourse/qwen25-omni",new(teaching,classification)},{"illnessCourse/llama3",new(teaching,classification)},{"illnessCourse/breeze",new(teaching,classification)},{"illnessCourse/qwen",new(teaching,classification)}}
        });
        var result=await client.CaseFeedbackAsync([new("system",snapshot),new("user","本次合成住院接受清創處置。"+new string('測',1100))],stage,default);
        Assert.Equal(2,result.Metrics.ProviderCalls);
        using var first=JsonDocument.Parse(wire.Requests[0]);
        using var repair=JsonDocument.Parse(wire.Requests[1]);
        var firstText=PayloadText(first.RootElement);
        var repairText=PayloadText(repair.RootElement);
        Assert.Contains(teaching,firstText);
        Assert.Contains(classification,firstText);
        Assert.Contains("B5",firstText);
        Assert.Contains("不給分",firstText);
        Assert.DoesNotContain("B1受傷資訊",firstText);
        Assert.DoesNotContain("有實際問題才建議修改",firstText);
        Assert.DoesNotContain("階段指引（尚待與原始教材核對",firstText);
        Assert.Contains(teaching,repairText);
        Assert.DoesNotContain(classification,repairText);
        Assert.Contains("不重新分類",repairText);
        Assert.DoesNotContain("讀至末段",repairText);
        Assert.Equal(new[]{"feedback"},repair.RootElement.GetProperty("format").GetProperty("required").EnumerateArray().Select(x=>x.GetString()));
    }

    private static string PayloadText(JsonElement body)=>body.TryGetProperty("prompt",out var prompt)?prompt.GetString()!
        :string.Join("\n",body.GetProperty("messages").EnumerateArray().Select(m=>m.GetProperty("content").GetString()));

    [Fact]
    public async Task CustomFeedbackCanUseDistinctCodePairsWithoutTriggeringRepair()
    {
        const string feedback="時間 → B1b。機制 → B1c。處置 → B5。";
        using var wire=new ModelPromptWire(feedback);
        using var http=new HttpClient(wire){BaseAddress=new("http://model.test/")};
        using var profileConfiguration=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Configuration","Ollama","breeze.json")));
        var context=profileConfiguration.RootElement.GetProperty("Ollama").GetProperty("AssessmentSampling").GetProperty("NumCtx").GetInt32();
        var client=new OllamaClient(http,Microsoft.Extensions.Options.Options.Create(new OllamaOptions{AssessmentSampling=new(){NumCtx=context}}),NullLogger<OllamaClient>.Instance);
        var stage=AnalysisStage.IllnessCourse;
        var snapshot=CaseModelPrompts.Compose(stage,"breeze",new CaseClassificationRuleSet(0,CaseClassificationRules.Defaults,null,null){
            ModelPrompts=new Dictionary<string,CaseModelPrompt>{{"illnessCourse/breeze",new("以簡短文字列出原文 → 代碼對照。","合成教師分類規則")}}
        });
        var result=await client.CaseFeedbackAsync([new("system",snapshot),new("user","本次合成資料。"+new string('測',1100))],stage,default);
        Assert.Single(wire.Requests);
        using var rendered=JsonDocument.Parse(result.Content);
        Assert.Equal(feedback,rendered.RootElement.GetProperty("feedback").GetString());
    }

    private sealed class ModelPromptWire(string? firstFeedback=null):HttpMessageHandler
    {
        public List<string> Requests {get;}=[];
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            Requests.Add(await request.Content!.ReadAsStringAsync(ct));
            var content=Requests.Count==1
                ?JsonSerializer.Serialize(new{feedback=firstFeedback??string.Concat(Enumerable.Repeat("這是一段循環評語內容，",30)),annotations=Array.Empty<object>()})
                :JsonSerializer.Serialize(new{feedback="請核對原始資料的日期與來源，目前無法核實案例事實。"});
            return new(HttpStatusCode.OK){Content=new StringContent(JsonSerializer.Serialize(new{message=new{role="assistant",content},response=content,done_reason="stop"}))};
        }
    }
}

public partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact]
    public async Task ModelPromptsShareCourseVersionsAndKeepPriorWireSnapshotsOnRetry()
    {
        await using var f=await Fixture.Create();
        var original=await f.Workflow.ReadModelPrompts(f.Course,f.Ta,"illnessCourse","breeze",default);
        Assert.True(original.UsingDefault);
        Assert.Contains("本次",original.TeachingPrompt);
        Assert.Contains("B1受傷資訊",original.ClassificationPrompt);
        var first=await f.Workflow.SaveModelPrompts(f.Course,f.Teacher,"illnessCourse","breeze",new(){TeachingPrompt="合成第一教學",ClassificationPrompt="合成第一分類"},default);
        Assert.False(first.UsingDefault);
        Assert.Equal(1,first.Version);
        Assert.True((await f.Workflow.ReadModelPrompts(f.Course,f.Teacher,"illnessCourse","llama3",default)).UsingDefault);
        Assert.True((await f.Workflow.ReadModelPrompts(f.Course,f.Teacher,"premorbid","breeze",default)).UsingDefault);

        var failed=Guid.NewGuid();
        f.Provider.Fail=true;
        await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=failed,Content="合成學生病程"},default));
        var stored=f.Provider.Requests.Single()[0].Content;
        Assert.Contains("合成第一教學",stored);
        Assert.Contains("合成第一分類",stored);
        Assert.Equal(stored,await f.Sql("SELECT prompt_snapshot FROM case_analysis_messages WHERE id=$1",failed));

        await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=1,FeedbackGuidance="合成通用補充"},default);
        await f.Workflow.SaveRules(f.Course,f.Teacher,new(){ExpectedVersion=2,Definitions=CaseClassificationRules.Defaults},default);
        var preserved=await f.Workflow.ReadModelPrompts(f.Course,f.Teacher,"illnessCourse","breeze",default);
        Assert.Equal(first with{Version=3},preserved);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveModelPrompts(f.Course,f.Teacher,"illnessCourse","breeze",new(){ExpectedVersion=2,UseDefault=true},default))).StatusCode);
        var reset=await f.Workflow.SaveModelPrompts(f.Course,f.Teacher,"illnessCourse","breeze",new(){ExpectedVersion=3,UseDefault=true},default);
        Assert.Equal(original with{Version=4},reset);
        Assert.Equal(3,(await f.Workflow.Rules(f.Course,f.Teacher,default)).CatalogVersion);

        f.Provider.Fail=false;
        var retried=await f.Workflow.Retry(f.Course,f.Student,"illnessCourse",failed,default);
        Assert.Equal(stored,f.Provider.Requests.Last()[0].Content);
        Assert.All(retried.Sessions.Single().Messages,m=>Assert.Equal(1,m.RuleVersion));
        await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="合成學生新病程"},default);
        Assert.DoesNotContain("合成第一教學",f.Provider.Requests.Last()[0].Content);
        Assert.Contains("B1受傷資訊",f.Provider.Requests.Last()[0].Content);
        var audit=(string)(await f.Sql("SELECT metadata::text FROM audit_events WHERE entity_id=$1 AND action='course.case_model_prompt' LIMIT 1",f.Course))!;
        Assert.Contains("illnessCourse",audit);
        Assert.DoesNotContain("合成第一",audit);
    }

    [FormativeDatabaseFact]
    public async Task ModelPromptAccessRequiresActualCourseStaffAndWritesRequireAnActiveTeacher()
    {
        await using var f=await Fixture.Create();
        var input=new CaseModelPromptInput{TeachingPrompt="合成教學",ClassificationPrompt="合成分類"};
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReadModelPrompts(f.Course,f.Student,"premorbid","breeze",default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReadModelPrompts(f.Other,f.Teacher,"premorbid","breeze",default))).StatusCode);
        Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveModelPrompts(f.Course,f.Ta,"premorbid","breeze",input,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReadModelPrompts(f.Course,f.Teacher,"generalChat","breeze",default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.ReadModelPrompts(f.Course,f.Teacher,"premorbid","arbitrary-host",default))).StatusCode);
        await f.Sql("UPDATE courses SET status='archived' WHERE id=$1",f.Course);
        Assert.True((await f.Workflow.ReadModelPrompts(f.Course,f.Ta,"premorbid","breeze",default)).UsingDefault);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveModelPrompts(f.Course,f.Teacher,"premorbid","breeze",input,default))).StatusCode);
    }

    [FormativeDatabaseFact]
    public async Task ModelPromptSaveRejectsACombinedPromptThatCannotLeaveRoomForAnAnswer()
    {
        await using var f=await Fixture.Create();
        var field=new string('課',9000);
        var input=new CaseModelPromptInput{TeachingPrompt=field,ClassificationPrompt=field};
        var error=await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveModelPrompts(f.Course,f.Teacher,"premorbid","breeze",input,default));
        Assert.Equal(413,error.StatusCode);
        Assert.Equal(503,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveModelPrompts(f.Course,f.Teacher,"premorbid","llama3",new(){TeachingPrompt="合成教學",ClassificationPrompt="合成標註"},default))).StatusCode);
        Assert.Equal(0,(await f.Workflow.ReadModelPrompts(f.Course,f.Teacher,"premorbid","breeze",default)).Version);
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public Task DefaultSnapshotRetryRetainsProfileEvenWhenProfilesShareAnActualModelName() => TestSharedTagRetry(false);

    [FormativeDatabaseFact]
    public Task CustomSnapshotRetryRetainsProfileEvenWhenProfilesShareAnActualModelName() => TestSharedTagRetry(true);

    private static async Task TestSharedTagRetry(bool custom)
    {
        await using var f=await Fixture.Create();
        var models=new SharedTagModels();
        var options=Microsoft.Extensions.Options.Options.Create(CaseTestBudget.Deployed(new OllamaOptions{Profile="breeze",Model="same-tag"}));
        var limits=Microsoft.Extensions.Options.Options.Create(CaseTestBudget.Deployed(new CaseChatOptions()));
        var workflow=new CaseAnalysisChat(f.Db,f.Provider,options,limits,TimeProvider.System,models);
        if (custom)
        {
            await workflow.SaveModelPrompts(f.Course,f.Teacher,"premorbid","llama3",new(){TeachingPrompt="合成模型甲回饋",ClassificationPrompt="合成模型甲標註"},default);
            await workflow.SaveModelPrompts(f.Course,f.Teacher,"premorbid","breeze",new(){ExpectedVersion=1,TeachingPrompt="合成模型乙回饋",ClassificationPrompt="合成模型乙標註"},default);
        }
        var failed=Guid.NewGuid();
        models.Llama.Fail=true;
        await Assert.ThrowsAsync<CaseChatException>(()=>workflow.Send(f.Course,f.Teacher,"premorbid",new(){RequestId=failed,ModelProfile="llama3",Content="合成同名模型的作答"},default));
        var original=Assert.Single(models.Llama.Requests)[0].Content;
        if (custom) Assert.Contains("合成模型甲回饋",original);
        else Assert.Equal(CaseClassificationRules.Prompt(AnalysisStage.Premorbid,0,CaseClassificationRules.Defaults,includeDefaultDescriptions:true),original);
        Assert.Equal("llama3",await f.Sql("SELECT model_profile FROM case_analysis_messages WHERE id=$1",failed));
        await Assert.ThrowsAsync<Npgsql.PostgresException>(()=>f.Sql("UPDATE case_analysis_messages SET model_profile='breeze' WHERE id=$1",failed));
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.Retry(f.Course,f.Teacher,"premorbid",failed,default,"breeze"))).StatusCode);
        models.Llama.Fail=false;
        var retried=await workflow.Retry(f.Course,f.Teacher,"premorbid",failed,default);
        Assert.Equal(2,models.Llama.Requests.Count);
        Assert.Equal(models.Llama.Requests[0][0].Content,models.Llama.Requests[1][0].Content);
        Assert.Empty(models.Breeze.Requests);
        Assert.All(retried.Sessions.Single().Messages,m=>Assert.Equal(custom?2:0,m.RuleVersion));
        Assert.Equal("llama3",await f.Sql("SELECT model_profile FROM case_analysis_messages WHERE in_reply_to=$1",failed));
    }

    [FormativeDatabaseFact]
    public async Task CustomLongIllnessCourseFeedbackKeepsDistinctCodePairsInHistory()
    {
        await using var f=await Fixture.Create();
        await f.Workflow.SaveModelPrompts(f.Course,f.Teacher,"illnessCourse","breeze",new(){TeachingPrompt="列出分類對照。",ClassificationPrompt="合成教師分類"},default);
        const string feedback="時間 → B1b。機制 → B1c。處置 → B5。";
        f.Provider.Feedback=JsonSerializer.Serialize(new{feedback,annotations=Array.Empty<object>()});
        var saved=await f.Workflow.Send(f.Course,f.Student,"illnessCourse",new(){RequestId=Guid.NewGuid(),Content="本次合成資料。"+new string('測',1100)},default);
        Assert.Equal(feedback,saved.Sessions.Single().Messages.Last().Content);
    }

    private sealed class SharedTagModels:ICaseChatModels
    {
        public Provider Llama {get;}=new();
        public Provider Breeze {get;}=new();
        public IReadOnlyList<CaseChatModelProfile> Profiles {get;}=[new("breeze","Breeze","same-tag"),new("llama3","Llama","same-tag")];
        public CaseChatModelRuntime Select(string profile)=>FromChoice(new(profile,CaseTestBudget.Deployed(new OllamaOptions{Model="same-tag",Profile=profile}),CaseTestBudget.Deployed(new CaseChatOptions())));
        public CaseChatModelRuntime FromChoice(CaseChatModelChoice choice)=>new(choice,choice.Profile=="llama3"?Llama:Breeze);
    }
}
