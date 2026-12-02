using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Options;

namespace AiTeachingAssistant.Services;

public static class CaseModelPrompts
{
    private const int MaximumCharacters = 12000, MaximumUtf8Bytes = 48000, MaximumStoredBytes = 500 * 1024;
    private const string SnapshotHeading = "本課模型提示詞\n";
    private const string TeachingHeading = "本課教師教學與回饋指示 ";
    private const string ClassificationHeading = "\n\n本課教師分類與標註指示 ";
    private static readonly UTF8Encoding Utf8 = new(false, true);
    private static readonly JsonSerializerOptions StorageJson = new(JsonSerializerDefaults.Web) { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    private static readonly string[] TransportControls =
        ["<|im_start|>", "<|im_end|>", "<|endoftext|>", "<|begin_of_text|>", "<|end_of_text|>",
         "<|start_header_id|>", "<|end_header_id|>", "<|eot_id|>", "<|eom_id|>", "[INST]", "[/INST]", "<<SYS>>", "<</SYS>>"];

    internal static string ProfileKey(string profile) => OllamaOptions.ProfileNames.Contains(profile, StringComparer.Ordinal)
        ? profile : throw new CaseChatException(400, "請選擇已設定的模型。");
    internal static string Key(string stage, string profile) => stage + "/" + profile;

    public static CaseModelPrompt Validate(string? teaching, string? classification) => new(ValidateField(teaching), ValidateField(classification));
    private static string ValidateField(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > MaximumCharacters || value.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t'))
            || TransportControls.Any(marker => value.Contains(marker, StringComparison.Ordinal)))
            throw InvalidField();
        try { if (Utf8.GetByteCount(value) > MaximumUtf8Bytes) throw InvalidField(); }
        catch (EncoderFallbackException) { throw InvalidField(); }
        return value;
    }
    private static CaseChatException InvalidField() => new(400, "提示詞兩欄皆須填寫，每欄最多 12,000 字元及 48,000 UTF-8 bytes，只允許換行與 Tab 控制字元，且不可包含模型傳輸標記。");

    internal static string Serialize(IReadOnlyDictionary<string, CaseModelPrompt> overrides)
    {
        var json = JsonSerializer.Serialize(overrides, StorageJson);
        if (Utf8.GetByteCount(json) > MaximumStoredBytes) throw new CaseChatException(400, "本課全部模型提示詞合計超過保存上限，請縮短部分提示詞後再儲存。");
        return json;
    }

    internal static CaseModelPromptResponse Effective(string stage, string profile, CaseClassificationRuleSet rules)
    {
        var usingDefault = !rules.ModelPrompts.TryGetValue(Key(stage, profile), out var prompt);
        prompt ??= CaseChatPrompts.EditableDefaults(AnalysisStageCatalog.All.Single(item => item.Key == stage).Stage);
        return new(rules.Version, stage, profile, prompt.TeachingPrompt, prompt.ClassificationPrompt, usingDefault);
    }

    public static string Compose(AnalysisStage stage, string profile, CaseClassificationRuleSet rules)
    {
        var definitions=CaseClassificationRules.ResolveDescriptions(rules.Definitions);
        string prompt;
        if (rules.ModelPrompts.TryGetValue(Key(AnalysisStageCatalog.Get(stage).Key, profile), out var saved))
        {
            var catalog = CaseClassificationRules.Catalog(rules.CatalogVersion, definitions,includeDefaultDescriptions:true);
            prompt = SnapshotHeading + Section(TeachingHeading, saved.TeachingPrompt) + Section(ClassificationHeading, saved.ClassificationPrompt)
                + "\n\n" + CaseChatPrompts.ProtectedSystem(stage, catalog);
        }
        else
            prompt = CaseClassificationRules.Prompt(stage, rules.CatalogVersion, definitions,includeDefaultDescriptions:true);
        return CaseTeachingRules.Append(prompt, stage, rules.TeachingGuidance);
    }

    // Include field lengths so permitted teacher text can contain arbitrary headings
    // or legacy supplement markers without changing where repair reads the snapshot.
    private static string Section(string heading, string text) => heading + text.Length.ToString(CultureInfo.InvariantCulture) + "\n" + text;
    internal sealed record Snapshot(string TeachingPrompt, string ProtectedTail);
    internal static bool IsCustomSnapshot(string? snapshot) => snapshot?.StartsWith(SnapshotHeading, StringComparison.Ordinal) == true;
    internal static Snapshot? ReadSnapshot(string? snapshot)
    {
        if (!IsCustomSnapshot(snapshot)) return null;
        var teaching = ReadSection(snapshot.AsSpan(SnapshotHeading.Length), TeachingHeading, out var tail);
        ReadSection(tail, ClassificationHeading, out var protectedTail);
        return new(teaching.ToString(), protectedTail.ToString());
    }
    private static ReadOnlySpan<char> ReadSection(ReadOnlySpan<char> text, string heading, out ReadOnlySpan<char> tail)
    {
        if (!text.StartsWith(heading, StringComparison.Ordinal)) throw new InvalidOperationException("Invalid case prompt snapshot heading.");
        var lengthText = text[heading.Length..];
        var newline = lengthText.IndexOf('\n');
        if (newline < 0 || !int.TryParse(lengthText[..newline], NumberStyles.None, CultureInfo.InvariantCulture, out var length)
            || length < 1 || length > lengthText.Length - newline - 1)
            throw new InvalidOperationException("Invalid case prompt snapshot length.");
        var body = lengthText[(newline + 1)..];
        tail = body[length..];
        return body[..length];
    }
}
