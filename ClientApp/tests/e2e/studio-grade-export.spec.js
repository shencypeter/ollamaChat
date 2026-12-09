import {test,expect} from '@playwright/test'
import {readFileSync} from 'node:fs'
import {resolve,basename} from 'node:path'
import {fileURLToPath} from 'node:url'

// All requests are intercepted. The workbook is produced from deterministic synthetic writer data.
const portal=process.env.CASE_UI_ASSET_ROOT||fileURLToPath(new URL('../../../wwwroot/portal/',import.meta.url))
const workbook=process.env.GRADEBOOK_EXPORT_FIXTURE
const mime='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
const courseId='grade-export-fixture',filename='課程成績_合成課程.xlsx'
const ids={manual:'10000000-0000-4000-8000-000000000001',assignment:'10000000-0000-4000-8000-000000000002',quiz:'10000000-0000-4000-8000-000000000003'}
async function fixture(page,options={}){
 const state={requests:[],unexpected:[],exportMode:'success',errors:[]}
 const course={id:courseId,title:'成績匯出合成課程',code:'SYNTHETIC',termCode:'115-1',status:options.archived?'archived':'active',courseRole:options.ta?'ta':'teacher',canPractice:true,taRestrictions:options.ta?['grading']:[],studentCount:30,resourceCount:0,quizCount:1,reportCount:1}
 const students=Array.from({length:30},(_,i)=>({id:`student-${i}`,studentNumber:String(i+1).padStart(6,'0'),displayName:`合成同學 ${i+1}`}))
 const items=[{id:ids.manual,title:'平時觀察',category:'offline_assignment',maxScore:100,version:1},{id:ids.assignment,title:'合成檔案作業',category:'assignment',sourceReportId:'report',maxScore:50,version:1},{id:ids.quiz,title:'合成測驗',category:'quiz',sourceAssignmentId:'quiz',maxScore:100,version:1}]
 page.on('pageerror',error=>state.errors.push(error.message))
 await page.route('**/*',async route=>{
  const request=route.request(),path=new URL(request.url()).pathname
  if(path.startsWith('/portal/assets/'))return route.fulfill({body:readFileSync(resolve(portal,'assets',basename(path))),contentType:path.endsWith('.js')?'text/javascript':'text/css'})
  if(!path.startsWith('/api/'))return route.fulfill({body:readFileSync(resolve(portal,'index.html')),contentType:'text/html'})
  const p=path.slice(4),method=request.method();state.requests.push({path:p,method,body:method==='POST'?request.postDataJSON():null,csrf:request.headers()['x-csrf-token']})
  if(p===`/courses/${courseId}/gradebook/export`&&method==='POST'){
   if(state.exportMode==='limit')return route.fulfill({status:413,json:{error:'報表超過匯出上限，請縮小篩選範圍。'}})
   if(state.exportMode==='invalid')return route.fulfill({json:{unexpected:'not an Excel workbook'}})
   if(state.exportMode==='forbidden')return route.fulfill({status:403,json:{error:'無法讀取課程成績。'}})
   if(options.exportReady)await options.exportReady
   return route.fulfill({body:readFileSync(workbook),headers:{'Content-Type':mime,'Content-Disposition':`attachment; filename*=UTF-8''${encodeURIComponent(filename)}`,'Cache-Control':'no-store'}})
  }
  if(method!=='GET'){state.unexpected.push(`${method} ${p}`);return route.fulfill({status:405,json:{error:'合成流程不允許其他寫入'}})}
  let body
  if(p==='/auth/session')body={user:{id:'synthetic-staff',displayName:'合成教師',role:'Member',canTeach:true}}
  else if(p==='/auth/csrf')body={token:'synthetic-csrf'}
  else if(p==='/notifications')body={total:0,courses:[]}
  else if(p==='/courses')body=[course]
  else if(p===`/courses/${courseId}`)body=course
  else if(p===`/courses/${courseId}/curriculum`)body={units:[{id:'u1',name:'作業單元'},{id:'u2',name:'測驗單元'}],activities:[{id:'report',kind:'report',unitId:'u1'},{id:'quiz',kind:'quiz',unitId:'u2'}]}
  else if(p===`/courses/${courseId}/gradebook`)body={staff:true,canPublishFinal:!options.ta,items,students,scores:[{itemId:ids.manual,studentId:students[0].id,score:20,publishedScore:null,version:1},{itemId:ids.assignment,studentId:students[0].id,score:0,publishedScore:0,version:1}],averages:[{studentId:students[0].id,average:10}],itemAverages:[],finals:[{studentId:students[0].id,adjustment:2,publishedTotal:0}],classAdjustment:1,classAverage:10,gradedStudentCount:1}
  else{state.unexpected.push(`${method} ${p}`);return route.fulfill({status:404,json:{error:'未定義的合成端點'}})}
  return route.fulfill({json:body})
 })
 return state
}
const exportRequests=state=>state.requests.filter(request=>request.path.endsWith('/gradebook/export'))
const url=`/courses/${courseId}?section=grades`
for(const width of [1440,390])test(`gradebook Excel downloads preserve filters, saved data and full pages at ${width}px`,async({page},testInfo)=>{
 test.skip(!workbook,'Set GRADEBOOK_EXPORT_FIXTURE to the deterministic synthetic GradebookExcelWriter workbook.')
 let release;const ready=new Promise(resolve=>release=resolve),state=await fixture(page,{exportReady:ready})
 await page.setViewportSize({width,height:1000});await page.goto(url)
 const button=page.locator('[data-grade-export]');await expect(button).toHaveText('匯出篩選成績 Excel')
 await page.locator('.grade-management>summary').click();await page.getByLabel('合成同學 1 得分',{exact:true}).fill('33')
 await page.locator('[data-view="details"]').click();await page.getByRole('button',{name:'下一頁成績',exact:true}).click()
 await expect(page.locator('.grade-pagination')).toContainText('第 2／4 頁')
 const downloaded=page.waitForEvent('download');await button.click();await expect(button).toBeDisabled();await expect(page.locator('[data-grade-export-status]')).toContainText('正在產生 Excel')
 await expect.poll(()=>exportRequests(state).length).toBe(1)
 expect(exportRequests(state)[0]).toMatchObject({method:'POST',body:{itemIds:[ids.manual,ids.assignment,ids.quiz]},csrf:'synthetic-csrf'})
 release();const file=await downloaded;expect(file.suggestedFilename()).toBe(filename);await file.saveAs(testInfo.outputPath('course-grades.xlsx'))
 expect(readFileSync(await file.path())).toEqual(readFileSync(workbook));await expect(button).toBeEnabled()
 await expect(page.getByLabel('合成同學 1 得分',{exact:true})).toHaveValue('33')
 await page.locator('.grade-management>summary').click();await page.locator('[data-view="overview"]').click()
 await page.getByLabel('成績單元',{exact:true}).selectOption('u1')
 const filtered=page.waitForEvent('download');await button.click();await filtered;expect(exportRequests(state).at(-1).body).toEqual({itemIds:[ids.assignment]})
 await page.locator('.gradebook-panel').screenshot({path:testInfo.outputPath('gradebook-excel.png'),animations:'disabled'})
 await page.getByLabel('成績類型',{exact:true}).selectOption('quiz')
 const empty=page.waitForEvent('download');await button.click();await empty;expect(exportRequests(state).at(-1).body).toEqual({itemIds:[]})
 expect(state.requests.filter(request=>request.method!=='GET').every(request=>request.path.endsWith('/gradebook/export'))).toBe(true)
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true);expect(state.unexpected).toEqual([]);expect(state.errors).toEqual([])
})
test('restricted TA can download filtered grades from an archived course without write controls',async({page},testInfo)=>{
 test.skip(!workbook,'Set GRADEBOOK_EXPORT_FIXTURE to the deterministic synthetic GradebookExcelWriter workbook.')
 const state=await fixture(page,{ta:true,archived:true});await page.goto(url)
 const button=page.locator('[data-grade-export]');await expect(button).toBeEnabled();await expect(page.locator('.grade-management input[type="number"]')).toHaveCount(0)
 await page.getByLabel('成績活動',{exact:true}).selectOption(ids.quiz)
 const downloaded=page.waitForEvent('download');await button.click();const file=await downloaded;await file.saveAs(testInfo.outputPath('ta-archived-grades.xlsx'))
 expect(readFileSync(await file.path())).toEqual(readFileSync(workbook));expect(exportRequests(state)[0].body).toEqual({itemIds:[ids.quiz]})
 expect(state.unexpected).toEqual([]);expect(state.errors).toEqual([])
})
test('gradebook Excel failures can be retried and lost authorization removes loaded grades',async({page})=>{
 test.skip(!workbook,'Set GRADEBOOK_EXPORT_FIXTURE to the deterministic synthetic GradebookExcelWriter workbook.')
 const state=await fixture(page);state.exportMode='limit';await page.goto(url)
 const button=page.locator('[data-grade-export]'),error=page.locator('[data-grade-export-error]');await button.click()
 await expect(error).toContainText('上限');await expect(button).toBeEnabled();state.exportMode='invalid';await button.click()
 await expect(error).toContainText('有效的 Excel');await expect(button).toBeEnabled();state.exportMode='success'
 const downloaded=page.waitForEvent('download');await button.click();await downloaded;await expect(error).toHaveCount(0)
 state.exportMode='forbidden';await button.click();await expect(error).toContainText('無法讀取課程成績')
 await expect(page.getByTestId('grade-overview')).toHaveCount(0);await expect(page.locator('.gradebook-panel')).not.toContainText('合成同學')
 expect(exportRequests(state)).toHaveLength(4);expect(state.unexpected).toEqual([]);expect(state.errors).toEqual([])
})
