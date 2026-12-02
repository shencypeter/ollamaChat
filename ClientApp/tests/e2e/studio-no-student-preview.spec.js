import {test,expect} from '@playwright/test'
import {readFileSync} from 'node:fs'
import {resolve,basename} from 'node:path'

for(const staff of [true,false])test(`${staff?'teacher':'student'} navigation after retiring student preview`,async({page})=>{
 const requests=[]
 const course={id:'preview-retired',code:'CASE',title:'合成課程',termCode:'115-1',status:'active',courseRole:staff?'teacher':'student',canPractice:staff,isOwner:staff,caseAnalysisEnabled:false,taRestrictions:[]}
 await page.addInitScript(()=>sessionStorage.setItem('preview-course:synthetic','preview-retired'))
 await page.route('**/*',async route=>{
  const req=route.request(),p=new URL(req.url()).pathname
  if(p.startsWith('/portal/assets/'))return route.fulfill({body:readFileSync(resolve('../wwwroot/portal/assets',basename(p))),contentType:p.endsWith('.js')?'text/javascript':'text/css'})
  if(!p.startsWith('/api/'))return route.fulfill({body:readFileSync('../wwwroot/portal/index.html'),contentType:'text/html'})
  requests.push(req.headers())
  let body={}
  if(p==='/api/auth/session')body={user:{id:'synthetic',displayName:'合成帳號',role:'Member',canTeach:staff,canCreateCourses:staff,hasStudentCourses:!staff}}
  else if(p==='/api/notifications')body={total:0,courses:[]}
  else if(p==='/api/academic-calendar')body={currentTerm:'115-1',terms:['115-1']}
  else if(p==='/api/courses')body=[course]
  else if(p==='/api/courses/'+course.id)body=course
  else if(p.endsWith('/curriculum'))body={units:[],activities:[],canManage:staff}
  else if(p.endsWith('/units'))body=[]
  else if(p.endsWith('/questions'))body={items:[]}
  else if(p==='/api/learning-history/courses')body=[]
  else if(p==='/api/learning-history')body={items:[],total:0}
  return route.fulfill({json:body})
 })
 await page.goto('/student/courses')
 await expect(page.getByRole('heading',{name:staff?'我的授課':'我的修課',exact:true})).toBeVisible()
 if(staff){
  await expect(page).toHaveURL(/\/courses$/)
  await expect(page.getByRole('link',{name:/學生視角/})).toHaveCount(0)
 }else await expect(page.getByRole('navigation',{name:'平台導覽',exact:true}).getByRole('link',{name:'我的修課',exact:true})).toBeVisible()
 await page.goto('/courses/'+course.id+'?view=preview&section=home')
 await expect(page).toHaveURL(/view=teaching/)
 await expect(page.locator('.experience-toggle,.experience-banner')).toHaveCount(0)
 await expect(page.getByRole('link',{name:/學生視角/})).toHaveCount(0)
 await expect(page.getByRole('link',{name:staff?'課程成員':'我的小組',exact:true})).toBeVisible()
 expect(await page.evaluate(()=>sessionStorage.getItem('preview-course:synthetic'))).toBeNull()
 expect(requests.every(h=>!h['x-portal-view'])).toBe(true)
 await page.setViewportSize({width:390,height:844})
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth)).toBe(true)
})
