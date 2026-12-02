using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Json;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace AiTeachingAssistant.Controllers;

[ApiController,Authorize,Route("api/case-dashboard")]
public sealed class CaseDashboardController(NpgsqlDataSource source,LearnerExperience experience):ControllerBase
{
    [HttpGet("teaching-summary")]
    public async Task<IActionResult> TeachingSummary(CancellationToken ct,[FromQuery]Guid? courseId=null,
        [FromQuery]string? term=null,[FromQuery]string? year=null,[FromQuery]string? semester=null)
    {
        await using var cmd=source.CreateCommand("WITH "+CaseDashboardProjection.Eligible+CaseDashboardProjection.Tasks+
            CaseDashboardProjection.TeachingSummary+
            " SELECT (SELECT count(*) FROM ordinary_pending),(SELECT count(*) FROM case_tasks),"+
            " (SELECT count(*) FROM unanswered_questions),(SELECT ("+CaseDashboardProjection.Payload+
            ")->>'url' FROM case_tasks x ORDER BY x.occurred_at DESC,x.event_key LIMIT 1)");
        CaseDashboardProjection.Bind(cmd,Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),"teaching",experience.Requested,courseId,term,year,semester);
        await using var reader=await cmd.ExecuteReaderAsync(ct);await reader.ReadAsync(ct);
        return Ok(new TeachingDashboardSummary(reader.GetInt64(0),reader.GetInt64(1),reader.GetInt64(2),reader.IsDBNull(3)?null:reader.GetString(3)));
    }
    [HttpGet("activities")]
    public Task<IActionResult> Activities(CancellationToken ct,[FromQuery,Range(1,100000)]int page=1,[FromQuery,Range(1,50)]int pageSize=5,
        [FromQuery]string view="all",[FromQuery]Guid? courseId=null,[FromQuery]string? term=null,[FromQuery]string? year=null,[FromQuery]string? semester=null)
        =>Read(false,ct,page,pageSize,view,courseId,term,year,semester);
    [HttpGet("tasks")]
    public Task<IActionResult> Tasks(CancellationToken ct,[FromQuery,Range(1,100000)]int page=1,[FromQuery,Range(1,50)]int pageSize=5,
        [FromQuery]string view="all",[FromQuery]Guid? courseId=null,[FromQuery]string? term=null,[FromQuery]string? year=null,[FromQuery]string? semester=null)
        =>Read(true,ct,page,pageSize,view,courseId,term,year,semester);
    private async Task<IActionResult> Read(bool tasks,CancellationToken ct,int page,int pageSize,string view,Guid? course,string? term,string? year,string? semester)
    {
        if(view is not ("all" or "student" or "teaching")||page<1||page>100000||pageSize<1||pageSize>50)return BadRequest();
        var relation=tasks?"case_tasks":"case_events";
        var sql="WITH "+CaseDashboardProjection.Eligible+(tasks?CaseDashboardProjection.Tasks:CaseDashboardProjection.Events)+
            ", page_items AS (SELECT "+CaseDashboardProjection.Payload+" payload,x.occurred_at,x.event_key FROM "+relation+" x ORDER BY occurred_at DESC,event_key LIMIT $8 OFFSET $9) "+
            "SELECT jsonb_build_object('items',COALESCE((SELECT jsonb_agg(payload ORDER BY occurred_at DESC,event_key) FROM page_items),'[]'::jsonb),'total',(SELECT count(*) FROM "+relation+")"+
            (tasks?",'firstTaskUrl',(SELECT ("+CaseDashboardProjection.Payload+")->>'url' FROM case_tasks x ORDER BY occurred_at DESC,event_key LIMIT 1)":"")+
            ")";
        await using var cmd=source.CreateCommand(sql);
        CaseDashboardProjection.Bind(cmd,Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),view,experience.Requested,course,term,year,semester);
        cmd.Parameters.AddWithValue(pageSize);cmd.Parameters.AddWithValue((page-1)*pageSize);
        using var document=JsonDocument.Parse((string)(await cmd.ExecuteScalarAsync(ct))!);var data=document.RootElement;
        var total=data.GetProperty("total").GetInt64();return Ok(new{items=data.GetProperty("items").Clone(),total,page,pageSize,hasMore=(long)page*pageSize<total,
            firstTaskUrl=tasks?data.GetProperty("firstTaskUrl").GetString():null});
    }
}
