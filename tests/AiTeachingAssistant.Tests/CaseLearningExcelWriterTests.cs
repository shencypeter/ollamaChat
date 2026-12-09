using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;

namespace AiTeachingAssistant.Tests;

public sealed class CaseLearningExcelWriterTests
{
    private static readonly Guid Student=Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid FirstVersion=Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly DateTimeOffset At=new(2026,12,3,0,15,0,TimeSpan.Zero);
    private static readonly string[] SheetNames=["班級學習歷程總覽","各階段分類涵蓋統計","階段版本歷程","作業繳交及審閱歷程","測驗紀錄","一般作業紀錄","報表資訊及欄位說明"];
    private static CaseLearningAssessmentRecord Assessment()=>new(Student,Guid.Parse("60000000-0000-0000-0000-000000000001"),"合成測驗","quiz","closed","formal_revision","submitted",
        Guid.Parse("70000000-0000-0000-0000-000000000001"),Guid.Parse("80000000-0000-0000-0000-000000000001"),1,2,At,At.AddMinutes(3),"released_with_draft",82.75m,80.5m,100m,At.AddMinutes(3),At.AddMinutes(2),null);
    private static CaseLearningExportReport Report()
    {
        var stages=new[]{new CaseLearningStage("premorbid",3,3,new(FirstVersion,1,At,"合成模型",7,1,3,33.3m)),new CaseLearningStage("illnessCourse",1,0),new CaseLearningStage("functionalAssessment",0,0),new CaseLearningStage("psychosocial",0,0)};
        var person=new CaseLearningStudent(Student,"合成學生","001234","returned",2,1,stages,4,3,1,At.AddHours(3),Guid.Parse("30000000-0000-0000-0000-000000000001"));
        var other=new CaseLearningStudent(Guid.Parse("10000000-0000-0000-0000-000000000002"),"尚未作答合成學生","000007","missing",0,0,[],0,0,0,null,null);
        var first=new CaseLearningAnalysis(FirstVersion,"premorbid",1,At,At.AddSeconds(12),"completed",null,"合成模型","DO_NOT_EXPORT_PROFILE","DO_NOT_EXPORT_PROMPT",7,new(1,3,33.3m),"initial",null,null,null);
        var zero=first with{Id=Guid.Parse("20000000-0000-0000-0000-000000000002"),Number=2,CreatedAt=At.AddHours(1),Coverage=new(0,3,0m),ContentRelation="unchanged",ComparedMessageId=FirstVersion,ComparedNumber=1,ModelChanged=true};
        var noDenominator=first with{Id=Guid.Parse("20000000-0000-0000-0000-000000000003"),Number=3,CreatedAt=At.AddHours(2),Coverage=new(0,0,null)};
        var pending=first with{Id=Guid.Parse("20000000-0000-0000-0000-000000000004"),Stage="illnessCourse",Number=1,Status="pending",CompletedAt=null,ModelName=null,RuleVersion=null,Coverage=null};
        return new(Guid.Parse("40000000-0000-0000-0000-000000000001"),"合成課程",Guid.Parse("50000000-0000-0000-0000-000000000001"),"合成個案作業",null,"","all",At.AddHours(4),new(2,1,0,0,1,0),
            [new(person,true,At.AddHours(2),At.AddHours(1)),new(other,true,null,null)],
            [new(Student,first,new("snapshot",[new("A1","人口學")],[new("A1a","年齡"),new("A1b","性別")]),true),new(Student,zero,new("snapshot",[],[new("A1","人口學"),new("A1a","年齡"),new("A1b","性別")]),false),new(Student,noDenominator,new("defaults-fallback",[],[]),false),new(Student,pending,null,false)],
            [new(Student,"event-return","returned",person.LatestPackageId!.Value,2,At.AddHours(3),At.AddHours(1),[new("premorbid",FirstVersion,1),new("illnessCourse",null,null)])])
        {
            QuizRecords=[Assessment(),Assessment() with{RevisionId=Guid.Parse("80000000-0000-0000-0000-000000000002"),RevisionNumber=2,Score=0,PublishedScore=null,GradingStatus="draft",ReleasedAt=null},
                Assessment() with{Kind="exam",Title="合成正式考試",RecordKind="current",RevisionId=null,RevisionNumber=null,SubmissionCount=1,Score=null,PublishedScore=null,GradingStatus="ungraded",UpdatedAt=null,GradedAt=null,ReleasedAt=null}],
            AssignmentRecords=[Assessment() with{Kind="assignment",Title="合成線上作業"},
                Assessment() with{Kind="report_individual",Title="合成個人 PDF",RecordKind="current",RevisionId=null,RevisionNumber=3,SubmissionCount=null},
                Assessment() with{Kind="report_group",Title="合成小組 PDF",RecordKind="current",RevisionId=null,RevisionNumber=4,SubmissionCount=null,GroupName="繳交時小組"}]
        };
    }
    private static XLWorkbook Open(CaseLearningExportReport? report=null)=>new(new MemoryStream(CaseLearningExcelWriter.Write(report??Report())));
    private static IXLCell Cell(IXLWorksheet sheet,int row,string header)
    {
        var column=sheet.Row(1).CellsUsed().Single(cell=>cell.GetString()==header).Address.ColumnNumber;
        return sheet.Cell(row,column);
    }
    private static IXLCell Info(IXLWorksheet sheet,string key)=>sheet.RowsUsed().Skip(1).Single(row=>row.Cell(1).GetString()==key).Cell(2);

    [Fact]
    public void ProducesValidSevenSheetWorkbookWithFrozenFilteredHeadersAndNativeValues()
    {
        var bytes=CaseLearningExcelWriter.Write(Report());
        if(Environment.GetEnvironmentVariable("CASE_LEARNING_EXCEL_ARTIFACT")=="1")
        {
            var root=new DirectoryInfo(Environment.CurrentDirectory);
            while(root is not null&&!File.Exists(Path.Combine(root.FullName,"AiTeachingAssistant.csproj")))root=root.Parent;
            Assert.NotNull(root);var directory=Path.Combine(root.FullName,".codex-build");Directory.CreateDirectory(directory);
            File.WriteAllBytes(Path.Combine(directory,"learning-export-synthetic.xlsx"),bytes);
        }
        using(var document=SpreadsheetDocument.Open(new MemoryStream(bytes),false))Assert.Empty(new OpenXmlValidator().Validate(document));
        using var workbook=new XLWorkbook(new MemoryStream(bytes));
        Assert.Equal(SheetNames,workbook.Worksheets.Select(sheet=>sheet.Name));
        foreach(var sheet in workbook.Worksheets){Assert.Equal(1,sheet.SheetView.SplitRow);Assert.True(sheet.AutoFilter.IsEnabled);Assert.Empty(sheet.MergedRanges);Assert.True(sheet.Column(1).Width>0);}
        var overview=workbook.Worksheet(SheetNames[0]);
        foreach(var name in SheetNames.Take(4))Assert.Equal("合成個案作業",Cell(workbook.Worksheet(name),2,"作業").GetText());
        Assert.Equal(XLDataType.Text,Cell(overview,2,"學號").DataType);Assert.Equal("001234",Cell(overview,2,"學號").GetText());
        Assert.Equal(XLDataType.Number,Cell(overview,2,"正式繳交次數").DataType);Assert.Equal(2,Cell(overview,2,"正式繳交次數").GetDouble());
        Assert.Equal(new DateTime(2026,12,3,10,15,0),Cell(overview,2,"最後作答時間").GetDateTime());
        Assert.Equal(XLDataType.DateTime,Cell(overview,2,"最後作答時間").DataType);Assert.Equal("yyyy/mm/dd hh:mm:ss",Cell(overview,2,"最後作答時間").Style.NumberFormat.Format);
        Assert.Equal(0,Cell(overview,3,"總版本數").GetDouble());Assert.True(Cell(overview,3,"最後作答時間").IsEmpty());
        var info=workbook.Worksheet(SheetNames[6]);Assert.Equal(CaseLearningExcelWriter.Notice,Info(info,"用途說明").GetText());Assert.Equal(new DateTime(2026,12,3,12,15,0),Info(info,"報表產生時間").GetDateTime());
        Assert.Equal(3,Info(info,"匯出測驗紀錄列數").GetDouble());Assert.Equal(3,Info(info,"匯出一般作業紀錄列數").GetDouble());
    }

    [Fact]
    public void ReopenedWorkbookSupportsNumericSortingAndStatusFilteringAfterSaving()
    {
        using var workbook=Open();var sheet=workbook.Worksheet(SheetNames[0]);
        var countColumn=Cell(sheet,1,"正式繳交次數").Address.ColumnNumber;
        var statusColumn=Cell(sheet,1,"目前作業狀態").Address.ColumnNumber;
        sheet.AutoFilter.Sort(countColumn,XLSortOrder.Ascending);
        sheet.AutoFilter.Column(statusColumn).AddFilter("退回修改");
        using var stream=new MemoryStream();workbook.SaveAs(stream);stream.Position=0;
        using var reopened=new XLWorkbook(stream);var saved=reopened.Worksheet(SheetNames[0]);
        Assert.Equal("000007",Cell(saved,2,"學號").GetText());Assert.Equal("001234",Cell(saved,3,"學號").GetText());
        Assert.Equal(0,Cell(saved,2,"正式繳交次數").GetDouble());Assert.Equal(2,Cell(saved,3,"正式繳交次數").GetDouble());
        Assert.Equal(XLDataType.Number,Cell(saved,3,"正式繳交次數").DataType);
        Assert.True(saved.AutoFilter.IsEnabled);Assert.True(saved.AutoFilter.Sorted);Assert.Equal(countColumn,saved.AutoFilter.SortColumn);
        Assert.True(saved.Row(2).IsHidden);Assert.False(saved.Row(3).IsHidden);
        saved.AutoFilter.Reapply();Assert.True(saved.Row(2).IsHidden);Assert.False(saved.Row(3).IsHidden);
    }

    [Fact]
    public void PreservesCoverageZeroUnknownAndSnapshotClassificationMetadata()
    {
        using var workbook=Open();var sheet=workbook.Worksheet(SheetNames[1]);
        Assert.Equal(.333,Cell(sheet,2,"分類涵蓋率").GetDouble(),10);Assert.Equal("0.0%",Cell(sheet,2,"分類涵蓋率").Style.NumberFormat.Format);
        Assert.Equal("A1",Cell(sheet,2,"辨識分類代碼").GetText());Assert.Equal("年齡\n性別",Cell(sheet,2,"未辨識分類名稱").GetText());
        Assert.Equal(0,Cell(sheet,3,"分類辨識數").GetDouble());Assert.Equal(0,Cell(sheet,3,"分類涵蓋率").GetDouble());
        Assert.Equal(0,Cell(sheet,4,"有效分類數").GetDouble());Assert.True(Cell(sheet,4,"分類涵蓋率").IsEmpty());Assert.Contains("系統預設",Cell(sheet,4,"分類資料來源").GetText());
        Assert.True(Cell(sheet,5,"分類辨識數").IsEmpty());Assert.True(Cell(sheet,5,"有效分類數").IsEmpty());Assert.True(Cell(sheet,5,"分類涵蓋率").IsEmpty());Assert.Equal("等待回覆",Cell(sheet,5,"AI 分析狀態").GetText());
    }

    [Theory]
    [InlineData("=HYPERLINK(\"https://invalid.example\",\"x\")")]
    [InlineData("+SUM(1,2)")]
    [InlineData("-1+2")]
    [InlineData("@SUM(A1)")]
    [InlineData("\t=1+2")]
    [InlineData("\r=1+2")]
    [InlineData("'00123")]
    [InlineData("https://invalid.example")]
    public void ExternalTextRemainsLiteralWithoutFormulasOrExternalLinks(string value)
    {
        var report=Report() with{CourseTitle=value};var bytes=CaseLearningExcelWriter.Write(report);
        using(var workbook=new XLWorkbook(new MemoryStream(bytes))){var cell=Info(workbook.Worksheet(SheetNames[6]),"課程名稱");Assert.Equal(XLDataType.Text,cell.DataType);Assert.Equal(value.Replace("\r\n","\n").Replace('\r','\n'),cell.GetText());Assert.False(cell.HasFormula);Assert.False(cell.HasHyperlink);}
        using var archive=new ZipArchive(new MemoryStream(bytes));Assert.DoesNotContain(archive.Entries,entry=>entry.FullName.Contains("externalLink",StringComparison.OrdinalIgnoreCase));
        foreach(var entry in archive.Entries.Where(entry=>entry.FullName.EndsWith(".xml"))){using var stream=entry.Open();var xml=XDocument.Load(stream);Assert.DoesNotContain(xml.Descendants(),element=>element.Name.LocalName is "f" or "hyperlink");}
    }

    [Fact]
    public void KeepsExactFormalVersionMappingAndExcludesPromptsProfilesAndComments()
    {
        var bytes=CaseLearningExcelWriter.Write(Report());using var workbook=new XLWorkbook(new MemoryStream(bytes));var sheet=workbook.Worksheet(SheetNames[3]);
        Assert.Equal(2,Cell(sheet,2,"正式繳交版次").GetDouble());Assert.Equal(1,Cell(sheet,2,"A 作答版號").GetDouble());Assert.Equal(FirstVersion.ToString(),Cell(sheet,2,"A 作答版本ID").GetText());Assert.True(Cell(sheet,2,"B 作答版號").IsEmpty());
        Assert.Equal(new DateTime(2026,12,3,9,15,0),Cell(sheet,2,"正式繳交時間").GetDateTime());Assert.Equal(new DateTime(2026,12,3,11,15,0),Cell(sheet,2,"審閱時間").GetDateTime());
        var history=workbook.Worksheet(SheetNames[2]);Assert.Equal("是",Cell(history,2,"曾納入正式繳交").GetText());Assert.Equal("否",Cell(history,3,"曾納入正式繳交").GetText());Assert.Contains("相同內容",Cell(history,3,"內容關係").GetText());
        using var archive=new ZipArchive(new MemoryStream(bytes));var xml=string.Join("\n",archive.Entries.Where(entry=>entry.FullName.EndsWith(".xml")).Select(entry=>{using var reader=new StreamReader(entry.Open());return reader.ReadToEnd();}));
        Assert.DoesNotContain("DO_NOT_EXPORT_PROFILE",xml);Assert.DoesNotContain("DO_NOT_EXPORT_PROMPT",xml);Assert.DoesNotContain(archive.Entries,entry=>entry.FullName.Contains("comments",StringComparison.OrdinalIgnoreCase));
    }

    [Theory]
    [InlineData("students")]
    [InlineData("versions")]
    [InlineData("events")]
    [InlineData("quizzes")]
    [InlineData("assignments")]
    public void RejectsOversizedReportsBeforeWritingInsteadOfTruncating(string kind)
    {
        var report=Report();report=kind switch{"students"=>report with{Students=Enumerable.Repeat(report.Students[0],1001).ToArray()},"versions"=>report with{Versions=Enumerable.Repeat(report.Versions[0],20001).ToArray()},"quizzes"=>report with{QuizRecords=Enumerable.Repeat(Assessment(),20001).ToArray()},"assignments"=>report with{AssignmentRecords=Enumerable.Repeat(Assessment(),20001).ToArray()},_=>report with{Events=Enumerable.Repeat(report.Events[0],20001).ToArray()}};
        Assert.Equal(413,Assert.Throws<CaseChatException>(()=>CaseLearningExcelWriter.Write(report)).StatusCode);
    }

    [Theory]
    [InlineData("too-long")]
    [InlineData("too-many-lines")]
    [InlineData("invalid-control")]
    [InlineData("invalid-surrogate")]
    public void RejectsUnrepresentableTextClearlyWithoutSilentlyChangingIt(string kind)
    {
        var value=kind switch{"too-long"=>new string('中',32768),"too-many-lines"=>string.Join("\n",Enumerable.Repeat("x",255)),"invalid-control"=>"秘密\0值",_=>"秘密\ud800值"};
        var error=Assert.Throws<CaseChatException>(()=>CaseLearningExcelWriter.Write(Report() with{CourseTitle=value}));Assert.InRange(error.StatusCode,400,499);Assert.DoesNotContain("秘密",error.Message);
    }

    [Fact]
    public void PreservesMaximumLengthLiteralTextIncludingLeadingApostrophe()
    {
        var value="'"+new string('中',32766);using var workbook=Open(Report() with{CourseTitle=value});Assert.Equal(value,Info(workbook.Worksheet(SheetNames[6]),"課程名稱").GetText());
    }

    [Fact]
    public void UsesSafeChineseFilenameAndHonorsCancellation()
    {
        var report=Report() with{CourseTitle="../課程\r\n\\bad:*?",AssignmentTitle="../作業"};var filename=CaseLearningExcelWriter.FileName(report);
        Assert.Contains("學習歷程",filename);Assert.EndsWith("20261203_121500.xlsx",filename);Assert.DoesNotContain(filename,ch=>"/\\:\r\n*?\"<>|".Contains(ch));
        Assert.Contains("課程",filename);Assert.Contains("作業",filename);
        Assert.Equal("個案分析_學習歷程_合成課程_合成個案作業_001234_20261203_121500.xlsx",CaseLearningExcelWriter.FileName(Report() with{StudentId=Student}));
        using var cancel=new CancellationTokenSource();cancel.Cancel();Assert.Throws<OperationCanceledException>(()=>CaseLearningExcelWriter.Write(report,cancel.Token));
    }

    [Fact]
    public void CompletedVersionWithoutFeedbackIsExplicitlyUnknownAndNeverZeroCoverage()
    {
        var report=Report();report=report with{Versions=[report.Versions[0] with{Analysis=report.Versions[0].Analysis with{Coverage=null},Classification=null}]};
        using var workbook=Open(report);foreach(var name in new[]{SheetNames[1],SheetNames[2]}){var sheet=workbook.Worksheet(name);Assert.Equal("已完成但缺少分析結果",Cell(sheet,2,"AI 分析狀態").GetText());Assert.True(Cell(sheet,2,"分類辨識數").IsEmpty());Assert.True(Cell(sheet,2,"有效分類數").IsEmpty());Assert.True(Cell(sheet,2,"分類涵蓋率").IsEmpty());}
    }

    [Fact]
    public void AssessmentRowsPreserveFormalRevisionIdentityAndSeparateSavedPublishedAndUnknownScores()
    {
        using var workbook=Open();var sheet=workbook.Worksheet("測驗紀錄");
        Assert.Equal("001234",Cell(sheet,2,"學號").GetText());Assert.Equal("合成測驗",Cell(sheet,2,"評量名稱").GetText());
        Assert.Equal("線上測驗",Cell(sheet,2,"評量類型").GetText());Assert.Equal("正式繳交版本",Cell(sheet,2,"紀錄範圍").GetText());
        Assert.Equal("已關閉",Cell(sheet,2,"評量狀態").GetText());Assert.Equal("已繳交",Cell(sheet,2,"目前繳交狀態").GetText());
        Assert.Equal("80000000-0000-0000-0000-000000000001",Cell(sheet,2,"正式版本ID").GetText());
        Assert.Equal(1,Cell(sheet,2,"正式版本／檔案版次").GetDouble());Assert.Equal(2,Cell(sheet,3,"正式版本／檔案版次").GetDouble());
        Assert.Equal(2,Cell(sheet,2,"累計正式繳交次數").GetDouble());
        Assert.Equal(82.75,Cell(sheet,2,"已保存分數").GetDouble());Assert.Equal(80.5,Cell(sheet,2,"已公布分數").GetDouble());
        Assert.Equal("已公布，另有評分草稿",Cell(sheet,2,"評分狀態").GetText());
        Assert.Equal(XLDataType.Number,Cell(sheet,2,"已保存分數").DataType);Assert.Equal("0.##",Cell(sheet,2,"已保存分數").Style.NumberFormat.Format);
        Assert.Equal(100,Cell(sheet,2,"滿分").GetDouble());Assert.Equal(0,Cell(sheet,3,"已保存分數").GetDouble());Assert.True(Cell(sheet,3,"已公布分數").IsEmpty());
        Assert.Equal(new DateTime(2026,12,3,8,15,0),Cell(sheet,2,"繳交時間").GetDateTime());
        Assert.Equal(new DateTime(2026,12,3,8,18,0),Cell(sheet,2,"評分時間").GetDateTime());
        Assert.Equal(new DateTime(2026,12,3,8,17,0),Cell(sheet,2,"成績公布時間").GetDateTime());
        Assert.Equal("正式考試",Cell(sheet,4,"評量類型").GetText());Assert.Equal("目前紀錄",Cell(sheet,4,"紀錄範圍").GetText());
        Assert.Equal(1,Cell(sheet,4,"累計正式繳交次數").GetDouble());
        foreach(var header in new[]{"正式版本ID","正式版本／檔案版次","已保存分數","已公布分數","已知更新時間","評分時間","成績公布時間"})Assert.True(Cell(sheet,4,header).IsEmpty(),header);
    }

    [Fact]
    public void AssignmentRowsKeepCurrentPdfRevisionAndHistoricalGroupWithoutInventingSubmissionCounts()
    {
        using var workbook=Open();var sheet=workbook.Worksheet("一般作業紀錄");
        Assert.Equal("線上作業",Cell(sheet,2,"評量類型").GetText());
        Assert.Equal("個人 PDF 作業",Cell(sheet,3,"評量類型").GetText());Assert.Equal(3,Cell(sheet,3,"正式版本／檔案版次").GetDouble());
        Assert.Equal("小組 PDF 作業",Cell(sheet,4,"評量類型").GetText());Assert.Equal("繳交時小組",Cell(sheet,4,"繳交小組").GetText());
        foreach(var row in new[]{3,4}){Assert.Equal("目前紀錄",Cell(sheet,row,"紀錄範圍").GetText());Assert.True(Cell(sheet,row,"正式版本ID").IsEmpty());Assert.True(Cell(sheet,row,"累計正式繳交次數").IsEmpty());}
    }

    [Fact]
    public void NotStartedAssessmentRetainsStatusWithoutFabricatedScoresOrDates()
    {
        var row=Assessment() with{RecordKind="not_started",SubmissionStatus="not_started",SubmissionId=null,RevisionId=null,RevisionNumber=null,SubmissionCount=0,SubmittedAt=null,UpdatedAt=null,GradingStatus="ungraded",Score=null,PublishedScore=null,GradedAt=null,ReleasedAt=null};
        using var workbook=Open(Report() with{QuizRecords=[row]});var sheet=workbook.Worksheet("測驗紀錄");
        Assert.Equal("尚無作答紀錄",Cell(sheet,2,"紀錄範圍").GetText());Assert.Equal("尚未作答",Cell(sheet,2,"目前繳交狀態").GetText());
        Assert.Equal(0,Cell(sheet,2,"累計正式繳交次數").GetDouble());
        foreach(var header in new[]{"繳交ID","正式版本ID","正式版本／檔案版次","已保存分數","已公布分數","繳交時間","已知更新時間","評分時間","成績公布時間"})Assert.True(Cell(sheet,2,header).IsEmpty(),header);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AssessmentRowsRejectStudentsOutsideTheExportedRoster(bool quiz)
    {
        var row=Assessment() with{StudentId=Guid.NewGuid()};var report=Report();
        report=quiz?report with{QuizRecords=[row]}:report with{AssignmentRecords=[row]};
        Assert.Equal(422,Assert.Throws<CaseChatException>(()=>CaseLearningExcelWriter.Write(report)).StatusCode);
    }

    [Fact]
    public void EmptyAssessmentCollectionsKeepFilteredHeadersWithoutInventedRows()
    {
        using var workbook=Open(Report() with{QuizRecords=[],AssignmentRecords=[]});
        foreach(var name in new[]{"測驗紀錄","一般作業紀錄"}){
            var sheet=workbook.Worksheet(name);Assert.Single(sheet.RowsUsed());Assert.True(sheet.AutoFilter.IsEnabled);Assert.Equal(1,sheet.SheetView.SplitRow);
        }
        var info=workbook.Worksheet("報表資訊及欄位說明");Assert.Equal(0,Info(info,"匯出測驗紀錄列數").GetDouble());Assert.Equal(0,Info(info,"匯出一般作業紀錄列數").GetDouble());
    }

    [Theory]
    [InlineData("=HYPERLINK(\"https://invalid.example\",\"x\")")]
    [InlineData("'00123")]
    [InlineData("\t=1+2")]
    public void AssessmentTitlesAndGroupNamesRemainLiteralWithoutActiveExcelContent(string value)
    {
        var row=Assessment() with{Title=value,GroupName=value};var report=Report() with{QuizRecords=[row],AssignmentRecords=[row]};
        using var workbook=Open(report);
        foreach(var name in new[]{"測驗紀錄","一般作業紀錄"})foreach(var header in new[]{"評量名稱","繳交小組"}){
            var cell=Cell(workbook.Worksheet(name),2,header);Assert.Equal(value,cell.GetText());Assert.Equal(XLDataType.Text,cell.DataType);Assert.False(cell.HasFormula);Assert.False(cell.HasHyperlink);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AssessmentTextBeyondExcelCapacityIsRejectedWithoutTruncation(bool title)
    {
        var value=new string('中',32768);var row=title?Assessment() with{Title=value}:Assessment() with{GroupName=value};
        Assert.Equal(413,Assert.Throws<CaseChatException>(()=>CaseLearningExcelWriter.Write(Report() with{AssignmentRecords=[row]})).StatusCode);
    }
}
