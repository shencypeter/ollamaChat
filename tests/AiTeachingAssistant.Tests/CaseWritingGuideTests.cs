using System.Text.Json;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;

namespace AiTeachingAssistant.Tests;
public sealed class CaseWritingGuideTests
{
    [Fact] public void GuideValidationKeepsFixedStageAndBoundsUntrustedText()
    {
        var guide=CaseWritingGuidance.Default("functionalAssessment");Assert.Contains("功能",guide.CoreQuestion);
        Assert.Equal(JsonSerializer.Serialize(guide),JsonSerializer.Serialize(CaseWritingGuidance.Validate(guide)));
        foreach(var bad in new[]{guide with{CoreQuestion=""},guide with{Description=new string('x',2001)},guide with{Topics=[]},guide with{Topics=[new string('x',201)]},guide with{WritingFocus="\ud800"},guide with{CoreQuestion="text\0"}})
            Assert.Equal(400,Assert.Throws<CaseChatException>(()=>CaseWritingGuidance.Validate(bad)).StatusCode);
        Assert.Throws<CaseChatException>(()=>CaseWritingGuidance.Default("raw"));
        Assert.Throws<JsonException>(()=>JsonSerializer.Deserialize<CaseWritingGuideInput>("""{"expectedVersion":0,"guide":{},"model":"attack"}""",new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
    [Fact] public void ConfiguredGuideEntersOnlyItsStageAndRepairFromOriginalSnapshot()
    {
        var guide=CaseWritingGuidance.Default("illnessCourse") with{CoreQuestion="SAVED_QUESTION",Description="SAVED_DESCRIPTION"};
        var saved=CaseTeachingRules.Normalize(null).ToDictionary(p=>p.Key,p=>p.Value);saved["illnessCourse"]=new("",""){WritingGuide=guide};
        var original=CaseChatPrompts.Get(AnalysisStage.IllnessCourse);var prompt=CaseTeachingRules.Append(original,AnalysisStage.IllnessCourse,saved);
        Assert.StartsWith(original,prompt);Assert.Contains("SAVED_QUESTION",prompt);Assert.Contains("SAVED_DESCRIPTION",prompt);
        Assert.Equal("original",CaseTeachingRules.Append("original",AnalysisStage.Premorbid,saved));
        var repair=CaseTeachingRules.AppendFeedbackRepair("repair",prompt);Assert.Contains("SAVED_QUESTION",repair);Assert.DoesNotContain("SAVED_DESCRIPTION",CaseTeachingRules.Append("",AnalysisStage.FunctionalAssessment,saved));
        Assert.Equal(original,CaseTeachingRules.Append(original,AnalysisStage.IllnessCourse,CaseTeachingGuidance.EmptyMap));
    }
}
public partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact] public async Task WritingGuidesPersistPerCourseStagePreserveOtherEditsAndRetrySnapshots()
    {
        await using var f=await Fixture.Create();var before=await f.Workflow.Rules(f.Course,f.Teacher,default);
        var guide=CaseWritingGuidance.Default("premorbid") with{CoreQuestion="COURSE_QUESTION_V1"};
        var saved=await f.Workflow.SaveWritingGuide(f.Course,f.Teacher,"premorbid",new(){Guide=guide},default);
        Assert.Equal(1,saved.Version);Assert.Equal(before.CatalogVersion,saved.CatalogVersion);
        Assert.Equal("COURSE_QUESTION_V1",(await f.Workflow.WritingGuides(f.Course,f.Student,default))["premorbid"].CoreQuestion);
        Assert.NotEqual("COURSE_QUESTION_V1",(await f.Workflow.WritingGuides(f.Course,f.Teacher,default))["illnessCourse"].CoreQuestion);
        Assert.Equal(0L,await f.Sql("SELECT count(*) FROM case_classification_rule_versions WHERE course_id=$1",f.Other));
        var second=await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=1,FeedbackGuidance="FEEDBACK_V2"},default);
        Assert.Equal("COURSE_QUESTION_V1",second.TeachingGuidance["premorbid"].WritingGuide!.CoreQuestion);
        var third=await f.Workflow.SaveRules(f.Course,f.Teacher,new(){ExpectedVersion=2,Definitions=before.Definitions},default);Assert.Equal("COURSE_QUESTION_V1",third.TeachingGuidance["premorbid"].WritingGuide!.CoreQuestion);
        var request=Guid.NewGuid();f.Provider.Fail=true;await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=request,Content="合成作答"},default));
        var prompt=f.Provider.Requests.Last()[0].Content;Assert.Contains("COURSE_QUESTION_V1",prompt);
        var fourth=await f.Workflow.SaveWritingGuide(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=3,Guide=guide with{CoreQuestion="COURSE_QUESTION_V2"}},default);Assert.Equal("FEEDBACK_V2",fourth.TeachingGuidance["premorbid"].FeedbackGuidance);
        f.Provider.Fail=false;await f.Workflow.Retry(f.Course,f.Student,"premorbid",request,default);Assert.Equal(prompt,f.Provider.Requests.Last()[0].Content);
        await f.Workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=Guid.NewGuid(),Content="第二份合成作答"},default);Assert.Contains("COURSE_QUESTION_V2",f.Provider.Requests.Last()[0].Content);
        var old=(string)(await f.Sql("SELECT teaching_guidance::text FROM case_classification_rule_versions WHERE course_id=$1 AND version=1",f.Course))!;Assert.Contains("COURSE_QUESTION_V1",old);Assert.DoesNotContain("COURSE_QUESTION_V2",old);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveWritingGuide(f.Course,f.Teacher,"premorbid",new(){ExpectedVersion=3,Guide=guide},default))).StatusCode);
        var audit=(string)(await f.Sql("SELECT metadata::text FROM audit_events WHERE entity_id=$1 AND action='course.case_writing_guide' LIMIT 1",f.Course))!;Assert.DoesNotContain("COURSE_QUESTION",audit);
    }
    [FormativeDatabaseFact] public async Task WritingGuideWritesRequireCourseTeacherAndKeepStoredSizeBounded()
    {
        await using var f=await Fixture.Create();var input=new CaseWritingGuideInput{Guide=CaseWritingGuidance.Default("premorbid")};
        foreach(var actor in new[]{f.Student,f.Ta})Assert.Equal(403,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveWritingGuide(f.Course,actor,"premorbid",input,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.WritingGuides(f.Other,f.Student,default))).StatusCode);
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveWritingGuide(f.Other,f.Teacher,"premorbid",input,default))).StatusCode);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveWritingGuide(f.Course,f.Teacher,"raw",input,default))).StatusCode);
        await f.Workflow.SaveTeachingGuidance(f.Course,f.Teacher,"premorbid",new(){FeedbackGuidance=new string('測',2000),ClassificationGuidance=new string('測',2000)},default);
        var large=CaseWritingGuidance.Default("premorbid") with{Description=new string('測',1500),WritingFocus=new string('測',1500),Topics=Enumerable.Repeat(new string('測',200),10).ToArray()};
        var stages=new[]{"premorbid","illnessCourse","functionalAssessment"};
        for(var i=0;i<stages.Length;i++)await f.Workflow.SaveWritingGuide(f.Course,f.Teacher,stages[i],new(){ExpectedVersion=i+1,Guide=large},default);
        Assert.Equal(400,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveWritingGuide(f.Course,f.Teacher,"psychosocial",new(){ExpectedVersion=4,Guide=large},default))).StatusCode);
        Assert.Equal(4,(await f.Workflow.Rules(f.Course,f.Teacher,default)).Version);
        Assert.True((long)(await f.Sql("SELECT max(octet_length(teaching_guidance::text))::bigint FROM case_classification_rule_versions WHERE course_id=$1",f.Course))!<=66000);
        await f.Sql("UPDATE courses SET status='archived' WHERE id=$1",f.Course);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.SaveWritingGuide(f.Course,f.Teacher,"premorbid",input,default))).StatusCode);
    }
}
