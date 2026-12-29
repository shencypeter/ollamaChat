using AiTeachingAssistant.Models;
using ClosedXML.Excel;
using System.Globalization;
using System.Xml;

namespace AiTeachingAssistant.Services;

public static class GradebookExcelWriter
{
    public const string ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public static byte[] Write(GradebookExportReport report,CancellationToken ct=default)
    {
        ArgumentNullException.ThrowIfNull(report);ct.ThrowIfCancellationRequested();
        var data=report.Snapshot;
        ValidateLimits(data.Students.Count,report.ItemIds.Count);
        var allItems=data.Items.ToDictionary(item=>item.Id);
        if(report.ItemIds.Distinct().Count()!=report.ItemIds.Count||report.ItemIds.Any(id=>!allItems.ContainsKey(id)))
            throw new AssignmentWorkflowException(400,"匯出項目重複或不屬於本課程，請重新查詢。");
        if(data.Students.Select(student=>student.Id).Distinct().Count()!=data.Students.Count)
            throw new AssignmentWorkflowException(422,"成績名單重複，無法匯出。");
        var items=report.ItemIds.Select(id=>allItems[id]).ToArray();
        var scores=data.Scores.ToDictionary(score=>(score.StudentId,score.ItemId));
        var finals=data.Finals.ToDictionary(final=>final.StudentId);
        var averages=data.Averages.ToDictionary(average=>average.StudentId);
        ValidateText(report.CourseTitle);
        using var workbook=new XLWorkbook();
        workbook.Style.Font.FontName="Arial";workbook.Style.Font.FontSize=11;
        workbook.Properties.Author="CSMU e-Learning";workbook.Properties.Title="課程成績："+report.CourseTitle;
        workbook.Properties.Created=report.GeneratedAt.UtcDateTime;workbook.Properties.Modified=report.GeneratedAt.UtcDateTime;
        var sheet=workbook.Worksheets.Add("課程成績");sheet.ColumnWidth=24;sheet.RowHeight=24;
        List<string> headers=["學號","姓名"];
        foreach(var item in items)headers.AddRange([$"{item.Title}（滿分 {item.MaxScore.ToString("0.##",CultureInfo.InvariantCulture)}）","公布狀態"]);
        headers.AddRange(["個人調分","暫算總分","已公布總分"]);
        for(var column=0;column<headers.Count;column++)Text(sheet.Cell(1,column+1),headers[column]);
        var top=sheet.Range(1,1,1,headers.Count);top.Style.Fill.BackgroundColor=XLColor.FromHtml("#096c64");top.Style.Font.FontColor=XLColor.White;top.Style.Font.Bold=true;top.Style.Alignment.WrapText=true;
        // Fixed/estimated dimensions avoid platform-dependent font measurement.
        sheet.Row(1).Height=Math.Min(360,Math.Max(36,Math.Ceiling(headers.Max(h=>h.Length)/12d)*16));
        sheet.SheetView.FreezeRows(1);
        var row=2;
        foreach(var student in data.Students)
        {
            ct.ThrowIfCancellationRequested();Text(sheet.Cell(row,1),student.StudentNumber);Text(sheet.Cell(row,2),student.DisplayName);
            var column=3;
            foreach(var item in items){var score=scores.GetValueOrDefault((student.Id,item.Id));Number(sheet.Cell(row,column++),score?.Score);Text(sheet.Cell(row,column++),Status(score));}
            var final=finals.GetValueOrDefault(student.Id);Number(sheet.Cell(row,column++),final?.Adjustment??0);
            // The GET endpoint's full-course average is authoritative, irrespective
            // of the exported item columns. Unsaved UI edits never reach this DTO.
            var average=averages.GetValueOrDefault(student.Id)?.Average;
            Number(sheet.Cell(row,column++),average.HasValue?average.Value+data.ClassAdjustment+(final?.Adjustment??0):null);
            Number(sheet.Cell(row,column),final?.PublishedTotal);row++;
        }
        sheet.Range(1,1,Math.Max(1,row-1),headers.Count).SetAutoFilter();
        ct.ThrowIfCancellationRequested();using var stream=new MemoryStream();
        workbook.SaveAs(stream,new SaveOptions{EvaluateFormulasBeforeSaving=false,GenerateCalculationChain=false});
        ct.ThrowIfCancellationRequested();return stream.ToArray();
    }
    public static void ValidateLimits(int students,int items)
    {
        if(students>GradebookExportLimits.Students||items>GradebookExportLimits.Items||(long)(students+1)*(items*2L+5)>GradebookExportLimits.Cells)
            throw new AssignmentWorkflowException(413,"成績匯出超過容量上限（1,000 位學生、500 個項目或 250,000 個儲存格），請縮小評量篩選範圍；未截斷資料。");
    }
    public static string FileName(GradebookExportReport report)
    {
        var safe=new string(report.CourseTitle.Select(c=>char.IsControl(c)||"/\\:*?\"<>|".Contains(c)?'_':c).ToArray()).Trim(' ','.','_');
        if(safe.Length>60){var length=char.IsHighSurrogate(safe[59])?59:60;safe=safe[..length];}
        if(safe.Length==0)safe="未命名課程";
        return $"課程成績_{safe}_{report.GeneratedAt.ToOffset(TimeSpan.FromHours(8)).ToString("yyyyMMdd_HHmmss",CultureInfo.InvariantCulture)}.xlsx";
    }
    private static string Status(GradeScore? score)=>score?.PublishedScore is not null
        ?score.Score!=score.PublishedScore?"已公布（另有草稿）":"已公布"
        :score?.Score is null?"未登錄":"草稿（未公布）";
    private static void Number(IXLCell cell,decimal? value)
    {if(value is null)return;cell.Value=(double)value.Value;cell.Style.NumberFormat.Format="0.00";}
    private static void Text(IXLCell cell,string? value)
    {
        if(string.IsNullOrEmpty(value))return;
        value=value.Replace("\r\n","\n",StringComparison.Ordinal).Replace('\r','\n');ValidateText(value);
        cell.Style.NumberFormat.Format="@";cell.Style.IncludeQuotePrefix=true;
        if(value.StartsWith('\''))cell.CreateRichText().AddText(value);else cell.Value=value;
    }
    private static void ValidateText(string value)
    {
        if(value.Length>32767||value.Count(c=>c=='\n')>253)throw new AssignmentWorkflowException(413,"成績欄位超過 Excel 文字容量，未截斷資料。");
        try{XmlConvert.VerifyXmlChars(value);}catch(XmlException){throw new AssignmentWorkflowException(422,"成績欄位含有 Excel 無法呈現的字元。");}
    }
}
