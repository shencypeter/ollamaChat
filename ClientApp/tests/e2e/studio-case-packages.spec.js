import {test,expect} from '@playwright/test'
import {readFileSync} from 'node:fs'
import {resolve,basename} from 'node:path'
import {randomUUID} from 'node:crypto'
const portal=process.env.CASE_UI_ASSET_ROOT||resolve('../wwwroot/portal')
const courseId='aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',student='11111111-1111-1111-1111-111111111111',teacher='33333333-3333-3333-3333-333333333333'
const stages=[{key:'premorbid',label:'A 病前功能'},{key:'illnessCourse',label:'B 疾病病程'},{key:'functionalAssessment',label:'C 功能評估結果'},{key:'psychosocial',label:'D 心理社會條件'}]
async function fixture(page){
 const state={teacher:false,packages:[],drafts:{},requests:[],histories:{}};let tick=0
 const stamp=()=>new Date(Date.UTC(2026,10,27,1,++tick)).toISOString()
 for(const [index,stage] of stages.entries())state.histories[stage.key]=Array.from({length:[3,2,4,1][index]},(_,n)=>n+1).flatMap(n=>{const id=randomUUID();return [{id,role:'user',content:`${stage.label} 合成作答第${n}次`,status:'completed',createdAt:stamp()},{id:randomUUID(),role:'assistant',replyTo:id,content:`${stage.label} 合成回饋第${n}次`,status:'completed',modelName:'synthetic',promptVersion:'synthetic',annotations:[],createdAt:stamp()}]})
 const course=()=>({id:courseId,code:'CASE',title:'合成四階段課程',termCode:'115-1',status:'active',courseRole:state.teacher?'teacher':'student',canPractice:state.teacher,isOwner:state.teacher,caseAnalysisEnabled:true,taRestrictions:[],studentCount:1})
 const choices=()=>stages.flatMap(s=>state.histories[s.key].filter(m=>m.role==='user').map((m,i)=>({stage:s.key,messageId:m.id,number:i+1,createdAt:m.createdAt})))
 const snapshot=(stage,messageId)=>{const list=state.histories[stage],m=list.find(m=>m.id===messageId),a=list.find(m=>m.replyTo===messageId);return {stage,analysisMessageId:m.id,answer:m.content,feedback:a.content,annotations:[],modelName:a.modelName,promptVersion:a.promptVersion}}
 const latest=()=>stages.map(stage=>{const users=state.histories[stage.key].filter(m=>m.role==='user'),m=users.at(-1);return {stage:stage.key,messageId:m.id,number:users.length,createdAt:m.createdAt,answer:m.content,status:m.status,isEligible:m.status==='completed'}})
 const envelope=()=>({packages:structuredClone(state.packages).map(p=>({...p,...(state.teacher&&state.drafts[p.id]?{reviewDraft:state.drafts[p.id]}:{})})),latest:state.teacher?[]:latest(),choices:[],students:state.teacher?[{id:student,displayName:'合成學生',studentNumber:'TEST01',isEnrolled:true}]:[]})
 const url=p=>`/courses/${courseId}?section=case-analysis&view=teaching&caseView=package&student=${student}&package=${p.id}`
 const events=()=>state.packages.flatMap(p=>[{id:'package-submission:'+p.id,eventType:p.version===1?'submitted':'resubmitted',status:'submitted',occurredAt:p.submittedAt,p},...p.reviews.filter(r=>r.action!=='comment').map(r=>({id:'package-review:'+r.id,eventType:r.action,status:r.action,occurredAt:r.createdAt,returnReason:r.action==='returned'?r.comment:null,reviewerName:'合成老師',p}))]).sort((a,b)=>b.occurredAt.localeCompare(a.occurredAt)).map(({p,...e})=>({...e,submissionId:p.id,packageId:p.id,isPackage:true,readOnly:false,courseId,courseTitle:course().title,studentId:student,studentName:'合成學生',studentNumber:'TEST01',stage:'all',version:p.version,url:url(p)}))
 await page.route('**/*',async route=>{
  const req=route.request(),u=new URL(req.url()),path=u.pathname,method=req.method(),body=req.postDataJSON()
  if(path.startsWith('/portal/assets/'))return route.fulfill({body:readFileSync(resolve(portal,'assets',basename(path))),contentType:path.endsWith('.js')?'text/javascript':'text/css'})
  if(!path.startsWith('/api/'))return route.fulfill({body:readFileSync(resolve(portal,'index.html')),contentType:'text/html'})
  const p=path.slice(4);state.requests.push({p,method,body});let data
  if(p.endsWith('/case-analysis/assignments'))data={assignments:[]}
  else if(p==='/auth/session')data={user:{id:state.teacher?teacher:student,displayName:state.teacher?'合成老師':'合成學生',role:'Member',canTeach:state.teacher,canCreateCourses:state.teacher,hasStudentCourses:!state.teacher}}
  else if(p==='/auth/csrf')data={token:'synthetic'}
  else if(p==='/notifications')data={total:0,courses:[]}
  else if(p==='/academic-calendar')data={currentTerm:'115-1',terms:['115-1']}
  else if(p==='/courses')data=[course()]
  else if(p===`/courses/${courseId}`)data=course()
  else if(p==='/learning-history/courses')data=[]
  else if(p==='/learning-history')data={items:[],total:0}
  else if(p.endsWith('/curriculum'))data={units:[],activities:[]}
  else if(p.endsWith('/questions'))data={items:[]}
  else if(p.endsWith('/case-analysis'))data={enabled:true,canChat:true,canReview:state.teacher,canReviewFormal:state.teacher,canReviewDrafts:state.teacher,canUseTesting:state.teacher,isPractice:state.teacher,canInspectRequests:state.teacher,canChooseModel:false,canMaintainRules:false,canSubmitFormal:!state.teacher,maximumMessageCharacters:8000,stages,classifications:[],modelName:'synthetic'}
  else if(p.endsWith('/case-analysis/records'))data={students:[{id:student,displayName:'合成學生',studentNumber:'TEST01',statistics:{},stages:[]}]}
  else if(p.endsWith('/case-analysis/submissions'))data={submissions:[],assignments:[],students:[]}
  else if(p==='/case-dashboard/teaching-summary'){const pending=state.teacher&&state.packages[0]?.status==='submitted'?1:0;data={ordinaryPending:0,casePending:pending,unansweredQuestions:0,caseReviewUrl:pending?url(state.packages[0]):null}}
  else if(p.endsWith('/case-analysis/packages')){
   if(method==='POST'){
    const prior=state.packages[0]
    if(state.teacher||body.selections||!latest().every(item=>item.isEligible&&body.expectedLatest?.[item.stage]===item.messageId)||prior&&prior.status!=='returned')return route.fulfill({status:409,json:{error:'Synthetic invalid package'}})
    if(!state.packages.some(p=>p.id===body.requestId))state.packages.unshift({id:body.requestId,courseId,studentId:student,studentName:'合成學生',version:(prior?.version||0)+1,status:'submitted',submittedAt:stamp(),stages:stages.map(s=>snapshot(s.key,latest().find(item=>item.stage===s.key).messageId)),reviews:[]})
   }
   data=envelope()
  }
  else if(p.endsWith('/draft')){const id=p.split('/').at(-2),draft=state.drafts[id];if(!state.teacher)return route.fulfill({status:403,json:{error:'Forbidden'}});if(body.expectedVersion!==(draft?.version||0))return route.fulfill({status:409,json:{error:'Draft conflict'}});state.drafts[id]={comment:body.comment,version:(draft?.version||0)+1};data=envelope()}
  else if(p.includes('/packages/choices/')){const choice=choices().find(c=>c.messageId===p.split('/').at(-1));data=choice?snapshot(choice.stage,choice.messageId):null}
  else if(/\/packages\/[^/]+\/(accept|return|comments)$/.test(p)){
   const target=state.packages.find(p=>p.id===path.split('/').at(-2)),action=p.endsWith('/return')?'returned':p.endsWith('/accept')?'accepted':'comment',at=stamp(),comment=body.reason||body.comment||''
   if(!state.teacher)return route.fulfill({status:403,json:{error:'Forbidden'}})
   if(action!=='comment')target.status=action
   if(action==='returned')Object.assign(target,{returnedAt:at,returnReason:comment})
   delete state.drafts[target.id];target.reviews.unshift({id:randomUUID(),action,comment,createdAt:at,reviewerId:teacher,reviewerName:'合成老師'});data=envelope()
  }
  else if(p.includes('/case-analysis/stages/')){const stage=p.split('/stages/')[1].split('/')[0];if(method==='POST'&&p.endsWith('/messages'))state.histories[stage].push({id:body.requestId,role:'user',content:body.content,revisesMessageId:body.revisesMessageId,status:'completed',createdAt:stamp()},{id:randomUUID(),replyTo:body.requestId,role:'assistant',content:'新的合成AI回饋',annotations:[],status:'completed',createdAt:stamp()});data={activeSessionId:'synthetic',sessions:[{id:'synthetic',status:'active',messages:structuredClone(state.histories[stage]||[])}]}}
  else if(p==='/portal-feed/agenda')data={items:[]}
  else if(['/portal-feed','/case-dashboard/activities','/case-dashboard/tasks'].includes(p)){
   const latest=state.packages[0],all=p.endsWith('/tasks')?latest&&(state.teacher?latest.status==='submitted':latest.status==='returned')?[{...events().find(e=>e.packageId===latest.id),eventType:state.teacher?(latest.version===1?'submitted':'resubmitted'):'revise'}]:[]:events(),size=Number(u.searchParams.get('pageSize')||5),n=Number(u.searchParams.get('page')||1),rows=all.slice((n-1)*size,n*size)
   data={firstTaskUrl:p.endsWith('/tasks')?all[0]?.url||null:null,items:p==='/portal-feed'?rows.map(e=>({id:e.id,kind:'case_'+e.eventType,courseTitle:e.courseTitle,url:e.url,caseActivity:e})):rows,total:all.length,page:n,pageSize:size,hasMore:n*size<all.length}
  }
  else return route.fulfill({status:404,json:{error:'Unmocked '+p}})
  return route.fulfill({json:data})
 })
 return {state,url}
}


for(const width of [1440,390])test(`Latest ABCD preview private review draft return revise and direct publish at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});if(width===390)await page.addInitScript(()=>localStorage.setItem('portal-theme','dark'));const f=await fixture(page),errors=[];page.on('pageerror',e=>errors.push(e.message));page.on('dialog',dialog=>dialog.accept())
 const root=page.locator('[data-case-package]'),open=async()=>{await page.goto(`/courses/${courseId}`);if(!f.state.teacher)await page.getByRole('tab',{name:'繳交預覽',exact:true}).click();await expect(root).toBeVisible()}
 const teacherCount=async n=>{await page.goto('/');const metric=page.locator('[data-case-review-summary]');await expect(metric).toContainText(String(n));expect(await metric.evaluate(el=>{const r=el.getBoundingClientRect();return r.top>=0&&r.bottom<=innerHeight})).toBe(true);if(n){await page.screenshot({path:`test-results/dec01-dashboard-${width}.png`,fullPage:true});await expect(metric).toHaveAttribute('href',f.url(f.state.packages[0]));await metric.click();await expect(page.locator('[data-package]')).toHaveAttribute('data-package',f.state.packages[0].id)}}
 await open();await expect(root.locator('[data-package-choice]')).toHaveCount(0);await expect(root.locator('[data-action="submit-package"]')).toBeEnabled();for(const stage of stages)await expect(root.locator(`[data-package-answer="${stage.key}"]`)).toHaveText(f.state.histories[stage.key].filter(m=>m.role==='user').at(-1).content)
 await root.screenshot({path:`test-results/dec01-preview-${width}.png`});await root.locator('[data-action="submit-package"]').click();await expect(root.locator('[data-package]')).toHaveCount(1);const first=structuredClone(f.state.packages[0]);expect(first.stages).toHaveLength(4)
 f.state.teacher=true;await teacherCount(1);await open();await expect(root.locator('[data-action="accept-package"] [data-accept-icon]')).toBeVisible();await expect(root.locator('[data-action="return-package"] [data-return-icon]')).toBeVisible();await expect(root.locator('[data-action="accept-package"]')).toHaveCSS('background-color','rgb(22, 101, 52)');await expect(root.locator('[data-action="return-package"]')).toHaveCSS('background-color','rgb(180, 35, 56)');await expect(root.locator('[data-action="accept-package"]')).toHaveCSS('color','rgb(255, 255, 255)');const [actionBar,saveAction,approveAction,rejectAction,commentBox]=await Promise.all([root.locator('.package-actions'),root.locator('[data-action="save-package-comment"]'),root.locator('[data-action="accept-package"]'),root.locator('[data-action="return-package"]'),root.locator('textarea')].map(item=>item.boundingBox()));expect(Math.abs(saveAction.x-actionBar.x)).toBeLessThan(2);expect(Math.abs(rejectAction.x+rejectAction.width-actionBar.x-actionBar.width)).toBeLessThan(2);expect(approveAction.x).toBeLessThan(rejectAction.x);expect(approveAction.y).toBeGreaterThanOrEqual(saveAction.y);expect(saveAction.y).toBeGreaterThan(commentBox.y+commentBox.height);await root.locator('textarea').fill('私人草稿第一版');await root.locator('[data-action="save-package-comment"]').click();await expect(root.getByRole('status')).toContainText('已暫存');expect(f.state.packages[0].reviews).toHaveLength(0);await teacherCount(1)
 await open();await expect(root.locator('textarea')).toHaveValue('私人草稿第一版');await root.locator('textarea').fill('私人草稿第二版');await root.locator('[data-action="save-package-comment"]').click();await expect(root.getByRole('status')).toContainText('已暫存');expect(f.state.drafts[first.id].version).toBe(2);expect(f.state.packages[0].reviews).toHaveLength(0)
 await root.locator('[data-package-phase-tab="illnessCourse"]').click();await expect(root.locator('textarea')).toHaveValue('私人草稿第二版')
 f.state.teacher=false;await open();await expect(root).not.toContainText('私人草稿');f.state.teacher=true;await open();await root.locator('textarea').fill('請修訂A，BCD可沿用。');await root.locator('[data-action="return-package"]').click();await expect(root.locator('[data-package]>h4')).toContainText('已退回');expect(f.state.drafts[first.id]).toBeUndefined();await teacherCount(0)
 f.state.teacher=false;await open();await expect(root.locator('.return-reason')).toContainText('請修訂A，BCD可沿用。')
 // Quote an older A attempt, revise it through the existing composer, creating a new immutable latest attempt.
 await page.locator('[data-mode="premorbid"]').click();await page.locator('[data-workspace-tab="view"]').click();const old=f.state.histories.premorbid[0];await page.locator(`[data-round="${old.id}"]`).click();await page.locator('[data-action="revise-answer"]').click();await page.locator('#case-chat-draft').fill(old.content+'，修訂後的新內容。');await page.locator('form.chat-composer button[type="submit"]').click();await expect.poll(()=>f.state.histories.premorbid.filter(m=>m.role==='user').length).toBe(4)
 expect(f.state.histories.premorbid[0].content).toBe(old.content);await page.locator('[data-mode="package"]').click();await expect(root.locator('[data-package-answer="premorbid"]')).toHaveText(old.content+'，修訂後的新內容。');for(const stage of stages.slice(1))await expect(root.locator(`[data-package-answer="${stage.key}"]`)).toHaveText(first.stages.find(s=>s.stage===stage.key).answer)
 await root.locator('[data-action="submit-package"]').click();await expect.poll(()=>f.state.packages[0].version).toBe(2);expect(f.state.packages[1].stages).toEqual(first.stages);const second=structuredClone(f.state.packages[0])
 f.state.teacher=true;await teacherCount(1);await open();await root.locator('textarea').fill('修訂已完成，內容已確認。');await root.locator('[data-action="accept-package"]').click();await expect(root.locator('[data-package]>h4')).toContainText('已確認完成');expect(f.state.packages[0].reviews[0].comment).toBe('修訂已完成，內容已確認。');await teacherCount(0)
 f.state.teacher=false;await page.goto(f.url(first));await expect(root.locator('[data-package]')).toHaveAttribute('data-package',first.id);await expect(root.locator('[data-action="submit-package"]')).toHaveCount(0);await expect(root.locator('.return-reason')).toContainText('請修訂A，BCD可沿用。');await page.goto(f.url(second));await expect(root).toContainText('修訂已完成，內容已確認。')
 await page.goto('/');await page.locator('[data-all-case-activities]').click();const history=page.getByRole('dialog',{name:'個案分析活動紀錄',exact:true});await expect(history.locator('li')).toHaveCount(4)
 expect(f.state.requests.filter(r=>r.method==='POST'&&r.p.endsWith('/packages'))).toHaveLength(2);expect(f.state.requests.filter(r=>r.method==='POST'&&r.p.includes('/submissions'))).toHaveLength(0);expect(f.state.requests.filter(r=>r.p.endsWith('/comments'))).toHaveLength(0);expect(errors).toEqual([]);expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 await page.screenshot({path:`test-results/dec01-lifecycle-${width}.png`,fullPage:true})
})
test('Latest preview retains responsive four two one layout without version selection',async({page})=>{
 const f=await fixture(page);await page.setViewportSize({width:1920,height:1050});await page.goto(`/courses/${courseId}`);await page.locator('[data-mode="package"]').click();const root=page.locator('[data-case-package]');await expect(root.locator('[data-package-choice]')).toHaveCount(0)
 for(const [width,columns] of [[1920,4],[1440,2],[900,1],[390,1]]){await page.setViewportSize({width,height:1050});await expect(async()=>expect(await root.locator('.package-choice').evaluateAll(cards=>new Set(cards.map(card=>Math.round(card.getBoundingClientRect().x))).size)).toBe(columns)).toPass({timeout:1500});await expect(root.locator('[data-action="submit-package"]')).toBeEnabled();expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)}
 expect(f.state.requests.filter(request=>request.method!=='GET')).toEqual([])
})
