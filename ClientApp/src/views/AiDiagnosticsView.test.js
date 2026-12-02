import {mount,flushPromises} from '@vue/test-utils'
import {nextTick} from 'vue'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import AiDiagnosticsView from './AiDiagnosticsView.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'

vi.mock('../api',()=>({api:vi.fn()}))
vi.mock('../composables/auth',async()=>({auth:(await import('vue')).reactive({user:null})}))
vi.mock('../composables/experience',async()=>({experience:(await import('vue')).reactive({student:false})}))
vi.mock('../components/CaseAnalysisChat.vue',()=>({default:{name:'CaseAnalysisChat',props:['course','engineering'],template:'<section data-engineering-chat>{{course.title}}</section>'}}))
const rows=[
 {id:'own',title:'本人授課',code:'OWN',termCode:'115-1',courseRole:'teacher',caseAnalysisEnabled:true,status:'active'},
 {id:'ta',title:'本人助教課程',code:'TA',termCode:'115-1',courseRole:'ta',caseAnalysisEnabled:true,status:'active'},
 {id:'student',title:'本人修課',courseRole:'student',caseAnalysisEnabled:true},
 {id:'disabled',title:'未啟用課程',courseRole:'teacher',caseAnalysisEnabled:false},
 {id:'unknown',title:'無成員角色',caseAnalysisEnabled:true}
]
const global={stubs:{RouterLink:{props:['to'],template:'<a :href="to"><slot/></a>'}}}
const views=[]
const open=()=>{const view=mount(AiDiagnosticsView,{global});views.push(view);return view}
const chat=view=>view.findComponent({name:'CaseAnalysisChat'})
beforeEach(()=>{
 auth.user={id:'admin',role:'Administrator',canTeach:true};experience.student=false
 api.mockReset().mockImplementation(async path=>path==='/courses'?rows:rows.find(row=>path==='/courses/'+row.id))
})
afterEach(()=>views.splice(0).forEach(view=>view.unmount()))

it('requires an explicit own enabled staff course before mounting engineering tools',async()=>{
 const view=open();await flushPromises()
 expect(chat(view).exists()).toBe(false)
 expect(view.get('select').findAll('option').map(option=>option.attributes('value'))).toEqual(['','own','ta'])
 expect(api.mock.calls.map(([path])=>path)).toEqual(['/courses'])
 await view.get('select').setValue('ta');await flushPromises()
 expect(chat(view).props()).toMatchObject({engineering:true,course:rows[1]})
 expect(view.get('a[href="/admin"]').text()).toContain('管理後台')
})

it.each([null,{id:'teacher',role:'Member',canTeach:true},{id:'student',role:'Member',canTeach:false}])('denies tools without Administrator even when mounted directly (%j)',async user=>{
 auth.user=user;const view=open();await flushPromises()
 expect(api).not.toHaveBeenCalled();expect(chat(view).exists()).toBe(false);expect(view.find('select').exists()).toBe(false)
})

it('does not bypass course membership when administrator has no own enabled staff courses',async()=>{
 api.mockResolvedValue(rows.slice(2));const view=open();await flushPromises()
 expect(chat(view).exists()).toBe(false);expect(view.text()).toContain('目前沒有已啟用個案分析的授課或助教課程')
})

it.each([{...rows[0],courseRole:'student'},{...rows[0],caseAnalysisEnabled:false},{...rows[0],id:'other'}])('rechecks selected course detail before exposing tools (%j)',async detail=>{
 api.mockImplementation(async path=>path==='/courses'?rows:detail)
 const view=open();await flushPromises();await view.get('select').setValue('own');await flushPromises()
 expect(chat(view).exists()).toBe(false);expect(view.get('[role="alert"]').text()).toContain('課程')
})

it('aborts a previous selection and ignores its late response',async()=>{
 let resolveOwn,ownSignal
 api.mockImplementation((path,options)=>path==='/courses'?Promise.resolve(rows):path==='/courses/own'?(ownSignal=options.signal,new Promise(resolve=>{resolveOwn=resolve})):Promise.resolve(rows[1]))
 const view=open();await flushPromises();await view.get('select').setValue('own');await view.get('select').setValue('ta');await flushPromises()
 expect(ownSignal.aborted).toBe(true);expect(chat(view).props('course').id).toBe('ta')
 resolveOwn(rows[0]);await flushPromises();expect(chat(view).props('course').id).toBe('ta')
})

it('unmounts existing tools immediately on selection and role changes',async()=>{
 const view=open();await flushPromises();await view.get('select').setValue('own');await flushPromises();expect(chat(view).exists()).toBe(true)
 let resolveTa;api.mockImplementation(()=>new Promise(resolve=>{resolveTa=resolve}))
 await view.get('select').setValue('ta');expect(chat(view).exists()).toBe(false)
 auth.user.role='Member';await nextTick();expect(view.find('select').exists()).toBe(false)
 resolveTa(rows[1]);await flushPromises();expect(chat(view).exists()).toBe(false)
})

it('aborts pending list loads and ignores data belonging to a previous identity',async()=>{
 let oldResolve,oldSignal
 api.mockImplementation((path,options)=>{oldSignal=options.signal;return new Promise(resolve=>{oldResolve=resolve})})
 const view=open();await nextTick()
 api.mockResolvedValue([]);auth.user={id:'other-admin',role:'Administrator'};await flushPromises()
 expect(oldSignal.aborted).toBe(true);oldResolve(rows);await flushPromises()
 expect(view.findAll('option').map(option=>option.attributes('value'))).toEqual([''])
})

it('clears sensitive tools on pagehide and rechecks course access on pageshow',async()=>{
 const view=open();await flushPromises();await view.get('select').setValue('own');await flushPromises()
 window.dispatchEvent(new Event('pagehide'));await nextTick();expect(chat(view).exists()).toBe(false)
 api.mockResolvedValue([]);window.dispatchEvent(new Event('pageshow'));await flushPromises()
 expect(chat(view).exists()).toBe(false);expect(view.get('select').element.value).toBe('')
})
