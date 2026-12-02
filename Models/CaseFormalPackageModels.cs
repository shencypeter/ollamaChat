using System.Text.Json;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace AiTeachingAssistant.Models;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseFormalPackageInput
{
    public Guid RequestId {get;set;}
    public Dictionary<string,Guid> Selections {get;set;}=[];
    public Dictionary<string,Guid>? ExpectedLatest {get;set;}
    public Guid? ExpectedPreviousId {get;set;}
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseFormalPackageDraftInput
{
    [StringLength(2000)] public string Comment {get;set;}="";
    [Range(0,int.MaxValue)] public int ExpectedVersion {get;set;}
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseFormalPackageReviewInput
{
    public Guid RequestId {get;set;}
    [StringLength(2000)] public string Comment {get;set;}="";
    [Range(0,int.MaxValue)] public int? ExpectedDraftVersion {get;set;}
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class CaseFormalPackageReturnInput
{
    [Required,StringLength(2000,MinimumLength=1)] public string Reason {get;set;}="";
    [Range(0,int.MaxValue)] public int? ExpectedDraftVersion {get;set;}
}
public sealed record CaseFormalPackageDraft(string Comment,int Version,DateTimeOffset UpdatedAt,Guid UpdatedBy);
public sealed record CaseFormalPackageStage(string Stage,Guid AnalysisMessageId,string Answer,string Feedback,
    IReadOnlyList<CaseTextAnnotation> Annotations,string ModelName,string PromptVersion,int? RuleVersion,JsonElement? RuleSnapshot);
public sealed record CaseFormalPackageChoice(string Stage,Guid MessageId,int Number,DateTimeOffset CreatedAt);
public sealed record CaseFormalPackageLatest(string Stage,Guid MessageId,int Number,DateTimeOffset CreatedAt,string Answer,string Status,bool IsEligible);
public sealed record CaseFormalPackage(Guid Id,Guid CourseId,Guid StudentId,string StudentName,int Version,string Status,
    DateTimeOffset SubmittedAt,DateTimeOffset? ReturnedAt,string? ReturnReason,
    IReadOnlyList<CaseFormalPackageStage> Stages,IReadOnlyList<CaseFormalReviewEvent> Reviews,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] CaseFormalPackageDraft? ReviewDraft=null);
public sealed record CaseFormalPackageEnvelope(IReadOnlyList<CaseFormalPackage> Packages,
    IReadOnlyList<CaseFormalStudent> Students,IReadOnlyList<CaseFormalPackageChoice> Choices,
    IReadOnlyList<CaseFormalPackageLatest>? Latest=null);
