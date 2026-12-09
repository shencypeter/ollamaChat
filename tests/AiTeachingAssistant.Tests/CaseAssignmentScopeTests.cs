using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using Npgsql;
using NpgsqlTypes;

namespace AiTeachingAssistant.Tests;

public sealed partial class CaseAnalysisChatTests
{
    [FormativeDatabaseFact] public async Task AssignmentScopesKeepSessionsHistoryRanksAndDraftStatisticsIndependent()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        var workflows=new[]{f.Workflow.WithAssignment(null),f.Workflow.WithAssignment(scope.First),f.Workflow.WithAssignment(scope.Second)};
        var ids=new List<Guid>();var sessions=new HashSet<Guid>();
        foreach(var workflow in workflows){
            var id=await AnalyzeScope(f,workflow);ids.Add(id);
            var history=await workflow.History(f.Course,f.Student,"premorbid",default,new(){Paged=true});
            var session=Assert.Single(history.Sessions);Assert.True(sessions.Add(session.Id));
            Assert.Equal(1,Assert.Single(session.Messages.Where(m=>m.Role=="user")).HistoryNumber);
            Assert.Equal(id,Assert.Single(session.Messages.Where(m=>m.Role=="user")).Id);
            Assert.Equal(1,(await workflow.Records(f.Course,f.Teacher,default)).Single(s=>s.Id==f.Student).Statistics.RoundTrips);
            await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"INSERT INTO case_analysis_sessions(course_id,student_id,stage,assignment_id) VALUES($1,$2,'premorbid',$3)",f.Course,f.Student,workflow.AssignmentId));
        }
        await workflows[1].Restart(f.Course,f.Student,"premorbid",default);
        var revision=Guid.NewGuid();await workflows[1].Send(f.Course,f.Student,"premorbid",new(){RequestId=revision,Content="合成甲作業修訂",RevisesMessageId=ids[1]},default);
        var firstHistory=await workflows[1].ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default,new(){Paged=true});
        Assert.Equal(new[]{1,2},firstHistory.Sessions.SelectMany(s=>s.Messages).Where(m=>m.Role=="user").Select(m=>m.HistoryNumber!.Value).Order());
        Assert.Equal(2,(await workflows[1].Records(f.Course,f.Teacher,default)).Single(s=>s.Id==f.Student).Statistics.RoundTrips);
        foreach(var workflow in new[]{workflows[0],workflows[2]}){
            Assert.Single((await workflow.History(f.Course,f.Student,"premorbid",default)).Sessions);
            Assert.Equal(1,(await workflow.Records(f.Course,f.Teacher,default)).Single(s=>s.Id==f.Student).Statistics.RoundTrips);
        }
        Assert.Equal(1L,await ScopeSql(f,"SELECT count(*) FROM case_analysis_sessions WHERE course_id=$1 AND assignment_id IS NULL",f.Course));
    }

    [FormativeDatabaseFact] public async Task AssignmentScopesRejectCrossScopeRetryReplayParentTrashAndFocusedHistory()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        var first=f.Workflow.WithAssignment(scope.First);var second=f.Workflow.WithAssignment(scope.Second);
        var original=await AnalyzeScope(f,first);await AnalyzeScope(f,second);
        foreach(var other in new[]{second,f.Workflow.WithAssignment(null)}){
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.Retry(f.Course,f.Student,"premorbid",original,default))).StatusCode);
            Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>other.Send(f.Course,f.Student,"premorbid",new(){RequestId=original,Content="合成範圍作答"},default))).StatusCode);
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.Send(f.Course,f.Student,"premorbid",new(){RequestId=Guid.NewGuid(),Content="合成跨作業修改",RevisesMessageId=original},default))).StatusCode);
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.SetAttemptTrashed(f.Course,f.Student,"premorbid",original,true,default))).StatusCode);
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.PackageChoice(f.Course,f.Student,original,default))).StatusCode);
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.ReviewHistory(f.Course,f.Teacher,f.Student,"premorbid",default,new(){Paged=true,Target=original}))).StatusCode);
        }
        var calls=f.Provider.Requests.Count;f.Provider.Fail=true;var failed=Guid.NewGuid();
        await Assert.ThrowsAsync<CaseChatException>(()=>first.Send(f.Course,f.Student,"premorbid",new(){RequestId=failed,Content="合成甲失敗作答"},default));
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>second.Retry(f.Course,f.Student,"premorbid",failed,default))).StatusCode);
        f.Provider.Fail=false;var recovered=await first.Retry(f.Course,f.Student,"premorbid",failed,default);
        Assert.Equal(calls+2,f.Provider.Requests.Count);Assert.Equal("completed",recovered.Sessions.SelectMany(s=>s.Messages).Single(m=>m.Id==failed).Status);
        Assert.Single((await second.History(f.Course,f.Student,"premorbid",default)).Sessions.Single().Messages.Where(m=>m.Role=="user"));
    }

    [FormativeDatabaseFact] public async Task AssignmentScopesEnforceSameCourseForeignKeysAndImmutableSessionIdentity()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>f.Workflow.WithAssignment(scope.External).History(f.Course,f.Student,"premorbid",default))).StatusCode);
        var badSession=await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"INSERT INTO case_analysis_sessions(course_id,student_id,stage,assignment_id) VALUES($1,$2,'premorbid',$3)",f.Course,f.Student,scope.External));
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation,badSession.SqlState);
        var badPackage=await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"INSERT INTO case_formal_packages(id,course_id,student_id,version,submitted_at,assignment_id) VALUES($1,$2,$3,1,now(),$4)",Guid.NewGuid(),f.Course,f.Student,scope.External));
        Assert.Equal(PostgresErrorCodes.ForeignKeyViolation,badPackage.SqlState);
        var workflow=f.Workflow.WithAssignment(scope.First);var message=await AnalyzeScope(f,workflow);
        var session=(await workflow.History(f.Course,f.Student,"premorbid",default)).ActiveSessionId!.Value;
        foreach(var sql in new[]{"assignment_id=$2","course_id=$2","student_id=$2"})
            await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,$"UPDATE case_analysis_sessions SET {sql} WHERE id=$1",session,sql.StartsWith("assignment")?scope.Second:sql.StartsWith("course")?f.Other:f.Peer));
        await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"UPDATE case_analysis_sessions SET stage='psychosocial' WHERE id=$1",session));
        await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"UPDATE case_analysis_sessions SET is_practice=true WHERE id=$1",session));
        await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"UPDATE case_analysis_messages SET content='改寫歷史' WHERE id=$1",message));
        await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"UPDATE case_analysis_messages SET model_profile='qwen' WHERE id=$1",message));
        await f.Sql("UPDATE assignments SET status='closed' WHERE id=$1",scope.First);
        Assert.Single((await workflow.History(f.Course,f.Student,"premorbid",default)).Sessions);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>workflow.Send(f.Course,f.Student,"premorbid",new(){RequestId=Guid.NewGuid(),Content="合成截止後作答"},default))).StatusCode);
    }

    [FormativeDatabaseFact] public async Task AssignmentScopesRejectCrossScopeRevisionParentsAtTheDatabaseBoundary()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        var first=f.Workflow.WithAssignment(scope.First);var original=await AnalyzeScope(f,first);
        foreach(var workflow in new[]{f.Workflow.WithAssignment(scope.Second),f.Workflow.WithAssignment(null)}){
            await AnalyzeScope(f,workflow);var session=(await workflow.History(f.Course,f.Student,"premorbid",default)).ActiveSessionId!.Value;
            var error=await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version,revises_message_id) VALUES($1,$2,'user','合成跨範圍來源',99,'completed','mock-model','synthetic',$3)",Guid.NewGuid(),session,original));
            Assert.Equal(PostgresErrorCodes.CheckViolation,error.SqlState);
        }
    }

    [FormativeDatabaseFact] public async Task AssignmentScopesKeepPackageVersionsPrivateDraftsReviewsAndFormalCountsIndependent()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        var legacy=f.Workflow.WithAssignment(null);var first=f.Workflow.WithAssignment(scope.First);var second=f.Workflow.WithAssignment(scope.Second);
        var old=await PackageScope(f,legacy,"未指定");var a=await PackageScope(f,first,"甲");var b=await PackageScope(f,second,"乙");
        Assert.All(new[]{old,a,b},package=>Assert.Equal(1,package.Version));
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>second.SubmitPackage(f.Course,f.Student,new(){RequestId=a.Id},default))).StatusCode);
        await first.ReturnPackage(f.Course,f.Teacher,a.Id,"合成甲退回",default);
        await second.ReturnPackage(f.Course,f.Teacher,b.Id,"合成乙退回",default);
        Assert.Equal(409,(await Assert.ThrowsAsync<CaseChatException>(()=>first.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),ExpectedPreviousId=b.Id},default))).StatusCode);
        await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"INSERT INTO case_formal_packages(id,course_id,student_id,version,previous_id,submitted_at,assignment_id) VALUES($1,$2,$3,2,$4,now(),$5)",Guid.NewGuid(),f.Course,f.Student,b.Id,scope.First));
        await AnalyzeScope(f,first,answer:"合成甲第二版");
        var a2=(await first.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),ExpectedPreviousId=a.Id},default)).Packages.First();
        // A higher version in another scope must not stop this scope's new version or its review draft.
        var b2=(await second.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),ExpectedPreviousId=b.Id},default)).Packages.First();
        await first.ReturnPackage(f.Course,f.Teacher,a2.Id,"合成甲再次退回",default);
        var a3=(await first.SubmitPackage(f.Course,f.Student,new(){RequestId=Guid.NewGuid(),ExpectedPreviousId=a2.Id},default)).Packages.First();
        await second.SavePackageDraft(f.Course,f.Teacher,b2.Id,new(){ExpectedVersion=0,Comment="合成乙私人評語"},default);
        var bTeacher=(await second.FormalPackages(f.Course,f.Teacher,default)).Packages.Single(p=>p.Id==b2.Id);
        Assert.Equal("合成乙私人評語",bTeacher.ReviewDraft!.Comment);
        Assert.All((await first.FormalPackages(f.Course,f.Teacher,default)).Packages,p=>Assert.Null(p.ReviewDraft));
        Assert.All((await second.FormalPackages(f.Course,f.Student,default)).Packages,p=>Assert.Null(p.ReviewDraft));
        foreach(var other in new[]{first,legacy}){
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.SavePackageDraft(f.Course,f.Teacher,b2.Id,new(){ExpectedVersion=1,Comment="合成越界草稿"},default))).StatusCode);
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.ReviewPackage(f.Course,f.Teacher,b2.Id,new(){RequestId=Guid.NewGuid()},true,default,1))).StatusCode);
            Assert.Equal(404,(await Assert.ThrowsAsync<CaseChatException>(()=>other.ReturnPackage(f.Course,f.Teacher,b2.Id,"合成越界退回",default,1))).StatusCode);
        }
        await second.ReviewPackage(f.Course,f.Teacher,b2.Id,new(){RequestId=Guid.NewGuid(),Comment="合成乙完成"},true,default,1);
        Assert.Equal(new[]{3,2,1},(await first.FormalPackages(f.Course,f.Teacher,default)).Packages.Select(p=>p.Version));
        Assert.Equal(new[]{2,1},(await second.FormalPackages(f.Course,f.Teacher,default)).Packages.Select(p=>p.Version));
        Assert.Equal(old.Id,Assert.Single((await legacy.FormalPackages(f.Course,f.Teacher,default)).Packages).Id);
        Assert.Equal("accepted",(await second.FormalPackages(f.Course,f.Teacher,default)).Packages.First().Status);
        Assert.Equal(5,(await first.Records(f.Course,f.Teacher,default)).Single(s=>s.Id==f.Student).Statistics.RoundTrips);
        Assert.Equal(4,(await second.Records(f.Course,f.Teacher,default)).Single(s=>s.Id==f.Student).Statistics.RoundTrips);
        Assert.All((await first.FormalPackages(f.Course,f.Student,default)).Latest!,source=>Assert.Contains(source.MessageId,a3.Stages.Select(stage=>stage.AnalysisMessageId)));
        await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"UPDATE case_formal_packages SET assignment_id=$2,status='accepted' WHERE id=$1",a3.Id,scope.Second));
        await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(f,"UPDATE case_formal_package_stages SET answer_text='改寫' WHERE package_id=$1",a3.Id));
    }

    [FormativeDatabaseFact] public async Task AssignmentScopesRejectForeignPackageSourcesEvenWhenTheirSnapshotsAreExact()
    {
        await using var scope=await AssignmentScopeFixture.Create();var f=scope.Data;
        foreach(var workflow in new[]{f.Workflow.WithAssignment(scope.Second),f.Workflow.WithAssignment(null)}){
            var source=await AnalyzeScope(f,workflow);
            await using var conn=await f.Db.OpenConnectionAsync();await using var tx=await conn.BeginTransactionAsync();var package=Guid.NewGuid();
            await ScopeSql(conn,"INSERT INTO case_formal_packages(id,course_id,student_id,version,submitted_at,assignment_id) VALUES($1,$2,$3,1,now(),$4)",package,f.Course,f.Student,scope.First);
            await Assert.ThrowsAsync<PostgresException>(()=>ScopeSql(conn,"""
                INSERT INTO case_formal_package_stages(package_id,stage,analysis_message_id,answer_text,feedback_text,annotations,model_name,prompt_version,rule_version,rule_snapshot)
                SELECT $1,'premorbid',m.id,m.content,a.content,COALESCE(a.annotations,'[]'::jsonb),a.model_name,a.prompt_version,COALESCE(a.rule_version,0),COALESCE(a.rule_snapshot,'[]'::jsonb)
                FROM case_analysis_messages m JOIN case_analysis_messages a ON a.in_reply_to=m.id WHERE m.id=$2
                """,package,source));
            await tx.RollbackAsync();
        }
    }

    [FormativeDatabaseFact] public async Task AssignmentScopeMigrationPreservesExistingUnassignedSessionsPackagesAndOriginals()
    {
        await using var conn=new NpgsqlConnection(Environment.GetEnvironmentVariable("FORMATIVE_TEST_CONNECTION"));await conn.OpenAsync();await using var tx=await conn.BeginTransactionAsync();
        var schema="case_scope_migration_"+Guid.NewGuid().ToString("N");
        await ScopeSql(conn,$"CREATE SCHEMA \"{schema}\"; SET LOCAL search_path TO \"{schema}\",public");
        var directory=Path.Combine(AppContext.BaseDirectory,"Database");
        foreach(var file in Directory.EnumerateFiles(directory,"*.sql").Where(path=>string.CompareOrdinal(Path.GetFileName(path),"049_")<0).OrderBy(path=>path,StringComparer.Ordinal))
            await ScopeSql(conn,await File.ReadAllTextAsync(file));
        var student=Guid.NewGuid();var course=Guid.NewGuid();var assignment=Guid.NewGuid();var package=Guid.NewGuid();
        await ScopeSql(conn,"INSERT INTO app_users(id,display_name) VALUES($1,'合成遷移帳號')",student);
        await ScopeSql(conn,"INSERT INTO courses(id,code,title,term_code,owner_user_id,status) VALUES($1,$2,'合成遷移課程','115-1',$3,'active')",course,"SCOPE-"+course.ToString("N"),student);
        await ScopeSql(conn,"INSERT INTO assignments(id,course_id,title,status) VALUES($1,$2,'合成既有作業','published')",assignment,course);
        await ScopeSql(conn,"INSERT INTO case_formal_packages(id,course_id,student_id,version,submitted_at) VALUES($1,$2,$3,1,now())",package,course,student);
        foreach(var stage in WholePackageStages){
            var session=Guid.NewGuid();var message=Guid.NewGuid();
            await ScopeSql(conn,"INSERT INTO case_analysis_sessions(id,course_id,student_id,stage) VALUES($1,$2,$3,$4)",session,course,student,stage);
            await ScopeSql(conn,"INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,model_name,prompt_version) VALUES($1,$2,'user','合成保留原文',1,'completed','mock-model','synthetic')",message,session);
            await ScopeSql(conn,"INSERT INTO case_analysis_messages(id,session_id,role,content,sequence_number,response_status,in_reply_to,model_name,prompt_version) VALUES($1,$2,'assistant','合成保留回饋',2,'completed',$3,'mock-model','synthetic')",Guid.NewGuid(),session,message);
            await ScopeSql(conn,"INSERT INTO case_formal_package_stages(package_id,stage,analysis_message_id,answer_text,feedback_text,annotations,model_name,prompt_version,rule_version,rule_snapshot) VALUES($1,$2,$3,'合成保留原文','合成保留回饋','[]','mock-model','synthetic',0,'[]')",package,stage,message);
        }
        await ScopeSql(conn,"SET CONSTRAINTS ALL IMMEDIATE");
        await ScopeSql(conn,await File.ReadAllTextAsync(Path.Combine(directory,"049_case_assignment_scopes.sql")));
        Assert.Equal(4L,await ScopeSql(conn,"SELECT count(*) FROM case_analysis_sessions WHERE assignment_id IS NULL"));
        Assert.Equal(1L,await ScopeSql(conn,"SELECT count(*) FROM case_formal_packages WHERE assignment_id IS NULL AND version=1"));
        Assert.Equal(4L,await ScopeSql(conn,"SELECT count(*) FROM case_formal_package_stages WHERE answer_text='合成保留原文' AND feedback_text='合成保留回饋'"));
        Assert.Equal(0L,await ScopeSql(conn,"SELECT count(*) FROM case_analysis_sessions WHERE assignment_id=$1",assignment));
        await tx.RollbackAsync();
    }

    private static async Task<Guid> AnalyzeScope(Fixture f,CaseAnalysisChat workflow,string stage="premorbid",string answer="合成範圍作答")
    {var id=Guid.NewGuid();await workflow.Send(f.Course,f.Student,stage,new(){RequestId=id,Content=answer},default);return id;}

    private static async Task<CaseFormalPackage> PackageScope(Fixture f,CaseAnalysisChat workflow,string label)
    {
        foreach(var stage in WholePackageStages)await AnalyzeScope(f,workflow,stage,$"合成{label}作業 {stage}");
        var id=Guid.NewGuid();return (await workflow.SubmitPackage(f.Course,f.Student,new(){RequestId=id},default)).Packages.Single(p=>p.Id==id);
    }

    private static async Task<object?> ScopeSql(Fixture fixture,string sql,params object?[] values)
    {await using var conn=await fixture.Db.OpenConnectionAsync();return await ScopeSql(conn,sql,values);}
    private static async Task<object?> ScopeSql(NpgsqlConnection conn,string sql,params object?[] values)
    {
        await using var cmd=new NpgsqlCommand(sql,conn);
        foreach(var value in values)if(value is null)cmd.Parameters.Add(new NpgsqlParameter{NpgsqlDbType=NpgsqlDbType.Uuid,Value=DBNull.Value});else cmd.Parameters.AddWithValue(value);
        return await cmd.ExecuteScalarAsync();
    }

    private sealed class AssignmentScopeFixture:IAsyncDisposable
    {
        public Fixture Data=null!;public Guid First=Guid.NewGuid(),Second=Guid.NewGuid(),External=Guid.NewGuid();
        public static async Task<AssignmentScopeFixture> Create()
        {
            var scope=new AssignmentScopeFixture{Data=await Fixture.Create()};
            foreach(var id in new[]{scope.First,scope.Second,scope.External})
                await scope.Data.Sql("INSERT INTO assignments(id,course_id,title,submission_mode,status) VALUES($1,$2,'合成範圍作業','individual','published')",id,id==scope.External?scope.Data.Other:scope.Data.Course);
            return scope;
        }
        public async ValueTask DisposeAsync()
        {
            // Append-only package fixtures are removed by the isolated schema teardown.
            if(await Data.Sql("SELECT EXISTS(SELECT 1 FROM case_formal_packages WHERE course_id=$1)",Data.Course) is not true){
                await Data.Sql("DELETE FROM case_analysis_messages WHERE session_id IN (SELECT id FROM case_analysis_sessions WHERE course_id=$1)",Data.Course);
                await Data.Sql("DELETE FROM case_analysis_sessions WHERE course_id=$1",Data.Course);
                await Data.Sql("DELETE FROM assignments WHERE id=ANY($1)",new[]{First,Second,External});
            }
            await Data.DisposeAsync();
        }
    }
}
