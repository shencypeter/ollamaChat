using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using ClosedXML.Excel;
using System.IO.Compression;

namespace AiTeachingAssistant.Tests;

public class GradebookExcelWriterTests
{
    private static readonly Guid A=Guid.NewGuid(),B=Guid.NewGuid(),S1=Guid.NewGuid(),S2=Guid.NewGuid(),S3=Guid.NewGuid();
    private static GradebookExportReport Report()
    {
        GradeItem[] items=[new(A,"作業", "assignment",20,1,1),new(B,"測驗","quiz",100,1,1)];
        GradeStudent[] students=[new(S1,"合成同學一","000123"),new(S2,"合成同學二","000124"),new(S3,"尚無成績",null)];
        GradeScore[] scores=[new(A,S1,10,1,0),new(B,S1,100,1,100),new(A,S2,0,1),new(B,S2,null,1)];
        var summary=GradebookPolicy.Summarize(items,students,scores);
        return new(Guid.NewGuid(),"合成課程",DateTimeOffset.Parse("2026-12-03T08:00:00Z"),new(items,students,scores,summary.Students,summary.Items,summary.ClassAverage,summary.GradedStudentCount,true,false,[new(S1,2,0),new(S2,-1,null)],3,true),[A,B]);
    }
    private static XLWorkbook Open(GradebookExportReport? report=null)=>new(new MemoryStream(GradebookExcelWriter.Write(report??Report())));

    [Fact] public void WritesRealXlsxWithOriginalColumnsTextStudentNumbersAndNativeScores()
    {
        var report=Report();var bytes=GradebookExcelWriter.Write(report);
        using var workbook=new XLWorkbook(new MemoryStream(bytes));var sheet=Assert.Single(workbook.Worksheets);
        Assert.Equal("課程成績",sheet.Name);Assert.Equal(1,sheet.SheetView.SplitRow);Assert.True(sheet.AutoFilter.IsEnabled);Assert.Empty(sheet.MergedRanges);
        Assert.Equal(new[]{"學號","姓名","作業（滿分 20）","公布狀態","測驗（滿分 100）","公布狀態","個人調分","暫算總分","已公布總分"},sheet.Row(1).CellsUsed().Select(c=>c.GetText()));
        Assert.Equal(4,sheet.LastRowUsed()!.RowNumber());Assert.Equal("000123",sheet.Cell(2,1).GetText());Assert.Equal(XLDataType.Text,sheet.Cell(2,1).DataType);
        Assert.Equal(10,sheet.Cell(2,3).GetDouble());Assert.Equal(XLDataType.Number,sheet.Cell(2,3).DataType);Assert.Equal("0.00",sheet.Cell(2,8).Style.NumberFormat.Format);
        Assert.Equal(80,sheet.Cell(2,8).GetDouble());Assert.Equal(0,sheet.Cell(2,9).GetDouble());Assert.Equal(2,sheet.Cell(3,8).GetDouble());Assert.True(sheet.Cell(4,8).IsEmpty());
        if(Environment.GetEnvironmentVariable("GRADEBOOK_EXCEL_ARTIFACT")=="1"){
            var root=new DirectoryInfo(Environment.CurrentDirectory);
            while(root is not null&&!File.Exists(Path.Combine(root.FullName,"AiTeachingAssistant.csproj")))root=root.Parent;
            Assert.NotNull(root);var dir=Path.Combine(root.FullName,".codex-build");Directory.CreateDirectory(dir);File.WriteAllBytes(Path.Combine(dir,"gradebook-export-synthetic.xlsx"),bytes);
        }
    }
    [Fact] public void SelectionPreservesRequestedColumnOrderAndDoesNotRecomputeFullCourseTotals()
    {
        var report=Report();using var workbook=Open(report with{ItemIds=[B]});var sheet=workbook.Worksheet(1);
        Assert.Equal(7,sheet.LastColumnUsed()!.ColumnNumber());Assert.Equal("測驗（滿分 100）",sheet.Cell(1,3).GetText());Assert.Equal(100,sheet.Cell(2,3).GetDouble());Assert.Equal(80,sheet.Cell(2,6).GetDouble());
        using var reordered=Open(report with{ItemIds=[B,A]});Assert.Equal("測驗（滿分 100）",reordered.Worksheet(1).Cell(1,3).GetText());Assert.Equal("作業（滿分 20）",reordered.Worksheet(1).Cell(1,5).GetText());
    }
    [Fact] public void EmptySelectionExportsAllStudentsAndOnlyIdentityAndTotals()
    {
        using var workbook=Open(Report() with{ItemIds=[]});var sheet=workbook.Worksheet(1);Assert.Equal(5,sheet.LastColumnUsed()!.ColumnNumber());Assert.Equal(4,sheet.LastRowUsed()!.RowNumber());Assert.Equal(80,sheet.Cell(2,4).GetDouble());
    }
    [Fact] public void DistinguishesMissingZeroDraftAndPublishedWithAnotherDraft()
    {
        using var workbook=Open();var sheet=workbook.Worksheet(1);
        Assert.Equal("已公布（另有草稿）",sheet.Cell(2,4).GetText());Assert.Equal("已公布",sheet.Cell(2,6).GetText());Assert.Equal("草稿（未公布）",sheet.Cell(3,4).GetText());Assert.Equal("未登錄",sheet.Cell(3,6).GetText());
        Assert.Equal(0,sheet.Cell(3,3).GetDouble());Assert.True(sheet.Cell(3,5).IsEmpty());Assert.True(sheet.Cell(3,9).IsEmpty());Assert.True(sheet.Cell(4,1).IsEmpty());
    }
    [Theory][InlineData("=1+1")][InlineData("+SUM(A1:A2)")][InlineData("-10")][InlineData("@SUM(A1:A2)")][InlineData("'literal")][InlineData("\t=1")]
    public void StoresUserControlledNamesAndHeadersAsLiteralText(string text)
    {
        var report=Report();var snapshot=report.Snapshot with{Students=[new(S1,text,text)],Items=[report.Snapshot.Items[0] with{Title=text},report.Snapshot.Items[1]]};
        var bytes=GradebookExcelWriter.Write(report with{Snapshot=snapshot});using var workbook=new XLWorkbook(new MemoryStream(bytes));var sheet=workbook.Worksheet(1);
        Assert.Equal(text,sheet.Cell(2,1).GetText());Assert.Equal(text,sheet.Cell(2,2).GetText());Assert.Equal(text+"（滿分 20）",sheet.Cell(1,3).GetText());
        Assert.All(sheet.CellsUsed(),cell=>{Assert.False(cell.HasFormula);Assert.False(cell.HasHyperlink);});
        using var archive=new ZipArchive(new MemoryStream(bytes));Assert.DoesNotContain(archive.Entries,e=>e.FullName.Contains("externalLink",StringComparison.OrdinalIgnoreCase));
    }
    [Fact] public void RejectsForeignAndDuplicateItemIdsInsteadOfIgnoringOrWideningSelection()
    {
        Assert.Equal(400,Assert.Throws<AssignmentWorkflowException>(()=>GradebookExcelWriter.Write(Report() with{ItemIds=[Guid.NewGuid()]})).StatusCode);
        Assert.Equal(400,Assert.Throws<AssignmentWorkflowException>(()=>GradebookExcelWriter.Write(Report() with{ItemIds=[A,A]})).StatusCode);
    }
    [Fact] public void RejectsOversizedStudentItemAndCellDimensions()
    {
        var report=Report();
        Assert.Equal(413,Assert.Throws<AssignmentWorkflowException>(()=>GradebookExcelWriter.Write(report with{Snapshot=report.Snapshot with{Students=Enumerable.Range(0,1001).Select(i=>new GradeStudent(Guid.NewGuid(),"合成",i.ToString())).ToArray()}})).StatusCode);
        Assert.Equal(413,Assert.Throws<AssignmentWorkflowException>(()=>GradebookExcelWriter.Write(report with{ItemIds=Enumerable.Range(0,501).Select(_=>Guid.NewGuid()).ToArray()})).StatusCode);
        var items=Enumerable.Range(0,200).Select(_=>report.Snapshot.Items[0] with{Id=Guid.NewGuid()}).ToArray();
        var students=Enumerable.Range(0,1000).Select(i=>new GradeStudent(Guid.NewGuid(),"合成",i.ToString())).ToArray();
        Assert.Equal(413,Assert.Throws<AssignmentWorkflowException>(()=>GradebookExcelWriter.Write(report with{ItemIds=items.Select(i=>i.Id).ToArray(),Snapshot=report.Snapshot with{Items=items,Students=students}})).StatusCode);
    }
    [Fact] public void EmptyRosterStillHasFilterAndFrozenHeaders()
    {
        var report=Report();using var workbook=Open(report with{Snapshot=report.Snapshot with{Students=[]}});var sheet=workbook.Worksheet(1);Assert.Equal(1,sheet.LastRowUsed()!.RowNumber());Assert.True(sheet.AutoFilter.IsEnabled);Assert.Equal(1,sheet.SheetView.SplitRow);
    }
    [Fact] public void HonorsCancellationAndRejectsInvalidExcelText()
    {
        var report=Report();Assert.Throws<OperationCanceledException>(()=>GradebookExcelWriter.Write(report,new CancellationToken(true)));
        Assert.Equal(422,Assert.Throws<AssignmentWorkflowException>(()=>GradebookExcelWriter.Write(report with{Snapshot=report.Snapshot with{Students=[new(S1,"bad\u0000name","001")]}})).StatusCode);
    }
    [Fact] public void UsesSafeCourseFilenameAndTaipeiTimestamp()
    {
        var name=GradebookExcelWriter.FileName(Report() with{CourseTitle="合成/課程:*?"});Assert.StartsWith("課程成績_合成_課程",name);Assert.EndsWith("_20261203_160000.xlsx",name);Assert.DoesNotContain('/',name);Assert.DoesNotContain(':',name);
    }
}
