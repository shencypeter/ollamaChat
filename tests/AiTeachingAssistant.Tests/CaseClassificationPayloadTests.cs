using System.Net;
using System.Text.Json;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Options;
using AiTeachingAssistant.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace AiTeachingAssistant.Tests;

public sealed class CaseClassificationPayloadTests
{
    [Theory]
    [InlineData("llama3")][InlineData("breeze")][InlineData("qwen")][InlineData("qwen25-omni")]
    public async Task CourseCatalogFlowsIntoActualSchemaAndNeverLeaksAsMessageMetadata(string profile)
    {
        var definitions=CaseClassificationRules.Defaults.Select(d=>d.Code=="A1"?d with{Enabled=false}:d).Concat([new CaseClassificationRuleDefinition("C7","合成分類","C","合成描述",["提示"],true)]).ToArray();
        using var handler=new Capture();
        using var profileConfiguration=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Configuration","Ollama",profile+".json")));
        var context=profileConfiguration.RootElement.GetProperty("Ollama").GetProperty("AssessmentSampling").GetProperty("NumCtx").GetInt32();
        var options=new OllamaOptions{AssessmentSampling=new(){NumCtx=context},Profile=profile,CompactCaseFeedback=profile=="qwen25-omni",ConversationTransport=profile=="qwen25-omni"?"qwen-chatml-generate":"chat"};
        var client=new OllamaClient(new HttpClient(handler){BaseAddress=new("http://localhost:11434/")},Microsoft.Extensions.Options.Options.Create(options),NullLogger<OllamaClient>.Instance);
        var prompt=CaseClassificationRules.Prompt(AnalysisStage.FunctionalAssessment,1,definitions);
        await client.CaseFeedbackAsync([new("system",prompt),new("user","合成原文"){CaseRules=definitions}],AnalysisStage.FunctionalAssessment,default);
        using var doc=JsonDocument.Parse(handler.Body!);var root=doc.RootElement;
        var codes=root.GetProperty("format").GetProperty("properties").GetProperty("annotations").GetProperty("items").GetProperty("properties").GetProperty("codes").GetProperty("items").GetProperty("enum").EnumerateArray().Select(x=>x.GetString()).ToArray();
        Assert.Contains("C7",codes);Assert.DoesNotContain("A1",codes);Assert.DoesNotContain("A1a",codes);Assert.DoesNotContain("caseRules",handler.Body!);
        if(profile=="qwen25-omni")Assert.Contains("合成描述",root.GetProperty("prompt").GetString());
        else Assert.Contains("合成描述",root.GetProperty("messages")[0].GetProperty("content").GetString());
        await client.ConversationAsync([new("user","合成Raw")],default);
        using var raw=JsonDocument.Parse(handler.Body!);Assert.False(raw.RootElement.TryGetProperty("format",out _));
        if(profile=="qwen25-omni")Assert.DoesNotContain("<|im_start|>system",raw.RootElement.GetProperty("prompt").GetString());
        else Assert.DoesNotContain(raw.RootElement.GetProperty("messages").EnumerateArray(),m=>m.GetProperty("role").GetString()=="system");
    }

    [Theory]
    [InlineData("llama3",false,false)][InlineData("breeze",false,false)][InlineData("qwen",false,false)][InlineData("qwen25-omni",false,false)]
    [InlineData("llama3",true,false)][InlineData("breeze",true,false)][InlineData("qwen",true,false)][InlineData("qwen25-omni",true,false)]
    [InlineData("llama3",false,true)][InlineData("breeze",false,true)][InlineData("qwen",false,true)][InlineData("qwen25-omni",false,true)]
    public async Task ConfiguredDefaultTagDescriptionsReachTheWireAndKeepTheCodeContract(string profile,bool custom,bool slots)
    {
        var rules=new CaseClassificationRuleSet(0,CaseClassificationRules.Defaults,null,null);
        if(custom)rules=rules with{ModelPrompts=new Dictionary<string,CaseModelPrompt>{{"premorbid/"+profile,new("合成教師回饋規則","合成教師分類規則")}}};
        var original=slots?string.Join("。",Enumerable.Range(0,34).Select(n=>"合成片段"+n))+"。":"合成利手資料";
        using var handler=new Capture();using var configuration=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Configuration","Ollama",profile+".json")));
        var context=configuration.RootElement.GetProperty("Ollama").GetProperty("AssessmentSampling").GetProperty("NumCtx").GetInt32();
        var options=new OllamaOptions{Profile=profile,AssessmentSampling=new(){NumCtx=context},CompactCaseFeedback=profile=="qwen25-omni",ConversationTransport=profile=="qwen25-omni"?"qwen-chatml-generate":"chat"};
        var client=new OllamaClient(new HttpClient(handler){BaseAddress=new("http://localhost:11434/")},Microsoft.Extensions.Options.Options.Create(options),NullLogger<OllamaClient>.Instance);
        var prompt=CaseModelPrompts.Compose(AnalysisStage.Premorbid,profile,rules);
        await client.CaseFeedbackAsync([new("system",prompt),new("user",original){CaseRules=rules.Definitions}],AnalysisStage.Premorbid,default);
        using var payload=JsonDocument.Parse(handler.Body!);var root=payload.RootElement;
        var text=root.TryGetProperty("prompt",out var flat)?flat.GetString()!:root.GetProperty("messages")[0].GetProperty("content").GetString()!;
        Assert.Contains(CaseClassificationRules.Defaults.Single(item=>item.Code=="A1f").Description,text);
        Assert.Contains(CaseClassificationRules.Defaults.Single(item=>item.Code=="C2").Description,text);
        var annotation=root.GetProperty("format").GetProperty("properties").GetProperty("annotations");
        var item=slots?annotation.GetProperty("properties").EnumerateObject().First().Value:annotation.GetProperty("items");
        var codeSchema=item.GetProperty("properties").GetProperty("codes").GetProperty("items");
        Assert.Equal("string",codeSchema.GetProperty("type").GetString());Assert.Contains(codeSchema.GetProperty("enum").EnumerateArray(),code=>code.GetString()=="A1f");
        Assert.DoesNotContain("caseRules",handler.Body!);
        await client.ConversationAsync([new("user","合成Raw測試")],default);Assert.DoesNotContain("handedness",handler.Body!);
    }
    [Theory]
    [InlineData("llama3")][InlineData("qwen")][InlineData("breeze")][InlineData("qwen25-omni")]
    public async Task SavedStageWritingGuideUsesExistingTransportAndNeverEntersRaw(string profile)
    {
        using var handler=new Capture();
        var options=CaseTestBudget.Deployed(new OllamaOptions{Profile=profile,CompactCaseFeedback=profile=="qwen25-omni",ConversationTransport=profile=="qwen25-omni"?"qwen-chatml-generate":"chat"});
        using var http=new HttpClient(handler){BaseAddress=new("http://model.test/")};
        var client=new OllamaClient(http,Microsoft.Extensions.Options.Options.Create(options),NullLogger<OllamaClient>.Instance);
        var saved=CaseTeachingRules.Normalize(null).ToDictionary(p=>p.Key,p=>p.Value);saved["premorbid"]=new("",""){WritingGuide=CaseWritingGuidance.Default("premorbid") with{CoreQuestion="WIRE_COURSE_QUESTION"}};
        var prompt=CaseModelPrompts.Compose(AnalysisStage.Premorbid,profile,new(1,CaseClassificationRules.Defaults,null,null){TeachingGuidance=saved});
        await client.CaseFeedbackAsync([new("system",prompt),new("user","合成作答")],AnalysisStage.Premorbid,default);
        using var doc=JsonDocument.Parse(handler.Body!);var root=doc.RootElement;
        var text=root.TryGetProperty("prompt",out var flat)?flat.GetString():root.GetProperty("messages")[0].GetProperty("content").GetString();
        Assert.Contains("WIRE_COURSE_QUESTION",text);Assert.Contains("writingGuide",text);Assert.True(root.TryGetProperty("format",out _));
        await client.ConversationAsync([new("user","合成Raw")],default);Assert.DoesNotContain("WIRE_COURSE_QUESTION",handler.Body!);Assert.DoesNotContain("writingGuide",handler.Body!);
    }
    private sealed class Capture:HttpMessageHandler
    {
        public string? Body;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            Body=await request.Content!.ReadAsStringAsync(ct);
            using var requestBody=JsonDocument.Parse(Body);var properties=requestBody.RootElement.TryGetProperty("format",out var format)?format.GetProperty("properties").GetProperty("annotations"):default;
            if(properties.ValueKind==JsonValueKind.Object&&properties.GetProperty("type").GetString()=="object"){
                var annotations=properties.GetProperty("properties").EnumerateObject().ToDictionary(item=>item.Name,_=>new{codes=Array.Empty<string>(),explanation="",status="unverified"});
                var content=JsonSerializer.Serialize(new{feedback="合成評語",annotations});
                return new(HttpStatusCode.OK){Content=new StringContent(JsonSerializer.Serialize(new{message=new{role="assistant",content},response=content,done_reason="stop"}))};
            }
            return new(HttpStatusCode.OK){Content=new StringContent("""{"message":{"role":"assistant","content":"{\"feedback\":\"合成評語\",\"annotations\":[]}"},"response":"{\"feedback\":\"合成評語\",\"annotations\":[]}","done_reason":"stop"}""")};
        }
    }
}
