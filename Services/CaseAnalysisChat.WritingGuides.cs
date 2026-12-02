using AiTeachingAssistant.Models;
using Npgsql;
namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public async Task<IReadOnlyDictionary<string,CaseStageWritingGuide>> WritingGuides(Guid course,Guid actor,CancellationToken ct)
    {
        await using var conn=await source.OpenConnectionAsync(ct);await Access(conn,course,actor,false,false,ct);
        var rules=await ReadRules(conn,course,ct);
        return CaseTeachingGuidance.EmptyMap.ToDictionary(p=>p.Key,p=>rules.TeachingGuidance[p.Key].WritingGuide??CaseWritingGuidance.Default(p.Key),StringComparer.Ordinal);
    }
    public async Task<CaseClassificationRuleSet> SaveWritingGuide(Guid course,Guid actor,string stage,CaseWritingGuideInput input,CancellationToken ct)
    {
        stage=CaseTeachingRules.StageKey(stage);var guide=CaseWritingGuidance.Validate(input.Guide);
        await using var conn=await source.OpenConnectionAsync(ct);await using var tx=await conn.BeginTransactionAsync(ct);
        var access=await Access(conn,course,actor,false,false,ct);
        if(access.Role!="teacher")throw new CaseChatException(403,"只有本課教師可維護階段說明。");
        if(access.Status=="archived")throw new CaseChatException(409,"封存課程不可修改階段說明。");
        await using(var gate=new NpgsqlCommand("SELECT pg_advisory_xact_lock(hashtextextended($1,741026042))",conn)){Add(gate,course.ToString());await gate.ExecuteNonQueryAsync(ct);}
        var previous=await ReadRules(conn,course,ct);
        if(input.ExpectedVersion!=previous.Version)throw new CaseChatException(409,"分類及教學設定已有新版本，請重新載入後再儲存。");
        var saved=CaseTeachingRules.Normalize(previous.TeachingGuidance).ToDictionary(p=>p.Key,p=>p.Value,StringComparer.Ordinal);saved[stage]=saved[stage] with{WritingGuide=guide};
        var version=checked(previous.Version+1);var at=clock.GetUtcNow();
        await InsertRuleVersion(conn,course,version,previous.Definitions,at,actor,saved,previous.CatalogVersion,previous.ModelPrompts,ct);
        await using(var audit=new NpgsqlCommand("INSERT INTO audit_events(actor_user_id,entity_type,entity_id,action,metadata) VALUES($1,'courses',$2,'course.case_writing_guide',jsonb_build_object('version',$3::integer,'previousVersion',$4::integer,'stage',$5::text))",conn))
        {Add(audit,actor,course,version,previous.Version,stage);await audit.ExecuteNonQueryAsync(ct);}
        await tx.CommitAsync(ct);return new(version,previous.Definitions,at,actor){TeachingGuidance=saved,CatalogVersion=previous.CatalogVersion,ModelPrompts=previous.ModelPrompts};
    }
}
