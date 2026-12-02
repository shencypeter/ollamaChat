import {mount,flushPromises} from '@vue/test-utils'
import {beforeEach,afterEach,expect,it,vi} from 'vitest'
import CaseActionItems from './CaseActionItems.vue'
import CaseActivityHistoryDialog from './CaseActivityHistoryDialog.vue'
import CaseActivityItem from './CaseActivityItem.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
const global={stubs:{RouterLink:{props:['to'],template:'<a :href="to"><slot/></a>'}}}
const item=(id='one')=>({id,submissionId:id,courseTitle:'合成個案課程',studentName:'合成同學',studentNumber:'T01',stage:'premorbid',version:2,eventType:'revise',status:'returned',returnReason:'補充時序',reviewerName:'合成教師',occurredAt:'2026-11-26T01:00:00Z',url:'/courses/c?caseView=write&submission='+id})
let wrappers=[]
beforeEach(()=>{api.mockReset();auth.user=null;experience.student=false;Object.defineProperty(HTMLDialogElement.prototype,'showModal',{configurable:true,value:vi.fn()});Object.defineProperty(HTMLDialogElement.prototype,'close',{configurable:true,value:vi.fn()})})
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks()})
it('renders returned student action, scopes term, pages by five, and removes it on refresh while preserving failure honesty',async()=>{
 api.mockResolvedValueOnce({items:[item()],total:6});const v=mount(CaseActionItems,{props:{term:'115-1'},global});wrappers.push(v);await flushPromises();expect(v.text()).toContain('補充時序');expect(v.text()).toContain('前往修正');expect(api.mock.calls[0][0]).toContain('view=student&page=1&pageSize=5&term=115-1');expect(v.emitted('state').at(-1)[0]).toMatchObject({total:6,busy:false,error:''})
 api.mockResolvedValueOnce({items:[item('two')],total:6});await v.findAll('nav button').at(-1).trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[0]).toContain('page=2');api.mockResolvedValueOnce({items:[],total:0});await v.get('[aria-label="重新整理個案分析待辦"]').trigger('click');await flushPromises();expect(v.find('li').exists()).toBe(false);expect(v.text()).toContain('目前沒有待處理');api.mockRejectedValueOnce(new Error('down'));await v.get('[aria-label="重新整理個案分析待辦"]').trigger('click');await flushPromises();expect(v.find('[role="alert"]').exists()).toBe(true);expect(v.text()).not.toContain('目前沒有待處理');expect(v.emitted('state').at(-1)[0].error).toBeTruthy()
})
it('displays teacher identity, resubmission and English action labels, and ignores old-role responses',async()=>{
 api.mockResolvedValueOnce({items:[{...item(),eventType:'resubmitted',status:'submitted',returnReason:null}],total:1});const v=mount(CaseActionItems,{props:{teaching:true,locale:'en'},global});wrappers.push(v);await flushPromises();expect(v.text()).toContain('Resubmission');expect(v.text()).toContain('T01');expect(v.text()).toContain('Review submission');expect(v.text()).toContain('Version 2')
 let finish;api.mockImplementationOnce(()=>new Promise(resolve=>{finish=resolve}));await v.get('[aria-label="Refresh case analysis tasks"]').trigger('click');api.mockResolvedValueOnce({items:[],total:0});await v.setProps({teaching:false});await flushPromises();finish({items:[item('private')],total:1});await flushPromises();expect(v.text()).not.toContain('補充時序');expect(v.find('li').exists()).toBe(false)
})
it('loads all authorized historical terms only when opened and preserves exact historical targets across pagination',async()=>{
 api.mockResolvedValueOnce({items:[{...item(),eventType:'returned'}],total:8});const v=mount(CaseActivityHistoryDialog,{props:{teaching:true,locale:'en'},global});wrappers.push(v);await flushPromises();expect(HTMLDialogElement.prototype.showModal).toHaveBeenCalled();expect(api.mock.calls[0][0]).toContain('/case-dashboard/activities?view=teaching&page=1&pageSize=5');expect(api.mock.calls[0][0]).not.toMatch(/term=|year=/);expect(v.text()).toContain('Returned for revision by instructor');expect(v.get('a').attributes('href')).toContain('submission=one');api.mockResolvedValueOnce({items:[{...item('two'),eventType:'submitted'}],total:8});await v.findAll('nav button').at(-1).trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[0]).toContain('page=2');await v.get('dialog').trigger('cancel');expect(v.emitted('close')).toHaveLength(1)
})
it('shows one whole-package task with its exact package link in both languages',async()=>{
 const url='/courses/c?section=case-analysis&caseView=package&student=s&package=p'
 api.mockResolvedValueOnce({items:[{...item(),stage:'all',isPackage:true,packageId:'p',url}],total:1})
 const v=mount(CaseActionItems,{props:{locale:'zh-TW'},global});wrappers.push(v);await flushPromises()
 expect(v.findAll('li')).toHaveLength(1);expect(v.text()).toContain('ABCD 完整作答');expect(v.get('a').attributes('href')).toBe(url)
 await v.setProps({locale:'en'});expect(v.text()).toContain('Complete ABCD response');expect(v.text()).not.toContain('A Premorbid')
})
it('marks historical single-stage events as read-only and preserves their stage label',()=>{
 const v=mount(CaseActivityItem,{props:{activity:{...item(),readOnly:true},locale:'en'}});wrappers.push(v)
 expect(v.text()).toContain('A Premorbid functioning');expect(v.text()).toContain('read-only')
})

it('emits global first task URL even when viewing another page',async()=>{
 const first='/courses/c?caseView=package&package=first'
 api.mockResolvedValueOnce({items:[item()],total:6,firstTaskUrl:first})
 const v=mount(CaseActionItems,{props:{teaching:true},global});wrappers.push(v);await flushPromises()
 expect(v.emitted('state').at(-1)[0]).toMatchObject({total:6,firstTaskUrl:first})
 api.mockResolvedValueOnce({items:[item('page-two')],total:6,firstTaskUrl:first})
 await v.findAll('nav button').at(-1).trigger('click');await flushPromises()
 expect(v.get('a').attributes('href')).toContain('page-two');expect(v.emitted('state').at(-1)[0].firstTaskUrl).toBe(first)
})
