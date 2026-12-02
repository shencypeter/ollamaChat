using System.Security.Claims;
using AiTeachingAssistant.Controllers;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Options;
using AiTeachingAssistant.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiTeachingAssistant.Tests;

public sealed class CaseEngineeringAuthorizationTests
{
    [Theory][InlineData(PortalRoles.Member,false)][InlineData("Professor",false)][InlineData(PortalRoles.Administrator,false)]
    public async Task EngineeringQueryNeverGrantsRawAccessWithoutAuthentication(string role,bool authenticated)
    {
        var context=new DefaultHttpContext{User=new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,Guid.NewGuid().ToString()),new Claim(ClaimTypes.Role,role)],authenticated?"test":null))};
        context.Request.QueryString=new("?engineering=true");var accessor=new HttpContextAccessor{HttpContext=context};
        var controller=new CaseAnalysisChatController(null!,null!,null!,Microsoft.Extensions.Options.Options.Create(new OllamaOptions()),Microsoft.Extensions.Options.Options.Create(new CaseChatOptions()),new LearnerExperience(accessor)){ControllerContext=new(){HttpContext=context}};
        var course=Guid.NewGuid();var session=Guid.NewGuid();
        Assert.Equal(403,Assert.IsType<ObjectResult>(await controller.CreateRaw(course,default)).StatusCode);
        Assert.Equal(403,Assert.IsType<ObjectResult>(await controller.SendRaw(course,session,new(){Content="合成拒絕"},default)).StatusCode);
        Assert.Equal(403,Assert.IsType<ObjectResult>(await controller.ClearRaw(course,session,default)).StatusCode);
        Assert.Equal(403,Assert.IsType<ObjectResult>(await controller.ResetRaw(default)).StatusCode);
    }
    [Fact] public void RawRoutesRetainAuthenticationAndDoNotRestrictRealTeachersToAdministrator()
    {
        Assert.NotEmpty(typeof(CaseAnalysisChatController).GetCustomAttributes(typeof(AuthorizeAttribute),true));
        foreach(var name in new[]{nameof(CaseAnalysisChatController.CreateRaw),nameof(CaseAnalysisChatController.SendRaw),nameof(CaseAnalysisChatController.ClearRaw),nameof(CaseAnalysisChatController.ResetRaw)}){
            var method=typeof(CaseAnalysisChatController).GetMethod(name)!;
            Assert.Empty(method.GetCustomAttributes(typeof(AllowAnonymousAttribute),true));
            Assert.DoesNotContain(method.GetCustomAttributes(typeof(AuthorizeAttribute),true).Cast<AuthorizeAttribute>(),attribute=>attribute.Roles==PortalRoles.Administrator);
        }
    }
}
