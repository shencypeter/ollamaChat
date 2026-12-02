using System.Text.Json;
using AiTeachingAssistant.Models;
namespace AiTeachingAssistant.Services;

// The same reviewed-source note and writing directions are bundled into Vue.
// These directions never add coding rules or constitute case evidence.
public static class CaseWritingGuidance
{
    private static readonly JsonDocument Document=Load();
    private static JsonDocument Load()
    {
        using var stream=typeof(CaseWritingGuidance).Assembly.GetManifestResourceStream("AiTeachingAssistant.Configuration.CaseAnalysis.stage-guidance.json")
            ??throw new InvalidOperationException("Missing phase writing guidance.");
        return JsonDocument.Parse(stream);
    }
    public static CaseStageWritingGuide Default(string stage)
    {
        CaseTeachingRules.StageKey(stage);
        var guide=Document.RootElement.GetProperty("stages").EnumerateArray().Single(g=>g.GetProperty("key").GetString()==stage);
        return new(guide.GetProperty("coreQuestion").GetString()!,guide.GetProperty("description").GetString()!,
            Array.AsReadOnly(guide.GetProperty("topics").EnumerateArray().Select(t=>t.GetString()!).ToArray()),guide.GetProperty("writingFocus").GetString()!);
    }
    public static CaseStageWritingGuide Validate(CaseStageWritingGuide? guide)
    {
        static CaseChatException Invalid()=>new(400,"階段說明各欄均須填寫；核心問題最多 300 字，說明與撰寫重點各 2,000 字，參考面向為 1 至 20 項、每項最多 200 字，合計最多 16,000 UTF-8 bytes，且不可包含無效或控制字元。");
        static bool Valid(string? text,int length)=>!string.IsNullOrWhiteSpace(text)&&text.Length<=length&&!text.Any(c=>char.IsControl(c)&&c is not ('\r' or '\n' or '\t'));
        if(guide is null||!Valid(guide.CoreQuestion,300)||!Valid(guide.Description,2000)||!Valid(guide.WritingFocus,2000)
            ||guide.Topics is null||guide.Topics.Count is <1 or >20||guide.Topics.Any(t=>!Valid(t,200)))throw Invalid();
        try{if(new System.Text.UTF8Encoding(false,true).GetByteCount(guide.CoreQuestion+guide.Description+guide.WritingFocus+string.Concat(guide.Topics))>16000)throw Invalid();}
        catch(System.Text.EncoderFallbackException){throw Invalid();}
        return guide with{Topics=Array.AsReadOnly(guide.Topics.ToArray())};
    }
    public static string ReviewRequirements(AnalysisStage? stage)
    {
        if(stage is null||stage==AnalysisStage.GeneralChat)return "";
        var key=AnalysisStageCatalog.Get(stage.Value).Key;
        var guide=Document.RootElement.GetProperty("stages").EnumerateArray().Single(g=>g.GetProperty("key").GetString()==key);
        return "\n階段指引（尚待與原始教材核對；不是案例事實或必填清單）："
            +guide.GetProperty("coreQuestion").GetString()+(stage==AnalysisStage.IllnessCourse?"":" "+guide.GetProperty("description").GetString())
            +" 參考面向："+string.Join("、",guide.GetProperty("topics").EnumerateArray().Select(t=>t.GetString()))
            +"。撰寫重點："+guide.GetProperty("writingFocus").GetString()
            +" 不新增分類碼或覆寫課內規則；不能據此判定學生遺漏。";
    }
}
