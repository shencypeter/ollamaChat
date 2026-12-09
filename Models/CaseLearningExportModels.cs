namespace AiTeachingAssistant.Models;

public static class CaseLearningExportLimits
{
    public const int Students=1000,Versions=20000,Events=20000,AssessmentRecords=20000;
}

// Metadata-only read model. Student answers, AI prose, prompts and review comments
// must never be retained here, even though coverage validates annotations internally.
public sealed record CaseLearningExportReport(Guid CourseId,string CourseTitle,Guid? AssignmentId,string AssignmentTitle,
    Guid? StudentId,string Search,string Status,DateTimeOffset GeneratedAt,CaseLearningSummary Summary,
    IReadOnlyList<CaseLearningExportStudent> Students,IReadOnlyList<CaseLearningExportVersion> Versions,IReadOnlyList<CaseLearningExportEvent> Events)
{
    public IReadOnlyList<CaseLearningAssessmentRecord> QuizRecords {get;init;}=[];
    public IReadOnlyList<CaseLearningAssessmentRecord> AssignmentRecords {get;init;}=[];
}
public sealed record CaseLearningAssessmentRecord(Guid StudentId,Guid AssessmentId,string Title,string Kind,string ActivityStatus,
    string RecordKind,string SubmissionStatus,Guid? SubmissionId,Guid? RevisionId,int? RevisionNumber,int? SubmissionCount,
    DateTimeOffset? SubmittedAt,DateTimeOffset? UpdatedAt,string GradingStatus,decimal? Score,decimal? PublishedScore,
    decimal? MaxScore,DateTimeOffset? GradedAt,DateTimeOffset? ReleasedAt,string? GroupName);
public sealed record CaseLearningExportStudent(CaseLearningStudent Summary,bool IsEnrolled,DateTimeOffset? LatestAttemptAt,DateTimeOffset? LatestFormalSubmissionAt);
public sealed record CaseLearningExportVersion(Guid StudentId,CaseLearningAnalysis Analysis,CaseLearningExportCoverage? Classification,bool IncludedInFormalPackage);
public sealed record CaseLearningExportCoverage(string Basis,IReadOnlyList<CaseLearningExportTag> Identified,IReadOnlyList<CaseLearningExportTag> Missing);
public sealed record CaseLearningExportTag(string Code,string Label);
public sealed record CaseLearningExportEvent(Guid StudentId,string Id,string Kind,Guid PackageId,int FormalVersion,DateTimeOffset At,DateTimeOffset SubmittedAt,
    IReadOnlyList<CaseLearningExportStageVersion> StageVersions);
public sealed record CaseLearningExportStageVersion(string Stage,Guid? MessageId,int? Number);
