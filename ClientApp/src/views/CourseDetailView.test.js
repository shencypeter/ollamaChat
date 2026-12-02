import {mount,flushPromises} from '@vue/test-utils'
import {beforeEach,it,expect,vi} from 'vitest'
import {reactive} from 'vue'
import CourseDetailView from './CourseDetailView.vue'
import {api} from '../api'
vi.mock('../api',()=>({api:vi.fn()}))
const routeState=vi.hoisted(()=>({current:null}))
vi.mock('vue-router',()=>({useRoute:()=>routeState.current,useRouter:()=>({replace:vi.fn()}),onBeforeRouteLeave:vi.fn(),onBeforeRouteUpdate:vi.fn()}))
beforeEach(()=>{api.mockReset();routeState.current=reactive({params:{courseId:'c'},path:'/courses/c',fullPath:'/courses/c?section=settings',query:{section:'settings'}})})
const course={id:'c',courseRole:'teacher',isOwner:true,status:'active',caseAnalysisEnabled:false}
it('remounts exact package navigation when only the package UUID changes',async()=>{
 routeState.current.query={section:'case-analysis',caseView:'package',student:'student',package:'first'};api.mockResolvedValue({...course,caseAnalysisEnabled:true});const v=mount(CourseDetailView,{global:{stubs:{RouterLink:true,CaseAnalysisChat:true}}});await flushPromises();const first=v.getComponent({name:'CaseAnalysisChat'}).vm
 routeState.current.query.package='second';await flushPromises();expect(v.getComponent({name:'CaseAnalysisChat'}).vm).not.toBe(first);v.unmount()
})
it('lets only the owner enable case analysis and reloads the persisted course setting',async()=>{
 api.mockResolvedValue({...course})
 const v=mount(CourseDetailView,{global:{stubs:{RouterLink:true}}});await flushPromises()
 api.mockImplementation(async(p,o)=>o?null:{...course,caseAnalysisEnabled:true})
 await v.get('input[aria-label="啟用個案分析 AI 助教"]').setValue(true);await flushPromises()
 expect(api).toHaveBeenCalledWith('/courses/c/case-analysis/settings',{method:'PUT',body:{enabled:true}})
 expect(v.get('input[aria-label="啟用個案分析 AI 助教"]').element.checked).toBe(true);v.unmount()
})
it('does not expose the owner setting to teaching assistants',async()=>{
 api.mockResolvedValue({...course,courseRole:'ta',isOwner:false})
 const v=mount(CourseDetailView,{global:{stubs:{RouterLink:true}}});await flushPromises()
 expect(v.find('input[aria-label="啟用個案分析 AI 助教"]').exists()).toBe(false);v.unmount()
})

it.each(['teacher','ta','student'])('opens enabled case-analysis courses in the AI tutor by default for %s',async courseRole=>{
 routeState.current.query={};api.mockResolvedValue({...course,courseRole,caseAnalysisEnabled:true})
 const v=mount(CourseDetailView,{global:{stubs:{RouterLink:true,CaseAnalysisChat:true,CourseUnits:true,CourseProgressSummary:true}}});await flushPromises()
 expect(v.findComponent({name:'CaseAnalysisChat'}).exists()).toBe(true);expect(v.findComponent({name:'CourseUnits'}).exists()).toBe(false);v.unmount()
})
it.each(['home','units'])('keeps an explicit %s course-content link on the unit list',async section=>{
 routeState.current.query={section};api.mockResolvedValue({...course,caseAnalysisEnabled:true})
 const v=mount(CourseDetailView,{global:{stubs:{RouterLink:true,CaseAnalysisChat:true,CourseUnits:true,CourseProgressSummary:true}}});await flushPromises()
 expect(v.findComponent({name:'CaseAnalysisChat'}).exists()).toBe(false);expect(v.findComponent({name:'CourseUnits'}).exists()).toBe(true);v.unmount()
})
it('keeps courses without the AI tutor on their normal course contents',async()=>{
 routeState.current.query={};api.mockResolvedValue({...course})
 const v=mount(CourseDetailView,{global:{stubs:{RouterLink:true,CaseAnalysisChat:true,CourseUnits:true,CourseProgressSummary:true}}});await flushPromises()
 expect(v.findComponent({name:'CaseAnalysisChat'}).exists()).toBe(false);expect(v.findComponent({name:'CourseUnits'}).exists()).toBe(true);v.unmount()
})
