namespace AiTeachingAssistant.Models;

public sealed record CaseLearningAssignment(Guid Id,string Title,string Status,bool CanWrite);
public sealed record CaseLearningSummary(int Enrolled,int Missing,int Handed,int PendingReview,int Returned,int Completed);
public sealed record CaseLearningCoverage(int Identified,int Total,decimal? Percentage);
public sealed record CaseLearningLatest(Guid MessageId,int Number,DateTimeOffset CreatedAt,string? ModelName,int? RuleVersion,int Identified,int Total,decimal? Percentage);
public sealed record CaseLearningStage(string Stage,int VersionCount,int AnalyzedVersionCount,CaseLearningLatest? LatestAnalysis=null);
public sealed record CaseLearningStudent(Guid Id,string DisplayName,string? StudentNumber,string Status,int FormalSubmissionCount,int ReturnCount,
    IReadOnlyList<CaseLearningStage> Stages,int TotalVersionCount,int AnalyzedVersionCount,int DraftVersionCount,DateTimeOffset? LastUpdatedAt,Guid? LatestPackageId);
public sealed record CaseLearningStatistics(Guid? AssignmentId,string AssignmentTitle,CaseLearningSummary Summary,IReadOnlyList<CaseLearningStudent> Students,int Page,int PageSize,int Total,bool HasMore);
public sealed record CaseLearningPerson(Guid Id,string DisplayName,string? StudentNumber,bool IsEnrolled);
public sealed record CaseLearningEvent(string Id,string Kind,Guid PackageId,int FormalVersion,DateTimeOffset At,string? ReviewerName,string? Comment);
public sealed record CaseLearningAnalysis(Guid Id,string Stage,int Number,DateTimeOffset CreatedAt,DateTimeOffset? CompletedAt,string Status,DateTimeOffset? TrashedAt,
    string? ModelName,string? ModelProfile,string PromptVersion,int? RuleVersion,CaseLearningCoverage? Coverage,string ContentRelation,Guid? ComparedMessageId,int? ComparedNumber,bool? ModelChanged);
public sealed record CaseLearningTimelineBucket(string Stage,DateTimeOffset FirstAttemptAt,DateTimeOffset LastAttemptAt,int Count,IReadOnlyList<DateTimeOffset>? AttemptTimes=null);
public sealed record CaseLearningTimelineAttempt(Guid MessageId,string Stage,int Number,DateTimeOffset CreatedAt,string Status,DateTimeOffset? TrashedAt,CaseLearningCoverage? Coverage);
public sealed record CaseLearningTimeline(DateTimeOffset? FirstAttemptAt,DateTimeOffset? LastAttemptAt,IReadOnlyList<CaseLearningTimelineBucket> Buckets,
    IReadOnlyList<CaseLearningTimelineAttempt>? Attempts=null);
public sealed record CaseLearningHistory(CaseLearningPerson Student,Guid? AssignmentId,string AssignmentTitle,IReadOnlyList<CaseLearningStage> Stages,
    IReadOnlyList<CaseLearningEvent> Events,IReadOnlyList<CaseLearningAnalysis> Analyses,int Page,int PageSize,int Total,bool HasMore,CaseLearningTimeline? Timeline=null);
public sealed record CaseLearningRevision(Guid Id,string Label,string Content);
