using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using System.Text.Json;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact]
    public async Task LearningAssessmentExportKeepsFormalRevisionsDraftsSelectedStudentsAndGradePublicationSeparate()
    {
        await using var fixture=await AssessmentExportFixture.Create();var f=fixture.Data;
        var quiz=await fixture.Assignment(true);var ordinary=await fixture.Assignment(false);
        var unused=await fixture.Assignment(true);var foreign=await fixture.Assignment(true,f.Other);
        var unsupportedGroup=await fixture.Assignment(false);
        await f.Sql("UPDATE assignments SET submission_mode='group' WHERE id=$1",unsupportedGroup);
        var first=await fixture.Online(quiz,f.Student,"submitted");
        var r1=await fixture.Revision(first,1);var r2=await fixture.Revision(first,2);
        await fixture.Grade(r1,0,true);await fixture.Grade(r2,60,true);await fixture.Grade(r2,75,false,1);
        await f.Sql("UPDATE grades SET released_at=now()+interval '1 hour' WHERE submission_revision_id=$1",r1);
        await fixture.Online(quiz,f.Peer,"draft");await fixture.Online(quiz,f.Student,"submitted",true);
        await fixture.Online(foreign,f.Student,"submitted");
        var plain=await fixture.Online(ordinary,f.Student,"draft");
        var report=await f.Workflow.LearningExport(f.Course,f.Teacher,null,null,null,default);
        Assert.DoesNotContain(report.AssignmentRecords,r=>r.AssessmentId==unsupportedGroup);
        var own=report.QuizRecords.Where(r=>r.AssessmentId==quiz&&r.StudentId==f.Student).ToArray();
        Assert.Equal(2,own.Length);Assert.Equal(new int?[]{1,2},own.Select(r=>r.RevisionNumber));
        Assert.All(own,r=>{Assert.Equal("formal_revision",r.RecordKind);Assert.Equal(2,r.SubmissionCount);});
        Assert.Equal(r1,own[0].RevisionId);Assert.Equal(0m,own[0].Score);Assert.Equal(0m,own[0].PublishedScore);
        Assert.Equal(own[0].ReleasedAt,own[0].UpdatedAt);
        Assert.Equal("released",own[0].GradingStatus);Assert.Equal(r2,own[1].RevisionId);
        Assert.Equal(75m,own[1].Score);Assert.Equal(60m,own[1].PublishedScore);Assert.Equal("released_with_draft",own[1].GradingStatus);
        var draft=Assert.Single(report.QuizRecords.Where(r=>r.AssessmentId==quiz&&r.StudentId==f.Peer));
        Assert.Equal("current",draft.RecordKind);Assert.Equal("draft",draft.SubmissionStatus);Assert.Null(draft.RevisionNumber);
        var untouched=report.QuizRecords.Where(r=>r.AssessmentId==unused).ToArray();Assert.Equal(2,untouched.Length);
        Assert.All(untouched,r=>{Assert.Equal("not_started",r.RecordKind);Assert.Null(r.SubmissionId);Assert.Null(r.Score);});
        var saved=Assert.Single(report.AssignmentRecords.Where(r=>r.StudentId==f.Student));
        Assert.Equal(plain,saved.SubmissionId);Assert.Equal("assignment",saved.Kind);Assert.Equal("draft",saved.SubmissionStatus);
        Assert.DoesNotContain(report.QuizRecords,r=>r.AssessmentId==foreign);
        await f.Sql("UPDATE submissions SET status='withdrawn' WHERE id=$1",first);
        var individual=await f.Workflow.LearningExport(f.Course,f.Teacher,f.Student,null,null,default);
        Assert.All(individual.QuizRecords.Concat(individual.AssignmentRecords),r=>Assert.Equal(f.Student,r.StudentId));
        Assert.All(individual.QuizRecords.Where(r=>r.AssessmentId==quiz),r=>{
            Assert.Equal("formal_revision",r.RecordKind);Assert.Equal("withdrawn",r.SubmissionStatus);
        });
        await f.Sql("UPDATE app_users SET student_number='ASSESSMENT-STUDENT' WHERE id=$1",f.Student);
        var scoped=f.Workflow.WithAssignment(ordinary);
        var filtered=await scoped.LearningExport(f.Course,f.Teacher,null,"ASSESSMENT-STUDENT","missing",default);
        Assert.Equal(ordinary,filtered.AssignmentId);Assert.Equal(3,filtered.QuizRecords.Count);
        Assert.All(filtered.QuizRecords.Concat(filtered.AssignmentRecords),r=>Assert.Equal(f.Student,r.StudentId));
        // The grouping is based on case packages, even though this student has
        // formally submitted an unrelated quiz in the same course.
        var caseSubmitted=await scoped.LearningExport(f.Course,f.Teacher,null,null,"hasSubmission",default);
        Assert.Empty(caseSubmitted.QuizRecords);Assert.Empty(caseSubmitted.AssignmentRecords);
        await scoped.CompleteLearningExport(f.Course,f.Teacher,filtered,default);
        using(var audit=JsonDocument.Parse((string)(await f.Sql("SELECT metadata::text FROM audit_events WHERE entity_id=$1 AND action='case_learning.exported'",f.Course))!)){
            Assert.Equal(3,audit.RootElement.GetProperty("quizRecordCount").GetInt32());
            Assert.Equal(1,audit.RootElement.GetProperty("assignmentRecordCount").GetInt32());
            Assert.DoesNotContain("ASSESSMENT-STUDENT",audit.RootElement.GetRawText());
        }
        var empty=await f.Workflow.LearningExport(f.Course,f.Teacher,null,"no matching synthetic student",null,default);
        Assert.Empty(empty.QuizRecords);Assert.Empty(empty.AssignmentRecords);
        var json=JsonSerializer.Serialize(report);Assert.DoesNotContain("PRIVATE ASSESSMENT BODY",json);
        Assert.Empty(f.Provider.Requests);
    }

    [FormativeDatabaseFact]
    public async Task LearningAssessmentExportUsesHistoricalReportMembersAndCurrentScoresWithoutInventingVersions()
    {
        await using var fixture=await AssessmentExportFixture.Create();var f=fixture.Data;
        var grouped=await fixture.Report(true);var individual=await fixture.Report(false);
        var group=Guid.NewGuid();
        await f.Sql("INSERT INTO course_groups(id,course_id,name) VALUES($1,$2,'current renamed group')",group,f.Course);
        await f.Sql("INSERT INTO report_groups(report_id,course_id,group_id) VALUES($1,$2,$3)",grouped,f.Course,group);
        await f.Sql("INSERT INTO course_group_members(group_id,user_id,is_leader) VALUES($1,$2,true)",group,f.Peer);
        var submission=Guid.NewGuid();
        await f.Sql("INSERT INTO report_submissions(id,report_id,student_id,file_name,content,group_id,group_name,revision,version,returned,score,published_score,graded_at,feedback) VALUES($1,$2,$3,'private.pdf',$4,$5,'submitted historical group',3,17,true,60,90,now(),'PRIVATE ASSESSMENT BODY')",submission,grouped,f.Ta,new byte[]{37,80,68,70},group);
        await f.Sql("INSERT INTO report_snapshot(submission_id,report_id,student_id,display_name,is_leader,override_score,published_score) VALUES($1,$2,$3,'saved member',true,0,0)",submission,grouped,f.Student);
        await f.Sql("INSERT INTO report_previous_files(submission_id,revision,actor,submitted_at,file_name,content) VALUES($1,1,$2,now()-interval '1 day','old.pdf',$3)",submission,f.Student,new byte[]{37,80,68,70});
        var own=Guid.NewGuid();
        await f.Sql("INSERT INTO report_submissions(id,report_id,student_id,file_name,content,score,feedback) VALUES($1,$2,$3,'individual.pdf',$4,0,'PRIVATE ASSESSMENT BODY')",own,individual,f.Student,new byte[]{37,80,68,70});
        await f.Sql("INSERT INTO report_submissions(report_id,student_id,file_name,content,score,is_practice) VALUES($1,$2,'practice.pdf',$3,99,true)",individual,f.Peer,new byte[]{37,80,68,70});
        var result=await f.Workflow.LearningExport(f.Course,f.Teacher,null,null,null,default);
        Assert.Equal(4,result.AssignmentRecords.Count);
        var historical=Assert.Single(result.AssignmentRecords.Where(r=>r.AssessmentId==grouped&&r.StudentId==f.Student));
        Assert.Equal(submission,historical.SubmissionId);Assert.Equal("report_group",historical.Kind);
        Assert.Equal("current",historical.RecordKind);Assert.Equal("returned",historical.SubmissionStatus);
        Assert.Equal(3,historical.RevisionNumber);Assert.Null(historical.RevisionId);Assert.Null(historical.SubmissionCount);
        Assert.Equal(0m,historical.Score);Assert.Equal(0m,historical.PublishedScore);Assert.Equal("submitted historical group",historical.GroupName);
        var newcomer=Assert.Single(result.AssignmentRecords.Where(r=>r.AssessmentId==grouped&&r.StudentId==f.Peer));
        Assert.Equal("not_started",newcomer.SubmissionStatus);Assert.Null(newcomer.SubmissionId);Assert.Null(newcomer.Score);
        var personal=Assert.Single(result.AssignmentRecords.Where(r=>r.AssessmentId==individual&&r.StudentId==f.Student));
        Assert.Equal(0m,personal.Score);Assert.Null(personal.PublishedScore);Assert.Equal("draft",personal.GradingStatus);
        var practice=Assert.Single(result.AssignmentRecords.Where(r=>r.AssessmentId==individual&&r.StudentId==f.Peer));
        Assert.Equal("not_started",practice.SubmissionStatus);Assert.Null(practice.Score);
        Assert.DoesNotContain("PRIVATE ASSESSMENT BODY",JsonSerializer.Serialize(result));
    }

    [FormativeDatabaseFact]
    public async Task LearningAssessmentExportIncludesActiveExamsWithoutTreatingEditVersionAsSubmissionCount()
    {
        await using var fixture=await AssessmentExportFixture.Create();var f=fixture.Data;
        var exam=await fixture.Exam();var unopened=await fixture.Exam();await fixture.Exam(f.Other);
        await f.Sql("INSERT INTO exam_attempts(exam_id,student_id,answers,submitted_at,score,version,feedback) VALUES($1,$2,'{\"0\":\"PRIVATE ASSESSMENT BODY\"}',now(),0,71,'PRIVATE ASSESSMENT BODY')",exam,f.Student);
        await f.Sql("INSERT INTO exam_attempts(exam_id,student_id,version) VALUES($1,$2,48)",exam,f.Peer);
        var result=await f.Workflow.LearningExport(f.Course,f.Teacher,null,null,null,default);
        Assert.Equal(4,result.QuizRecords.Count);Assert.Empty(result.AssignmentRecords);
        var submitted=Assert.Single(result.QuizRecords.Where(r=>r.AssessmentId==exam&&r.StudentId==f.Student));
        Assert.Equal("exam",submitted.Kind);Assert.Equal("current",submitted.RecordKind);Assert.Equal("submitted",submitted.SubmissionStatus);
        Assert.Null(submitted.RevisionId);Assert.Null(submitted.RevisionNumber);Assert.Equal(1,submitted.SubmissionCount);
        Assert.Equal(0m,submitted.Score);Assert.Equal(0m,submitted.PublishedScore);Assert.Equal(100m,submitted.MaxScore);
        Assert.Null(submitted.GradedAt);Assert.Null(submitted.ReleasedAt);
        var draft=Assert.Single(result.QuizRecords.Where(r=>r.AssessmentId==exam&&r.StudentId==f.Peer));
        Assert.Equal("draft",draft.SubmissionStatus);Assert.Null(draft.RevisionNumber);Assert.Null(draft.SubmittedAt);
        Assert.All(result.QuizRecords.Where(r=>r.AssessmentId==unopened),r=>Assert.Equal("not_started",r.RecordKind));
        Assert.DoesNotContain("PRIVATE ASSESSMENT BODY",JsonSerializer.Serialize(result));
    }

    [FormativeDatabaseFact]
    public async Task LearningAssessmentExportKeepsTheKnownStartTimeWithoutAStoredAnswerOrPracticeRecord()
    {
        await using var fixture=await AssessmentExportFixture.Create();var f=fixture.Data;
        var quiz=await fixture.Assignment(true);var started=new DateTimeOffset(2026,12,1,9,0,0,TimeSpan.Zero);
        await f.Sql("INSERT INTO quiz_learning_starts(assignment_id,user_id,is_practice,started_at,evidence) VALUES($1,$2,false,$3,'{}'),($1,$4,true,$3,'{}')",quiz,f.Student,started,f.Peer);
        var report=await f.Workflow.LearningExport(f.Course,f.Teacher,null,null,null,default);
        var own=Assert.Single(report.QuizRecords.Where(r=>r.StudentId==f.Student));
        Assert.Equal("started",own.SubmissionStatus);Assert.Equal("current",own.RecordKind);
        Assert.Equal(started,own.UpdatedAt);Assert.Null(own.SubmittedAt);Assert.Null(own.SubmissionId);
        var peer=Assert.Single(report.QuizRecords.Where(r=>r.StudentId==f.Peer));
        Assert.Equal("not_started",peer.SubmissionStatus);Assert.Null(peer.UpdatedAt);
    }

    [FormativeDatabaseFact]
    public async Task LearningAssessmentExportRejectsQuizAndAssignmentRowLimitsWithoutTruncating()
    {
        await using var fixture=await AssessmentExportFixture.Create();var f=fixture.Data;
        await f.Sql("INSERT INTO exams(course_id,title,status,questions) SELECT $1,'合成容量測驗 '||n,'published','[]' FROM generate_series(1,10000) n",f.Course);
        var atLimit=await f.Workflow.LearningExport(f.Course,f.Teacher,null,null,null,default);
        Assert.Equal(20000,atLimit.QuizRecords.Count);
        await fixture.Exam();
        Assert.Equal(413,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.LearningExport(f.Course,f.Teacher,null,null,null,default))).StatusCode);
        await f.Sql("DELETE FROM exams WHERE course_id=$1",f.Course);
        await f.Sql("INSERT INTO assignments(course_id,title,status) SELECT $1,'合成容量作業 '||n,'published' FROM generate_series(1,10001) n",f.Course);
        Assert.Equal(413,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.LearningExport(f.Course,f.Teacher,null,null,null,default))).StatusCode);
    }

    private sealed class AssessmentExportFixture:IAsyncDisposable
    {
        public Fixture Data=null!;
        public static async Task<AssessmentExportFixture> Create()=>new(){Data=await Fixture.Create()};
        public async Task<Guid> Assignment(bool quiz,Guid? course=null)
        {
            var id=Guid.NewGuid();await Data.Sql("INSERT INTO assignments(id,course_id,title,status,instructions) VALUES($1,$2,'合成評量','published','PRIVATE ASSESSMENT BODY')",id,course??Data.Course);
            if(quiz)await Data.Sql("INSERT INTO course_grade_items(course_id,title,category,max_score,weight,created_by,source_assignment_id) VALUES($1,'合成測驗','quiz',100,1,$2,$3)",course??Data.Course,Data.Teacher,id);
            return id;
        }
        public async Task<Guid> Online(Guid assignment,Guid student,string state,bool practice=false)
        {
            var id=Guid.NewGuid();await Data.Sql("INSERT INTO submissions(id,assignment_id,student_user_id,attempt_no,status,submitted_at,is_practice) VALUES($1,$2,$3,1,$4,CASE WHEN $4='submitted' THEN now() END,$5)",id,assignment,student,state,practice);return id;
        }
        public async Task<Guid> Revision(Guid submission,int revision)
        {
            var id=Guid.NewGuid();await Data.Sql("INSERT INTO submission_revisions(id,submission_id,revision_no,author_user_id,answers,submitted_at) VALUES($1,$2,$3,$4,'[{\"text\":\"PRIVATE ASSESSMENT BODY\"}]',now()+$3*interval '1 minute')",id,submission,revision,Data.Student);return id;
        }
        public Task<object?> Grade(Guid revision,decimal score,bool released,int minutes=0)=>Data.Sql("INSERT INTO grades(submission_revision_id,grader_user_id,score,feedback,graded_at,released_at) VALUES($1,$2,$3,'PRIVATE ASSESSMENT BODY',now()+$4*interval '1 minute',CASE WHEN $5 THEN now() END)",revision,Data.Teacher,score,minutes,released);
        public async Task<Guid> Report(bool grouped)
        {
            var id=Guid.NewGuid();await Data.Sql("INSERT INTO report_assignments(id,course_id,title,max_score,status,created_by,submission_mode) VALUES($1,$2,'合成檔案作業',100,'published',$3,$4)",id,Data.Course,Data.Teacher,grouped?"group":"individual");return id;
        }
        public async Task<Guid> Exam(Guid? course=null)
        {
            var id=Guid.NewGuid();await Data.Sql("INSERT INTO exams(id,course_id,title,status,questions) VALUES($1,$2,'合成正式考試','published','[]')",id,course??Data.Course);return id;
        }
        public async ValueTask DisposeAsync()
        {
            var courses=new[]{Data.Course,Data.Other};
            await Data.Sql("DELETE FROM grades WHERE submission_revision_id IN (SELECT r.id FROM submission_revisions r JOIN submissions s ON s.id=r.submission_id JOIN assignments a ON a.id=s.assignment_id WHERE a.course_id=ANY($1))",courses);
            await Data.Sql("DELETE FROM submission_revisions WHERE submission_id IN (SELECT s.id FROM submissions s JOIN assignments a ON a.id=s.assignment_id WHERE a.course_id=ANY($1))",courses);
            await Data.Sql("DELETE FROM submissions WHERE assignment_id IN (SELECT id FROM assignments WHERE course_id=ANY($1))",courses);
            await Data.Sql("DELETE FROM quiz_learning_starts WHERE assignment_id IN (SELECT id FROM assignments WHERE course_id=ANY($1))",courses);
            await Data.Sql("DELETE FROM course_grade_items WHERE course_id=ANY($1)",courses);
            await Data.Sql("DELETE FROM report_submissions WHERE report_id IN (SELECT id FROM report_assignments WHERE course_id=ANY($1))",courses);
            await Data.Sql("DELETE FROM report_assignments WHERE course_id=ANY($1)",courses);
            await Data.Sql("DELETE FROM course_groups WHERE course_id=ANY($1)",courses);
            await Data.Sql("DELETE FROM exam_attempts WHERE exam_id IN (SELECT id FROM exams WHERE course_id=ANY($1))",courses);
            await Data.Sql("DELETE FROM exams WHERE course_id=ANY($1)",courses);
            await Data.Sql("DELETE FROM assignments WHERE course_id=ANY($1)",courses);
            await Data.DisposeAsync();
        }
    }
}
