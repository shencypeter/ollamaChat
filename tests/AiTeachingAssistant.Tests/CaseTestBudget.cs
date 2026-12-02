using System.Text.Json;
using AiTeachingAssistant.Options;

namespace AiTeachingAssistant.Tests;

// Workflow and authorization fixtures use deployed capacities. Tests of capacity
// boundaries continue to supply their own explicit smaller options.
internal static class CaseTestBudget
{
    private static JsonDocument Profile(string name) => JsonDocument.Parse(File.ReadAllText(
        Path.Combine(AppContext.BaseDirectory, "Configuration", "Ollama", name + ".json")));

    internal static OllamaOptions Deployed(OllamaOptions options)
    {
        using var document = Profile(options.Profile);
        var context = document.RootElement.GetProperty("Ollama").GetProperty("AssessmentSampling").GetProperty("NumCtx").GetInt32();
        options.AssessmentSampling = options.AssessmentSampling with { NumCtx = context };
        return options;
    }

    internal static CaseChatOptions Deployed(CaseChatOptions options)
    {
        using var document = Profile("llama3");
        options.MaxContextBytes = document.RootElement.GetProperty("CaseChat").GetProperty("MaxContextBytes").GetInt32();
        return options;
    }
}
