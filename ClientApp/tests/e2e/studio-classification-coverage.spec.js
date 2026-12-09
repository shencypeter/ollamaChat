import {test,expect} from '@playwright/test'
import {readFileSync} from 'node:fs'
import {resolve,basename} from 'node:path'
import {fileURLToPath} from 'node:url'

// The production bundle and every API response are local synthetic fixtures.
const portal=process.env.CASE_UI_ASSET_ROOT||fileURLToPath(new URL('../../../wwwroot/portal/',import.meta.url))
const courseId='coverage-course',studentId='11111111-1111-4111-8111-111111111111'
const oldPackage='22222222-2222-4222-8222-222222222222',newPackage='33333333-3333-4333-8333-333333333333'
const stages=[{key:'premorbid',label:'A 病前功能'},{key:'illnessCourse',label:'B 疾病病程'},{key:'functionalAssessment',label:'C 功能評估結果'},{key:'psychosocial',label:'D 心理社會條件'}]
const savedCatalog=[
 {code:'A1',phase:'A',label:'人口學資料'},
 {code:'A1a',phase:'A',label:'年齡'},
 {code:'A1b',phase:'A',label:'性別'},
 {code:'A2',phase:'A',label:'停用父分類',enabled:false},
 {code:'A2a',phase:'A',label:'停用父分類下的子項',enabled:true},
 {code:'A2c',phase:'A',label:'固定排除項',enabled:true},
 {code:'B1',phase:'B',label:'病程'},
 {code:'B1a',phase:'B',label:'病程時間'},
 {code:'C1',phase:'C',label:'功能觀察'},
 {code:'D1',phase:'D',label:'社會支持'},
 {code:'D2',phase:'D',label:'停用支持項',enabled:false},
]
const currentCatalog=[...savedCatalog,{code:'A3',phase:'A',label:'目前新增分類'}]
const answer='合成個案：55歲男性，病程穩定。'
const annotation=(id,text,codes)=>({annotationId:id,start:answer.indexOf(text),end:answer.indexOf(text)+text.length,text,codes,status:'unverified'})
const historicalAnnotations=[
 annotation('age','55歲',['A1a']),annotation('age-duplicate','55歲',['A1a']),
 annotation('gender','男性',['A1b']),annotation('other-phase','病程穩定',['B1']),
 annotation('disabled-parent','合成個案',['A2a']),annotation('fixed-disabled','合成個案',['A2c']),
 annotation('unknown','合成個案',['A99']),{...annotation('invalid-original','合成個案',['A1']),text:'並非原文'},
]
function history(){
 const pair=(id,index,annotations,catalog)=>[
  {id,role:'user',status:'completed',content:answer,createdAt:`2026-12-01T00:0${index}:00Z`,ruleSnapshot:catalog},
  {id:id+'-reply',role:'assistant',replyTo:id,status:'completed',content:'合成已完成回饋',annotations,ruleSnapshot:catalog,createdAt:`2026-12-01T00:0${index}:01Z`},
 ]
 return {activeSessionId:'coverage-history',sessions:[{id:'coverage-history',stage:'premorbid',status:'active',messages:[
  ...pair('coverage-old',1,historicalAnnotations,savedCatalog),
  ...pair('coverage-zero',2,[],savedCatalog),
  ...pair('coverage-empty',3,[annotation('empty-catalog','55歲',['A1a'])],[]),
  {id:'coverage-unanalysed',role:'user',status:'failed',content:answer,ruleSnapshot:savedCatalog,createdAt:'2026-12-01T00:04:00Z'},
 ]}]}
}
function packages(){
 // Persisted packages require completed AI feedback for all four stages; empty annotations are still analyzed.
 const stage=(key,annotations,ruleSnapshot=savedCatalog,feedback='合成正式回饋')=>({stage:key,answer,annotations,ruleSnapshot,feedback})
 const pack=(id,version,stageSnapshots)=>({id,studentId,studentName:'合成學生',version,status:'submitted',submittedAt:`2026-12-0${version}T01:00:00Z`,reviews:[],stages:stageSnapshots})
 return [
  pack(oldPackage,1,[stage('premorbid',historicalAnnotations),stage('illnessCourse',[]),stage('functionalAssessment',[],[]),stage('psychosocial',[])]),
  pack(newPackage,2,[stage('premorbid',[annotation('current-parent','合成個案',['A1'])],currentCatalog),stage('illnessCourse',[annotation('current-course','病程穩定',['B1','B1a'])]),stage('functionalAssessment',[annotation('current-function','合成個案',['C1'])]),stage('psychosocial',[annotation('current-support','合成個案',['D1'])])]),
 ]
}
async function fixture(page,role){
 const teacher=role==='teacher',requests=[],unexpected=[]
 const person={id:studentId,displayName:'合成學生',studentNumber:'C001',isEnrolled:true}
 const course={id:courseId,title:'分類涵蓋率合成課程',code:'COV',termCode:'115-1',status:'active',courseRole:role,isOwner:teacher,canPractice:teacher,caseAnalysisEnabled:true,taRestrictions:[],studentCount:1,resourceCount:0,quizCount:0,reportCount:0}
 await page.route('**/*',async route=>{
  const req=route.request(),url=new URL(req.url()),path=url.pathname,method=req.method()
  if(path.startsWith('/portal/assets/'))return route.fulfill({body:readFileSync(resolve(portal,'assets',basename(path))),contentType:path.endsWith('.js')?'text/javascript':'text/css'})
  if(!path.startsWith('/api/'))return route.fulfill({body:readFileSync(resolve(portal,'index.html')),contentType:'text/html'})
  const p=path.slice(4);requests.push({path:p,method})
  if(method!=='GET'){unexpected.push(`${method} ${p}`);return route.fulfill({status:405,json:{error:'此合成測試只允許讀取'}})}
  let data
  if(p.endsWith('/case-analysis/assignments'))data={assignments:[]}
  else if(p==='/auth/session')data={user:{id:teacher?'coverage-teacher':studentId,displayName:teacher?'合成教師':'合成學生',role:'Member',canTeach:teacher,canCreateCourses:teacher,hasStudentCourses:!teacher}}
  else if(p==='/auth/csrf')data={token:'synthetic-csrf'}
  else if(p==='/notifications')data={total:0,courses:[]}
  else if(p==='/academic-calendar')data={currentTerm:'115-1',terms:['115-1'],semesters:[]}
  else if(p==='/courses')data=[course]
  else if(p===`/courses/${courseId}`)data=course
  else if(p===`/courses/${courseId}/case-analysis`)data={enabled:true,canChat:true,canReview:teacher,canReviewFormal:teacher,canReviewDrafts:teacher,canUseTesting:teacher,canChooseModel:false,canInspectRequests:false,canMaintainRules:false,canSubmitFormal:!teacher,isPractice:teacher,modelName:'synthetic-model',maximumMessageCharacters:8000,stages,classifications:currentCatalog}
  else if(p.endsWith('/case-analysis/records'))data={students:[{...person,statistics:{},stages:[]}]}
  else if(p===`/courses/${courseId}/case-analysis/records/${studentId}/premorbid`)data=history()
  else if(p.endsWith('/case-analysis/packages'))data={students:[person],packages:packages(),latest:[]}
  else if(p.endsWith('/case-analysis/submissions'))data={students:[person],submissions:[],assignments:[]}
  else if(p.endsWith('/case-analysis/stages/premorbid'))data=history()
  else if(p.includes('/case-analysis/stages/'))data={sessions:[],activeSessionId:null}
  if(data===undefined){unexpected.push(`${method} ${p}`);return route.fulfill({status:404,json:{error:'未定義合成端點'}})}
  return route.fulfill({json:data})
 })
 return {requests,unexpected}
}
async function badgeText(badge,text,state='analyzed'){
 await expect(badge).toBeVisible();await expect(badge).toHaveText(text);await expect(badge).toHaveAttribute('data-analysis-state',state)
 await expect(badge).toHaveAttribute('title',/涵蓋率/);await expect(badge).toHaveAttribute('title',/不.*成績|非.*成績/)
 await expect(badge).toHaveCSS('background-color','rgba(0, 0, 0, 0)');await expect(badge).toHaveCSS('padding','0px');await expect(badge).toHaveCSS('border-radius','0px');await expect(badge).toHaveCSS('border-width','0px')
 if(state==='analyzed'){
  const [identified,total]=text.split('/').map(Number),percentage=total?new Intl.NumberFormat('zh-TW',{style:'percent',maximumFractionDigits:1}).format(identified/total):'百分比不適用'
  await expect(badge).toHaveAttribute('title',new RegExp(percentage.replace(/[.*+?^${}()|[\]\\]/g,'\\$&')))
  const dark=await badge.evaluate(el=>!!el.closest('[data-theme="dark"]'))
  await expect(badge).toHaveCSS('color',dark?'rgb(248, 113, 113)':'rgb(220, 38, 38)')
 }else{await expect(badge).not.toHaveAttribute('title',/%/);await expect(badge).not.toHaveCSS('color','rgb(220, 38, 38)');await expect(badge).not.toHaveCSS('color','rgb(248, 113, 113)')}
}
async function fitsHeading(heading){
 expect(await heading.evaluate(element=>{
  const rect=element.getBoundingClientRect(),badge=element.querySelector('[data-classification-coverage]')?.getBoundingClientRect()
  return !!badge&&badge.left>=rect.left-1&&badge.right<=rect.right+1&&badge.top>=rect.top-1&&badge.bottom<=rect.bottom+1
 })).toBe(true)
 expect(await heading.page().evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
}
const caseRequests=state=>state.requests.filter(request=>request.path.includes('/case-analysis'))

for(const width of [1440,390])for(const role of ['teacher','student'])test(`classification coverage follows ${role} answer versions at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1000});const state=await fixture(page,role);await page.goto(`/courses/${courseId}?section=case-analysis`)
 if(width===390)await page.getByRole('button',{name:'切換深色模式',exact:true}).click()
 if(role==='teacher')await page.locator('[data-review-view="drafts"]').click()
 else{await expect(page.locator('[data-workspace-tab="view"]')).toHaveText('歷史');await page.locator('[data-workspace-tab="view"]').click()}
 const reading=role==='teacher'?page.locator('.student-draft-reading'):page.locator('.from-user'),heading=reading.locator('[data-answer-stage-heading]'),badge=heading.locator('[data-classification-coverage="A"]')
 await expect(heading).toContainText('A 病前功能');await badgeText(badge,'尚未分析','unanalyzed')
 const before=structuredClone(caseRequests(state))
 await page.locator('[data-round="coverage-zero"]').click();await badgeText(badge,'0/3')
 await page.locator('[data-round="coverage-empty"]').click();await badgeText(badge,'0/0')
 await page.locator('[data-round="coverage-old"]').click();await badgeText(badge,'2/3');await expect(reading.locator('[data-annotated-text]')).toHaveText(answer)
 await reading.locator('[data-annotation-mode="badges"]').click();await reading.locator('[data-category-tab="A"]').click();await reading.locator('[data-legend-code="A1a"]').click();await badgeText(badge,'2/3')
 await reading.locator('[data-annotation-mode="underline"]').click();await badgeText(badge,'2/3');await expect(reading.locator('[data-annotated-text]')).toHaveText(answer)
 await fitsHeading(heading);await heading.scrollIntoViewIfNeeded();await reading.screenshot({path:`test-results/classification-coverage-versions-${role}-${width}.png`,animations:'disabled'})
 await page.locator('[data-round="coverage-unanalysed"]').click();await badgeText(badge,'尚未分析','unanalyzed')
 expect(caseRequests(state)).toEqual(before);expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})

for(const width of [1440,390])for(const role of ['teacher','student'])test(`classification coverage follows ${role} formal snapshots at ${width}px`,async({page})=>{
 await page.setViewportSize({width,height:1000});const state=await fixture(page,role);await page.goto(`/courses/${courseId}?section=case-analysis&caseView=package&student=${studentId}&package=${newPackage}`)
 if(width===390)await page.getByRole('button',{name:'切換深色模式',exact:true}).click()
 const snapshot=page.locator('[data-package]'),tabs=snapshot.locator('[data-package-phase-tab]')
 await expect(snapshot).toHaveAttribute('data-package',newPackage);await expect(tabs).toHaveCount(4)
 const before=structuredClone(caseRequests(state))
 for(const [index,text] of ['1/4','2/2','1/1','1/1'].entries())await badgeText(tabs.nth(index).locator(`[data-classification-coverage="${'ABCD'[index]}"]`),text)
 await page.locator('[data-package-version]').selectOption(oldPackage);await expect(snapshot).toHaveAttribute('data-package',oldPackage)
 for(const [index,text] of ['2/3','0/2','0/0','0/1'].entries()){
  const phase=stages[index],tab=snapshot.locator(`[data-package-phase-tab="${phase.key}"]`)
  await badgeText(tab.locator(`[data-classification-coverage="${'ABCD'[index]}"]`),text);await tab.click()
  const panel=snapshot.locator(`[data-package-stage="${phase.key}"]`),heading=panel.locator('[data-answer-stage-heading]')
  await expect(heading).toContainText(phase.label);await badgeText(heading.locator(`[data-classification-coverage="${'ABCD'[index]}"]`),text);await expect(panel.locator('[data-annotated-text]')).toHaveText(answer);await fitsHeading(heading)
 }
 await snapshot.locator('[data-package-phase-tab="premorbid"]').click();await snapshot.locator('.package-phase-tabs').scrollIntoViewIfNeeded();await snapshot.screenshot({path:`test-results/classification-coverage-snapshots-${role}-${width}.png`,animations:'disabled'})
 await page.locator('[data-package-version]').selectOption(newPackage);await badgeText(snapshot.locator('[data-package-phase-tab="premorbid"] [data-classification-coverage="A"]'),'1/4')
 expect(caseRequests(state)).toEqual(before);expect(state.requests.filter(request=>request.method!=='GET')).toEqual([]);expect(state.unexpected).toEqual([])
})
