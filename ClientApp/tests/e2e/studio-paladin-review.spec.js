import {test,expect} from '@playwright/test'
import {readFileSync} from 'node:fs'
import {resolve,basename} from 'node:path'
import {fileURLToPath} from 'node:url'

// Uses the repository Playwright config, including its Windows Chrome security flags.
// Every API and asset request is intercepted; no model or persisted data is used.
const portal=process.env.CASE_UI_ASSET_ROOT||fileURLToPath(new URL('../../../wwwroot/portal/',import.meta.url))
const stages=[{key:'premorbid',label:'A 病前功能'},{key:'illnessCourse',label:'B 疾病病程'},{key:'functionalAssessment',label:'C 功能評估結果'},{key:'psychosocial',label:'D 心理社會條件'}]
const studentOne='11111111-1111-4111-8111-111111111111',studentTwo='22222222-2222-4222-8222-222222222222'
const oldPackage='33333333-3333-4333-8333-333333333333',latestPackage='44444444-4444-4444-8444-444444444444',legacySubmission='55555555-5555-4555-8555-555555555555'
const catalog=[{code:'A1',label:'人口學資料',phase:'A',description:'合成分類說明',keywords:[],enabled:true}]
async function openPhaseEditor(page,stage,action){
 await page.locator(`[data-phase-settings="${stage}"] [data-settings-menu-trigger]`).click()
 await page.locator(`[role="menu"] [data-action="${action}"]`).click()
}
async function openClassificationEditor(page){
 await page.locator('[data-definition-settings] [data-settings-menu-trigger]').click()
 await page.locator('[role="menu"] [data-action="edit-rules"]').click()
}
async function checkDialogClose(page,modal,name){
 const width=page.viewportSize().width
 await page.evaluate(dark=>{document.documentElement.dataset.theme=dark?'dark':'light'},width<500)
 const close=modal.getByRole('button',{name:'關閉',exact:true})
 await expect(close).toHaveCount(1);await expect(close).toBeVisible();await expect(close.locator('svg')).toBeVisible()
 await expect(modal.locator('header').getByRole('button',{name:'關閉',exact:true})).toHaveCount(1)
 await expect(modal.locator('footer').getByRole('button',{name:'關閉',exact:true})).toHaveCount(0)
 expect(await close.evaluate(button=>{
  const header=button.closest('header'),r=button.getBoundingClientRect(),h=header.getBoundingClientRect(),s=getComputedStyle(header),d=button.closest('dialog')
  const top=h.top+parseFloat(s.paddingTop)+parseFloat(s.borderTopWidth),right=h.right-parseFloat(s.paddingRight)-parseFloat(s.borderRightWidth)
  return r.width>=44&&r.height>=44&&Math.abs(r.top-top)<2&&Math.abs(r.right-right)<2
   &&r.left>=0&&r.right<=innerWidth&&r.top>=0&&r.bottom<=innerHeight&&d.scrollWidth<=d.clientWidth+1
 })).toBe(true)
 await modal.screenshot({path:`test-results/dialog-close-${name}-${width}.png`})
}
async function fixture(page,{administrator=false,student=false,ownStaffCourse=true,reviewData=false,statusData=false,modelPromptData=false,composeGuideData=false}={}){
 const requests=[],unexpected=[],modelPromptValues=new Map()
 const modelPromptProfiles=['llama3','qwen','breeze','qwen25-omni'].map(key=>({key,label:key,modelName:key+'-model'}))
 const user={id:'paladin-user',displayName:'合成測試帳號',role:administrator?'Administrator':'Member',canTeach:!student,canCreateCourses:!student,hasStudentCourses:student}
 const own={id:'paladin-own',title:'合成授課課程',code:'PAL',termCode:'115-1',courseRole:student?'student':'teacher',status:'active',caseAnalysisEnabled:true,canPractice:!student,isOwner:!student,taRestrictions:[]}
 const ta={...own,id:'paladin-ta',title:'合成助教課程',courseRole:'ta',isOwner:false}
 const courses=ownStaffCourse?[own,...(!student?[ta,{...own,id:'paladin-disabled',title:'未啟用課程',caseAnalysisEnabled:false},{...own,id:'paladin-enrolled',title:'僅修課課程',courseRole:'student'}]:[])]:[]
 let sequence=0
 const raw=new Map()
 const roster=[{id:studentOne,displayName:'合成學生甲',studentNumber:'S001',isEnrolled:true},{id:studentTwo,displayName:'合成學生乙',studentNumber:'S002',isEnrolled:true}]
 const packageOf=(id,studentId,version)=>({id,studentId,studentName:roster.find(person=>person.id===studentId).displayName,version,status:'submitted',submittedAt:`2026-11-${version===1?'27':'30'}T01:00:00Z`,reviews:[],stages:stages.map(stage=>({stage:stage.key,answer:`${studentId===studentOne?'甲':'乙'}整份第${version}版 ${stage.key} 合成正式作答`,feedback:`第${version}版 ${stage.key} 合成正式回饋`,annotations:[],ruleSnapshot:catalog}))})
 const packages=reviewData?[packageOf(oldPackage,studentTwo,1),packageOf(latestPackage,studentTwo,2),packageOf('66666666-6666-4666-8666-666666666666',studentOne,1)]:[]
 if(statusData){
  for(const [i,key] of ['returned','accepted','missing'].entries())roster.push({id:`88888888-8888-4888-8888-${String(i+1).padStart(12,'0')}`,displayName:{returned:'已退回學生',accepted:'已完成學生',missing:'未交學生'}[key],studentNumber:`S00${i+3}`,isEnrolled:true})
  for(const [i,status] of ['returned','accepted'].entries())packages.push({...packageOf(`99999999-9999-4999-8999-${String(i+1).padStart(12,'0')}`,roster[i+2].id,1),status})
 }
 const submissions=reviewData?roster.flatMap(person=>stages.map((stage,index)=>({id:person.id===studentTwo&&index===0?legacySubmission:`legacy-${person.id}-${stage.key}`,studentId:person.id,studentName:person.displayName,stage:stage.key,version:1,status:'submitted',submittedAt:'2026-11-25T01:00:00Z',answer:`${person.displayName} ${stage.key} 合成舊階段正式作答`,feedback:`${person.displayName} ${stage.key} 合成舊階段回饋`,annotations:[],ruleSnapshot:catalog,reviews:[]}))):[]
 const courseRules=new Map(courses.map(course=>[course.id,{version:4,catalogVersion:4,definitions:structuredClone(composeGuideData?[{code:'A1f',phase:'A',label:'利手'},{code:'B6',phase:'B',label:'診斷'},{code:'C2',phase:'C',label:'Muscle Power（肌力與相關動作檢查）'},{code:'D1',phase:'D',label:'婚姻狀態'}]:catalog),teachingGuidance:Object.fromEntries(stages.map(stage=>[stage.key,{feedbackGuidance:stage.key==='illnessCourse'?'既有B回饋補充':'',classificationGuidance:''}]))}]))
 const draftHistory=(person,stage)=>{const id=`${person.id}-${stage}`;return {activeSessionId:id,sessions:[{id,stage,status:'active',messages:[{id:id+'-user',role:'user',status:'completed',content:`${person.displayName} ${stage} 合成私人草稿`,createdAt:'2026-11-30T02:00:00Z'},{id:id+'-reply',role:'assistant',status:'completed',replyTo:id+'-user',content:`${person.displayName} ${stage} 合成草稿回饋`,annotations:[],ruleSnapshot:catalog}]}]}}
 await page.route('**/*',async route=>{
  const req=route.request(),url=new URL(req.url()),path=url.pathname,method=req.method()
  if(path.startsWith('/portal/assets/'))return route.fulfill({body:readFileSync(resolve(portal,'assets',basename(path))),contentType:path.endsWith('.js')?'text/javascript':'text/css'})
  if(!path.startsWith('/api/'))return route.fulfill({body:readFileSync(resolve(portal,'index.html')),contentType:'text/html'})
  const p=path.slice(4),engineering=url.searchParams.get('engineering')==='true',body=req.postDataJSON()
  requests.push({path:p,method,engineering,body})
  let result
  if(p.endsWith('/case-analysis/assignments'))result={assignments:[]}
  else if(p==='/auth/session')result={user}
  else if(p==='/auth/csrf')result={token:'synthetic-csrf'}
  else if(p==='/notifications')result={total:0,courses:[]}
  else if(p==='/academic-calendar')result={currentTerm:'115-1',terms:['115-1']}
  else if(p==='/courses')result=courses
  else if(p==='/studio/admin/overview')result={accounts:0,cases:0,published:0,submitted:0}
  else if(/^\/courses\/[^/]+$/.test(p)){
   result=courses.find(course=>p==='/courses/'+course.id)
   if(!result)return route.fulfill({status:404,json:{error:'找不到本人課程'}})
  }
  else if(p.endsWith('/curriculum'))result={units:[],activities:[],canManage:!student}
  else if(p.endsWith('/statistics'))result={enrolled:0,submitters:0,submissions:0}
  else if(p==='/learning-history/courses')result=[]
  else if(p.includes('/case-analysis')){
   const course=courses.find(course=>p.startsWith(`/courses/${course.id}/`)),staff=['teacher','ta'].includes(course?.courseRole),tools=administrator&&engineering&&staff&&course.caseAnalysisEnabled
   if(!course)return route.fulfill({status:403,json:{error:'非本人課程'}})
   if(p.endsWith('/case-analysis'))result={enabled:true,canChat:true,canReview:staff,canReviewFormal:staff,canReviewDrafts:staff,canInspectRequests:tools,canUseTesting:staff,canChooseModel:staff,canMaintainRules:staff&&!student,canSubmitFormal:student,isPractice:staff,modelName:'synthetic-model',defaultModelProfile:modelPromptData?'llama3':'synthetic',modelProfiles:staff?(modelPromptData?modelPromptProfiles:[{key:'synthetic',label:'合成模型',modelName:'synthetic-model'}]):null,maximumMessageCharacters:8000,stages,classifications:courseRules.get(course.id).definitions,writingGuidance:Object.fromEntries(Object.entries(courseRules.get(course.id).teachingGuidance).filter(([,v])=>v.writingGuide).map(([key,v])=>[key,v.writingGuide]))}
   else if(p.includes('/rules/prompts/')){
    const [stage,modelProfile]=p.split('/').slice(-2),saved=courseRules.get(course.id),key=[course.id,stage,modelProfile].join(':')
    if(!staff||!stages.some(item=>item.key===stage)||!modelPromptProfiles.some(item=>item.key===modelProfile))return route.fulfill({status:403,json:{error:'合成模型提示詞授權拒絕'}})
    if(method==='PUT'){
     if(body.expectedVersion!==saved.version)return route.fulfill({status:409,json:{error:'合成提示詞版本衝突'}})
     if(body.useDefault)modelPromptValues.delete(key);else modelPromptValues.set(key,{teachingPrompt:body.teachingPrompt,classificationPrompt:body.classificationPrompt});saved.version++
    }
    result={version:saved.version,stage,modelProfile,usingDefault:!modelPromptValues.has(key),...(modelPromptValues.get(key)||{teachingPrompt:`既有完整教學提示詞 ${stage} ${modelProfile}`,classificationPrompt:`既有完整分類提示詞 ${stage} ${modelProfile}`})}
   }
   else if(p.includes('/rules/guidance/')){
    const saved=courseRules.get(course.id),stage=p.split('/').at(-1)
    if(course.courseRole!=='teacher')return route.fulfill({status:403,json:{error:'僅本課教師可編輯'}})
    if(method!=='PUT'||body.expectedVersion!==saved.version)return route.fulfill({status:409,json:{error:'版本衝突'}})
    saved.version++;saved.teachingGuidance[stage]={...saved.teachingGuidance[stage],writingGuide:structuredClone(body.guide)};result=saved
   }
   else if(p.includes('/rules/teaching/')){
    const saved=courseRules.get(course.id),stage=p.split('/').at(-1)
    if(method!=='PUT'||body.expectedVersion!==saved.version||!stages.some(item=>item.key===stage))return route.fulfill({status:409,json:{error:'合成規則版本衝突'}})
    saved.version++;saved.teachingGuidance[stage]={...saved.teachingGuidance[stage],feedbackGuidance:body.feedbackGuidance,classificationGuidance:body.classificationGuidance};result=saved
   }
   else if(p.endsWith('/rules')){
    const saved=courseRules.get(course.id)
    if(method==='PUT'){if(body.expectedVersion!==saved.version)return route.fulfill({status:409,json:{error:'合成規則版本衝突'}});saved.version++;saved.catalogVersion=saved.version;saved.definitions=structuredClone(body.definitions)}
    result=saved
   }
   else if(p.endsWith('/records'))result={students:reviewData?roster.map(person=>({...person,statistics:{},stages:[]})):[]}
   else if(/\/records\/[^/]+\/[^/]+$/.test(p)){
    const [,personId,stage]=p.match(/\/records\/([^/]+)\/([^/]+)$/),person=roster.find(person=>person.id===personId)
    if(!reviewData||!person)return route.fulfill({status:404,json:{error:'查無合成學生'}})
    result=draftHistory(person,stage)
   }
   else if(p.endsWith('/packages'))result={packages,students:reviewData?roster:[],choices:[]}
   else if(p.endsWith('/submissions'))result={submissions,students:reviewData?roster:[],assignments:[]}
   else if(p.includes('/stages/'))result={sessions:[],activeSessionId:null}
   else if(p.includes('/raw/')){
    if(!staff)return route.fulfill({status:403,json:{error:'對話測試需本人課程教師／助教資格'}})
    if(p.endsWith('/raw/sessions')){
     if(method==='POST'){const id=`raw-${++sequence}`;raw.set(id,[]);result={id}}
     else{raw.clear();result=null}
    }else{
     const id=p.split('/')[6]
     if(method==='DELETE'){raw.delete(id);result=null}
     else{
      const messages=raw.get(id)
      if(!messages)return route.fulfill({status:404,json:{error:'合成對話已結束'}})
      messages.push({role:'user',content:body.content},{role:'assistant',content:'合成模型回覆',modelName:'synthetic-model',metrics:{promptTokens:10,responseTokens:5,doneReason:'stop'}})
      result={sessionId:id,messages,modelName:'synthetic-model',...(tools?{requestInspection:{requests:[{purpose:'conversation',url:'http://synthetic.invalid/api/chat',payload:{model:'synthetic-model',messages:messages.slice(0,-1),stream:false}}]}}:{})}
     }
    }
   }
  }
  if(result===undefined){unexpected.push(`${method} ${p}`);return route.fulfill({status:404,json:{error:'未定義合成端點'}})}
  return route.fulfill({json:result})
 })
 return {requests,unexpected,courseRules}
}

for(const width of [1440,390])test(`Ordinary teacher keeps failed Omni performance at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});await fixture(page)
 await page.route('**/case-analysis/stages/psychosocial/messages*',async route=>route.fulfill({status:502,json:{error:'模型回覆達到輸出上限而未完成，原作答已保留，請重試回覆。',diagnostic:{code:'output_limit',reason:'Ollama 回報 done_reason=length；本次輸出上限 8192 tokens；實際生成 8192 tokens。',modelName:'synthetic-qwen25-omni',performanceMetrics:{roundTripMilliseconds:67000,promptTokens:3949,responseTokens:8192,tokensPerSecond:125,doneReason:'length',availableFields:['roundTripMilliseconds','promptTokens','responseTokens','tokensPerSecond']}}}}))
 await page.goto('/courses/paladin-own?section=case-analysis');await page.locator('[data-teacher-workspace="practice"]').click();await phaseButton(page,'psychosocial').click()
 await page.locator('#case-chat-draft').fill('合成 D 階段效能檢查。');await page.locator('.chat-composer button[type="submit"]').click()
 const failed=page.locator('[data-reply-failed]');await expect(failed).toContainText('output_limit')
 const performance=failed.locator('[data-action="performance"]');await performance.focus();await expect(page.getByRole('tooltip')).toContainText('synthetic-qwen25-omni');await performance.click()
 const dialog=page.getByRole('dialog',{name:'未完成回覆效能',exact:true});await expect(dialog).toContainText('67.00 秒');await expect(dialog).toContainText('8192');await expect(dialog).toContainText('3949');await expect(dialog.locator('[data-tab="request"]')).toHaveCount(0)
 await expect(page.locator('[data-action="failed-request"],[data-action="request-inspection"]')).toHaveCount(0)
 expect(await dialog.evaluate(el=>el.scrollWidth<=el.clientWidth+1)).toBe(true)
 await dialog.screenshot({path:`test-results/teacher-omni-failure-performance-${width}.png`});await dialog.getByRole('button',{name:'關閉效能資訊',exact:true}).click();await expect(page.locator('#case-chat-draft')).toHaveValue('合成 D 階段效能檢查。')
})

for(const student of [false,true])test(`Paladin engineering route rejects ordinary ${student?'student':'teacher'}`,async({page})=>{
 const state=await fixture(page,{student})
 await page.goto('/admin/ai-testing')
 await expect(page).toHaveURL(/\/courses$/)
 await expect(page.getByRole('heading',{name:student?'我的修課':'我的授課',exact:true})).toBeVisible()
 await expect(page.locator('[data-mode="raw"]')).toHaveCount(0)
 expect(state.requests.some(request=>request.engineering||request.path.includes('/raw/'))).toBe(false)
 expect(state.unexpected).toEqual([])
})

for(const actor of ['teacher','student','administrator'])test(`Paladin normal course hides engineering tools for ${actor}`,async({page})=>{
 const student=actor==='student',state=await fixture(page,{administrator:actor==='administrator',student})
 await page.goto('/courses/paladin-own?section=case-analysis')
 await expect(page.getByRole('region',{name:'個案分析 AI 助教',exact:true})).toBeVisible()
 if(!student){await expect(page.locator('[data-teacher-workspace="practice"]')).toHaveText('AI 助教設定');await expect(page.locator('[data-settings-icon]')).toHaveCount(1);await expect(page.locator('[data-teacher-workspace="practice"]')).toBeEnabled();await page.locator('[data-teacher-workspace="practice"]').click()}
 await expect(page.locator('#case-chat-draft')).toBeVisible()
 await expect(page.locator('.reply-diagnostics,[data-action="failed-request"]')).toHaveCount(0)
 if(student)await expect(page.locator('[data-mode="raw"]')).toHaveCount(0);else{const raw=page.locator('[data-workspace-navigation] [data-mode="raw"]');const nav=page.locator('[data-workspace-navigation]');const rawBox=await raw.boundingBox(),navBox=await nav.boundingBox();expect(Math.abs(rawBox.x+rawBox.width-navBox.x-navBox.width)).toBeLessThan(3);await raw.click();await expect(page.locator('[data-raw-purpose]')).toHaveCount(0);await expect(page.locator('#case-chat-draft')).toHaveAttribute('placeholder','模型測試用對話，不套用各階段教學提示詞與分類規則。教學分析逾時時，可在此切換模型、簡短提問，確認模型是否能正常回應。');await page.locator('#case-chat-draft').fill('合成教師模型驗證');await page.getByRole('button',{name:'傳送',exact:true}).click();await expect(page.getByRole('log')).toContainText('合成模型回覆');await expect(page.locator('.reply-diagnostics')).toHaveCount(1);await expect(page.locator('[data-action="request-inspection"]')).toHaveCount(0)}
 expect(state.requests.some(request=>request.engineering)).toBe(false)
 expect(state.requests.some(request=>request.path.includes('/raw/'))).toBe(!student)
 expect(state.unexpected).toEqual([])
})

for(const width of [1440,390])test(`Paladin administrator explicitly selects own course for Raw and request tools at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050})
 const state=await fixture(page,{administrator:true})
 await page.goto('/admin')
 await page.getByRole('link',{name:'AI 工程測試',exact:true}).click()
 await expect(page).toHaveURL(/\/admin\/ai-testing$/)
 await expect(page.getByRole('heading',{name:'AI 工程測試',exact:true})).toBeVisible()
 const picker=page.getByRole('combobox',{name:'工程測試課程',exact:true})
 await expect(picker.locator('option')).toHaveCount(3)
 await expect(page.locator('.case-analysis')).toHaveCount(0)
 expect(state.requests.some(request=>request.path.includes('/case-analysis'))).toBe(false)
 await picker.selectOption('paladin-own')
 await expect(page.locator('[data-mode="raw"]')).toHaveAttribute('aria-selected','true')
 await expect(page.locator('[data-teacher-workspace="students"]')).toHaveCount(0)
 await page.locator('#case-chat-draft').fill('合成工程測試')
 await page.getByRole('button',{name:'傳送',exact:true}).click()
 await expect(page.getByRole('log',{name:'對話內容',exact:true})).toContainText('合成模型回覆')
 await page.getByRole('button',{name:'查看 Ollama 請求',exact:true}).click()
 await expect(page.getByRole('dialog')).toContainText('synthetic-model')
 await page.keyboard.press('Escape')
 await picker.selectOption('paladin-ta')
 await expect(page.locator('#case-chat-draft')).toBeEnabled()
 await expect(page.getByRole('log',{name:'對話內容',exact:true})).not.toContainText('合成工程測試')
 const rawRequests=state.requests.filter(request=>request.path.includes('/raw/'))
 expect(rawRequests.some(request=>request.path.startsWith('/courses/paladin-own/')&&request.method==='POST')).toBe(true)
 expect(rawRequests.some(request=>request.path.startsWith('/courses/paladin-own/')&&request.method==='DELETE')).toBe(true)
 expect(rawRequests.some(request=>request.path.startsWith('/courses/paladin-ta/')&&request.method==='POST')).toBe(true)
 expect(rawRequests.every(request=>request.engineering)).toBe(true)
 expect(state.unexpected).toEqual([])
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 await page.screenshot({path:`test-results/paladin-engineering-${width}.png`,fullPage:true})
})

test('Paladin Administrator role alone cannot enter another course through the engineering URL',async({page})=>{
 const state=await fixture(page,{administrator:true,ownStaffCourse:false})
 await page.goto('/admin/ai-testing?course=foreign-course')
 await expect(page.getByText('目前沒有已啟用個案分析的授課或助教課程。',{exact:true})).toBeVisible()
 await expect(page.locator('.case-analysis')).toHaveCount(0)
 expect(state.requests.some(request=>request.path.includes('foreign-course')||request.path.includes('/case-analysis'))).toBe(false)
 expect(state.unexpected).toEqual([])
})

const reviewButton=(page,key)=>page.locator(`[data-review-view="${key}"]`)
const reviewStudent=page=>page.locator('[data-review-student-select]')
const draftRegion=page=>page.getByRole('region',{name:'學生 AI 草稿',exact:true})
const phaseButton=(page,key)=>page.locator(`[data-phase-navigation] [data-mode="${key}"]`)
const reviewUrl=(kind,id)=>`/courses/paladin-own?section=case-analysis&caseView=${kind}&student=${studentTwo}&${kind==='package'?'package='+id:'stage=premorbid&submission='+id}`

for(const width of [1440,390])test(`Paladin chosen student survives whole and ABCD drafts at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page,{reviewData:true})
 await page.goto('/courses/paladin-own?section=case-analysis')
 await expect(page.locator('.aggregate-statistics')).toHaveCount(0);await expect(page.getByText('AI 分析使用統計（不含私人作答內容）',{exact:true})).toHaveCount(0)
 await expect(reviewStudent(page)).toBeEnabled();await reviewStudent(page).selectOption(studentOne)
 await expect(page.locator('[data-package]')).toHaveAttribute('data-package','66666666-6666-4666-8666-666666666666')
 await reviewButton(page,'drafts').click()
 for(const stage of stages){
  await phaseButton(page,stage.key).click()
  await expect(reviewStudent(page)).toHaveValue(studentOne)
  await expect(draftRegion(page)).toContainText(`合成學生甲 ${stage.key} 合成草稿回饋`)
  await expect(draftRegion(page)).not.toContainText('合成學生乙')
 }
 await expect(page.locator('[data-phase-alignment]')).toHaveCount(0)
 const draftDefinitions=draftRegion(page).locator('[data-classification-definitions]');await expect(draftDefinitions).not.toHaveAttribute('open');await draftDefinitions.locator('summary').click();await expect(draftDefinitions.locator('[data-writing-category-reference]')).toHaveCount(4);await draftDefinitions.locator('[data-reference-code="A1"]').hover();await expect(page.getByRole('tooltip')).toContainText('合成分類說明');await draftDefinitions.locator('summary').click();await expect(page.getByRole('tooltip')).toHaveCount(0)
 await expect(reviewButton(page,'legacy')).toHaveCount(0)
 await reviewButton(page,'formal').click()
 const formalDefinitions=page.locator('[data-package-stage="premorbid"] [data-classification-definitions]');await expect(formalDefinitions).not.toHaveAttribute('open');await formalDefinitions.locator('summary').click();await formalDefinitions.locator('[data-reference-code="A1"]').hover();await expect(page.getByRole('tooltip')).toContainText('合成分類說明');await formalDefinitions.locator('summary').click();await expect(page.getByRole('tooltip')).toHaveCount(0);await expect(page.locator('[data-phase-alignment]')).toHaveCount(0)
 await expect(reviewStudent(page)).toHaveValue(studentOne)
 await expect(page.locator('[data-package]')).toHaveAttribute('data-package','66666666-6666-4666-8666-666666666666')
 const readDrafts=state.requests.filter(request=>/\/records\/[^/]+\/[^/]+$/.test(request.path))
 expect(readDrafts.every(request=>request.path.includes(studentOne))).toBe(true)
 expect(new Set(readDrafts.map(request=>request.path.split('/').at(-1)))).toEqual(new Set(stages.map(stage=>stage.key)))
 expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
 await page.screenshot({path:`test-results/paladin-review-selection-${width}.png`,fullPage:true})
})

for(const width of [1440,390])test(`Paladin historical package remains exact after draft phase navigation at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page,{reviewData:true})
 await page.goto(reviewUrl('package',oldPackage))
 await expect(page.locator('[data-package-version]')).toHaveValue(oldPackage)
 await expect(page.locator('[data-package-readonly]')).toBeVisible()
 await reviewButton(page,'drafts').click()
 for(const stage of stages){await phaseButton(page,stage.key).click();await expect(draftRegion(page)).toContainText(`合成學生乙 ${stage.key} 合成草稿回饋`);await expect(reviewStudent(page)).toHaveValue(studentTwo)}
 await reviewButton(page,'formal').click()
 await expect(page.locator('[data-package-version]')).toHaveValue(oldPackage)
 await expect(page.locator('[data-package]')).toHaveAttribute('data-package',oldPackage)
 await expect(page.locator('[data-package-readonly]')).toBeVisible()
 for(const stage of stages){await page.locator(`[data-package-phase-tab="${stage.key}"]`).click();await expect(page.locator(`[data-package-stage="${stage.key}"]`)).toContainText(`乙整份第1版 ${stage.key} 合成正式作答`)}
 await expect(page.locator('[data-action="accept-package"],[data-action="return-package"],[data-action="save-package-comment"]')).toHaveCount(0)
 expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
 await page.screenshot({path:`test-results/paladin-historical-package-${width}.png`,fullPage:true})
})

for(const width of [1440,390])test(`Paladin legacy deep link explicitly opens whole or drafts without stale snapshots at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page,{reviewData:true})
 await page.goto(reviewUrl('review',legacySubmission))
 await expect(page.locator('[data-submission]')).toHaveAttribute('data-submission',legacySubmission)
 await reviewButton(page,'formal').click()
 await expect(page.locator('.formal-snapshot')).toHaveCount(0)
 await expect(page.locator('[data-package]')).toHaveAttribute('data-package',latestPackage)
 await expect(reviewStudent(page)).toHaveValue(studentTwo)
 await page.goto(reviewUrl('review',legacySubmission))
 await expect(page.locator('[data-submission]')).toHaveAttribute('data-submission',legacySubmission)
 await reviewButton(page,'drafts').click()
 await expect(page.locator('.formal-snapshot,[data-case-package]')).toHaveCount(0)
 await expect(draftRegion(page)).toContainText('合成學生乙 premorbid 合成草稿回饋')
 await phaseButton(page,'illnessCourse').click();await expect(draftRegion(page)).toContainText('合成學生乙 illnessCourse 合成草稿回饋')
 await expect(reviewStudent(page)).toHaveValue(studentTwo)
 expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})

for(const width of [1440,390])test(`Paladin teacher saves separate phase feedback and classification guidance at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page)
 await page.goto('/courses/paladin-own?section=case-analysis')
 await page.locator('[data-teacher-workspace="practice"]').click();await phaseButton(page,'illnessCourse').click()
 await openPhaseEditor(page,'illnessCourse','edit-teaching-rules')
 const modal=page.getByRole('dialog',{name:'B 疾病病程 教學規則',exact:true})
 await expect(modal.locator('textarea')).toHaveCount(2)
 await expect(modal.locator('[data-feedback-guidance]')).toHaveValue('既有B回饋補充')
 await expect(modal.locator('[data-classification-guidance]')).toHaveValue('')
 await checkDialogClose(page,modal,'teaching')
 await modal.locator('[data-feedback-guidance]').fill('合成B回饋補充：以時間說明可核對的內容。')
 await modal.locator('[data-classification-guidance]').fill('合成B分類補充：依原文辨識目前病程。')
 await modal.locator('[data-action="save-teaching-rules"]').click()
 await expect(modal.getByRole('status')).toContainText('已套用至本課')
 const saves=state.requests.filter(request=>request.method==='PUT')
 expect(saves).toEqual([{path:'/courses/paladin-own/case-analysis/rules/teaching/illnessCourse',method:'PUT',engineering:false,body:{expectedVersion:4,feedbackGuidance:'合成B回饋補充：以時間說明可核對的內容。',classificationGuidance:'合成B分類補充：依原文辨識目前病程。'}}])
 await modal.locator('[data-action="close-teaching-rules"]').click()
 await openPhaseEditor(page,'illnessCourse','edit-teaching-rules')
 await expect(modal).toContainText('規則版本：5');await expect(modal.locator('[data-classification-guidance]')).toHaveValue('合成B分類補充：依原文辨識目前病程。')
 await page.screenshot({path:`test-results/paladin-teaching-guidance-${width}.png`,fullPage:true})
 await modal.locator('[data-action="close-teaching-rules"]').click()
 await phaseButton(page,'premorbid').click();await openPhaseEditor(page,'premorbid','edit-teaching-rules')
 const phaseA=page.getByRole('dialog',{name:'A 病前功能 教學規則',exact:true})
 await expect(phaseA.locator('[data-feedback-guidance]')).toHaveValue('');await expect(phaseA.locator('[data-classification-guidance]')).toHaveValue('')
 await phaseA.locator('[data-action="close-teaching-rules"]').click()
 await openClassificationEditor(page)
 const classification=page.getByRole('dialog',{name:'編輯分類說明',exact:true})
 await checkDialogClose(page,classification,'classification')
 await expect(classification.locator('[data-edit-rule="A1"]')).toBeVisible();await classification.locator('[data-edit-rule="A1"]').click()
 await expect(classification.getByLabel('分類名稱',{exact:true})).toHaveValue('人口學資料')
 await expect(classification.getByLabel('分類說明',{exact:true})).toHaveValue('合成分類說明')
 await expect(classification.locator('[data-feedback-guidance],[data-classification-guidance]')).toHaveCount(0)
 await classification.locator('[data-action="cancel-rules"]').click()
 expect(state.courseRules.get('paladin-ta').version).toBe(4)
 expect(state.requests.some(request=>request.method==='POST')).toBe(false);expect(state.unexpected).toEqual([])
})

for(const width of [1440,390])test(`Formal roster colors distinguish workflow and missing entries remain disabled at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});if(width===390)await page.addInitScript(()=>localStorage.setItem('portal-theme','dark'));const state=await fixture(page,{reviewData:true,statusData:true})
 await page.goto('/courses/paladin-own?section=case-analysis');const roster=page.getByRole('complementary',{name:'繳交名冊'});await expect(roster.locator('[data-package-student]')).toHaveCount(5)
 const colors=[];for(const status of ['submitted','resubmitted','returned','accepted','missing']){const row=roster.locator(`[data-submission-state="${status}"]`);await expect(row).toHaveCount(1);colors.push(await row.locator('.case-status-badge').evaluate(el=>getComputedStyle(el).color))}expect(new Set(colors).size).toBe(5)
 const missing='88888888-8888-4888-8888-000000000003';await expect(roster.locator(`[data-package-student="${missing}"]`)).toBeDisabled();await expect(reviewStudent(page).locator(`option[value="${missing}"]`)).toHaveJSProperty('disabled',true);await expect(roster.locator('[data-submission-state="resubmitted"]')).toContainText('重新繳交')
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true);await page.screenshot({path:`test-results/submission-statuses-${width}.png`,fullPage:true})
 await reviewButton(page,'drafts').click();await expect(reviewStudent(page).locator(`option[value="${missing}"]`)).toHaveJSProperty('disabled',false);await reviewStudent(page).selectOption(missing);await expect(draftRegion(page)).toContainText('未交學生');expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})

for(const width of [1440,390])test(`Teacher edits full phase prompts independently by model and resets only one override at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});page.on('dialog',dialog=>dialog.accept());const state=await fixture(page,{modelPromptData:true})
 await page.goto('/courses/paladin-own?section=case-analysis');await page.locator('[data-teacher-workspace="practice"]').click();await expect(page.locator('[data-stage-settings-tools]')).toHaveCount(0);await expect(page.locator('[data-phase-settings]')).toHaveCount(4);await openPhaseEditor(page,'premorbid','edit-model-prompts')
 const modal=page.getByRole('dialog'),profile=modal.locator('[data-model-prompt-profile]'),teaching=modal.locator('[data-model-teaching-prompt]'),classification=modal.locator('[data-model-classification-prompt]')
 await expect(teaching).toHaveValue('既有完整教學提示詞 premorbid llama3');await expect(classification).toHaveValue('既有完整分類提示詞 premorbid llama3')
 await checkDialogClose(page,modal,'model-prompts')
 await teaching.fill('本課Llama A教學新版');await classification.fill('本課Llama A分類新版');await modal.locator('[data-action="save-model-prompts"]').click();await expect(modal.getByRole('status')).toContainText('套用')
 await profile.selectOption('qwen');await expect(teaching).toHaveValue('既有完整教學提示詞 premorbid qwen');await teaching.fill('本課Qwen A教學新版');await classification.fill('本課Qwen A分類新版');await modal.locator('[data-action="save-model-prompts"]').click();await expect(modal.getByRole('status')).toContainText('套用')
 await profile.selectOption('llama3');await expect(teaching).toHaveValue('本課Llama A教學新版');await expect(classification).toHaveValue('本課Llama A分類新版');expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true);await page.screenshot({path:`test-results/model-prompt-editor-${width}.png`,fullPage:true})
 await modal.locator('[data-action="reset-model-prompts"]').click();await expect(teaching).toHaveValue('既有完整教學提示詞 premorbid llama3');await profile.selectOption('qwen');await expect(teaching).toHaveValue('本課Qwen A教學新版')
 await modal.getByRole('button',{name:'關閉',exact:true}).click();await phaseButton(page,'illnessCourse').click();await openPhaseEditor(page,'illnessCourse','edit-model-prompts');await profile.selectOption('qwen');await expect(teaching).toHaveValue('既有完整教學提示詞 illnessCourse qwen')
 const writes=state.requests.filter(request=>request.method==='PUT');expect(writes).toHaveLength(3);expect(writes[0].path).toBe('/courses/paladin-own/case-analysis/rules/prompts/premorbid/llama3');expect(writes[0].body).toMatchObject({expectedVersion:4,teachingPrompt:'本課Llama A教學新版',classificationPrompt:'本課Llama A分類新版'});expect(writes[1].body.expectedVersion).toBe(5);expect(writes[2].body).toMatchObject({expectedVersion:6,useDefault:true});expect(state.requests.filter(request=>request.method==='POST')).toEqual([]);expect(state.unexpected).toEqual([])
})

for(const role of ['student','teacher'])for(const width of [1440,390])test(`Compose guide order and all-phase definitions for ${role} at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});if(width===390)await page.addInitScript(()=>localStorage.setItem('portal-theme','dark'));const state=await fixture(page,{student:role==='student',composeGuideData:true})
 await page.goto('/courses/paladin-own?section=case-analysis');if(role==='teacher')await page.locator('[data-teacher-workspace="practice"]').click();await page.locator('[data-workspace-tab="write"]').click()
 await expect(page.locator('#case-chat-draft')).toHaveAttribute('placeholder','請輸入本階段的個案內容');await expect(page.locator('form button[type="submit"]')).toHaveText(role==='teacher'?'驗證調整後的 AI 回饋內容':'取得 AI 回饋')
 await expect(page.locator('[data-phase-overview]')).toHaveCount(0);await expect(page.locator('[data-phase-navigation] [role=tab][aria-selected=true] [data-phase-question]')).toHaveCount(1);await expect(page.locator('[data-phase-question]')).toHaveText('個案生病以前是什麼樣子？');await expect(page.locator('[data-stage-guidance] [data-guide-phase]')).toHaveCount(1);await expect(page.locator('[data-compose-classifications] [data-writing-category-reference]')).toHaveCount(4)
 expect(await page.evaluate(()=>{const selectors=['[data-phase-navigation]','[data-phase-question]','[data-stage-guidance]','[data-compose-classifications]','#case-chat-draft'];return selectors.slice(0,-1).every((selector,i)=>Boolean(document.querySelector(selector).compareDocumentPosition(document.querySelector(selectors[i+1]))&Node.DOCUMENT_POSITION_FOLLOWING))})).toBe(true)
 await phaseButton(page,'illnessCourse').click();await expect(page.locator('[data-phase-question]')).toHaveText('個案經歷了什麼？');await page.locator('[data-stage-guidance] > summary').click();await expect(page.locator('[data-stage-guidance] [data-guide-phase]')).toHaveAttribute('data-guide-phase','B');await page.locator('#case-chat-draft').fill('合成未送作答，切換查看仍保留。')
 await expect(page.locator('[data-compose-classifications]')).not.toHaveAttribute('open');await page.locator('[data-compose-classifications] > summary').click();await page.locator('[data-compose-classifications] [data-reference-code="A1f"]').hover();await expect(page.getByRole('tooltip')).toContainText('慣用手');await page.locator('[data-compose-classifications] > summary').click();await expect(page.getByRole('tooltip')).toHaveCount(0);await page.locator('[data-compose-classifications] > summary').click();await page.locator('#case-chat-draft').click();await expect(page.getByRole('tooltip')).toHaveCount(0)
 await page.locator('[data-workspace-tab="view"]').click();await expect(page.locator('[data-phase-question]')).toBeHidden();await expect(page.locator('[data-compose-classifications]')).toBeHidden();await page.locator('[data-workspace-tab="write"]').click();await expect(page.locator('#case-chat-draft')).toHaveValue('合成未送作答，切換查看仍保留。');expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true);await page.screenshot({path:`test-results/compose-order-${role}-${width}.png`,fullPage:true});expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})

for(const width of [1440,390])test(`Professor edits configured terminology and reading aids use the saved description at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page)
 state.courseRules.get('paladin-own').definitions.push({code:'A1f',phase:'A',label:'利手',description:'',keywords:[],enabled:true})
 await page.goto('/courses/paladin-own?section=case-analysis');await page.locator('[data-teacher-workspace="practice"]').click();const definitions=page.locator('[data-compose-classifications]');await definitions.locator('summary').click()
 await definitions.locator('[data-reference-code="A1f"]').hover();await expect(page.getByRole('tooltip')).toContainText('慣用手（handedness）')
 await openClassificationEditor(page);const modal=page.getByRole('dialog',{name:'編輯分類說明',exact:true});await modal.locator('[data-edit-rule="A1f"]').click();const description=modal.getByLabel('分類說明',{exact:true});await expect(description).toHaveValue(/慣用手（handedness）/)
 const wording='教授合成定義：以訪談紀錄確認慣用手。';await description.fill(wording);await modal.locator('[data-action="save-rules"]').click();await expect(modal).toContainText('規則版本：5');await modal.locator('[data-action="cancel-rules"]').click()
 await definitions.locator('[data-reference-code="A1f"]').hover();await expect(page.getByRole('tooltip')).toContainText(wording)
 expect(state.courseRules.get('paladin-own').definitions.find(rule=>rule.code==='A1f').description).toBe(wording);expect(state.courseRules.get('paladin-ta').version).toBe(4);expect(state.requests.filter(request=>request.method==='PUT')).toHaveLength(1);expect(state.unexpected).toEqual([])
})

for(const width of [1440,390])test(`AI settings menus navigate to stage guides while keeping model edits separate at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page,{modelPromptData:true})
 await page.goto('/courses/paladin-own?section=case-analysis');await page.locator('[data-teacher-workspace="practice"]').click()
 const definitions=page.locator('[data-compose-classifications]'),gear=page.locator('[data-definition-settings] [data-settings-menu-trigger]')
 await expect(definitions).not.toHaveAttribute('open');await expect(gear).toBeVisible()
 const aligned=await definitions.evaluate(el=>{const summary=el.querySelector('summary').getBoundingClientRect(),gear=el.querySelector('[data-definition-settings]').getBoundingClientRect();return summary.right-gear.right<5});expect(aligned).toBe(true)
 await openClassificationEditor(page);await expect(definitions).not.toHaveAttribute('open');await page.locator('[data-action="cancel-rules"]').click();await expect(gear).toBeFocused()
 const draft=page.locator('#case-chat-draft');await draft.fill('合成A作答：設定其他階段不應切換或送出。')
 const phase=page.locator('[data-phase-settings="illnessCourse"] [data-settings-menu-trigger]');await phase.focus();await phase.press('ArrowDown')
 const popup=page.getByRole('menu');await expect(popup).toBeVisible();expect(await popup.evaluate(el=>{const r=el.getBoundingClientRect();return r.left>=0&&r.right<=innerWidth&&r.top>=0&&r.bottom<=innerHeight})).toBe(true)
 await expect(popup.getByRole('menuitem')).toHaveText(['模型提示詞','教學規則','修改階段說明'])
 await page.screenshot({path:`test-results/stage-writing-guide-menu-${width}.png`,fullPage:true})
 await popup.press('Escape');await expect(phase).toBeFocused();await expect(popup).toHaveCount(0)
 await openPhaseEditor(page,'illnessCourse','edit-teaching-rules');await expect(page.getByRole('dialog')).toHaveAccessibleName('B 疾病病程 教學規則');await page.locator('[data-action="close-teaching-rules"]').click();await expect(phase).toBeFocused()
 page.once('dialog',dialog=>dialog.dismiss());await openPhaseEditor(page,'psychosocial','edit-writing-guide')
 await expect(page.getByRole('dialog')).toHaveCount(0);await expect(phaseButton(page,'premorbid')).toHaveAttribute('aria-selected','true');await expect(draft).toHaveValue('合成A作答：設定其他階段不應切換或送出。')
 page.once('dialog',dialog=>dialog.accept())
 for(const stage of stages){
  const trigger=page.locator(`[data-phase-settings="${stage.key}"] [data-settings-menu-trigger]`)
  await openPhaseEditor(page,stage.key,'edit-writing-guide')
  const guide=page.getByRole('dialog',{name:stage.label+' 階段說明',exact:true});await expect(guide).toBeVisible();await expect(guide.locator('[data-guide-core-question]')).not.toHaveValue('')
  await expect(phaseButton(page,stage.key)).toHaveAttribute('aria-selected','true');await expect(draft).toHaveValue(stage.key==='premorbid'?'合成A作答：設定其他階段不應切換或送出。':'')
  if(stage.key==='psychosocial')await page.screenshot({path:`test-results/stage-d-writing-guide-navigation-${width}.png`,fullPage:true})
  await guide.getByRole('button',{name:'關閉',exact:true}).click();await expect(trigger).toBeFocused()
 }
 const guideGear=page.locator('[data-guidance-settings] [data-settings-menu-trigger]')
 await guideGear.click();await page.locator('[role="menu"] [data-action="edit-writing-guide"]').click()
 const activeGuide=page.getByRole('dialog',{name:'D 心理社會條件 階段說明',exact:true});await expect(activeGuide).toBeVisible();await expect(activeGuide.locator('[data-guide-core-question]')).toHaveValue(await page.locator('[data-phase-question]').textContent())
 await activeGuide.getByRole('button',{name:'關閉',exact:true}).click();await expect(guideGear).toBeFocused()
 await expect(phaseButton(page,'psychosocial')).toHaveAttribute('aria-selected','true');await expect(draft).toHaveValue('')
 await expect(page.locator('[data-stage-settings-tools]')).toHaveCount(0);await expect(page.locator('[data-action="edit-rules"],[data-action="edit-teaching-rules"],[data-action="edit-model-prompts"]')).toHaveCount(0)
 expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
 await phaseButton(page,'psychosocial').scrollIntoViewIfNeeded();await page.screenshot({path:`test-results/ai-settings-menus-${width}.png`,fullPage:true})
})

for(const width of [1440,390])test(`Teacher edits visible stage guide without losing draft and reloads saved wording at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page);await page.goto('/courses/paladin-own?section=case-analysis');await page.locator('[data-teacher-workspace="practice"]').click();await phaseButton(page,'functionalAssessment').click()
 const draft=page.locator('#case-chat-draft');await draft.fill('保留合成C作答，編輯說明不會送出。');const details=page.locator('[data-stage-guidance]'),gear=page.locator('[data-guidance-settings] [data-settings-menu-trigger]')
 await expect(details).not.toHaveAttribute('open');await gear.click();await page.locator('[role="menu"] [data-action="edit-writing-guide"]').click();await expect(details).not.toHaveAttribute('open')
 const modal=page.getByRole('dialog',{name:'C 功能評估結果 階段說明',exact:true});await expect(modal.locator('[data-guide-core-question]')).toHaveValue('個案現在的功能如何？');await expect(modal.locator('[data-guide-topics]')).toHaveValue(/注意力/)
 await checkDialogClose(page,modal,'writing-guide')
 await modal.locator('[data-guide-core-question]').fill('本課合成核心問題：現在有哪些功能觀察？');await modal.locator('[data-guide-description]').fill('本課合成階段說明');await modal.locator('[data-guide-topics]').fill('合成觀察面向一\n合成觀察面向二');await modal.locator('[data-guide-writing-focus]').fill('合成撰寫重點：區分原文與推論。')
 await modal.locator('[data-action="save-writing-guide"]').click();await expect(modal.getByRole('status')).toContainText('已套用');await modal.locator('[data-action="close-writing-guide"]').click();await expect(gear).toBeFocused();await expect(draft).toHaveValue('保留合成C作答，編輯說明不會送出。');await expect(page.locator('[data-phase-question]')).toHaveText('本課合成核心問題：現在有哪些功能觀察？')
 await details.locator('summary').click();await expect(details).toContainText('本課合成階段說明');await expect(details.locator('.guide-topics li')).toHaveText(['合成觀察面向一','合成觀察面向二']);expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true);await page.screenshot({path:`test-results/editable-stage-guide-${width}.png`,fullPage:true})
 page.on('dialog',dialog=>dialog.accept());await page.reload();await page.locator('[data-teacher-workspace="practice"]').click();await phaseButton(page,'functionalAssessment').click();await expect(page.locator('[data-phase-question]')).toHaveText('本課合成核心問題：現在有哪些功能觀察？');await phaseButton(page,'premorbid').click();await expect(page.locator('[data-phase-question]')).toHaveText('個案生病以前是什麼樣子？')
 expect(state.requests.filter(r=>r.method==='PUT')).toHaveLength(1);expect(state.requests.filter(r=>r.method==='POST')).toEqual([]);expect(state.courseRules.get('paladin-ta').version).toBe(4);expect(state.unexpected).toEqual([])
})
for(const width of [1440,390])test(`Student reads course-specific writing guide without editing controls at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page,{student:true});state.courseRules.get('paladin-own').teachingGuidance.functionalAssessment.writingGuide={coreQuestion:'教授給學生的合成問題',description:'教授給學生的合成說明',topics:['教授面向'],writingFocus:'教授重點'}
 await page.goto('/courses/paladin-own?section=case-analysis');await phaseButton(page,'functionalAssessment').click();await expect(page.locator('[data-phase-question]')).toHaveText('教授給學生的合成問題');await page.locator('[data-stage-guidance]>summary').click();await expect(page.locator('[data-stage-guidance]')).toContainText('教授給學生的合成說明');await expect(page.locator('[data-guidance-settings],[data-phase-settings],[data-definition-settings]')).toHaveCount(0);expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})

for(const role of ['teacher','student'])for(const width of [1440,390])test(`Course entry defaults to AI tutor and explicit contents remain available for ${role} at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1050});const state=await fixture(page,{student:role==='student'})
 await page.goto('/courses/paladin-own');await expect(page.getByRole('region',{name:'個案分析 AI 助教',exact:true})).toBeVisible();await expect(page.locator('#workspace-navigation a[href="/courses/paladin-own?section=case-analysis"]')).toHaveAttribute('aria-current','page');await expect(page.locator('.course-units')).toHaveCount(0)
 if(role==='teacher')await expect(page.getByRole('tab',{name:'學習歷程',exact:true})).toHaveAttribute('aria-selected','true')
 else await expect(page.locator('[data-workspace-tab="write"]')).toHaveAttribute('aria-selected','true')
 await page.goto('/courses/paladin-own?section=home');await expect(page.locator('.course-units')).toBeVisible();await expect(page.getByRole('region',{name:'個案分析 AI 助教',exact:true})).toHaveCount(0);await expect(page.locator('#workspace-navigation a[href="/courses/paladin-own?section=home"]')).toHaveAttribute('aria-current','page')
 if(role==='teacher'){await page.goto('/courses/paladin-disabled');await expect(page.locator('.course-units')).toBeVisible();await expect(page.getByRole('region',{name:'個案分析 AI 助教',exact:true})).toHaveCount(0)}
 expect(state.requests.filter(r=>r.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
