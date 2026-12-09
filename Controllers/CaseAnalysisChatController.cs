using System.Security.Claims;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Options;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace AiTeachingAssistant.Controllers;

[ApiController,Authorize,Route("api/courses/{course:guid}/case-analysis")]
public sealed class CaseAnalysisChatController(CaseAnalysisChat workflow,RawChatSessions raw,IOllamaClient provider,IOptions<OllamaOptions> model,IOptions<CaseChatOptions> options,LearnerExperience experience,OllamaRequestInspection? inspection=null,ICaseChatModels? models=null):ControllerBase
{
    private Guid Actor=>Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private CaseAnalysisChat ScopedWorkflow
    {
        get
        {
            if(!Request.Query.TryGetValue("assignmentId",out var values))return workflow;
            if(values.Count!=1||!Guid.TryParse(values[0],out var id)||id==Guid.Empty)throw new CaseChatException(400,"作業識別碼無效。");
            return workflow.WithAssignment(id);
        }
    }
    private void LearningTeacherView()
    {
        if(experience.IsPractice)throw new CaseChatException(403,"學生視角不能查看教師學習歷程統計。");
    }
    private bool Administrator=>User.Identity?.IsAuthenticated==true&&User.IsInRole(PortalRoles.Administrator);
    private bool Engineering=>Administrator&&Request.Query.TryGetValue("engineering",out var value)&&value.Count==1&&bool.TryParse(value[0],out var enabled)&&enabled;
    private void RequireRawUser(){if(User.Identity?.IsAuthenticated!=true)throw new CaseChatException(403,"請先登入後使用 AI 對話測試。");}
    private async Task<IActionResult> Run(Func<Task<object>> action,Guid? failureCourse=null,CancellationToken ct=default)
    {
        try{return Ok(await action());}
        catch(CaseChatException error)
        {
            if(failureCourse.HasValue)
            {
                try
                {
                    // Recheck course role after the failing call; platform role alone
                    // cannot expose diagnostics or a captured request in student POV.
                    var staff=!experience.IsPractice&&(await ScopedWorkflow.Access(failureCourse.Value,Actor,false,ct)).Practice;
                    if(!staff)inspection?.DisableConversationCapture();
                    else if(error.Diagnostic is not null||error.StatusCode>=500)
                    {
                        var diagnostic=error.Diagnostic??new CaseChatFailure("unknown_failure","系統未取得可進一步辨識的失敗原因；未確認模型拒答。");
                        var captured=await AuthorizedInspection(failureCourse.Value,ct);
                        return captured is null
                            ?StatusCode(error.StatusCode,new{error=error.Message,diagnostic})
                            :StatusCode(error.StatusCode,new{error=error.Message,diagnostic,requestInspection=captured});
                    }
                }
                catch(Exception){inspection?.DisableConversationCapture();} // Fail closed if authorization cannot be revalidated.
            }
            return StatusCode(error.StatusCode,new{error=error.Message});
        }
    }
    private void WritableView(){if(experience.IsPractice)throw new CaseChatException(403,"學生視角預覽為唯讀，請返回教師模式試聊。");}
    private async Task PrepareInspection(Guid course,string version,CancellationToken ct)
    {
        if(!Engineering||experience.IsPractice){inspection?.DisableConversationCapture();return;}
        if(inspection is not null)inspection.EnableConversationCapture(await ScopedWorkflow.Access(course,Actor,true,ct),version);
    }
    private async Task<OllamaInspection?> AuthorizedInspection(Guid course,CancellationToken ct)
    {
        if(inspection?.Current is not {} captured)return null;
        if(!Engineering||experience.IsPractice||!(await ScopedWorkflow.Access(course,Actor,false,ct)).Practice){inspection.DisableConversationCapture();return null;}
        return captured;
    }
    private async Task<object> WithInspection(Guid course,CaseStageHistory result,CancellationToken ct)
        =>await AuthorizedInspection(course,ct) is {} captured?new{result.Sessions,result.ActiveSessionId,result.Pagination,requestInspection=captured}:result;
    private async Task<object> WithInspection(Guid course,RawChatReply result,CancellationToken ct)
        =>await AuthorizedInspection(course,ct) is {} captured?new{result.SessionId,result.Messages,result.ModelName,requestInspection=captured}:result;

    [HttpGet]
    public Task<IActionResult> Configuration(Guid course,CancellationToken ct)=>Run(async()=>{
        var access=await ScopedWorkflow.Access(course,Actor,false,ct,false);
        var canChooseModel=models is not null&&access.Practice&&access.Enabled&&access.Status=="active"&&!experience.IsPractice;
        return new{enabled=access.Enabled,canChat=access.Enabled&&access.Status=="active"&&(access.Practice||access.AssignmentOpen)&&!experience.IsPractice,canReview=access.Enabled&&access.CanReview&&!experience.IsPractice,modelName=model.Value.Model,canChooseModel,modelProfiles=canChooseModel?models!.Profiles:null,defaultModelProfile=model.Value.Profile,
            stages=AnalysisStageCatalog.All.Where(s=>s.Stage!=AnalysisStage.GeneralChat).Select(s=>new{s.Key,s.Label}),classifications=await ScopedWorkflow.Classifications(course,Actor,ct),writingGuidance=await ScopedWorkflow.WritingGuides(course,Actor,ct),maximumMessageCharacters=options.Value.MaxMessageCharacters,isPractice=access.Practice,canInspectRequests=access.Practice&&Engineering&&!experience.IsPractice,
            canUseTesting=access.Practice&&!experience.IsPractice,canSubmitFormal=access.Role=="student"&&access.Enabled&&access.Status=="active"&&access.AssignmentOpen&&!experience.IsPractice,canMaintainRules=access.Role=="teacher"&&access.Status!="archived"&&!experience.IsPractice,
            canReviewFormal=access.Enabled&&(access.Role=="teacher"||access.Role=="ta"&&!access.Restrictions.Contains("grading"))&&!experience.IsPractice,
            canReviewDrafts=access.Enabled&&access.Role=="teacher"&&!experience.IsPractice};
    });
    public sealed class SettingsInput{public bool Enabled{get;set;}}
    [HttpGet("assignments")]
    public Task<IActionResult> LearningAssignments(Guid course,CancellationToken ct)=>Run(async()=>new{assignments=await workflow.LearningAssignments(course,Actor,ct)});
    [HttpGet("learning-statistics")]
    public Task<IActionResult> LearningStatistics(Guid course,CancellationToken ct,[FromQuery]int page=1,[FromQuery]int pageSize=20,[FromQuery]string? search=null,[FromQuery]string? status=null)
        =>Run(async()=>{LearningTeacherView();return await ScopedWorkflow.LearningStatistics(course,Actor,page,pageSize,search,status,ct);});
    [HttpGet("learning-export")]
    public async Task<IActionResult> LearningExport(Guid course,CancellationToken ct,[FromQuery]Guid? studentId=null,[FromQuery]string? search=null,[FromQuery]string? status=null)
    {
        Response.Headers.CacheControl="no-store";
        Response.Headers.Pragma="no-cache";
        try
        {
            LearningTeacherView();
            var scoped=ScopedWorkflow;
            var report=await scoped.LearningExport(course,Actor,studentId,search,status,ct);
            var workbook=CaseLearningExcelWriter.Write(report,ct);
            // Rendering may take time: recheck the current scope and permissions
            // before auditing and releasing any student metadata to the caller.
            LearningTeacherView();
            await scoped.CompleteLearningExport(course,Actor,report,ct);
            ct.ThrowIfCancellationRequested();
            return File(workbook,CaseLearningExcelWriter.ContentType,CaseLearningExcelWriter.FileName(report));
        }
        catch(CaseChatException error){return StatusCode(error.StatusCode,new{error=error.Message});}
    }
    [HttpGet("learning-history/{student:guid}")]
    public Task<IActionResult> LearningHistory(Guid course,Guid student,CancellationToken ct,[FromQuery]string stage="premorbid",[FromQuery]int page=1,[FromQuery]int pageSize=20)
        =>Run(async()=>{LearningTeacherView();return await ScopedWorkflow.LearningHistory(course,Actor,student,stage,page,pageSize,ct);});
    [HttpGet("learning-history/{student:guid}/compare")]
    public Task<IActionResult> LearningCompare(Guid course,Guid student,CancellationToken ct,[FromQuery]string stage="premorbid",[FromQuery]Guid left=default,[FromQuery]Guid right=default)
        =>Run(async()=>{LearningTeacherView();return new{revisions=await ScopedWorkflow.LearningCompare(course,Actor,student,stage,left,right,ct)};});
    [HttpPut("settings")]
    public Task<IActionResult> Settings(Guid course,SettingsInput input,CancellationToken ct)=>Run(async()=>{WritableView();await ScopedWorkflow.SetEnabled(course,Actor,input.Enabled,ct);return new{enabled=input.Enabled};});

    [HttpGet("stages/{stage}")]
    public Task<IActionResult> History(Guid course,string stage,CancellationToken ct,[FromQuery] CaseHistoryQuery? query=null)=>Run(async()=>await ScopedWorkflow.History(course,Actor,stage,ct,query));
    [EnableRateLimiting("case-chat"),HttpPost("stages/{stage}/messages"),RequestSizeLimit(64*1024)]
    public Task<IActionResult> Send(Guid course,string stage,CaseChatInput input,CancellationToken ct,[FromQuery] CaseHistoryQuery? query=null)=>Run(async()=>{WritableView();await PrepareInspection(course,AnalysisStageCatalog.TryParse(stage,out var selectedStage)?CaseChatPrompts.VersionFor(selectedStage):CaseChatPrompts.Version,ct);return await WithInspection(course,await ScopedWorkflow.Send(course,Actor,stage,input,ct,query?.Paged==true?new(){Paged=true}:null),ct);},course,ct);
    [EnableRateLimiting("case-chat"),HttpPost("stages/{stage}/messages/{message:guid}/retry")]
    public Task<IActionResult> Retry(Guid course,string stage,Guid message,CancellationToken ct,[FromBody(EmptyBodyBehavior=Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] CaseChatModelSelection? selection=null,[FromQuery] CaseHistoryQuery? query=null)=>Run(async()=>{WritableView();await PrepareInspection(course,AnalysisStageCatalog.TryParse(stage,out var selectedStage)?CaseChatPrompts.VersionFor(selectedStage):CaseChatPrompts.Version,ct);return await WithInspection(course,await ScopedWorkflow.Retry(course,Actor,stage,message,ct,selection?.ModelProfile,query?.Paged==true?new(){Paged=true}:null),ct);},course,ct);
    [HttpPost("stages/{stage}/restart")]
    public Task<IActionResult> Restart(Guid course,string stage,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.Restart(course,Actor,stage,ct);});
    [HttpPost("stages/{stage}/messages/{message:guid}/trash")]
    public Task<IActionResult> TrashAttempt(Guid course,string stage,Guid message,CancellationToken ct,[FromQuery] CaseHistoryQuery? query=null)=>Run(async()=>{WritableView();return await ScopedWorkflow.SetAttemptTrashed(course,Actor,stage,message,true,ct,query);});
    [HttpPost("stages/{stage}/messages/{message:guid}/restore")]
    public Task<IActionResult> RestoreAttempt(Guid course,string stage,Guid message,CancellationToken ct,[FromQuery] CaseHistoryQuery? query=null)=>Run(async()=>{WritableView();return await ScopedWorkflow.SetAttemptTrashed(course,Actor,stage,message,false,ct,query);});

    [HttpGet("submissions")]
    public Task<IActionResult> FormalSubmissions(Guid course,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.FormalSubmissions(course,Actor,ct);});
    [HttpPost("submissions")]
    public Task<IActionResult> SubmitFormal(Guid course,CaseFormalSubmissionInput input,CancellationToken ct)=>LegacyFormalWrite();
    [CourseCapability("grading"),HttpPost("submissions/{submission:guid}/return")]
    public Task<IActionResult> ReturnFormal(Guid course,Guid submission,CaseFormalReturnInput input,CancellationToken ct)=>LegacyFormalWrite();
    [CourseCapability("grading"),HttpPost("submissions/{submission:guid}/accept")]
    public Task<IActionResult> AcceptFormal(Guid course,Guid submission,CaseFormalReviewInput input,CancellationToken ct)=>LegacyFormalWrite();
    [CourseCapability("grading"),HttpPost("submissions/{submission:guid}/comments")]
    public Task<IActionResult> CommentFormal(Guid course,Guid submission,CaseFormalReviewInput input,CancellationToken ct)=>LegacyFormalWrite();
    private Task<IActionResult> LegacyFormalWrite()=>Task.FromResult<IActionResult>(StatusCode(409,new{error="單階段繳交與審閱已停止，請改用 ABCD 彙整繳交及整份審閱。"}));

    [HttpGet("packages")]
    public Task<IActionResult> Packages(Guid course,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.FormalPackages(course,Actor,ct);});
    [HttpGet("packages/choices/{message:guid}")]
    public Task<IActionResult> PackageChoice(Guid course,Guid message,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.PackageChoice(course,Actor,message,ct);});
    [HttpPost("packages")]
    public Task<IActionResult> SubmitPackage(Guid course,CaseFormalPackageInput input,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.SubmitPackage(course,Actor,input,ct);});
    [CourseCapability("grading"),HttpPost("packages/{package:guid}/return")]
    public Task<IActionResult> ReturnPackage(Guid course,Guid package,CaseFormalPackageReturnInput input,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.ReturnPackage(course,Actor,package,input.Reason,ct,input.ExpectedDraftVersion);});
    [CourseCapability("grading"),HttpPost("packages/{package:guid}/accept")]
    public Task<IActionResult> AcceptPackage(Guid course,Guid package,CaseFormalPackageReviewInput input,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.ReviewPackage(course,Actor,package,new(){RequestId=input.RequestId,Comment=input.Comment},true,ct,input.ExpectedDraftVersion);});
    [CourseCapability("grading"),HttpPut("packages/{package:guid}/draft")]
    public Task<IActionResult> SavePackageDraft(Guid course,Guid package,CaseFormalPackageDraftInput input,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.SavePackageDraft(course,Actor,package,input,ct);});
    [CourseCapability("grading"),HttpPost("packages/{package:guid}/comments")]
    public Task<IActionResult> CommentPackage(Guid course,Guid package,CaseFormalReviewInput input,CancellationToken ct)=>Run(async()=>{WritableView();return await ScopedWorkflow.ReviewPackage(course,Actor,package,input,false,ct);});

    [EnableRateLimiting("case-chat"),HttpPost("raw/sessions")]
    public Task<IActionResult> CreateRaw(Guid course,CancellationToken ct,[FromBody(EmptyBodyBehavior=Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] CaseChatModelSelection? selection=null)=>Run(async()=>{
        RequireRawUser();WritableView();var access=await ScopedWorkflow.Access(course,Actor,true,ct);if(!access.Practice)throw new CaseChatException(403,"純聊天測試需要本課教師或助教權限。");CaseChatModelChoice? choice=null;
        if(selection?.ModelProfile is {} key){choice=models?.Select(key).Choice??throw new CaseChatException(503,"此環境暫時無法選擇其他模型。");}
        return new{id=raw.Create(course,Actor,choice)};
    });
    [EnableRateLimiting("case-chat"),HttpPost("raw/sessions/{session:guid}/messages"),RequestSizeLimit(64*1024)]
    public Task<IActionResult> SendRaw(Guid course,Guid session,RawChatInput input,CancellationToken ct)=>Run(async()=>{
        RequireRawUser();WritableView();var access=await ScopedWorkflow.Access(course,Actor,true,ct);if(!access.Practice)throw new CaseChatException(403,"純聊天測試需要本課教師或助教權限。");var choice=raw.GetChoice(course,Actor,session);
        var runtime=input.ModelProfile is {} key?models?.Select(key)??throw new CaseChatException(503,"此環境暫時無法選擇其他模型。")
            :choice is null?null:models?.FromChoice(choice)??throw new CaseChatException(503,"此環境暫時無法選擇其他模型。");
        var selectedProvider=runtime?.Provider??provider;
        await PrepareInspection(course,"raw-chat-no-system",ct);
        return await WithInspection(course,await raw.Send(course,Actor,session,input.Content,selectedProvider,ct,async token=>{RequireRawUser();var current=await ScopedWorkflow.Access(course,Actor,true,token);if(current.Practice!=access.Practice)throw new CaseChatException(403,"課程角色已變更，未保留純聊天回覆。");},runtime?.Choice),ct);
    },course,ct);
    // Deletion is bound to the authenticated owner even after withdrawal. It never
    // exposes content and must remain possible when course access was revoked.
    [HttpDelete("raw/sessions/{session:guid}")]
    public Task<IActionResult> ClearRaw(Guid course,Guid session,CancellationToken ct)=>Run(async()=>{RequireRawUser();await raw.Clear(course,Actor,session,ct);return new{cleared=true};});
    [HttpDelete("raw/sessions")]
    public Task<IActionResult> ResetRaw(CancellationToken ct)=>Run(async()=>{RequireRawUser();await raw.ClearAll(Actor,ct);return new{cleared=true};});

    [CourseCapability("statistics"),HttpGet("records")]
    public Task<IActionResult> Records(Guid course,CancellationToken ct)=>Run(async()=>{if(experience.IsPractice)throw new CaseChatException(403,"預覽不可查閱學生紀錄。");return new{students=await ScopedWorkflow.Records(course,Actor,ct)};});
    [CourseCapability("statistics"),HttpGet("records/{student:guid}/{stage}")]
    public Task<IActionResult> StudentHistory(Guid course,Guid student,string stage,CancellationToken ct,[FromQuery] CaseHistoryQuery? query=null)=>Run(async()=>{if(experience.IsPractice)throw new CaseChatException(403,"預覽不可查閱學生紀錄。");return await ScopedWorkflow.ReviewHistory(course,Actor,student,stage,ct,query);});
}
