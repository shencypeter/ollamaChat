using AiTeachingAssistant.Models;
using Npgsql;
using NpgsqlTypes;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public Guid? AssignmentId=>assignmentId;
    public CaseAnalysisChat WithAssignment(Guid? id)=>new(source,provider,modelOptions,chatOptions,clock,models,id);

    // NULL is the legacy scope, never a wildcard over every assignment.
    // Bind after the existing arguments so each query keeps its positional parameters.
    private void Scoped(NpgsqlCommand cmd,params object[] values)
    {
        Add(cmd,values);
        if(!cmd.CommandText.Contains("@caseAssignment",StringComparison.Ordinal))
            throw new InvalidOperationException("Scoped query requires an assignment parameter.");
        cmd.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Uuid,Value=(object?)assignmentId??DBNull.Value});
        cmd.CommandText=cmd.CommandText.Replace("@caseAssignment","$"+cmd.Parameters.Count,StringComparison.Ordinal);
    }

    private string ScopeLock(string key)=>assignmentId is {} id?key+":"+id.ToString("D"):key;

    private async Task<CaseChatAccess> AssignmentAccess(NpgsqlConnection conn,Guid course,CaseChatAccess access,bool write,CancellationToken ct)
    {
        if(assignmentId is not {} assignment)return access;
        await using var cmd=new NpgsqlCommand("""
            SELECT status,opens_at,due_at FROM assignments
            WHERE id=$1 AND course_id=$2 AND submission_mode='individual' FOR SHARE
            """,conn);
        Add(cmd,assignment,course);
        await using var row=await cmd.ExecuteReaderAsync(ct);
        if(!await row.ReadAsync(ct))throw new CaseChatException(404,"找不到本課可存取的個案作業。");
        var status=row.GetString(0);var now=clock.GetUtcNow();
        var open=status=="published"&&(row.IsDBNull(1)||row.GetFieldValue<DateTimeOffset>(1)<=now)
            &&(row.IsDBNull(2)||row.GetFieldValue<DateTimeOffset>(2)>=now);
        if(access.Role=="student"){
            if(status=="draft")throw new CaseChatException(404,"找不到本課可存取的個案作業。");
            if(write&&!open)throw new CaseChatException(409,"此作業目前未開放作答或已截止；既有紀錄仍可查閱。");
        }
        return access with{AssignmentOpen=open};
    }

    private void RequireLegacyScope()
    {
        if(assignmentId.HasValue)throw new CaseChatException(404,"舊版單階段繳交不屬於此作業範圍。");
    }
}
