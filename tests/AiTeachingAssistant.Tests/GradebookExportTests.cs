using System.Security.Claims;
using System.Text.Json;
using AiTeachingAssistant.Controllers;
using AiTeachingAssistant.Models;
using AiTeachingAssistant.Services;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace AiTeachingAssistant.Tests;

public sealed class GradebookExportTests:IAsyncLifetime
{
    private NpgsqlDataSource db=null!;
    private readonly Guid teacher=Guid.NewGuid(),ta=Guid.NewGuid(),student=Guid.NewGuid(),peer=Guid.NewGuid(),course=Guid.NewGuid(),other=Guid.NewGuid(),first=Guid.NewGuid(),second=Guid.NewGuid(),foreign=Guid.NewGuid();
    private readonly string application="gradebook-export-test-"+Guid.NewGuid().ToString("N");
    private readonly List<Guid> users=[];
    private static bool Enabled=>!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("FORMATIVE_TEST_CONNECTION"));
    private async Task<object?> Sql(string sql,params object[] args){await using var cmd=db.CreateCommand(sql);foreach(var arg in args)cmd.Parameters.AddWithValue(arg);return await cmd.ExecuteScalarAsync();}
    public async Task InitializeAsync()
    {
        if(!Enabled)return;
        var settings=new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable("FORMATIVE_TEST_CONNECTION")){ApplicationName=application};
        Assert.Matches("^group_test_[a-f0-9]+$",settings.SearchPath!); // Never seed a real/public schema.
        db=NpgsqlDataSource.Create(settings.ConnectionString);
        users.AddRange([teacher,ta,student,peer]);
        foreach(var id in users)await Sql("INSERT INTO app_users(id,display_name,student_number) VALUES($1,'合成成績匯出學生',$2)",id,id==student?"001234":id==peer?"000007":id.ToString("N"));
        foreach(var id in new[]{course,other})await Sql("INSERT INTO courses(id,code,title,term_code,owner_user_id,status,grade_adjustment) VALUES($1,$2,'合成成績匯出課程','115-1',$3,'active',5)",id,"EXPORT-"+id.ToString("N"),teacher);
        foreach(var (id,role) in new[]{(teacher,"teacher"),(ta,"ta"),(student,"student"),(peer,"student")})await Sql("INSERT INTO course_members(course_id,user_id,course_role) VALUES($1,$2,$3)",course,id,role);
        foreach(var (id,owner,title,max) in new[]{(first,course,"合成線下作業",50),(second,course,"合成測驗",100),(foreign,other,"外課不得匯出",100)})
            await Sql("INSERT INTO course_grade_items(id,course_id,title,category,max_score,weight,created_by) VALUES($1,$2,$3,'offline_assignment',$4,1,$5)",id,owner,title,max,teacher);
        await Sql("INSERT INTO course_grade_scores(item_id,course_id,student_id,score,published_score,updated_by) VALUES($1,$2,$3,0,0,$4),($5,$2,$3,100,90,$4)",first,course,student,teacher,second);
        await Sql("INSERT INTO course_final_grades(course_id,student_id,adjustment,published_total) VALUES($1,$2,2,0),($1,$3,3,NULL)",course,student,peer);
    }
    private GradebookController Controller(Guid actor,bool preview=false)
    {
        var context=new DefaultHttpContext{User=new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier,actor.ToString())],"test"))};
        if(preview)context.Request.Headers[LearnerExperience.Header]="student";
        return new(db,new LearnerExperience(new HttpContextAccessor{HttpContext=context}){CourseRole=actor==teacher?"teacher":actor==ta?"ta":"student"}){ControllerContext=new(){HttpContext=context}};
    }
    private static void Status(int expected,IActionResult value)=>Assert.Equal(expected,Assert.IsAssignableFrom<ObjectResult>(value).StatusCode);
    private static JsonElement Json(IActionResult value)=>JsonSerializer.SerializeToElement(Assert.IsType<OkObjectResult>(value).Value);
    private static IXLCell Cell(IXLWorksheet sheet,int row,string header)=>sheet.Cell(row,sheet.Row(1).CellsUsed().Single(cell=>cell.GetString()==header).Address.ColumnNumber);
    private static int StudentRow(IXLWorksheet sheet,string number)=>sheet.RowsUsed().Skip(1).Single(row=>row.Cell(1).GetString()==number).RowNumber();

    [FormativeDatabaseFact]
    public async Task GradebookExportUsesSelectedItemsButKeepsWholeCourseAverageAndAllRosterRows()
    {
        var controller=Controller(teacher);var read=Json(await controller.Read(course,default));
        Assert.Equal(50m,read.GetProperty("averages").EnumerateArray().Single(row=>row.GetProperty("StudentId").GetGuid()==student).GetProperty("Average").GetDecimal());
        var file=Assert.IsType<FileContentResult>(await controller.Export(course,new(){ItemIds=[first]},default));
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",file.ContentType);Assert.EndsWith(".xlsx",file.FileDownloadName);
        Assert.Equal("no-store",controller.Response.Headers.CacheControl.ToString());Assert.Equal("no-cache",controller.Response.Headers.Pragma.ToString());
        using var book=new XLWorkbook(new MemoryStream(file.FileContents));var sheet=Assert.Single(book.Worksheets);
        Assert.Equal("課程成績",sheet.Name);Assert.Equal(3,sheet.RowsUsed().Count());Assert.Equal(7,sheet.Row(1).CellsUsed().Count());
        Assert.DoesNotContain(sheet.Row(1).CellsUsed(),cell=>cell.GetString().Contains("合成測驗"));
        var row=StudentRow(sheet,"001234");Assert.Equal(XLDataType.Text,sheet.Cell(row,1).DataType);
        Assert.Equal(0,Cell(sheet,row,"合成線下作業（滿分 50）").GetDouble());Assert.Equal("已公布",Cell(sheet,row,"公布狀態").GetText());
        Assert.Equal(2,Cell(sheet,row,"個人調分").GetDouble());Assert.Equal(57,Cell(sheet,row,"暫算總分").GetDouble());Assert.Equal(0,Cell(sheet,row,"已公布總分").GetDouble());
        var empty=StudentRow(sheet,"000007");Assert.True(Cell(sheet,empty,"合成線下作業（滿分 50）").IsEmpty());Assert.True(Cell(sheet,empty,"暫算總分").IsEmpty());Assert.True(Cell(sheet,empty,"已公布總分").IsEmpty());
        using var audit=JsonDocument.Parse((string)(await Sql("SELECT metadata::text FROM audit_events WHERE entity_id=$1 AND action='gradebook.exported'",course))!);
        Assert.Equal(2,audit.RootElement.GetProperty("studentCount").GetInt32());Assert.Equal(1,audit.RootElement.GetProperty("itemCount").GetInt32());
        Assert.DoesNotContain("001234",audit.RootElement.GetRawText());Assert.DoesNotContain("合成",audit.RootElement.GetRawText());
    }

    [FormativeDatabaseFact]
    public async Task GradebookExportRejectsInvalidIdsAndPreservesExplicitEmptyAndOrderedSelections()
    {
        var controller=Controller(teacher);
        foreach(var ids in new Guid[]?[]{null,[first,first],[foreign],[Guid.Empty],[Guid.NewGuid()]})Status(400,await controller.Export(course,new(){ItemIds=ids},default));
        Assert.Equal(0L,await Sql("SELECT count(*) FROM audit_events WHERE entity_id=$1 AND action='gradebook.exported'",course));
        var file=Assert.IsType<FileContentResult>(await controller.Export(course,new(){ItemIds=[]},default));
        using(var workbook=new XLWorkbook(new MemoryStream(file.FileContents))){var sheet=Assert.Single(workbook.Worksheets);Assert.Equal(5,sheet.Row(1).CellsUsed().Count());Assert.Equal(57,Cell(sheet,StudentRow(sheet,"001234"),"暫算總分").GetDouble());}
        file=Assert.IsType<FileContentResult>(await controller.Export(course,new(){ItemIds=[second,first]},default));
        using(var workbook=new XLWorkbook(new MemoryStream(file.FileContents))){var sheet=Assert.Single(workbook.Worksheets);Assert.Equal("合成測驗（滿分 100）",sheet.Cell(1,3).GetString());Assert.Equal("合成線下作業（滿分 50）",sheet.Cell(1,5).GetString());Assert.Equal("已公布（另有草稿）",sheet.Cell(StudentRow(sheet,"001234"),4).GetString());}
    }

    [FormativeDatabaseFact]
    public async Task GradebookExportPreservesReadRightsForRestrictedTaAndArchiveButRejectsStudentsAndPreview()
    {
        foreach(var actor in new[]{student,Guid.NewGuid()}){var denied=Controller(actor);Status(403,await denied.Export(course,new(){ItemIds=[first]},default));Assert.Equal("no-store",denied.Response.Headers.CacheControl.ToString());}
        Status(403,await Controller(teacher,true).Export(course,new(){ItemIds=[first]},default));
        await Sql("UPDATE course_members SET ta_restrictions=ARRAY['grading'] WHERE course_id=$1 AND user_id=$2",course,ta);
        Assert.IsType<FileContentResult>(await Controller(ta).Export(course,new(){ItemIds=[first]},default));
        await Sql("UPDATE courses SET status='archived' WHERE id=$1",course);
        Assert.IsType<FileContentResult>(await Controller(teacher).Export(course,new(){ItemIds=[first]},default));Assert.IsType<FileContentResult>(await Controller(ta).Export(course,new(){ItemIds=[first]},default));
        var own=Json(await Controller(student).Read(course,default));Assert.Single(own.GetProperty("students").EnumerateArray());Assert.Empty(own.GetProperty("averages").EnumerateArray());
        Assert.Equal(90m,own.GetProperty("scores").EnumerateArray().Single(row=>row.GetProperty("ItemId").GetGuid()==second).GetProperty("Score").GetDecimal());
        Assert.DoesNotContain(peer.ToString(),own.GetRawText());
    }

    [FormativeDatabaseFact]
    public async Task GradebookExportRejectsStudentItemAndCellLimitsWithoutPartialFilesOrAudit()
    {
        var controller=Controller(teacher);
        Status(413,await controller.Export(course,new(){ItemIds=Enumerable.Range(0,501).Select(_=>Guid.NewGuid()).ToArray()},default));
        var ids=Enumerable.Range(0,999).Select(_=>Guid.NewGuid()).ToArray();users.AddRange(ids);
        await Sql("INSERT INTO app_users(id,display_name) SELECT unnest($1::uuid[]),'合成容量學生'",ids);
        await Sql("INSERT INTO course_members(course_id,user_id,course_role) SELECT $1,unnest($2::uuid[]),'student'",course,ids);
        Status(413,await controller.Export(course,new(){ItemIds=[]},default));
        await Sql("DELETE FROM course_members WHERE course_id=$1 AND user_id=$2",course,ids[0]);
        var itemIds=Enumerable.Range(0,123).Select(_=>Guid.NewGuid()).ToArray();
        await Sql("INSERT INTO course_grade_items(id,course_id,title,category,max_score,weight,created_by) SELECT unnest($1::uuid[]),$2,'合成容量項目','other',100,1,$3",itemIds,course,teacher);
        Status(413,await controller.Export(course,new(){ItemIds=itemIds},default));
        Assert.Equal(0L,await Sql("SELECT count(*) FROM audit_events WHERE entity_id=$1 AND action='gradebook.exported'",course));
    }

    [FormativeDatabaseFact]
    public async Task GradebookExportRechecksRevokedStaffRightsAfterItsSnapshotRead()
    {
        await using var holder=await db.OpenConnectionAsync();await using var held=await holder.BeginTransactionAsync();
        await using(var gate=new NpgsqlCommand("LOCK TABLE course_grade_scores IN ACCESS EXCLUSIVE MODE",holder))await gate.ExecuteNonQueryAsync();
        var pending=Controller(teacher).Export(course,new(){ItemIds=[first]},default);var blocked=false;
        try{
            for(var poll=0;poll<100;poll++){
                blocked=(long)(await Sql("SELECT count(*) FROM pg_stat_activity WHERE application_name=$1 AND wait_event_type='Lock'",application))!>0;
                if(blocked)break;await Task.Delay(25);
            }
            if(blocked)await Sql("UPDATE course_members SET course_role='student' WHERE course_id=$1 AND user_id=$2",course,teacher);
        }finally{await held.CommitAsync();}
        Assert.True(blocked,"Export must reach the controlled snapshot read gate.");Status(403,await pending.WaitAsync(TimeSpan.FromSeconds(30)));
        Assert.Equal(0L,await Sql("SELECT count(*) FROM audit_events WHERE entity_id=$1 AND action='gradebook.exported'",course));
    }

    public async Task DisposeAsync()
    {
        if(!Enabled||db is null)return;
        await Sql("DELETE FROM audit_events WHERE entity_id=ANY($1)",new[]{course,other});await Sql("DELETE FROM course_final_grades WHERE course_id=ANY($1)",new[]{course,other});
        await Sql("DELETE FROM course_grade_scores WHERE course_id=ANY($1)",new[]{course,other});await Sql("DELETE FROM course_grade_items WHERE course_id=ANY($1)",new[]{course,other});
        await Sql("DELETE FROM course_members WHERE course_id=ANY($1)",new[]{course,other});await Sql("DELETE FROM courses WHERE id=ANY($1)",new[]{course,other});
        await Sql("DELETE FROM app_users WHERE id=ANY($1)",users.ToArray());await db.DisposeAsync();
    }
}
