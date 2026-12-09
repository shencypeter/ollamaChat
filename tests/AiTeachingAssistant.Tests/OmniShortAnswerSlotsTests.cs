using System.Net;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Options;
using AiTeachingAssistant.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace AiTeachingAssistant.Tests;

public sealed class OmniShortAnswerSlotsTests
{
    private const string Feedback = "合成回饋，分類仍需人工判斷。";
    private static readonly string ShortAnswer = string.Join("。", Enumerable.Range(1, 15).Select(i => $"合成片段{i:D2}")) + "。";

    public static IEnumerable<object[]> ProfilesAndStages =>
        from profile in OllamaOptions.ProfileNames
        from stage in new[] { AnalysisStage.Premorbid, AnalysisStage.IllnessCourse, AnalysisStage.FunctionalAssessment, AnalysisStage.Psychosocial }
        select new object[] { profile, stage };

    [Theory]
    [MemberData(nameof(ProfilesAndStages))]
    public async Task OnlyOmniUsesFixedSlotsForShortAnswersAcrossAllFourStages(string profile, AnalysisStage stage)
    {
        using var wire = new Wire();
        var settings = Profile(profile);
        var result = await Client(wire, settings).CaseFeedbackAsync(
            [new("system", CaseChatPrompts.Get(stage)), new("user", ShortAnswer)], stage, default);

        var request = Assert.Single(wire.Requests);
        Assert.Equal(profile == "qwen25-omni" ? "/api/generate" : "/api/chat", Assert.Single(wire.Paths));
        Assert.Equal(settings.Model, request.GetProperty("model").GetString());
        Assert.Equal(profile == "qwen25-omni" ? 8192 : 4096, request.GetProperty("options").GetProperty("num_predict").GetInt32());
        Assert.Equal(32768, request.GetProperty("options").GetProperty("num_ctx").GetInt32());
        using var user = JsonDocument.Parse(UserContent(request));
        Assert.Equal(ShortAnswer, user.RootElement.GetProperty("answerText").GetString());
        Assert.Equal(AnalysisStageCatalog.PhaseCode(stage), user.RootElement.GetProperty("currentPhase").GetString());
        var schema = request.GetProperty("format").GetProperty("properties").GetProperty("annotations");
        Assert.Equal(profile == "qwen25-omni" ? "object" : "array", schema.GetProperty("type").GetString());
        if (profile == "qwen25-omni")
        {
            Assert.Equal(15, user.RootElement.GetProperty("annotationSlots").EnumerateObject().Count());
            Assert.Equal("合成片段01", user.RootElement.GetProperty("annotationSlots").GetProperty("s000").GetProperty("text").GetString());
            Assert.Equal("合成片段15", user.RootElement.GetProperty("annotationSlots").GetProperty("s014").GetProperty("text").GetString());
            Assert.Equal(15, schema.GetProperty("required").GetArrayLength());
            Assert.False(schema.GetProperty("additionalProperties").GetBoolean());
            foreach (var slot in schema.GetProperty("properties").EnumerateObject())
            {
                var properties = slot.Value.GetProperty("properties");
                Assert.False(properties.TryGetProperty("text", out _));
                Assert.False(properties.TryGetProperty("occurrence", out _));
                Assert.Equal(0, properties.GetProperty("codes").GetProperty("minItems").GetInt32());
                Assert.False(slot.Value.GetProperty("additionalProperties").GetBoolean());
            }
        }
        else
        {
            Assert.Equal(JsonValueKind.Null, user.RootElement.GetProperty("annotationSlots").ValueKind);
            Assert.Equal(128, schema.GetProperty("maxItems").GetInt32());
        }
        Assert.Empty(CaseAnnotationContract.Parse(result.Content, ShortAnswer).Annotations);
    }

    [Theory]
    [InlineData("llama3")]
    [InlineData("breeze")]
    [InlineData("qwen")]
    [InlineData("qwen25-omni")]
    public async Task RawKeepsItsOriginalMessagesAndOutputBudgetWithoutAnnotationSlots(string profile)
    {
        using var wire = new Wire();
        var settings = Profile(profile);
        await Client(wire, settings).ConversationAsync(
            [new("system", "合成語言規則"), new("user", "合成前一輪"), new("assistant", "合成前一則回覆"), new("user", "合成最新訊息")], default);
        var request = Assert.Single(wire.Requests);
        Assert.False(request.TryGetProperty("format", out _));
        Assert.DoesNotContain("annotationSlots", request.GetRawText());
        Assert.Equal(profile == "qwen25-omni" ? 512 : 4096, request.GetProperty("options").GetProperty("num_predict").GetInt32());
        if (profile == "qwen25-omni")
        {
            var prompt = request.GetProperty("prompt").GetString()!;
            Assert.Contains("<|im_start|>system\n合成語言規則<|im_end|>", prompt);
            Assert.Contains("<|im_start|>user\n合成前一輪<|im_end|>", prompt);
            Assert.Contains("<|im_start|>assistant\n合成前一則回覆<|im_end|>", prompt);
            Assert.Contains("<|im_start|>user\n合成最新訊息<|im_end|>", prompt);
        }
        else
        {
            var messages = request.GetProperty("messages");
            Assert.Equal(4, messages.GetArrayLength());
            Assert.Equal("合成語言規則", messages[0].GetProperty("content").GetString());
            Assert.Equal("合成前一輪", messages[1].GetProperty("content").GetString());
            Assert.Equal("合成前一則回覆", messages[2].GetProperty("content").GetString());
            Assert.Equal("合成最新訊息", messages[3].GetProperty("content").GetString());
        }
    }

    [Fact]
    public async Task UnconfiguredOptionsKeepTheOriginalShortAnswerContract()
    {
        using var wire = new Wire();
        await Client(wire, new OllamaOptions { CompactCaseFeedback = true }).CaseFeedbackAsync(
            [new("system", "合成規則"), new("user", "合成單句")], AnalysisStage.Premorbid, default);
        var schema = Assert.Single(wire.Requests).GetProperty("format").GetProperty("properties").GetProperty("annotations");
        Assert.Equal("array", schema.GetProperty("type").GetString());
    }

    [Fact]
    public async Task OmniSingleClauseCanRemainUnclassifiedWithoutInventedCodes()
    {
        using var wire = new Wire();
        var result = await Client(wire, Profile("qwen25-omni")).CaseFeedbackAsync(
            [new("system", "合成規則"), new("user", "合成未分類片段")], AnalysisStage.Psychosocial, default);
        var annotations = Assert.Single(wire.Requests).GetProperty("format").GetProperty("properties").GetProperty("annotations");
        Assert.Equal("object", annotations.GetProperty("type").GetString());
        Assert.Single(annotations.GetProperty("required").EnumerateArray());
        Assert.Empty(CaseAnnotationContract.Parse(result.Content, "合成未分類片段").Annotations);
    }

    [Fact]
    public async Task OmniNormalizesRepeatedUnicodeClausesToTheirOwnOriginalPositions()
    {
        const string source = "  合成🙂甲。\r\n未分類，合成🙂甲。";
        using var wire = new Wire(_ => """{"feedback":"合成回饋","annotations":{"s000":{"codes":["A1f"],"explanation":"合成參考","status":"unverified"},"s001":{"codes":[],"explanation":"","status":"unverified"},"s002":{"codes":["D3"],"explanation":"合成參考","status":"unverified"}}}""");
        var result = await Client(wire, Profile("qwen25-omni")).CaseFeedbackAsync(
            [new("system", "合成規則"), new("user", source)], AnalysisStage.Psychosocial, default);
        var annotations = CaseAnnotationContract.Parse(result.Content, source).Annotations;
        Assert.Equal(2, annotations.Count);
        Assert.Equal((2, 7, "合成🙂甲"), (annotations[0].Start, annotations[0].End, annotations[0].Text));
        Assert.Equal((14, 19, "合成🙂甲"), (annotations[1].Start, annotations[1].End, annotations[1].Text));
        Assert.Equal(new[] { "A1f" }, annotations[0].Codes);
        Assert.Equal(new[] { "D3" }, annotations[1].Codes);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("duplicate")]
    [InlineData("unknown")]
    public async Task OmniRejectsIncompleteOrRepeatedShortAnswerSlotsWithoutAnotherModelCall(string fault)
    {
        var values = Enumerable.Range(0, 3).ToDictionary(i => $"s{i:D3}", _ => new { codes = Array.Empty<string>(), explanation = "", status = "unverified" });
        if (fault == "missing") values.Remove("s002");
        if (fault == "unknown") { values.Remove("s002"); values.Add("s999", values["s000"]); }
        var content = JsonSerializer.Serialize(new { feedback = Feedback, annotations = values });
        if (fault == "duplicate") content = content.Replace("\"s002\":", "\"s000\":", StringComparison.Ordinal);
        using var wire = new Wire(_ => content);
        var failure = await Assert.ThrowsAsync<CaseChatException>(() => Client(wire, Profile("qwen25-omni")).CaseFeedbackAsync(
            [new("system", "合成規則"), new("user", "合成甲。合成乙。合成丙。")], AnalysisStage.Psychosocial, default));
        Assert.Equal("annotation_slots", failure.Diagnostic!.Code);
        Assert.Equal(Profile("qwen25-omni").Model, failure.Diagnostic.ModelName);
        Assert.NotNull(failure.Diagnostic.PerformanceMetrics);
        Assert.Equal(10, failure.Diagnostic.PerformanceMetrics!.PromptTokens);
        Assert.Equal(5, failure.Diagnostic.PerformanceMetrics.ResponseTokens);
        Assert.Single(wire.Requests);
        Assert.DoesNotContain("合成甲", failure.ToString());
    }

    [Theory]
    [InlineData(13311, false)]
    [InlineData(13312, true)]
    public async Task OmniPromptSavePreflightMatchesTheSingleClauseRequestAtItsCapacityBoundary(int context, bool fits)
    {
        var settings = Profile("qwen25-omni");
        settings.AssessmentSampling = settings.AssessmentSampling with { NumCtx = context };
        var rules = new CaseClassificationRuleSet(0, [], null, null)
        {
            ModelPrompts = new Dictionary<string, CaseModelPrompt> { ["psychosocial/qwen25-omni"] = new(new string('x', 2200), "合成分類規則") }
        };
        var prompt = CaseModelPrompts.Compose(AnalysisStage.Psychosocial, "qwen25-omni", rules);
        using var wire = new Wire();
        var validate = typeof(OllamaClient).GetMethod("ValidateCasePromptBudget", BindingFlags.NonPublic | BindingFlags.Static)!
            .CreateDelegate<Action<string, AnalysisStage, CaseChatOptions, OllamaOptions>>();
        if (fits)
        {
            validate(prompt, AnalysisStage.Psychosocial, new() { MaxContextBytes = 48000 }, settings);
            await Client(wire, settings).CaseFeedbackAsync([new("system", prompt), new("user", "例")], AnalysisStage.Psychosocial, default);
            Assert.Single(wire.Requests);
        }
        else
        {
            var failure = await Assert.ThrowsAsync<CaseChatException>(() => Client(wire, settings).CaseFeedbackAsync(
                [new("system", prompt), new("user", "例")], AnalysisStage.Psychosocial, default));
            Assert.Equal(413, failure.StatusCode);
            Assert.Empty(wire.Requests);
            Assert.Equal(413, Assert.Throws<CaseChatException>(() => validate(prompt, AnalysisStage.Psychosocial, new() { MaxContextBytes = 48000 }, settings)).StatusCode);
        }
    }

    public static IEnumerable<object[]> FallbackAnswers => new[] { "", " \r\n ", new string('測', 161), string.Join("。", Enumerable.Range(0, 129).Select(i => $"片段{i}")) }.Select(answer => new object[] { answer });

    [Theory]
    [MemberData(nameof(FallbackAnswers))]
    public async Task OmniPreservesFreeExcerptFallbackForEmptyOrUnsafeClauseSplits(string answer)
    {
        using var wire = new Wire();
        await Client(wire, Profile("qwen25-omni")).CaseFeedbackAsync(
            [new("system", "合成規則"), new("user", answer)], AnalysisStage.Psychosocial, default);
        var request = Assert.Single(wire.Requests);
        Assert.Equal("array", request.GetProperty("format").GetProperty("properties").GetProperty("annotations").GetProperty("type").GetString());
        using var user = JsonDocument.Parse(UserContent(request));
        Assert.Equal(JsonValueKind.Null, user.RootElement.GetProperty("annotationSlots").ValueKind);
        Assert.Equal(answer, user.RootElement.GetProperty("answerText").GetString());
    }

    private static OllamaOptions Profile(string profile) => new ConfigurationBuilder()
        .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "Configuration", "Ollama", profile + ".json"))
        .Build().GetSection("Ollama").Get<OllamaOptions>()!;

    private static OllamaClient Client(Wire wire, OllamaOptions options) => new(
        new HttpClient(wire) { BaseAddress = new Uri("http://model.test/") },
        Microsoft.Extensions.Options.Options.Create(options), NullLogger<OllamaClient>.Instance);

    private static string UserContent(JsonElement request) => request.TryGetProperty("messages", out var messages)
        ? messages.EnumerateArray().Last(m => m.GetProperty("role").GetString() == "user").GetProperty("content").GetString()!
        : Regex.Match(request.GetProperty("prompt").GetString()!, @"<\|im_start\|>user\n(.*?)<\|im_end\|>", RegexOptions.Singleline).Groups[1].Value;

    private sealed class Wire(Func<JsonElement, string>? response = null) : HttpMessageHandler
    {
        public List<JsonElement> Requests { get; } = [];
        public List<string> Paths { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            using var document = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            var body = document.RootElement.Clone();
            Requests.Add(body);
            Paths.Add(request.RequestUri!.AbsolutePath);
            string content;
            if (response is not null) content = response(body);
            else if (!body.TryGetProperty("format", out var format)) content = "合成 Raw 回覆";
            else
            {
                var annotations = format.GetProperty("properties").GetProperty("annotations");
                object result = annotations.GetProperty("type").GetString() == "object"
                    ? annotations.GetProperty("properties").EnumerateObject().ToDictionary(item => item.Name, _ => new { codes = Array.Empty<string>(), explanation = "", status = "unverified" })
                    : Array.Empty<object>();
                content = JsonSerializer.Serialize(new { feedback = Feedback, annotations = result });
            }
            var envelope = JsonSerializer.Serialize(new { message = new { role = "assistant", content }, response = content, done_reason = "stop", prompt_eval_count = 10, eval_count = 5, eval_duration = 1000000000 });
            return new(HttpStatusCode.OK) { Content = new StringContent(envelope) };
        }
    }
}
