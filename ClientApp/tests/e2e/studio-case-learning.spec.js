import {test,expect} from '@playwright/test'
import {readFileSync} from 'node:fs'
import {resolve,basename} from 'node:path'
import {fileURLToPath} from 'node:url'

// Every API is synthetic. Optional staged assets keep frontend/backend deployment atomic.
const portal=process.env.CASE_UI_ASSET_ROOT||fileURLToPath(new URL('../../../wwwroot/portal/',import.meta.url))
const courseId='learning-fixture',student='11111111-1111-4111-8111-111111111111',assignment='22222222-2222-4222-8222-222222222222',other='33333333-3333-4333-8333-333333333333',message='44444444-4444-4444-8444-444444444444',previous='55555555-5555-4555-8555-555555555555',packageId='66666666-6666-4666-8666-666666666666'
const returnedStudent='77777777-7777-4777-8777-777777777777',missingStudent='88888888-8888-4888-8888-888888888888'
const phases=[{key:'premorbid',label:'A 病前功能'},{key:'illnessCourse',label:'B 疾病病程'},{key:'functionalAssessment',label:'C 功能評估結果'},{key:'psychosocial',label:'D 心理社會條件'}]
const coverageAttemptId=(phase,number)=>`90000000-0000-4000-8000-${String(phase*100+number).padStart(12,'0')}`
const counts=phases.map((p,i)=>({stage:p.key,versionCount:i+2,analyzedVersionCount:i+1}))
const answer='合成版本原文：生活作息規律。',feedback='合成 AI 回饋：保留原文證據。',rules=[{code:'A1',phase:'A',label:'資料',enabled:true},{code:'A1a',phase:'A',label:'生活作息',enabled:true}]
async function fixture(page,role='teacher',options={}){
 const requests=[],unexpected=[],teacher=role==='teacher',staff=['teacher','ta'].includes(role),person={id:student,displayName:'合成學生',studentNumber:'S001',isEnrolled:true}
 let exports=0
 const course={id:courseId,title:'學習歷程合成課程',code:'HISTORY',termCode:'115-1',status:'active',courseRole:role,isOwner:teacher,canPractice:staff,caseAnalysisEnabled:true,taRestrictions:[],studentCount:3,resourceCount:0,quizCount:0,reportCount:0}
 await page.route('**/*',async route=>{
  const req=route.request(),url=new URL(req.url()),path=url.pathname,method=req.method()
  if(path.startsWith('/portal/assets/'))return route.fulfill({body:readFileSync(resolve(portal,'assets',basename(path))),contentType:path.endsWith('.js')?'text/javascript':'text/css'})
  if(!path.startsWith('/api/'))return route.fulfill({body:readFileSync(resolve(portal,'index.html')),contentType:'text/html'})
  const p=path.slice(4),scope=url.searchParams.get('assignmentId');requests.push({path:p,scope,method,query:Object.fromEntries(url.searchParams)})
  if(method!=='GET'){unexpected.push(`${method} ${p}`);return route.fulfill({status:405,json:{error:'此合成流程不允許資料寫入或模型呼叫'}})}
  let data
  if(p==='/auth/session')data={user:{id:staff?'synthetic-staff':student,displayName:staff?'合成教師':'合成學生',role:'Member',canTeach:staff,canCreateCourses:teacher,hasStudentCourses:!staff}}
  else if(p==='/auth/csrf')data={token:'synthetic-token'}
  else if(p==='/notifications')data={total:0,courses:[]}
  else if(p==='/academic-calendar')data={currentTerm:'115-1',terms:['115-1'],semesters:[]}
  else if(p==='/courses')data=[course]
  else if(p===`/courses/${courseId}`)data=course
  else if(p===`/courses/${courseId}/case-analysis/assignments`)data={assignments:[{id:assignment,title:'個案作業一',status:'published',canWrite:true},{id:other,title:'個案作業二',status:'published',canWrite:true}]}
  else if(p===`/courses/${courseId}/case-analysis`)data={enabled:true,canChat:true,canReview:staff,canReviewFormal:staff,canReviewDrafts:teacher,canUseTesting:staff,canChooseModel:false,canMaintainRules:false,isPractice:staff,canSubmitFormal:!staff,stages:phases,classifications:rules}
  else if(p.endsWith('/learning-export')&&options.exportWorkbook){
   exports++
   if(!teacher)return route.fulfill({status:403,json:{error:'沒有匯出權限'}})
   if(options.failExportOnce&&exports===1)return route.fulfill({status:413,json:{error:'報表超出上限，請縮小範圍。'}})
   if(options.exportReady)await options.exportReady
   const filename=url.searchParams.has('studentId')?'個案分析_學習歷程_合成課程_作業一_000123.xlsx':'個案分析_學習歷程_合成課程_作業一.xlsx'
   return route.fulfill({body:readFileSync(options.exportWorkbook),headers:{'Content-Type':'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet','Content-Disposition':`attachment; filename*=UTF-8''${encodeURIComponent(filename)}`,'Cache-Control':'no-store'}})
  }
  else if(p.endsWith('/learning-statistics')){
   if(!teacher)return route.fulfill({status:403,json:{error:'沒有查閱權限'}})
   const n=scope===assignment?3:scope===other?2:1
   data={assignmentId:scope,assignmentTitle:scope===assignment?'個案作業一':scope===other?'個案作業二':null,summary:{enrolled:n,missing:n-1,handed:1,pendingReview:0,returned:0,completed:1},students:[{...person,status:'accepted',formalSubmissionCount:2,returnCount:1,stages:counts.map(s=>({...s,latestAnalysis:{messageId:message,number:2,modelName:'saved-model',identified:1,total:2,percentage:50}})),totalVersionCount:14,analyzedVersionCount:10,draftVersionCount:3,lastUpdatedAt:'2026-12-01T03:00:00Z',latestPackageId:packageId}],page:1,pageSize:20,total:1,hasMore:false}
   const completed=data.students[0],roster=[completed]
   if(n===3)roster.push({...completed,id:returnedStudent,displayName:'合成退回學生',studentNumber:'S002',status:'returned',formalSubmissionCount:1})
   if(n>1)roster.push({...completed,id:missingStudent,displayName:'合成草稿學生',studentNumber:'S003',status:'missing',formalSubmissionCount:0,returnCount:0,draftVersionCount:14,latestPackageId:null})
   data.summary={enrolled:n,missing:n>1?1:0,handed:1,pendingReview:0,returned:n===3?1:0,completed:1}
   const filter=url.searchParams.get('status')||'all',search=(url.searchParams.get('search')||'').toLowerCase()
   const filtered=roster.filter(p=>(filter==='all'||filter==='hasSubmission'&&p.formalSubmissionCount>0||p.status===filter)&&`${p.displayName} ${p.studentNumber}`.toLowerCase().includes(search))
   data.page=Number(url.searchParams.get('page')||1);data.total=filtered.length;data.students=filtered.slice((data.page-1)*20,data.page*20);data.hasMore=data.page*20<data.total
  }
  else if(p.endsWith(`/learning-history/${student}/compare`))data={revisions:[{id:previous,label:'#1',content:answer},{id:message,label:'#2',content:answer}]}
  else if(p.endsWith(`/learning-history/${student}`)){
   const stage=url.searchParams.get('stage')||'premorbid'
   data={student:person,assignmentId:scope,assignmentTitle:scope===assignment?'個案作業一':null,stages:counts,events:['submitted','accepted','returned','resubmitted'].map((kind,i)=>({id:`event-${i}`,kind,packageId,formalVersion:i===3?2:1,at:`2026-12-01T0${i}:00:00Z`,reviewerName:i===1?'合成教師':null,comment:i===2?'合成退回原因':null})),analyses:[{id:message,stage,number:2,status:'completed',createdAt:'2026-12-01T00:00:00Z',completedAt:'2026-12-01T00:00:05Z',modelName:'new-model',modelProfile:'qwen',ruleVersion:2,promptVersion:'v2',coverage:{identified:0,total:2,percentage:0},contentRelation:'unchanged',comparedMessageId:previous,comparedNumber:1,modelChanged:true},{id:previous,stage,number:1,status:'failed',trashedAt:'2026-12-01T01:00:00Z',modelName:'old-model',coverage:null,contentRelation:'initial'}],page:1,pageSize:20,total:2,hasMore:false}
   if(options.individualEvents)data.events=['submitted','returned','resubmitted','returned'].map((kind,i)=>({id:`event-${i}`,kind,packageId,formalVersion:i<2?1:2,at:`2026-12-01T0${i}:00:00Z`,reviewerName:kind==='returned'?'合成教師':null,comment:kind==='returned'?(i===3?'合成退回原因，請補充說明。'.repeat(60):'合成退回原因'):null}))
   data.timeline={firstAttemptAt:'2026-11-21T00:00:00Z',lastAttemptAt:'2026-12-01T00:00:00Z',buckets:phases.map((p,i)=>({stage:p.key,firstAttemptAt:`2026-${i===0?'11-21':i===1?'11-22':i===2?'11-26':'12-01'}T00:00:00Z`,lastAttemptAt:`2026-${i===0?'11-21':i===1?'11-22':i===2?'11-26':'12-01'}T00:00:00Z`,count:i+2}))}
   data.timeline.buckets.forEach(bucket=>bucket.attemptTimes=Array.from({length:bucket.count},()=>bucket.firstAttemptAt))
   if(options.stageSwitch){
    const start=Date.parse('2026-11-21T00:00:00Z'),offsets={premorbid:Array.from({length:20},(_,i)=>i/24),illnessCourse:[5],functionalAssessment:[],psychosocial:[9,10]}
    const time=day=>new Date(start+day*86400000).toISOString()
    data.stages=phases.map(p=>({stage:p.key,versionCount:offsets[p.key].length,analyzedVersionCount:offsets[p.key].length}))
    data.timeline={firstAttemptAt:time(0),lastAttemptAt:time(10),buckets:phases.flatMap(p=>offsets[p.key].map(day=>({stage:p.key,firstAttemptAt:time(day),lastAttemptAt:time(day),count:1,attemptTimes:[time(day)]})))}
    data.analyses=offsets[stage].map((day,i)=>({id:`synthetic-${stage}-${i}`,stage,number:i+1,status:'completed',createdAt:time(day),modelName:'saved-model-name-that-wraps-'+('long-provider-model-tag-'.repeat(5)),modelProfile:'qwen',promptVersion:'stored-prompt-v1',ruleVersion:2,coverage:{identified:1,total:2,percentage:50},contentRelation:i?'different':'initial'}));data.total=data.analyses.length
    if(stage!=='premorbid')await new Promise(resolve=>setTimeout(resolve,350))
   }
   if(options.exampleDates){
    const start=Date.parse('2026-11-25T00:00:00Z'),time=day=>new Date(start+day*86400000).toISOString(),days={premorbid:[0,1,2,6,7],illnessCourse:[1,2,6,7],functionalAssessment:[1,2,6],psychosocial:[1,6,6.1]}
    data.stages=phases.map(p=>({stage:p.key,versionCount:days[p.key].length,analyzedVersionCount:days[p.key].length}))
    data.timeline={firstAttemptAt:time(0),lastAttemptAt:time(7),buckets:phases.flatMap(p=>days[p.key].map(day=>({stage:p.key,firstAttemptAt:time(day),lastAttemptAt:time(day),count:1,attemptTimes:[time(day)]})))}
    data.events=[['submitted',5,1],['returned',5.1,1],['resubmitted',6,2],['accepted',6.05,2],['returned',6.1,2],['resubmitted',6.15,3],['returned',7.1,3]].map(([kind,day,formalVersion],i)=>({id:`example-${i}`,kind,at:time(day),formalVersion,packageId}))
   }
   if(options.timelineCoverage){
    // Distinct IDs deliberately share timestamps: coverage must never be joined by time or the current list page.
    const values=[[3,6,4,4,0,'failed',2,'pending'],[9,10],[1],[0]],time='2026-12-01T00:00:00Z'
    const attempts=phases.flatMap((phase,index)=>values[index].map((value,i)=>({messageId:coverageAttemptId(index,i+1),stage:phase.key,number:i+1,createdAt:index===2?'2026-11-30T00:00:00Z':time,status:typeof value==='number'?'completed':value,trashedAt:index===0&&i===2?'2026-12-02T00:00:00Z':null,coverage:typeof value==='number'?{identified:value,total:14,percentage:Math.round(value/14*1000)/10}:null})))
    data.timeline={firstAttemptAt:'2026-11-30T00:00:00Z',lastAttemptAt:time,attempts,buckets:attempts.map(item=>({stage:item.stage,firstAttemptAt:item.createdAt,lastAttemptAt:item.createdAt,count:1,attemptTimes:[item.createdAt]}))}
    data.stages=phases.map(phase=>({stage:phase.key,versionCount:attempts.filter(item=>item.stage===phase.key).length,analyzedVersionCount:attempts.filter(item=>item.stage===phase.key&&item.status==='completed').length}))
    const stageAttempts=attempts.filter(item=>item.stage===stage)
    data.analyses=stageAttempts.slice(-3).reverse().map(({messageId,...item})=>({...item,id:messageId,modelName:'synthetic-coverage-model',ruleVersion:1,contentRelation:item.number===1?'initial':'different'}))
    data.total=stageAttempts.length;data.pageSize=3;data.hasMore=data.total>data.analyses.length
    if(stage!=='premorbid')await new Promise(resolve=>setTimeout(resolve,350))
   }
  }
  else if(p.includes(`/records/${student}/`)){
   const id=url.searchParams.get('target'),deleted=url.searchParams.get('trashed')==='true'
   if(!id||id===previous&&!deleted)return route.fulfill({status:404,json:{error:'指定作答不存在'}})
   data={sessions:[{id:'saved-session',status:'closed',messages:[{id,role:'user',status:id===previous?'failed':'completed',content:answer,historyNumber:id===previous?1:2,trashedAt:deleted?'2026-12-01':null},...(id===previous?[]:[{id:'reply',role:'assistant',status:'completed',replyTo:id,content:feedback,annotations:[],ruleSnapshot:rules}])]}],pagination:{totalCount:1,trashCount:1,nextCursor:null}}
  }
  else if(p.endsWith('/case-analysis/packages'))data={students:[person],packages:[{id:packageId,studentId:student,studentName:person.displayName,version:2,status:'submitted',submittedAt:'2026-12-01T03:00:00Z',reviews:[],stages:phases.map(s=>({stage:s.key,analysisMessageId:message,answer,feedback,ruleSnapshot:rules,annotations:[]}))}],latest:[]}
  else if(p.endsWith('/case-analysis/records'))data={students:[{...person,statistics:{},stages:[]}]}
  else if(p.includes('/case-analysis/stages/'))data={sessions:[],activeSessionId:null}
  else if(p.endsWith('/case-analysis/submissions'))data={submissions:[],students:[person],assignments:[]}
  if(data===undefined){unexpected.push(`${method} ${p}`);return route.fulfill({status:404,json:{error:'未定義合成端點'}})}
  return route.fulfill({json:data})
 })
 return {requests,unexpected}
}
const url=(view='statistics',scope=assignment)=>`/courses/${courseId}?section=case-analysis&caseView=${view}${scope?`&assignment=${scope}`:''}`
for(const width of [1440,390])test(`timeline classification counts and changes follow exact versions at ${width}px`,async({page},testInfo)=>{
 await page.setViewportSize({width,height:900});const state=await fixture(page,'teacher',{timelineCoverage:true,individualEvents:true})
 await page.goto(url('history')+`&student=${student}`)
 const chart=page.locator('[data-learning-timeline]'),scroll=chart.locator('[data-timeline-scroll]')
 await expect(chart.locator('[data-timeline-marker]')).toHaveCount(12);await expect(page.locator('[data-analysis-version]')).toHaveCount(3)
 const marker=(phase,number)=>chart.locator(`[data-timeline-marker][data-message-id="${coverageAttemptId(phase,number)}"]`)
 for(const [number,count,direction,arrow] of [[1,'3',null,null],[2,'6','up','↑'],[3,'4','down','↓'],[4,'4','flat','→'],[5,'0','down','↓'],[6,'—',null,null],[7,'2',null,null],[8,'—',null,null]]){
  const item=marker(0,number);await expect(item).toHaveCount(1);await expect(item.locator('[data-timeline-identified]')).toHaveText(count)
  if(direction){await expect(item.locator('[data-timeline-change]')).toHaveText(arrow);await expect(item.locator('[data-timeline-change]')).toHaveAttribute('data-direction',direction)}
  else await expect(item.locator('[data-timeline-change]')).toHaveCount(0)
 }
 await expect(marker(1,1).locator('[data-timeline-identified]')).toHaveText('9');await expect(marker(1,1).locator('[data-timeline-change]')).toHaveCount(0)
 await expect(marker(1,2).locator('[data-timeline-change]')).toHaveText('↑')
 await expect(marker(3,1).locator('[data-timeline-identified]')).toHaveText('0');await expect(marker(3,1).locator('[data-timeline-change]')).toHaveCount(0)
 const identified=marker(0,2).locator('[data-timeline-identified]')
 expect(await identified.evaluate(el=>getComputedStyle(el).color)).toBe('rgb(220, 38, 38)')
 const valueStyle=await marker(0,2).locator('.timeline-identified-value').evaluate(el=>{const style=getComputedStyle(el);return {background:style.backgroundColor,radius:style.borderRadius,padding:style.padding}})
 expect(valueStyle).toEqual({background:'rgba(0, 0, 0, 0)',radius:'0px',padding:'0px'})
 const neutrals=await chart.locator('[data-timeline-change],.timeline-phase,[data-timeline-marker],[data-timeline-event-marker]').evaluateAll(els=>els.flatMap(el=>{const style=getComputedStyle(el);return [style.color,...(el.matches('[data-timeline-marker],[data-timeline-event-marker]')?[style.borderTopColor]:[])]}))
 for(const color of neutrals){const rgb=color.match(/[\d.]+/g).slice(0,3).map(Number);expect(Math.max(...rgb)-Math.min(...rgb),`Expected a neutral timeline color: ${color}`).toBeLessThanOrEqual(40)}
 const formal=chart.locator('[data-timeline-event-marker]');await expect(formal).toHaveCount(4)
 expect(await formal.evaluateAll(els=>els.map(el=>el.dataset.eventKind))).toEqual(['submitted','returned','resubmitted','returned'])
 await expect(formal.nth(2).locator('[data-timeline-formal-version]')).toHaveText('2')
 await expect(chart.locator('[data-timeline-submission-total]')).toHaveAttribute('data-count','2')
 const day=chart.locator('[data-timeline-row="premorbid"] [data-timeline-day-group][data-day="2026-12-01"]'),eventDay=chart.locator('[data-timeline-formal-row] [data-timeline-day-group][data-day="2026-12-01"]')
 await expect(day.locator('[data-timeline-marker-date]')).toHaveText('12/01');await expect(eventDay.locator('[data-timeline-marker-date]')).toHaveText('12/01')
 const alignment=async()=>{
  const attemptBox=await day.boundingBox(),eventBox=await eventDay.boundingBox()
  expect(Math.abs(attemptBox.x+attemptBox.width/2-eventBox.x-eventBox.width/2)).toBeLessThanOrEqual(1)
  expect(await chart.locator('[data-timeline-marker]').evaluateAll(els=>els.every(el=>el.querySelectorAll('[data-timeline-tutor-icon]').length===1))).toBe(true)
  expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 }
 await alignment()
 await marker(0,7).click();await expect(marker(0,7)).toHaveAttribute('aria-pressed','true')
 const detail=chart.locator('[data-timeline-detail]'),detailText=await detail.textContent(),initialUrl=page.url(),initialScrollLeft=await scroll.evaluate(el=>el.scrollLeft)
 if(width<500)expect(initialScrollLeft).toBeGreaterThan(0)
 await chart.screenshot({path:testInfo.outputPath('classification-timeline.png'),animations:'disabled'})
 await page.locator('.history-phases').evaluate(el=>window.scrollTo(0,el.getBoundingClientRect().top+window.scrollY-100))
 const initialY=await page.evaluate(()=>window.scrollY)
 await page.locator('[data-history-stage="illnessCourse"]').click();await expect(page.locator('[data-history-stage-results]')).toHaveAttribute('aria-busy','true')
 expect(Math.abs(await page.evaluate(()=>window.scrollY)-initialY)).toBeLessThanOrEqual(2)
 await expect(page.locator('[data-history-stage-results]')).toHaveAttribute('aria-busy','false');await expect(page.locator('[data-analysis-version]')).toHaveCount(2)
 expect(Math.abs(await page.evaluate(()=>window.scrollY)-initialY)).toBeLessThanOrEqual(2);expect(page.url()).toBe(initialUrl)
 await expect(chart.locator('[data-timeline-marker]')).toHaveCount(12);await expect(marker(0,7)).toHaveAttribute('aria-pressed','true')
 expect(await detail.textContent()).toBe(detailText);expect(await scroll.evaluate(el=>el.scrollLeft)).toBe(initialScrollLeft)
 await expect(marker(0,2).locator('[data-timeline-identified]')).toHaveText('6');await expect(marker(0,2).locator('[data-timeline-change]')).toHaveText('↑')
 await alignment();await page.evaluate(()=>document.documentElement.dataset.theme='dark')
 await chart.screenshot({path:testInfo.outputPath('classification-timeline-dark.png'),animations:'disabled'})
 const darkStyle=await marker(0,2).evaluate(el=>{const rgb=color=>color.match(/[\d.]+/g).slice(0,3).map(Number),luminance=color=>rgb(color).map(v=>{v/=255;return v<=.04045?v/12.92:((v+.055)/1.055)**2.4}).reduce((sum,v,i)=>sum+v*[.2126,.7152,.0722][i],0),background=getComputedStyle(el).backgroundColor,score=getComputedStyle(el.querySelector('[data-timeline-identified]')).color,arrow=rgb(getComputedStyle(el.querySelector('[data-timeline-change]')).color),a=luminance(background),b=luminance(score);return {background,score,arrowSpread:Math.max(...arrow)-Math.min(...arrow),contrast:(Math.max(a,b)+.05)/(Math.min(a,b)+.05)}})
 expect(['rgb(23, 23, 23)','rgb(38, 38, 38)']).toContain(darkStyle.background);expect(darkStyle.score).toBe('rgb(248, 113, 113)');expect(darkStyle.arrowSpread).toBe(0);expect(darkStyle.contrast).toBeGreaterThanOrEqual(4.5)
 expect(state.requests.filter(r=>r.path.endsWith(`/learning-history/${student}`))).toHaveLength(2)
 expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
for(const width of [1440,390])test(`Excel downloads preserve applied scope and full individual history at ${width}px`,async({page},testInfo)=>{
 test.skip(!process.env.CASE_EXPORT_FIXTURE,'Run writer tests with CASE_LEARNING_EXCEL_ARTIFACT=1, then set CASE_EXPORT_FIXTURE to the synthetic workbook.')
 let release;const ready=new Promise(resolve=>release=resolve),state=await fixture(page,'teacher',{exportWorkbook:process.env.CASE_EXPORT_FIXTURE,exportReady:ready})
 await page.setViewportSize({width,height:1000});await page.goto(url());const button=page.locator('[data-learning-export-button]')
 await expect(button).toBeEnabled();await page.locator('[data-learning-search]').fill('unsent search')
 const first=page.waitForEvent('download');await button.click();await expect(button).toBeDisabled();await expect(page.getByRole('status')).toContainText('正在產生 Excel')
 await expect.poll(()=>state.requests.filter(r=>r.path.endsWith('/learning-export')).length).toBe(1)
 expect(state.requests.at(-1).query).toEqual({search:'',status:'hasSubmission',assignmentId:assignment});release()
 const download=await first;expect(download.suggestedFilename()).toBe('個案分析_學習歷程_合成課程_作業一.xlsx');await download.saveAs(testInfo.outputPath('class.xlsx'))
 expect(readFileSync(await download.path())).toEqual(readFileSync(process.env.CASE_EXPORT_FIXTURE));await expect(button).toBeEnabled()
 await page.locator('[data-learning-search]').fill('');await page.locator('[data-learning-group="missing"]').click();await expect(page.locator('[data-learning-student]')).toContainText('合成草稿學生')
 const missing=page.waitForEvent('download');await button.click();await missing;expect(state.requests.at(-1).query).toEqual({search:'',status:'missing',assignmentId:assignment})
 await page.goto(url('history')+`&student=${student}`);await expect(button).toBeEnabled();await expect(page.locator('[data-learning-export]')).toContainText('全部 A／B／C／D')
 const individual=page.waitForEvent('download');await button.click();const personal=await individual;expect(personal.suggestedFilename()).toContain('000123.xlsx');await personal.saveAs(testInfo.outputPath('individual.xlsx'))
 expect(state.requests.at(-1).query).toEqual({studentId:student,assignmentId:assignment});expect(state.unexpected).toEqual([])
 await page.locator('[data-learning-export]').screenshot({path:testInfo.outputPath('export-button.png')})
})
test('Excel export reports a limit error and permits retry',async({page})=>{
 test.skip(!process.env.CASE_EXPORT_FIXTURE,'Requires the synthetic writer fixture.')
 const state=await fixture(page,'teacher',{exportWorkbook:process.env.CASE_EXPORT_FIXTURE,failExportOnce:true});await page.goto(url());const button=page.locator('[data-learning-export-button]')
 await button.click();await expect(page.locator('[data-learning-export] [role=alert]')).toContainText('請縮小範圍');await expect(button).toBeEnabled()
 const pending=page.waitForEvent('download');await button.click();await pending;await expect(page.locator('[data-learning-export] [role=alert]')).toHaveCount(0);expect(state.unexpected).toEqual([])
})
for(const width of [1440,390])test(`busy timeline dates reserve space for separate attempt and formal icons at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1000});const state=await fixture(page,'teacher',{exampleDates:true});await page.goto(url('history')+`&student=${student}`)
 await expect(page.locator('[data-timeline-marker]')).toHaveCount(15);await expect(page.locator('[data-timeline-event-marker]')).toHaveCount(7)
 const alignment=await page.locator('[data-learning-timeline]').evaluate(chart=>{
  const rows=[...chart.querySelectorAll('[data-timeline-row]')].map(row=>{
   const box=row.getBoundingClientRect(),groups=[...row.querySelectorAll('[data-timeline-day-group]')].map(group=>group.getBoundingClientRect())
   return {stage:row.dataset.timelineRow,top:Math.min(...groups.map(group=>group.top))-box.top,bottom:box.bottom-Math.max(...groups.map(group=>group.bottom))}
  })
  const dates=[...chart.querySelectorAll('[data-timeline-day-group]:not([data-wide="true"])')].map(group=>{
   const icons=[...group.querySelectorAll('[data-timeline-marker],[data-timeline-event-marker]')].map(icon=>icon.getBoundingClientRect()),range=document.createRange();range.selectNodeContents(group.querySelector('[data-timeline-marker-date] time'));const date=range.getBoundingClientRect()
   return {day:group.dataset.day,offset:date.left+date.width/2-(icons[0].left+icons.at(-1).right)/2}
  })
  return {rows,dates}
 })
 for(const row of alignment.rows){expect(row.top,JSON.stringify(row)).toBeGreaterThanOrEqual(10);expect(Math.abs(row.top-row.bottom),JSON.stringify(row)).toBeLessThanOrEqual(2)}
 for(const date of alignment.dates)expect(Math.abs(date.offset),JSON.stringify(date)).toBeLessThanOrEqual(1)
 const formal=page.locator('[data-timeline-formal-row]'),scroll=page.locator('[data-timeline-scroll]'),groups=formal.locator('[data-timeline-day-group]')
 expect(await groups.evaluateAll(els=>els.map(el=>el.dataset.day))).toEqual(['2026-11-30','2026-12-01','2026-12-02'])
 const nov=groups.nth(0),dec=groups.nth(1),last=groups.nth(2)
 await expect(nov.locator('[data-timeline-event-marker]')).toHaveCount(2);await expect(dec.locator('[data-timeline-event-marker]')).toHaveCount(4)
 await expect(dec.locator('[data-timeline-formal-version]')).toHaveText(['2','3'])
 const bounds=await Promise.all([nov,dec,last].map(el=>el.boundingBox()))
 expect(bounds[0].x+bounds[0].width).toBeLessThan(bounds[1].x);expect(bounds[1].x+bounds[1].width).toBeLessThan(bounds[2].x)
 const d=page.locator('[data-timeline-row="psychosocial"] [data-timeline-day-group][data-day="2026-12-01"]')
 await expect(d.locator('[data-timeline-marker]')).toHaveCount(2)
 expect(await d.locator('[data-timeline-marker]').evaluateAll(els=>els.every(el=>el.dataset.count==='1'&&el.querySelectorAll('svg').length===1))).toBe(true)
 const db=await d.boundingBox();expect(Math.abs(db.x+db.width/2-bounds[1].x-bounds[1].width/2)).toBeLessThanOrEqual(1)
 await expect(page.locator('[data-timeline-submission-total]')).toHaveAttribute('data-count','3')
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 if(width<500){
  expect(await scroll.evaluate(el=>el.scrollWidth>el.clientWidth)).toBe(true)
  await scroll.evaluate(el=>el.scrollLeft=el.scrollWidth)
  await expect.poll(()=>scroll.evaluate(el=>el.scrollLeft)).toBeGreaterThan(0)
  const dayCenter=await d.evaluate(el=>{const b=el.getBoundingClientRect();return b.left+b.width/2}),eventCenter=await dec.evaluate(el=>{const b=el.getBoundingClientRect();return b.left+b.width/2})
  expect(Math.abs(dayCenter-eventCenter)).toBeLessThanOrEqual(1)
 }
 await page.locator('[data-learning-timeline]').screenshot({path:`test-results/learning-date-groups-${width}.png`})
 expect(state.unexpected).toEqual([])
})
async function checkTimelineDatesAndTotals(page){
 for(const [stage,count] of [['premorbid',20],['illnessCourse',1],['functionalAssessment',0],['psychosocial',2]]){
  const row=page.locator(`[data-timeline-row="${stage}"]`)
  await expect(row.locator(`[data-timeline-stage-total="${stage}"]`)).toContainText(String(count));await expect(row.locator(`[data-timeline-stage-total="${stage}"]`)).toContainText('作答')
  await expect(row.locator('[data-timeline-marker]')).toHaveCount(count)
  expect(await row.locator('[data-timeline-marker]').evaluateAll(markers=>markers.every(marker=>marker.dataset.count==='1'&&marker.querySelectorAll('svg').length===1))).toBe(true)
 }
 await expect(page.locator('[data-timeline-submission-total]')).toContainText('2');await expect(page.locator('[data-timeline-submission-total]')).toContainText('正式繳交')
 const labels=await page.locator('[data-timeline-marker-date]').allTextContents();expect(labels.length).toBeGreaterThan(0)
 for(const label of labels){expect(label).toMatch(/\d{2}\/\d{2}/);expect(label).not.toMatch(/2026|\d{1,2}:\d{2}/)}
 const issues=await page.locator('[data-learning-timeline]').evaluate(chart=>{
  const issues=[]
  const columns=new Map(),viewport=chart.querySelector('[data-timeline-scroll]').getBoundingClientRect()
  for(const row of chart.querySelectorAll('[data-timeline-row],[data-timeline-formal-row]')){
   const total=row.querySelector('[data-timeline-stage-total],[data-timeline-submission-total]').getBoundingClientRect()
   let previous
   for(const group of row.querySelectorAll('[data-timeline-day-group]')){
    const box=group.getBoundingClientRect(),date=group.querySelector('[data-timeline-marker-date]')?.getBoundingClientRect(),markers=[...group.querySelectorAll('[data-timeline-marker],[data-timeline-event-marker]')].map(el=>el.getBoundingClientRect())
    if(previous&&(previous.day>=group.dataset.day||previous.right>box.left-1))issues.push('day groups overlap or are out of order')
    previous={day:group.dataset.day,right:box.right}
    if(columns.has(group.dataset.day)&&Math.abs(columns.get(group.dataset.day)-(box.left+box.width/2))>1)issues.push('day columns differ across stages')
    columns.set(group.dataset.day,box.left+box.width/2)
    if(date&&markers.some(marker=>date.top<marker.bottom-1))issues.push('date not below icons')
    markers.forEach((marker,i)=>{if(i&&marker.left<markers[i-1].right+1)issues.push('attempt borders overlap')})
   }
   if(total.right>viewport.right+1||total.left<viewport.left)issues.push('sticky total outside viewport')
  }
  return issues
 });expect(issues).toEqual([])
 if(page.viewportSize().width<500){
  const scroll=page.locator('[data-timeline-scroll]'),date=page.locator('[data-timeline-row="premorbid"] [data-timeline-day-group][data-wide="true"]').first().locator('[data-timeline-marker-date]')
  const visible=async()=>{const caption=await date.boundingBox(),left=await page.locator('[data-timeline-row="premorbid"] .timeline-row-label').boundingBox(),right=await page.locator('[data-timeline-stage-total="premorbid"]').boundingBox();expect(caption.x).toBeGreaterThanOrEqual(left.x+left.width);expect(caption.x+caption.width).toBeLessThanOrEqual(right.x)}
  await visible();await scroll.evaluate(el=>el.scrollLeft=150);await visible();await scroll.evaluate(el=>el.scrollLeft=0)
 }
}

for(const width of [1440,390])test(`teacher class and individual learning history remains scoped at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1000});const state=await fixture(page);await page.goto(url())
 await expect(page.locator('[data-summary="enrolled"]')).toHaveText('3');await expect(page.locator('[data-review-student-select]')).toHaveCount(0)
 await expect(page.locator('[data-learning-statistics]')).toContainText('已繳交＝待審閱＋已完成');await expect(page.locator('[data-learning-statistics]')).toContainText('1/2 · 50%')
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 await page.locator('[data-learning-statistics]').screenshot({path:`test-results/learning-statistics-${width}.png`})
 await page.locator(`[data-learning-student="${student}"]`).getByRole('link',{name:'個別學習歷程',exact:true}).click();await expect(page.locator('[data-learning-history]')).toBeVisible()
 await expect(page.getByRole('heading',{name:'正式繳交時間序列',exact:true})).toHaveCount(0);await expect(page.locator('[data-learning-event]')).toHaveCount(0)
 await expect(page.locator('[data-timeline-event-marker]')).toHaveCount(4)
 await page.locator('[data-timeline-event-marker][data-event-kind="returned"]').click();await expect(page.locator('[data-learning-event]')).toHaveCount(1);await expect(page.locator('[data-learning-event="returned"]')).toContainText('合成退回原因')
 await page.locator('[data-timeline-event-marker][data-event-kind="accepted"]').click();await expect(page.locator('[data-learning-event="accepted"]')).toContainText('合成教師')
 await expect(page.locator(`[data-analysis-version="${message}"]`)).toContainText('0/2 · 0%');await expect(page.locator(`[data-analysis-version="${previous}"]`)).toContainText('尚未分析')
 const compare=page.getByRole('button',{name:'比較 #1 與 #2',exact:true});await compare.click();await expect(page.locator('dialog[open]')).toContainText('兩個版本內容相同。');await page.getByRole('button',{name:'關閉作答版本比較'}).click();await expect(compare).toBeFocused()
 expect(state.requests.filter(r=>r.path.endsWith('/compare'))).toHaveLength(1)
 await page.locator(`[data-analysis-version="${message}"]`).getByRole('link',{name:'原文與 AI 回饋'}).click();await expect(page.locator('.student-draft-reading')).toContainText(answer);await expect(page.locator('.student-draft-reading')).toContainText(feedback)
 expect(state.requests.at(-1).query).toMatchObject({target:message,assignmentId:assignment})
 await page.locator(`[data-analysis-version="${previous}"]`).getByRole('link',{name:'原文與 AI 回饋'}).click();await expect(page.locator('.student-draft-reading')).toContainText('尚無完整 AI 回饋');expect(state.requests.at(-1).query).toMatchObject({target:previous,trashed:'true',assignmentId:assignment})
 await page.locator('[data-learning-history]').screenshot({path:`test-results/learning-history-${width}.png`})
 await page.locator('[data-timeline-event-marker]').last().click();await page.locator('[data-learning-event]').getByRole('link').click();await expect(page.locator('[data-package]')).toHaveAttribute('data-package',packageId);await expect(page).toHaveURL(new RegExp(`assignment=${assignment}`))
 await page.goto(url());await page.locator('[data-case-assignment]').selectOption(other);await expect(page.locator('[data-summary="enrolled"]')).toHaveText('2');await page.locator('[data-case-assignment]').selectOption('');await expect(page.locator('[data-summary="enrolled"]')).toHaveText('1');await expect(page).not.toHaveURL(/assignment=/)
 await expect(page.locator('[data-learning-statistics]')).toContainText('以 ABCD 整份繳交計算');await expect(page.getByRole('button',{name:'舊版正式繳交',exact:true})).toHaveCount(0)
 await page.locator(`[data-learning-student="${student}"]`).getByRole('link',{name:'個別學習歷程',exact:true}).click();await expect(page.locator('[data-learning-history]')).toContainText('以 ABCD 整份繳交計算');await expect(page.getByRole('button',{name:'舊版正式繳交',exact:true})).toHaveCount(0)
 expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
for(const width of [1440,390])test(`teacher separates formal submissions from draft-only students at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1000});const state=await fixture(page);await page.goto(url())
 const handed=page.locator('[data-learning-group="hasSubmission"]'),missing=page.locator('[data-learning-group="missing"]')
 await expect(handed).toHaveAttribute('aria-pressed','true');await expect(handed).toContainText('2 人');await expect(missing).toContainText('1 人');await expect(page.locator('[data-summary="handed"]')).toHaveText('1')
 await expect(page.locator('[data-learning-student]')).toHaveCount(2);await expect(page.locator(`[data-learning-student="${returnedStudent}"]`)).toContainText('已退回');await expect(page.locator(`[data-learning-student="${missingStudent}"]`)).toHaveCount(0)
 await page.locator('[data-learning-status]').selectOption('returned');await page.getByRole('button',{name:'查詢',exact:true}).click();await expect(page.locator('[data-learning-student]')).toHaveCount(1);await expect(page.locator(`[data-learning-student="${returnedStudent}"]`)).toBeVisible()
 await missing.click();await expect(missing).toHaveAttribute('aria-pressed','true');await expect(page.locator('[data-learning-status]')).toHaveCount(0);await expect(page.locator(`[data-learning-student="${missingStudent}"]`)).toContainText('0 次／0 次');await expect(page.locator(`[data-learning-student="${missingStudent}"]`)).toContainText('未正式繳交的作答版本 14')
 const missingRequest=state.requests.filter(r=>r.path.endsWith('/learning-statistics')).at(-1);expect(missingRequest.query).toMatchObject({status:'missing',page:'1',assignmentId:assignment})
 await expect(page.locator(`[data-learning-student="${missingStudent}"] a`)).toHaveAttribute('href',new RegExp(`student=${missingStudent}`))
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 await page.locator('[data-learning-statistics]').screenshot({path:`test-results/learning-groups-missing-${width}.png`})
 await page.locator('[data-learning-search]').fill('沒有符合的合成姓名');await page.getByRole('button',{name:'查詢',exact:true}).click();await expect(page.locator('.empty-inline')).toContainText('尚未繳交作業的名單中沒有符合條件的學生');await expect(missing).toContainText('1 人')
 await handed.click();await expect(page.locator('[data-learning-status]')).toHaveValue('all');await expect(page.locator('[data-learning-search]')).toHaveValue('沒有符合的合成姓名');await expect(page.locator('.empty-inline')).toContainText('已繳交作業的名單中沒有符合條件的學生')
 await page.locator('[data-learning-search]').fill('');await page.getByRole('button',{name:'查詢',exact:true}).click();await expect(page.locator('[data-learning-student]')).toHaveCount(2)
 await page.evaluate(()=>document.documentElement.dataset.theme='dark');await page.locator('[data-learning-statistics]').screenshot({path:`test-results/learning-groups-handed-dark-${width}.png`})
 await missing.click();await page.locator('[data-case-assignment]').selectOption(other);await expect(handed).toHaveAttribute('aria-pressed','true');await expect(handed).toContainText('1 人')
 expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
for(const width of [1440,390])test(`student assignment switch confirms unsent answers at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1000});const state=await fixture(page,'student');await page.goto(`/courses/${courseId}?section=case-analysis&assignment=${assignment}`)
 await page.locator('#case-chat-draft').fill('合成未送作答');page.once('dialog',dialog=>dialog.dismiss());await page.locator('[data-case-assignment]').selectOption(other);await expect(page.locator('#case-chat-draft')).toHaveValue('合成未送作答');await expect(page).toHaveURL(new RegExp(`assignment=${assignment}`))
 expect(state.requests.some(r=>r.scope===other)).toBe(false)
 page.once('dialog',dialog=>dialog.accept());await page.locator('[data-case-assignment]').selectOption(other);await expect(page).toHaveURL(new RegExp(`assignment=${other}`));await expect(page.locator('#case-chat-draft')).toHaveValue('');await expect(page.locator('[data-review-view="statistics"]')).toHaveCount(0)
 expect(state.requests.some(r=>r.path.includes('/stages/')&&r.scope===other)).toBe(true);expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
for(const role of ['student','ta'])test(`${role} cannot open teacher learning statistics from a deep link`,async({page})=>{
 const state=await fixture(page,role);await page.goto(url());await expect(page.getByRole('alert')).toContainText('沒有此課程的學生學習歷程查閱權限');await expect(page.locator('[data-learning-statistics]')).toHaveCount(0);expect(state.requests.some(r=>r.path.includes('/learning-statistics')||r.path.includes('/learning-history'))).toBe(false);expect(state.unexpected).toEqual([])
})
for(const width of [1440,390])test(`individual timeline and in-place stages preserve the viewport at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:900});const state=await fixture(page,'teacher',{stageSwitch:true});await page.goto(url('history')+`&student=${student}`)
 await expect(page.locator('[data-analysis-version]')).toHaveCount(20)
 await expect(page.locator('[data-learning-timeline]')).toBeVisible()
 await checkTimelineDatesAndTotals(page)
 await page.locator('[data-timeline-row="premorbid"] [data-timeline-marker]').first().click()
 const detail=page.locator('[data-timeline-detail]'),selectedStart=await detail.getAttribute('data-first-at'),selectedEnd=await detail.getAttribute('data-last-at')
 const axisStart=await page.locator('[data-timeline-start]').getAttribute('datetime'),axisEnd=await page.locator('[data-timeline-end]').getAttribute('datetime')
 const initialUrl=page.url(),phaseNav=page.locator('.history-phases')
 await phaseNav.evaluate(el=>window.scrollTo(0,el.getBoundingClientRect().top+window.scrollY-100))
 let initialY=await page.evaluate(()=>window.scrollY)
 expect(initialY).toBeGreaterThan(100)
 for(const [key,count] of [['illnessCourse',1],['functionalAssessment',0],['psychosocial',2]]){
  await page.locator(`[data-history-stage="${key}"]`).click();await expect(page.locator('[data-history-stage-results]')).toHaveAttribute('aria-busy','true')
  expect(Math.abs(await page.evaluate(()=>window.scrollY)-initialY)).toBeLessThanOrEqual(2)
  if(key==='functionalAssessment'){await page.evaluate(()=>window.scrollBy(0,-40));initialY=await page.evaluate(()=>window.scrollY)}
  await expect(page.locator('[data-history-stage-results]')).toHaveAttribute('aria-busy','false');await expect(page.locator('[data-analysis-version]')).toHaveCount(count)
  expect(Math.abs(await page.evaluate(()=>window.scrollY)-initialY)).toBeLessThanOrEqual(2);expect(page.url()).toBe(initialUrl)
  await expect(detail).toHaveAttribute('data-first-at',selectedStart);await expect(detail).toHaveAttribute('data-last-at',selectedEnd)
  await expect(page.locator('[data-timeline-start]')).toHaveAttribute('datetime',axisStart);await expect(page.locator('[data-timeline-end]')).toHaveAttribute('datetime',axisEnd)
 }
 expect(state.requests.filter(r=>r.path===`/courses/${courseId}/case-analysis`)).toHaveLength(1)
 await expect(page.locator('[data-learning-history]')).not.toContainText('saved-model-name-that-wraps')
 await page.locator('[data-analysis-version]').first().getByRole('button',{name:'作答 #1 分析資訊'}).click();const tooltip=page.locator('[data-learning-model-tooltip]');await expect(tooltip).toContainText('saved-model-name-that-wraps')
 const box=await tooltip.boundingBox();expect(box.x).toBeGreaterThanOrEqual(0);expect(box.x+box.width).toBeLessThanOrEqual(width)
 await page.screenshot({path:`test-results/learning-timeline-tooltip-${width}.png`});await page.keyboard.press('Escape');await expect(tooltip).toHaveCount(0)
 await page.locator('[data-learning-timeline]').screenshot({path:`test-results/learning-timeline-${width}.png`})
 expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
for(const width of [1440,390])test(`same-day formal events align to the shared timeline and keep their details while stages change at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:900});const state=await fixture(page,'teacher',{stageSwitch:true,individualEvents:true});await page.goto(url('history')+`&student=${student}`)
 await expect(page.locator('[data-analysis-version]')).toHaveCount(20)
 const markers=page.locator('[data-timeline-event-marker]'),strip=page.locator('[data-timeline-event-strip]');await expect(markers).toHaveCount(4)
 await expect(page.locator('[data-timeline-formal-row]')).toContainText('繳交次數')
 await expect(page.locator('[data-timeline-scroll] [data-timeline-formal-row]')).toHaveCount(1)
 expect(await markers.evaluateAll(rows=>rows.map(row=>row.dataset.eventKind))).toEqual(['submitted','returned','resubmitted','returned'])
 expect(await markers.evaluateAll(rows=>rows.map(row=>row.dataset.count))).toEqual(['1','1','1','1'])
 await expect(markers.nth(0).locator('[data-timeline-formal-version]')).toHaveCount(0);await expect(markers.nth(2).locator('[data-timeline-formal-version]')).toHaveText('2')
 await expect(strip.locator('[data-timeline-marker-date]')).toHaveCount(1)
 for(const label of await strip.locator('[data-timeline-marker-date]').all())await expect(label).toHaveText('12/01')
 const attemptPlot=await page.locator('[data-timeline-row="premorbid"] .timeline-plot').boundingBox(),eventPlot=await page.locator('[data-timeline-event-plot]').boundingBox()
 expect(Math.abs(attemptPlot.x-eventPlot.x)).toBeLessThanOrEqual(1);expect(Math.abs(attemptPlot.width-eventPlot.width)).toBeLessThanOrEqual(1)
 const boxes=[]
 const eventGroup=page.locator('[data-timeline-formal-row] [data-timeline-day-group][data-day="2026-12-01"]'),attemptGroup=page.locator('[data-timeline-row="psychosocial"] [data-timeline-day-group][data-day="2026-12-01"]')
 const eventDayBox=await eventGroup.boundingBox(),attemptDayBox=await attemptGroup.boundingBox()
 expect(Math.abs(eventDayBox.x+eventDayBox.width/2-attemptDayBox.x-attemptDayBox.width/2)).toBeLessThanOrEqual(1)
 for(let i=0;i<4;i++){
  const box=await markers.nth(i).boundingBox();boxes.push(box)
  if(i){expect(Math.abs(box.y-boxes[0].y)).toBeLessThanOrEqual(1);expect(box.x).toBeGreaterThan(boxes[i-1].x+boxes[i-1].width)}
 }
 for(const [i,kind] of ['submitted','returned','resubmitted','returned'].entries()){
  await markers.nth(i).click();await expect(page.locator('[data-learning-event]')).toHaveCount(1);await expect(page.locator('[data-learning-event]')).toHaveAttribute('data-learning-event',kind)
  await expect(page.locator('[data-learning-event] a')).toHaveAttribute('href',new RegExp(`assignment=${assignment}.*package=${packageId}|package=${packageId}.*assignment=${assignment}`))
 }
 const marker=markers.last();await expect(marker).toHaveAttribute('aria-pressed','true')
 const eventRowBounds=await page.locator('[data-timeline-formal-row]').boundingBox(),lastBounds=await marker.boundingBox(),eventTotalBounds=await page.locator('[data-timeline-submission-total]').boundingBox()
 expect(lastBounds.x).toBeGreaterThanOrEqual(eventRowBounds.x);expect(lastBounds.x+lastBounds.width).toBeLessThanOrEqual(eventTotalBounds.x)
 expect(Date.parse(await page.locator('[data-timeline-start]').getAttribute('datetime'))).toBe(Date.parse('2026-11-21T00:00:00Z'))
 expect(Date.parse(await page.locator('[data-timeline-end]').getAttribute('datetime'))).toBe(Date.parse('2026-12-01T03:00:00Z'))
 await expect(page.locator('[data-learning-event="returned"]')).toContainText('合成退回原因');await expect(page.locator('[data-learning-event="returned"]')).toContainText('合成教師')
 await expect(page.locator('[data-timeline-submission-total]')).toHaveAttribute('data-count','2')
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 await page.locator('[data-learning-timeline]').screenshot({path:`test-results/learning-formal-timeline-${width}.png`})
 const detail=page.locator('[data-timeline-detail]'),initialText=await detail.textContent(),initialHeight=await detail.evaluate(el=>el.getBoundingClientRect().height),initialUrl=page.url()
 expect(initialHeight).toBeLessThanOrEqual(260);expect(await detail.evaluate(el=>el.scrollHeight>el.clientHeight)).toBe(true)
 await page.locator('[data-learning-event]').last().getByRole('link').focus();expect(await detail.evaluate(el=>el.scrollTop)).toBeGreaterThan(0)
 await detail.evaluate(el=>el.scrollTop=0);await page.evaluate(()=>document.documentElement.dataset.theme='dark')
 await expect.poll(()=>marker.evaluate(el=>{const style=getComputedStyle(el),luminance=color=>color.match(/[\d.]+/g).slice(0,3).map(Number).map(v=>{v/=255;return v<=.04045?v/12.92:((v+.055)/1.055)**2.4}).reduce((sum,v,i)=>sum+v*[.2126,.7152,.0722][i],0),a=luminance(style.color),b=luminance(style.backgroundColor);return (Math.max(a,b)+.05)/(Math.min(a,b)+.05)})).toBeGreaterThanOrEqual(4.5)
 await page.locator('[data-learning-timeline]').screenshot({path:`test-results/learning-formal-timeline-dark-${width}.png`})
 await page.locator('.history-phases').evaluate(el=>window.scrollTo(0,el.getBoundingClientRect().top+window.scrollY-100))
 const initialY=await page.evaluate(()=>window.scrollY)
 await page.locator('[data-history-stage="illnessCourse"]').click();await expect(page.locator('[data-history-stage-results]')).toHaveAttribute('aria-busy','true')
 expect(Math.abs(await page.evaluate(()=>window.scrollY)-initialY)).toBeLessThanOrEqual(2)
 await expect(page.locator('[data-history-stage-results]')).toHaveAttribute('aria-busy','false');await expect(page.locator('[data-analysis-version]')).toHaveCount(1)
 expect(Math.abs(await page.evaluate(()=>window.scrollY)-initialY)).toBeLessThanOrEqual(2);expect(page.url()).toBe(initialUrl)
 expect(await detail.textContent()).toBe(initialText);expect(await detail.evaluate(el=>el.getBoundingClientRect().height)).toBe(initialHeight)
 expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
