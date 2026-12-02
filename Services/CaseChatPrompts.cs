using System.Text.Json;
using AiTeachingAssistant.Models;

namespace AiTeachingAssistant.Services;

public static class CaseChatPrompts
{
    public const string Version = "professor-four-phase-20261120-v8";
    public static string VersionFor(AnalysisStage stage) => stage == AnalysisStage.IllnessCourse
        ? "professor-four-phase-20261120-b-v10" : Version;

    private static readonly JsonElement Defaults = Load();
    private static JsonElement Load()
    {
        using var stream = typeof(CaseChatPrompts).Assembly.GetManifestResourceStream("AiTeachingAssistant.Configuration.CaseAnalysis.system-prompts.json")
            ?? throw new InvalidOperationException("Missing case analysis prompt defaults.");
        using var document = JsonDocument.Parse(stream);
        return document.RootElement.Clone();
    }

    private static string Text(string key) => Defaults.GetProperty(key).GetString()!;
    private static string StandardFeedback(string key) => Defaults.GetProperty("standardFeedbackRequest").GetProperty(key).GetString()!;
    private static string PhaseInstructions(AnalysisStage stage) => stage switch
    {
        AnalysisStage.Premorbid or AnalysisStage.IllnessCourse or AnalysisStage.FunctionalAssessment or AnalysisStage.Psychosocial
            => Defaults.GetProperty("phaseInstructions").GetProperty(AnalysisStageCatalog.Get(stage).Key).GetString()!,
        AnalysisStage.GeneralChat => throw new ArgumentException("一般對話不使用助教階段指令。", nameof(stage)),
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, null)
    };

    internal static string StaticCatalog { get; } = string.Join("\n", CaseCodingCatalog.All.Select(d => $"{d.Code} {d.PromptLabel ?? d.Label}"));
    private const string CatalogHeading = "通用分類代碼表（只表示分類，不表示事實正確）：\n";
    private static string StageHeading(AnalysisStage stage) => "本次作答階段：" + AnalysisStageCatalog.Get(stage).Label;

    public static string FeedbackRequirements(AnalysisStage? stage, int characters = 0) =>
        (stage == AnalysisStage.IllnessCourse ? Text("illnessFeedbackRequest") :
            StandardFeedback("intro") + StandardFeedback("clinicalAlignment") + StandardFeedback("envelope")
            + StandardFeedback("clinicalCoverage") + StandardFeedback("annotationProtocol") + StandardFeedback("clinicalAnnotationQuality"))
        + CaseWritingGuidance.ReviewRequirements(stage);

    // Studio uses the original methodology with its own payload and schema.
    public static string TeachingInstructions(AnalysisStage stage)
    {
        var phase = PhaseInstructions(stage);
        return string.Join("\n", StageHeading(stage), Text("roleAndFixedStages"), Text("caseEvidence"), Text("teaching"),
            Text("classification"), Text("systemSafety")) + "\n\n" + CatalogHeading + StaticCatalog + "\n\n" + phase;
    }

    public static string Get(AnalysisStage stage) => TeachingInstructions(stage) + "\n\n"
        + string.Join("\n", Text("annotationEnvelope"), Text("annotationEvidence"), Text("annotationClassification"), Text("annotationCodes"), Text("annotationStatus"))
        + (stage == AnalysisStage.IllnessCourse ? "\n\n" + Text("illnessClassificationExamples") + "\n" + Text("illnessTeaching") : "");

    internal static CaseModelPrompt EditableDefaults(AnalysisStage stage)
    {
        var teaching = Text("teaching") + "\n\n";
        var classification = string.Join("\n\n", Text("classification"), PhaseInstructions(stage), Text("annotationClassification"), Text("annotationStatus"));
        if (stage == AnalysisStage.IllnessCourse)
        {
            teaching += Text("illnessTeaching") + "\n\n" + Text("illnessFeedbackRequest") + "\n\n" + Text("illnessRepairTeaching");
            classification += "\n\n" + Text("illnessClassificationExamples");
        }
        else
            teaching += StandardFeedback("clinicalAlignment") + "\n\n" + StandardFeedback("clinicalCoverage") + "。" + StandardFeedback("clinicalAnnotationQuality");
        return new(teaching + CaseWritingGuidance.ReviewRequirements(stage), classification);
    }

    internal static string ProtectedSystem(AnalysisStage stage, string catalog) => string.Join("\n", StageHeading(stage),
        "請遵循前面的本課教師教學與分類指示。下列平台規則優先。",
        Text("roleAndFixedStages"), Text("caseEvidence"), Text("systemSafety"), Text("annotationEnvelope"), Text("annotationEvidence"),
        Text("annotationCodes"), "status 只接受 unverified、unsupported、misplaced。") + "\n\n" + CatalogHeading + catalog;

    internal const string CustomFeedbackRequirements = "只評閱本次 answerText。遵循系統中的本課教師教學與標註指示。只回傳符合 schema 的 feedback 與 annotations JSON；引用限本次 answerText，不標註包裝文字，不計算位置。";

    internal static string DefaultRepairSystem => Text("illnessRepairSystem") + CaseWritingGuidance.ReviewRequirements(AnalysisStage.IllnessCourse);

    internal static string CustomRepairSystem(string teaching) => "本課教師教學與回饋指示：\n" + teaching
        + "\n\n目前是 B 疾病病程，請依上方本課教師指示整理本次回饋。下列平台規則優先。本次只重整評語，不重新分類或修改既有標註。只回傳含 feedback 文字的 JSON。"
        + "\n" + Text("roleAndFixedStages") + "\n" + Text("caseEvidence") + "\n" + Text("systemSafety");
}
