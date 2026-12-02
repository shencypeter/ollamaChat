using System.Security.Claims;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AiTeachingAssistant.Controllers;

[ApiController,Authorize,Route("api/courses/{course:guid}/case-analysis/rules")]
public sealed class CaseClassificationRulesController(CaseAnalysisChat workflow,LearnerExperience experience):ControllerBase
{
    private Guid Actor=>Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private async Task<IActionResult> Run<T>(Func<Task<T>> action)
    {
        try
        {
            if(experience.IsPractice)throw new CaseChatException(403,"學生視角預覽不可查看或維護分類設定。");
            return Ok(await action());
        }
        catch(CaseChatException e){return StatusCode(e.StatusCode,new{error=e.Message});}
    }
    [HttpGet] public Task<IActionResult> Read(Guid course,CancellationToken ct)=>Run(()=>workflow.Rules(course,Actor,ct));
    [HttpPut,RequestSizeLimit(64*1024)] public Task<IActionResult> Save(Guid course,CaseClassificationRulesInput input,CancellationToken ct)=>Run(()=>workflow.SaveRules(course,Actor,input,ct));
    [HttpPut("teaching/{stage}"),RequestSizeLimit(64*1024)] public Task<IActionResult> SaveTeaching(Guid course,string stage,CaseTeachingGuidanceInput input,CancellationToken ct)=>Run(()=>workflow.SaveTeachingGuidance(course,Actor,stage,input,ct));
    [HttpPut("guidance/{stage}"),RequestSizeLimit(64*1024)] public Task<IActionResult> SaveGuide(Guid course,string stage,CaseWritingGuideInput input,CancellationToken ct)=>Run(()=>workflow.SaveWritingGuide(course,Actor,stage,input,ct));
    [HttpGet("prompts/{stage}/{profile}")] public Task<IActionResult> ReadPrompts(Guid course,string stage,string profile,CancellationToken ct)=>Run(()=>workflow.ReadModelPrompts(course,Actor,stage,profile,ct));
    [HttpPut("prompts/{stage}/{profile}"),RequestSizeLimit(160*1024)] public Task<IActionResult> SavePrompts(Guid course,string stage,string profile,CaseModelPromptInput input,CancellationToken ct)=>Run(()=>workflow.SaveModelPrompts(course,Actor,stage,profile,input,ct));
}
