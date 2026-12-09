using System.ComponentModel.DataAnnotations;
namespace AiTeachingAssistant.Models;

public sealed class GradeItemInput
{
    [Required,StringLength(200)] public string Title { get; set; } = "";
    public string Category { get; set; } = "offline_assignment";
    [Range(0.01,999999)] public decimal MaxScore { get; set; } = 100;
    // Accept legacy payloads, but course-level items always contribute equally.
    public decimal Weight { get => 1; set { } }
    public int ExpectedVersion { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
}
public sealed class GradeScoreInput
{
    public bool Publish {get;set;}
    public Guid StudentId { get; set; }
    public decimal? Score { get; set; }
    [Range(0,int.MaxValue)] public int ExpectedVersion { get; set; }
}
public sealed record GradeItem(Guid Id,string Title,string Category,decimal MaxScore,decimal Weight,int Version,Guid? SourceAssignmentId=null,Guid? SourceReportId=null,DateTimeOffset? ScheduledAt=null);
public sealed record GradeScore(Guid ItemId,Guid StudentId,decimal? Score,int Version,decimal? PublishedScore=null);
public sealed record GradeStudent(Guid Id,string DisplayName,string? StudentNumber);
public sealed record StudentAverage(Guid StudentId,decimal? Average,int RecordedCount);
public sealed record ItemAverage(Guid ItemId,decimal? Average,int RecordedCount);
public sealed record GradebookSummary(IReadOnlyList<StudentAverage> Students,IReadOnlyList<ItemAverage> Items,decimal? ClassAverage,int GradedStudentCount);
public sealed record GradeFinal(Guid StudentId,decimal Adjustment,decimal? PublishedTotal);
public sealed record GradebookSnapshot(IReadOnlyList<GradeItem> Items,IReadOnlyList<GradeStudent> Students,IReadOnlyList<GradeScore> Scores,
    IReadOnlyList<StudentAverage> Averages,IReadOnlyList<ItemAverage> ItemAverages,decimal? ClassAverage,int GradedStudentCount,
    bool Staff,bool IsPractice,IReadOnlyList<GradeFinal> Finals,decimal ClassAdjustment,bool CanPublishFinal);
public sealed class GradebookExportRequest
{
    [Required] public Guid[]? ItemIds {get;set;}
}
public static class GradebookExportLimits
{
    public const int Students=1000,Items=500,Cells=250000;
}
public sealed record GradebookExportReport(Guid CourseId,string CourseTitle,DateTimeOffset GeneratedAt,GradebookSnapshot Snapshot,IReadOnlyList<Guid> ItemIds);
