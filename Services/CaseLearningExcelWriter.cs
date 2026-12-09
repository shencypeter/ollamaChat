using AiTeachingAssistant.Models;
using ClosedXML.Excel;
using System.Globalization;
using System.Xml;

namespace AiTeachingAssistant.Services;

public static class CaseLearningExcelWriter
{
    public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public const string Notice = "本報表呈現學生於系統內的作答、修改、繳交及 AI 分類辨識歷程，僅供教師觀察學習狀態與教學研究參考。作答版本數、AI 使用次數及分類涵蓋率不直接代表學習成效、作答正確性或正式成績。";
    private const int ExcelRows=1_048_576,ExcelTextLength=32_767,ExcelLineFeeds=253;
    private static readonly TimeSpan TaipeiOffset=TimeSpan.FromHours(8);
    private static readonly (string Key,string Code)[] Stages=[("premorbid","A"),("illnessCourse","B"),("functionalAssessment","C"),("psychosocial","D")];
    private sealed record Percent(decimal Value);

    // ClosedXML 0.105.1: MIT, https://github.com/ClosedXML/ClosedXML/blob/0.105.1/LICENSE
    // Fixed widths/heights only: no Excel installation, System.Drawing, images or
    // AdjustToContents/font measurement. https://docs.closedxml.io/en/latest/features/graphic-engine.html
    public static byte[] Write(CaseLearningExportReport report,CancellationToken ct=default)
    {
        ArgumentNullException.ThrowIfNull(report);
        ct.ThrowIfCancellationRequested();
        CheckRows(report.Students.Count,CaseLearningExportLimits.Students);
        CheckRows(report.Versions.Count,CaseLearningExportLimits.Versions);
        CheckRows(report.Events.Count,CaseLearningExportLimits.Events);
        CheckRows(report.QuizRecords.Count,CaseLearningExportLimits.AssessmentRecords);
        CheckRows(report.AssignmentRecords.Count,CaseLearningExportLimits.AssessmentRecords);
        ValidateText(report.CourseTitle);ValidateText(report.AssignmentTitle);ValidateText(report.Search);
        if(report.Students.Select(row=>row.Summary.Id).Distinct().Count()!=report.Students.Count)
            throw new CaseChatException(422,"匯出學生資料重複，無法產生報表。");
        var students=report.Students.ToDictionary(row=>row.Summary.Id,row=>row.Summary);
        using var workbook=new XLWorkbook();
        workbook.Style.Font.FontName="Arial";
        workbook.Style.Font.FontSize=11;
        workbook.Style.Alignment.Vertical=XLAlignmentVerticalValues.Top;
        workbook.Properties.Author="CSMU e-Learning";
        workbook.Properties.LastModifiedBy="CSMU e-Learning";
        workbook.Properties.Title="個案分析學習歷程";
        workbook.Properties.Created=report.GeneratedAt.UtcDateTime;
        workbook.Properties.Modified=report.GeneratedAt.UtcDateTime;
        Overview(workbook,report,ct);
        Classification(workbook,report,students,ct);
        Versions(workbook,report,students,ct);
        Events(workbook,report,students,ct);
        Assessments(workbook,"測驗紀錄",report.QuizRecords,students,ct);
        Assessments(workbook,"一般作業紀錄",report.AssignmentRecords,students,ct);
        Information(workbook,report,ct);
        ct.ThrowIfCancellationRequested();
        using var stream=new MemoryStream();
        workbook.SaveAs(stream,new SaveOptions{EvaluateFormulasBeforeSaving=false,GenerateCalculationChain=false});
        ct.ThrowIfCancellationRequested();
        return stream.ToArray();
    }

    public static string FileName(CaseLearningExportReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var course=FileSegment(report.CourseTitle,"未命名課程",30);
        var assignment=FileSegment(report.AssignmentTitle,"未指定作業",30);
        var student=report.StudentId.HasValue?"_"+FileSegment(report.Students.FirstOrDefault(row=>row.Summary.Id==report.StudentId)?.Summary.StudentNumber,"學號未記錄",20):"";
        return $"個案分析_學習歷程_{course}_{assignment}{student}_{Taipei(report.GeneratedAt).ToString("yyyyMMdd_HHmmss",CultureInfo.InvariantCulture)}.xlsx";
    }
    private static string FileSegment(string? value,string fallback,int maxLength)
    {
        if(string.IsNullOrWhiteSpace(value))return fallback;
        // Apply the Windows + Linux forbidden characters regardless of host OS.
        var safe=new string(value.Select(character=>char.IsControl(character)||"/\\:*?\"<>|".Contains(character)?'_':character).ToArray()).Trim(' ','.','_');
        if(safe.Length>maxLength){var length=maxLength;if(char.IsHighSurrogate(safe[length-1]))length--;safe=safe[..length].TrimEnd(' ','.','_');}
        return safe.Length==0?fallback:safe;
    }

    private static void Overview(XLWorkbook workbook,CaseLearningExportReport report,CancellationToken ct)
    {
        List<string> headers=["學生ID","學號","學生姓名","作業","修課狀態","目前作業狀態","正式繳交次數","教師退回次數","A 版本數","B 版本數","C 版本數","D 版本數","總版本數","已分析版本數","未正式繳交版本數","最後作答時間","最後正式繳交時間","最後更新時間"];
        foreach(var (_,code) in Stages)headers.AddRange([$"{code} 最近分析版號",$"{code} 分類辨識數",$"{code} 有效分類數",$"{code} 分類涵蓋率"]);
        var sheet=Sheet(workbook,"班級學習歷程總覽",headers);var row=2;
        foreach(var student in report.Students)
        {
            var value=student.Summary;
            List<object?> cells=[value.Id,value.StudentNumber,value.DisplayName,report.AssignmentTitle,student.IsEnrolled?"修課中":"非目前修課學生",WorkStatus(value.Status),value.FormalSubmissionCount,value.ReturnCount];
            foreach(var (stage,_) in Stages)cells.Add(value.Stages.FirstOrDefault(item=>item.Stage==stage)?.VersionCount??0);
            cells.AddRange([value.TotalVersionCount,value.AnalyzedVersionCount,value.DraftVersionCount,student.LatestAttemptAt,student.LatestFormalSubmissionAt,value.LastUpdatedAt]);
            foreach(var (stage,_) in Stages)
            {
                var latest=value.Stages.FirstOrDefault(item=>item.Stage==stage)?.LatestAnalysis;
                cells.AddRange([latest?.Number,latest?.Identified,latest?.Total,Percentage(latest?.Percentage)]);
            }
            Row(sheet,row++,cells,ct);
        }
        Finish(sheet,row,headers.Count);
    }

    private static void Classification(XLWorkbook workbook,CaseLearningExportReport report,IReadOnlyDictionary<Guid,CaseLearningStudent> students,CancellationToken ct)
    {
        string[] headers=["學生ID","學號","學生姓名","作業","階段","版本ID","版號","AI 分析狀態","作答時間","分析完成時間","模型","規則版本","分類資料來源","分類辨識數","有效分類數","分類涵蓋率","辨識分類代碼","辨識分類名稱","未辨識分類代碼","未辨識分類名稱"];
        var sheet=Sheet(workbook,"各階段分類涵蓋統計",headers);var row=2;
        foreach(var version in report.Versions)
        {
            var student=Student(students,version.StudentId);var analysis=version.Analysis;var coverage=analysis.Coverage;var tags=version.Classification;
            Row(sheet,row++,[student.Id,student.StudentNumber,student.DisplayName,report.AssignmentTitle,Stage(analysis.Stage),analysis.Id,analysis.Number,AnalysisStatus(analysis),analysis.CreatedAt,analysis.CompletedAt,analysis.ModelName,analysis.RuleVersion,Basis(tags?.Basis),coverage?.Identified,coverage?.Total,Percentage(coverage?.Percentage),JoinTags(tags?.Identified,true),JoinTags(tags?.Identified,false),JoinTags(tags?.Missing,true),JoinTags(tags?.Missing,false)],ct);
        }
        Finish(sheet,row,headers.Length);
    }

    private static void Versions(XLWorkbook workbook,CaseLearningExportReport report,IReadOnlyDictionary<Guid,CaseLearningStudent> students,CancellationToken ct)
    {
        string[] headers=["學生ID","學號","學生姓名","作業","階段","版本ID","版號","作答時間","分析完成時間","AI 分析狀態","已刪除","刪除時間","模型","規則版本","內容關係","比較版本ID","比較版號","模型是否變更","曾納入正式繳交","分類辨識數","有效分類數","分類涵蓋率"];
        var sheet=Sheet(workbook,"階段版本歷程",headers);var row=2;
        foreach(var version in report.Versions)
        {
            var student=Student(students,version.StudentId);var analysis=version.Analysis;var coverage=analysis.Coverage;
            Row(sheet,row++,[student.Id,student.StudentNumber,student.DisplayName,report.AssignmentTitle,Stage(analysis.Stage),analysis.Id,analysis.Number,analysis.CreatedAt,analysis.CompletedAt,AnalysisStatus(analysis),YesNo(analysis.TrashedAt.HasValue),analysis.TrashedAt,analysis.ModelName,analysis.RuleVersion,Relation(analysis.ContentRelation),analysis.ComparedMessageId,analysis.ComparedNumber,analysis.ModelChanged.HasValue?YesNo(analysis.ModelChanged.Value):null,YesNo(version.IncludedInFormalPackage),coverage?.Identified,coverage?.Total,Percentage(coverage?.Percentage)],ct);
        }
        Finish(sheet,row,headers.Length);
    }

    private static void Events(XLWorkbook workbook,CaseLearningExportReport report,IReadOnlyDictionary<Guid,CaseLearningStudent> students,CancellationToken ct)
    {
        List<string> headers=["學生ID","學號","學生姓名","作業","事件ID","事件種類","正式繳交ID","正式繳交版次","正式繳交時間","事件時間","審閱時間"];
        foreach(var (_,code) in Stages)headers.AddRange([$"{code} 作答版本ID",$"{code} 作答版號"]);
        var sheet=Sheet(workbook,"作業繳交及審閱歷程",headers);var row=2;
        foreach(var item in report.Events)
        {
            var student=Student(students,item.StudentId);
            List<object?> cells=[student.Id,student.StudentNumber,student.DisplayName,report.AssignmentTitle,item.Id,EventKind(item.Kind),item.PackageId,item.FormalVersion,item.SubmittedAt,item.At,item.Kind is "returned" or "accepted"?item.At:null];
            foreach(var (stage,_) in Stages)
            {
                var reference=item.StageVersions.FirstOrDefault(value=>value.Stage==stage);
                cells.AddRange([reference?.MessageId,reference?.Number]);
            }
            Row(sheet,row++,cells,ct);
        }
        Finish(sheet,row,headers.Count);
    }

    private static void Assessments(XLWorkbook workbook,string name,IReadOnlyList<CaseLearningAssessmentRecord> records,IReadOnlyDictionary<Guid,CaseLearningStudent> students,CancellationToken ct)
    {
        string[] headers=["學生ID","學號","學生姓名","評量ID","評量名稱","評量類型","評量狀態","紀錄範圍","目前繳交狀態","繳交ID","正式版本ID","正式版本／檔案版次","累計正式繳交次數","繳交時間","已知更新時間","評分狀態","已保存分數","已公布分數","滿分","評分時間","成績公布時間","繳交小組"];
        var sheet=Sheet(workbook,name,headers);var row=2;
        foreach(var item in records)
        {
            var student=Student(students,item.StudentId);
            Row(sheet,row++,[student.Id,student.StudentNumber,student.DisplayName,item.AssessmentId,item.Title,AssessmentKind(item.Kind),ActivityStatus(item.ActivityStatus),AssessmentRecordKind(item.RecordKind),SubmissionStatus(item.SubmissionStatus),item.SubmissionId,item.RevisionId,item.RevisionNumber,item.SubmissionCount,item.SubmittedAt,item.UpdatedAt,GradingStatus(item.GradingStatus),item.Score,item.PublishedScore,item.MaxScore,item.GradedAt,item.ReleasedAt,item.GroupName],ct);
        }
        Finish(sheet,row,headers.Length);
    }

    private static void Information(XLWorkbook workbook,CaseLearningExportReport report,CancellationToken ct)
    {
        string[] headers=["項目","內容","說明"];var sheet=Sheet(workbook,"報表資訊及欄位說明",headers);var row=2;
        void Add(string label,object? value,string? explanation=null)=>Row(sheet,row++,[label,value,explanation],ct);
        Add("平台","CSMU e-Learning");Add("課程ID",report.CourseId);Add("課程名稱",report.CourseTitle);
        Add("作業ID",report.AssignmentId,"個案分析範圍；空白表示舊版／未指定作業，並非所有個案作業。新兩表的評量範圍另見下方說明。");Add("作業名稱",report.AssignmentTitle);
        Add("匯出範圍",report.StudentId.HasValue?"指定學生的全部 A／B／C／D 階段與版本":"目前課程及作業的所有符合條件學生，不限畫面分頁");
        Add("指定學生ID",report.StudentId);Add("姓名或學號篩選",report.Search);Add("作業狀態篩選",FilterStatus(report.Status));
        Add("日期篩選","未套用日期篩選，保留上述範圍全部歷程");Add("報表產生時間",report.GeneratedAt,"Asia/Taipei（UTC+8）；所有時間欄皆為 Excel 原生日期值。");
        Add("匯出學生數",report.Students.Count);Add("匯出版本數",report.Versions.Count);Add("匯出正式事件數",report.Events.Count);
        Add("匯出測驗紀錄列數",report.QuizRecords.Count);Add("匯出一般作業紀錄列數",report.AssignmentRecords.Count);
        Add("測驗及一般作業範圍","新兩表包含同課程、本次匯出名單學生的所有適用測驗與一般作業。","個案作業、繳交分組及狀態篩選用於決定個案範圍與學生名單，不用來限制新兩表的評量ID；個別匯出只含該學生。");
        Add("評量來源","測驗紀錄含線上測驗及正式考試；一般作業紀錄含線上作業、個人及小組 PDF 作業。","作業目錄可同時用於個案與一般評量；新兩表只計一般評量的繳交，不重計個案整份繳交或 AI 作答。無繳交資料的線下人工登分不列入。");
        Add("評量紀錄範圍","線上作業／測驗按已保存的正式繳交快照逐版列出；草稿與尚未作答另依目前狀態呈現。","正式考試及 PDF 只呈現可確認的目前紀錄，不推造已覆寫的歷史內容、逐版成績或缺少的時間。");
        Add("目前繳交狀態","此欄表示該繳交紀錄目前的狀態；正式版本列的版號、繳交時間及成績仍屬該列快照。","曾正式繳交後撤回的作業會保留正式版本列，並顯示目前已撤回，不把目前狀態誤作當時快照狀態。");
        Add("已知更新時間","依來源已有的保存、繳交、評分及公布時間取最新值；缺少來源紀錄時留白。","此欄不是完整異動時鐘。PDF 僅有可確認的繳交及評分時間，未另存的退回、公布或其他異動時間不推測。");
        Add("正式版本與檔案版次","線上作業／測驗使用正式快照ID與版號；PDF 版次是目前檔案版次，正式考試無獨立正式版號時留白。","不把儲存、編輯或評分的資料版本當成正式繳交版號。正式考試只能提交一次，已交次數為 1，草稿／尚未作答為 0；PDF 累計正式繳交次數留白。");
        Add("評量分數","已保存分數與已公布分數分欄，可能不同；空白表示未記錄，數值 0 表示已記錄零分。","分數為既有評量成績，與個案 AI 分類涵蓋率不同；匯出不新增 AI 評分。線上依正式快照，PDF 與正式考試依目前紀錄。正式考試沿原即時顯示分數，未保存的公布時間留白。");
        Add("小組作業歸屬","已繳交的小組 PDF 按繳交時保存的成員快照，逐位本次匯出學生列出。","保留當時小組名稱；目前分組變動不改寫已交歸屬。表中列數包含學生與正式版本，不能直接當成全班實際交卷份數。");
        Add("人數摘要範圍","以下人數摘要為本課程目前修課學生在指定作業的全班統計，不受名單篩選或個別學生匯出影響。","匯出學生數及明細列才反映本次篩選條件。");
        Add("修課學生總人數",report.Summary.Enrolled);Add("尚未繳交人數",report.Summary.Missing);Add("目前已繳交人數",report.Summary.Handed,"待審閱與已完成合計；摘要計數沿既有作業狀態定義。");Add("待審閱人數",report.Summary.PendingReview);Add("退回修改人數",report.Summary.Returned);Add("已完成人數",report.Summary.Completed);
        Add("用途說明",Notice);
        Add("名單範圍","全班匯出包含符合條件的目前修課學生；個別匯出亦可包含依原權限可讀的原修課學生。","未作答學生仍可出現在總覽；修課狀態依資料快照記錄。");
        Add("版本與修改","保存版本、內容修改及相同內容重新分析是不同概念；版本數包含等待、失敗及已刪除紀錄，增加不代表內容必然修改。","內容關係與比較版號沿現有紀錄，缺值留白，不推測學生學習進退。");
        Add("重新分析與重試","同一筆作答重試不增加保存版本；逐次重試的模型與時間若未另存，無法還原。","本報表不把保存版本數當成完整 AI 呼叫次數。");
        Add("最近有效分析","總覽的最近分析指已完成、有配對 AI 回饋且未刪除的最近版本。","可能不是最新作答；沒有有效分析時相關欄位留白。");
        Add("AI 分析狀態","已分析、等待回覆、回覆未完成依原版本狀態記錄；已完成但缺少配對結果時另行標示。","未分析或缺結果的分類數與比率留白；已分析且辨識為零則保留數值 0。");
        Add("分類涵蓋率","分類辨識數／該版本有效分類總數。","以系統既有結果輸出；Excel 存放數值比例並以 0.0% 顯示，不是正確率或成績；分母為零時比率留白。");
        Add("分類資料來源","優先使用版本分類快照；缺少快照時明示使用系統預設分類。","不將未辨識分類解讀為學生錯誤；有效分類與辨識數不在匯出器另行計算。");
        Add("正式繳交與草稿","正式繳交以整份 A／B／C／D package 計次；草稿、AI 分析及同一作答重試不算正式繳交。","舊單階段繳交不混入 A／B／C／D 正式次數。當時階段版號依精確紀錄輸出，歷史缺值留白，不改用最新版本。");
        Add("模型與規則","僅輸出已有紀錄的模型名稱與分類規則版本；缺值留白。","不匯出模型設定、提示詞版本、提示詞或任何憑證。");
        Add("資料內容","本檔僅含學習歷程、分類辨識及評量紀錄中繼資料與既有分數。","不含學生作答、題目、PDF 內容、AI 回饋、案例原文或教師評語全文。");
        Add("文字儲存","外部文字與學號以 Excel 文字值儲存，保留前導零，不建立公式或外部連結。","換行統一使用 LF；文字超出 Excel 容量或含非法字元時明確拒絕，不截斷內容。");
        Add("報表容量上限",$"{CaseLearningExportLimits.Students} 位學生、{CaseLearningExportLimits.Versions} 筆個案版本、{CaseLearningExportLimits.Events} 筆個案正式事件；測驗及一般作業各 {CaseLearningExportLimits.AssessmentRecords} 列。","超過任一上限明確拒絕匯出，不截斷資料。");
        sheet.Column(1).Width=26;sheet.Column(2).Width=85;sheet.Column(3).Width=85;
        sheet.Rows(2,row-1).Height=60;
        Finish(sheet,row,headers.Length);
    }

    private static IXLWorksheet Sheet(XLWorkbook workbook,string name,IReadOnlyList<string> headers)
    {
        var sheet=workbook.Worksheets.Add(name);sheet.RowHeight=24;sheet.ColumnWidth=20;
        for(var column=1;column<=headers.Count;column++)
        {
            Set(sheet.Cell(1,column),headers[column-1]);
            var header=headers[column-1];
            sheet.Column(column).Width=header.Contains("ID",StringComparison.Ordinal)?38:header.Contains("時間",StringComparison.Ordinal)?24:header.Contains("名稱",StringComparison.Ordinal)||header.Contains("代碼",StringComparison.Ordinal)?36:header=="模型"?36:20;
        }
        var top=sheet.Range(1,1,1,headers.Count);top.Style.Fill.BackgroundColor=XLColor.FromHtml("#096c64");top.Style.Font.FontColor=XLColor.White;top.Style.Font.Bold=true;top.Style.Alignment.WrapText=true;sheet.Row(1).Height=34;sheet.SheetView.FreezeRows(1);
        return sheet;
    }
    private static void Finish(IXLWorksheet sheet,int nextRow,int columns)
    {
        sheet.Range(1,1,Math.Max(1,nextRow-1),columns).SetAutoFilter();
        if(nextRow>2)sheet.Range(2,1,nextRow-1,columns).Style.Alignment.WrapText=true;
    }
    private static void Row(IXLWorksheet sheet,int row,IReadOnlyList<object?> values,CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if(row>ExcelRows)throw new CaseChatException(413,"匯出資料超過 Excel 工作表列數上限，未產生不完整報表。");
        for(var column=0;column<values.Count;column++)Set(sheet.Cell(row,column+1),values[column]);
    }
    private static void Set(IXLCell cell,object? value)
    {
        switch(value)
        {
            case null:return;
            case string text:
                // Excel XML readers normalize carriage returns; make LF explicit.
                text=text.Replace("\r\n","\n",StringComparison.Ordinal).Replace('\r','\n');
                ValidateText(text);cell.Style.NumberFormat.Format="@";cell.Style.IncludeQuotePrefix=true;
                // Value strips a leading apostrophe. Rich text preserves that literal
                // without adding another character beyond Excel's 32,767 limit.
                if(text.StartsWith('\''))cell.CreateRichText().AddText(text);else cell.Value=text;
                break;
            case Guid id:Set(cell,id.ToString());break;
            case DateTimeOffset at:cell.Value=Taipei(at);cell.Style.NumberFormat.Format="yyyy/mm/dd hh:mm:ss";break;
            case Percent ratio:cell.Value=(double)ratio.Value;cell.Style.NumberFormat.Format="0.0%";break;
            case int number:cell.Value=number;cell.Style.NumberFormat.Format="0";break;
            case decimal number:cell.Value=(double)number;cell.Style.NumberFormat.Format="0.##";break;
            default:throw new InvalidOperationException("Unsupported Excel metadata cell type.");
        }
    }
    private static DateTime Taipei(DateTimeOffset value)
    {
        DateTime local;
        try{local=value.ToOffset(TaipeiOffset).DateTime;}catch(ArgumentOutOfRangeException){throw new CaseChatException(422,"歷程時間超過 Excel 可呈現範圍，無法產生報表。");}
        if(local.Year<1900)throw new CaseChatException(422,"歷程時間超過 Excel 可呈現範圍，無法產生報表。");
        return DateTime.SpecifyKind(local,DateTimeKind.Unspecified);
    }
    private static void ValidateText(string? value)
    {
        if(value is null)return;
        if(value.Length>ExcelTextLength||value.Count(character=>character=='\n')>ExcelLineFeeds)
            throw new CaseChatException(413,"匯出欄位超過 Excel 文字容量上限，未截斷內容；請縮小或修正資料後再試。");
        try{XmlConvert.VerifyXmlChars(value);}catch(XmlException){throw new CaseChatException(422,"匯出欄位含有 Excel 無法呈現的字元，請修正資料後再試。");}
    }
    private static void CheckRows(int rows,int limit){if(rows>limit||rows>=ExcelRows)throw new CaseChatException(413,"匯出資料超過報表容量上限，請縮小範圍後再試；未截斷資料。");}
    private static CaseLearningStudent Student(IReadOnlyDictionary<Guid,CaseLearningStudent> students,Guid id)=>students.TryGetValue(id,out var student)?student:throw new CaseChatException(422,"匯出學生資料不完整，無法產生報表。");
    private static object? Percentage(decimal? value)=>value.HasValue?new Percent(value.Value/100m):null;
    private static string? JoinTags(IReadOnlyList<CaseLearningExportTag>? tags,bool codes)=>tags is null?null:string.Join("\n",tags.Select(tag=>codes?tag.Code:tag.Label));
    private static string YesNo(bool value)=>value?"是":"否";
    private static string Stage(string value)=>value switch{"premorbid"=>"A 病前功能","illnessCourse"=>"B 疾病病程","functionalAssessment"=>"C 功能評估結果","psychosocial"=>"D 心理社會條件",_=>"階段未記錄"};
    private static string WorkStatus(string value)=>value switch{"missing"=>"尚未繳交","submitted"=>"待審閱","returned"=>"退回修改","accepted"=>"已完成",_=>"狀態未記錄"};
    private static string EventKind(string value)=>value switch{"submitted"=>"正式繳交","resubmitted"=>"重新繳交","returned"=>"退回修改","accepted"=>"確認完成",_=>"事件未記錄"};
    private static string FilterStatus(string value)=>value switch{"all"=>"全部","hasSubmission"=>"已繳交作業",_=>WorkStatus(value)};
    private static string AnalysisStatus(CaseLearningAnalysis value)=>value.Status switch{"completed" when value.Coverage is null=>"已完成但缺少分析結果","completed"=>"已分析","pending"=>"等待回覆",_=>"回覆未完成"};
    private static string? Basis(string? value)=>value switch{"snapshot"=>"版本分類快照","defaults-fallback"=>"系統預設分類（歷史快照缺漏）",null=>null,_=>"分類來源未記錄"};
    private static string Relation(string value)=>value switch{"initial"=>"首次作答","revised"=>"修改內容","unchanged"=>"相同內容再次送出／分析","repeated"=>"與更早版本相同內容","different"=>"內容與前版不同",_=>"內容關係未記錄"};
    private static string AssessmentKind(string value)=>value switch{"quiz"=>"線上測驗","assignment"=>"線上作業","exam"=>"正式考試","report_individual"=>"個人 PDF 作業","report_group"=>"小組 PDF 作業",_=>"評量類型未記錄"};
    private static string ActivityStatus(string value)=>value switch{"draft"=>"草稿","published"=>"已發布","closed"=>"已關閉",_=>"評量狀態未記錄"};
    private static string AssessmentRecordKind(string value)=>value switch{"formal_revision"=>"正式繳交版本","current"=>"目前紀錄","not_started"=>"尚無作答紀錄",_=>"紀錄範圍未記錄"};
    private static string SubmissionStatus(string value)=>value switch{"not_started"=>"尚未作答","started"=>"已開始作答","draft"=>"草稿","submitted"=>"已繳交","returned"=>"退回修改","withdrawn"=>"已撤回",_=>"繳交狀態未記錄"};
    private static string GradingStatus(string value)=>value switch{"ungraded"=>"尚未評分","pending_essay"=>"申論題待評分","auto_scored"=>"已自動評分","draft"=>"評分草稿","released"=>"已公布","released_with_draft"=>"已公布，另有評分草稿",_=>"評分狀態未記錄"};
}
