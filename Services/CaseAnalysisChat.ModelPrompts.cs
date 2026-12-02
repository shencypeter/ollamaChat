using AiTeachingAssistant.Models;
using Npgsql;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public async Task<CaseModelPromptResponse> ReadModelPrompts(Guid course, Guid actor, string stage, string profile, CancellationToken ct)
    {
        stage = CaseTeachingRules.StageKey(stage);
        profile = CaseModelPrompts.ProfileKey(profile);
        return CaseModelPrompts.Effective(stage, profile, await Rules(course, actor, ct));
    }

    public async Task<CaseModelPromptResponse> SaveModelPrompts(Guid course, Guid actor, string stage, string profile, CaseModelPromptInput input, CancellationToken ct)
    {
        stage = CaseTeachingRules.StageKey(stage);
        profile = CaseModelPrompts.ProfileKey(profile);
        await using var conn = await source.OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        var access = await Access(conn, course, actor, false, false, ct);
        if (access.Role != "teacher") throw new CaseChatException(403, "只有本課教師可維護模型提示詞。");
        if (access.Status != "active") throw new CaseChatException(409, "只有進行中的課程可修改模型提示詞。");
        await using (var gate = new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended($1,741026042))", conn))
        {
            Add(gate, course.ToString());
            await gate.ExecuteNonQueryAsync(ct);
        }
        var previous = await ReadRules(conn, course, ct);
        if (input.ExpectedVersion != previous.Version) throw new CaseChatException(409, "分類及教學設定已有新版本，請重新載入後再儲存。");
        var saved = new Dictionary<string, CaseModelPrompt>(previous.ModelPrompts, StringComparer.Ordinal);
        var key = CaseModelPrompts.Key(stage, profile);
        if (input.UseDefault) saved.Remove(key);
        else saved[key] = CaseModelPrompts.Validate(input.TeachingPrompt, input.ClassificationPrompt);
        var version = checked(previous.Version + 1);
        var at = clock.GetUtcNow();
        var updated = previous with { Version = version, UpdatedAt = at, UpdatedBy = actor, ModelPrompts = saved };
        if (!input.UseDefault)
        {
            var selected = profile == modelOptions.Value.Profile ? new CaseChatModelChoice(profile, modelOptions.Value, chatOptions.Value)
                : models?.Select(profile).Choice ?? throw new CaseChatException(503, "此環境暫時無法載入選定模型的容量設定。");
            var analysisStage = Stage(stage);
            OllamaClient.ValidateCasePromptBudget(CaseModelPrompts.Compose(analysisStage, profile, updated), analysisStage, selected.Limits, selected.Options);
        }
        await InsertRuleVersion(conn, course, version, previous.Definitions, at, actor, previous.TeachingGuidance, previous.CatalogVersion, saved, ct);
        await using (var audit = new NpgsqlCommand("""
            INSERT INTO audit_events(actor_user_id,entity_type,entity_id,action,metadata)
            VALUES($1,'courses',$2,'course.case_model_prompt',jsonb_build_object('version',$3::integer,'previousVersion',$4::integer,'stage',$5::text,'modelProfile',$6::text,'usingDefault',$7::boolean))
            """, conn))
        {
            Add(audit, actor, course, version, previous.Version, stage, profile, input.UseDefault);
            await audit.ExecuteNonQueryAsync(ct);
        }
        await tx.CommitAsync(ct);
        return CaseModelPrompts.Effective(stage, profile, updated);
    }
}
