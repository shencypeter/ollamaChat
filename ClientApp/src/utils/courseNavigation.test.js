import {it,expect} from 'vitest'
import {courseSections,resolveCourseSection} from './courseNavigation'
it('only exposes the course case-analysis section when enabled for that course',()=>{
 for(const courseRole of ['teacher','ta','student']){
  expect(courseSections({courseRole}).some(s=>s.key==='case-analysis')).toBe(false)
  expect(courseSections({courseRole})[0].key).toBe('home')
  expect(courseSections({courseRole,caseAnalysisEnabled:true}).filter(s=>s.key==='case-analysis')).toMatchObject([{label:'個案分析 AI 助教'}])
  expect(courseSections({courseRole,caseAnalysisEnabled:true})[0]).toMatchObject({key:'case-analysis',primary:true})
 }
})

it('keeps explicit and protected destinations while defaulting only enabled course entries to the tutor',()=>{
 for(const courseRole of ['teacher','ta','student']){
  const course={courseRole,caseAnalysisEnabled:true}
  expect(resolveCourseSection(course)).toBe('case-analysis')
  for(const section of ['home','units','unknown','settings'])expect(resolveCourseSection(course,section)).toBe(section==='settings'&&courseRole!=='student'?'settings':'home')
  expect(resolveCourseSection(course,'questions')).toBe('questions')
  expect(resolveCourseSection({...course,caseAnalysisEnabled:false})).toBe('home')
  expect(resolveCourseSection({...course,caseAnalysisEnabled:false},'case-analysis')).toBe('home')
 }
})
