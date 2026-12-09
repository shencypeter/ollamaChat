using AiTeachingAssistant.Models;
using Npgsql;

namespace AiTeachingAssistant.Services;

public sealed partial class CaseAnalysisChat
{
    public async Task<IReadOnlyList<CaseLearningAssignment>> LearningAssignments(Guid course,Guid actor,CancellationToken ct)
    {
        var access=await WithAssignment(null).Access(course,actor,false,ct);
        var result=new List<CaseLearningAssignment>();
        await using var cmd=source.CreateCommand("""
            SELECT id,title,status,($3 OR status='published' AND (opens_at IS NULL OR opens_at<=$2) AND (due_at IS NULL OR due_at>=$2))
            FROM assignments WHERE course_id=$1 AND submission_mode='individual' AND ($3 OR status<>'draft')
            ORDER BY created_at,id
            """);
        Add(cmd,course,clock.GetUtcNow(),access.Practice);
        await using(var row=await cmd.ExecuteReaderAsync(ct))
            while(await row.ReadAsync(ct))result.Add(new(row.GetGuid(0),row.GetString(1),row.GetString(2),access.Status=="active"&&row.GetBoolean(3)));
        await WithAssignment(null).Access(course,actor,false,ct);
        return result;
    }

    private async Task<string> LearningAssignmentTitle(NpgsqlConnection conn,Guid course,CancellationToken ct)
    {
        if(AssignmentId is null)return "舊版／未指定作業";
        await using var cmd=new NpgsqlCommand("SELECT title FROM assignments WHERE course_id=$1 AND id=$2 AND submission_mode='individual'",conn);
        Add(cmd,course,AssignmentId.Value);
        return await cmd.ExecuteScalarAsync(ct) as string??throw new CaseChatException(404,"找不到本課指定作業。");
    }
}
