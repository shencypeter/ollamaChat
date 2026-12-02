using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AiTeachingAssistant.Models;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CaseClassificationRuleDefinition(string Code,string Label,string Phase,string Description,IReadOnlyList<string> Keywords,bool Enabled);
public sealed record CaseClassificationRuleSet(int Version,IReadOnlyList<CaseClassificationRuleDefinition> Definitions,DateTimeOffset? UpdatedAt,Guid? UpdatedBy)
{
    public IReadOnlyDictionary<string,CaseTeachingGuidance> TeachingGuidance {get;init;}=CaseTeachingGuidance.EmptyMap;
    // Source version of the existing catalog prompt, within this same rule history.
    public int CatalogVersion {get;init;}
    [JsonIgnore] public IReadOnlyDictionary<string,CaseModelPrompt> ModelPrompts {get;init;}=
        new System.Collections.ObjectModel.ReadOnlyDictionary<string,CaseModelPrompt>(new Dictionary<string,CaseModelPrompt>(StringComparer.Ordinal));
}
public sealed record CaseTeachingGuidance(string FeedbackGuidance,string ClassificationGuidance)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CaseStageWritingGuide? WritingGuide {get;init;}
    public static IReadOnlyDictionary<string,CaseTeachingGuidance> EmptyMap {get;}=
        new System.Collections.ObjectModel.ReadOnlyDictionary<string,CaseTeachingGuidance>(AnalysisStageCatalog.All.Where(s=>s.Stage!=AnalysisStage.GeneralChat).ToDictionary(s=>s.Key,_=>new CaseTeachingGuidance("",""),StringComparer.Ordinal));
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseTeachingGuidanceInput
{
    [Range(0,int.MaxValue)] public int ExpectedVersion {get;set;}
    [Required(AllowEmptyStrings=true),MaxLength(2000)] public string FeedbackGuidance {get;set;}="";
    [Required(AllowEmptyStrings=true),MaxLength(2000)] public string ClassificationGuidance {get;set;}="";
}
public sealed record CaseModelPrompt(string TeachingPrompt,string ClassificationPrompt);
public sealed record CaseModelPromptResponse(int Version,string Stage,string ModelProfile,string TeachingPrompt,string ClassificationPrompt,bool UsingDefault);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseModelPromptInput
{
    [Range(0,int.MaxValue)] public int ExpectedVersion {get;set;}
    [MaxLength(12000)] public string? TeachingPrompt {get;set;}
    [MaxLength(12000)] public string? ClassificationPrompt {get;set;}
    public bool UseDefault {get;set;}
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseClassificationRulesInput
{
    [Range(0,int.MaxValue)] public int ExpectedVersion {get;set;}
    [Required,MinLength(1),MaxLength(128)] public IReadOnlyList<CaseClassificationRuleDefinition> Definitions {get;set;}=[];
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CaseStageWritingGuide(string CoreQuestion,string Description,IReadOnlyList<string> Topics,string WritingFocus);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseWritingGuideInput
{
    [Range(0,int.MaxValue)] public int ExpectedVersion {get;set;}
    [Required] public CaseStageWritingGuide? Guide {get;set;}
}
