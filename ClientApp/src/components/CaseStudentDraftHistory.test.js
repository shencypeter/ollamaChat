import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import CaseStudentDraftHistory from './CaseStudentDraftHistory.vue'
import {api} from '../api'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
let wrapper
const page=(numbers=[6,5,4,3,2],nextCursor=2)=>({sessions:[{id:'session',status:'active',messages:numbers.slice().reverse().flatMap(n=>[{id:`u${n}`,role:'user',content:`合成作答${n}`,status:'completed',historyNumber:n},{id:`a${n}`,role:'assistant',replyTo:`u${n}`,content:`合成回饋${n}`}])}],pagination:{totalCount:6,trashCount:0,nextCursor,pageSize:5,modelKey:'',trashed:false,models:[]}})
const view=(extra={})=>wrapper=mount(CaseStudentDraftHistory,{props:{course:{id:'c',courseRole:'teacher'},studentId:'s',stage:'premorbid',enabled:true,...extra}})
beforeEach(()=>{experience.student=false;api.mockReset().mockResolvedValue(page())})
afterEach(()=>{wrapper?.unmount();vi.restoreAllMocks()})
it('reads only the selected course student stage and appends five pairs only on click',async()=>{
 const v=view();await flushPromises();expect(api.mock.calls[0][0]).toBe('/courses/c/case-analysis/records/s/premorbid?paged=true');expect(v.findAll('[data-round]')).toHaveLength(5);expect(v.text()).toContain('合成回饋6');expect(v.find('textarea,form,[data-remove-round],[data-action="revise-answer"]').exists()).toBe(false)
 api.mockResolvedValueOnce(page([1],null));await v.get('[data-action="load-more-student-drafts"]').trigger('click');await flushPromises();expect(api.mock.calls[1][0]).toContain('before=2');expect(v.findAll('[data-round]')).toHaveLength(6);expect(v.get('[data-round="u6"]').attributes('aria-current')).toBe('true');expect(v.text()).toContain('合成回饋6')
})
it('clears learner content and ignores an obsolete result when the student or role changes',async()=>{
 let old;api.mockImplementationOnce(()=>new Promise(resolve=>old=resolve));const v=view();await v.setProps({studentId:'peer'});await flushPromises();old(page([99],null));await flushPromises();expect(v.text()).not.toContain('合成作答99');expect(api.mock.calls[1][0]).toContain('/records/peer/');await v.setProps({course:{id:'c',courseRole:'student'}});expect(v.find('[data-student-draft-workspace]').exists()).toBe(false)
})
it('does not request student history for a TA or student preview',async()=>{
 const v=view({course:{id:'c',courseRole:'ta'}});await flushPromises();expect(api).not.toHaveBeenCalled();await v.setProps({course:{id:'c',courseRole:'teacher'}});await flushPromises();expect(api).toHaveBeenCalledTimes(1);experience.student=true;await flushPromises();expect(v.find('[data-student-draft-workspace]').exists()).toBe(false)
})
it('drops cached learner content on pagehide and reauthorizes a restored page',async()=>{
 const v=view();await flushPromises();expect(v.text()).toContain('合成作答6');window.dispatchEvent(new Event('pagehide'));await flushPromises();expect(v.text()).not.toContain('合成作答6');api.mockRejectedValueOnce(Object.assign(new Error('查閱權限已撤銷'),{status:403}));const event=new Event('pageshow');Object.defineProperty(event,'persisted',{value:true});window.dispatchEvent(event);await flushPromises();expect(api).toHaveBeenCalledTimes(2);expect(v.text()).toContain('查閱權限已撤銷');expect(v.text()).not.toContain('合成作答6')
})

it('offers collapsed all-phase terminology from the saved draft rules without a phase-check panel',async()=>{
 const data=page([1],null);data.sessions[0].messages[1].ruleSnapshot=[{code:'A1f',phase:'A',label:'利手',description:'歷史定義：慣用手'}];api.mockResolvedValueOnce(data)
 const v=view({classifications:[{code:'A1f',phase:'A',label:'新版利手',description:'不應覆蓋歷史'}]});await flushPromises()
 expect(v.find('[data-phase-alignment]').exists()).toBe(false)
 const definitions=v.get('[data-classification-definitions]');expect(definitions.element.open).toBe(false);expect(definitions.findAll('[data-writing-category-reference]')).toHaveLength(4)
 definitions.element.open=true;await definitions.trigger('toggle');await definitions.get('[data-reference-code="A1f"]').trigger('mouseenter');await flushPromises()
 expect(document.querySelector('[data-writing-definition-tip]').textContent).toContain('歷史定義：慣用手')
 definitions.element.open=false;await definitions.trigger('toggle');expect(document.querySelector('[data-writing-definition-tip]')).toBeNull()
 expect(v.text()).toContain('合成回饋1');expect(api.mock.calls.every(([,options])=>!options?.method||options.method==='GET')).toBe(true)
})
