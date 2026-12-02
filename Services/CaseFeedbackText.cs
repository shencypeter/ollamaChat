using System.Text.Json;
using System.Text.RegularExpressions;
using AiTeachingAssistant.Models;
namespace AiTeachingAssistant.Services;

// Mechanical presentation checks only: never score clinical correctness or
// remove repetitions from a model response and pretend it wrote a better one.
public static class CaseFeedbackText
{
    public static bool Applies(AnalysisStage? stage,int characters)=>stage==AnalysisStage.IllnessCourse&&characters>=1000;
    public static bool RequiresRepair(string text,bool legacyCodeListCheck=true)
    {
        var clauses=Regex.Split(text,"[，,。！？!?；;\\r\\n]+",RegexOptions.None,TimeSpan.FromMilliseconds(100)).Select(s=>s.Trim()).Where(s=>s.Length>=8);
        var repeated=clauses.GroupBy(s=>s,StringComparer.Ordinal).Where(g=>g.Count()>=4).Sum(g=>g.Key.Length*g.Count());
        return repeated>0&&repeated*2>=text.Count(c=>!char.IsWhiteSpace(c))
            ||legacyCodeListCheck&&Regex.Matches(text,"→\\s*[A-D][1-7]",RegexOptions.None,TimeSpan.FromMilliseconds(100)).Count>=3;
    }
    public static void EnsureAcceptable(string feedback,bool legacyCodeListCheck=true)
    {
        if(!RequiresRepair(feedback,legacyCodeListCheck))return;
        if(!legacyCodeListCheck)throw new CaseChatException(502,"AI 評語出現大量重複，未當成正常回饋保存；原作答已保留。",new("feedback_repetition","B長篇評語仍出現機械重複，已停止重整。"));
        throw new CaseChatException(502,"AI 評語出現大量重複或編碼清單，未當成正常回饋保存；原作答已保留。",new("feedback_repetition","B長篇評語仍出現機械重複或逐項編碼配對；已停止重整，沒有保存不適用的assistant回饋。"));
    }
    public static JsonElement Schema=>JsonSerializer.SerializeToElement(new{type="object",additionalProperties=false,required=new[]{"feedback"},properties=new{feedback=new{type="string",minLength=1,maxLength=360}}});
    public static IReadOnlyList<OllamaMessage> RepairRequest(string original,IReadOnlyList<CaseTextAnnotation> annotations,string? teachingPrompt=null)
    {
        var codes=annotations.SelectMany(a=>a.Codes).Distinct().ToArray();var phases=codes.Select(c=>c[..1]).Distinct().ToArray();
        var relation=teachingPrompt is not null?string.Join("、",phases):phases.Length==0?"沒有有效分類標註，不斷定是否錯置。":phases.All(p=>p=="B")?"分類碼都屬B，與目前B同階段；子碼不是新階段。":phases.Contains("B")?"辨識結果包含B及其他階段，需分開說明，不能概括整份錯置。":"辨識結果屬"+string.Join("、",phases)+"，與目前B不同。";
        var system=teachingPrompt is null?CaseChatPrompts.DefaultRepairSystem:CaseChatPrompts.CustomRepairSystem(teachingPrompt);
        return [new("system",system),
            new("user",JsonSerializer.Serialize(new{currentPhase="B",phaseRelation=relation,recognizedAnnotations=annotations.Select(a=>new{a.Text,a.Codes,a.Status}),answerText=original},new JsonSerializerOptions{Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping}))];
    }
    public static string ParseRepair(string response)
    {
        try{
            using var doc=JsonDocument.Parse(response,new(){MaxDepth=8});var root=doc.RootElement;
            if(root.ValueKind==JsonValueKind.Object&&root.EnumerateObject().Count()==1&&root.TryGetProperty("feedback",out var field)&&field.ValueKind==JsonValueKind.String&&field.GetString() is {Length:>0 and <=360} text&&!string.IsNullOrWhiteSpace(text))return text;
        }catch(JsonException){}
        throw new CaseChatException(502,"AI 重整評語格式不完整，原作答已保留，可重新送出分析。",new("feedback_format","評語重整未回傳唯一且有效的feedback文字欄位；沒有保存不完整回饋。"));
    }
}
