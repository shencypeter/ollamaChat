import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import CaseTeachingRules from './CaseTeachingRules.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
const base='/courses/c/case-analysis/rules',rules=()=>({version:4,definitions:[{code:'A1',enabled:true}],teachingGuidance:{premorbid:{feedbackGuidance:'原回饋補充',classificationGuidance:'原分類補充'}}})
let wrappers=[]
function view(extra={}){const v=mount(CaseTeachingRules,{attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'},config:{canMaintainRules:true},stage:'premorbid',...extra}});wrappers.push(v);return v}
async function open(v){await v.get('[data-action="edit-teaching-rules"]').trigger('click');await flushPromises()}
beforeEach(()=>{auth.user={id:'teacher'};experience.student=false;api.mockReset().mockResolvedValue(rules())})
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks()})
it('loads two independent current-phase guidance fields and saves through the shared version',async()=>{
 const v=view();await flushPromises();expect(api).not.toHaveBeenCalled();await open(v);expect(v.findAll('textarea')).toHaveLength(2);expect(v.get('[data-feedback-guidance]').element.value).toBe('原回饋補充');await v.get('[data-feedback-guidance]').setValue('新回饋補充');await v.get('[data-classification-guidance]').setValue('');const saved={...rules(),version:5};api.mockResolvedValueOnce(saved);await v.get('[data-action="save-teaching-rules"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)).toEqual([base+'/teaching/premorbid',expect.objectContaining({method:'PUT',body:{expectedVersion:4,feedbackGuidance:'新回饋補充',classificationGuidance:''}})]);expect(v.emitted('saved')[0][0]).toEqual(saved)
})
it('retains edits on version conflict until explicitly reloaded and closes when phase changes',async()=>{
 const v=view();await open(v);await v.get('[data-feedback-guidance]').setValue('保留修改');api.mockRejectedValueOnce(Object.assign(new Error('版本衝突'),{status:409}));await v.get('[data-action="save-teaching-rules"]').trigger('click');await flushPromises();expect(v.get('[role="alert"]').text()).toContain('版本衝突');expect(v.get('[data-feedback-guidance]').element.value).toBe('保留修改');await v.get('[data-action="reload-teaching-rules"]').trigger('click');await flushPromises();expect(v.get('[data-feedback-guidance]').element.value).toBe('原回饋補充');await v.setProps({stage:'illnessCourse'});expect(v.get('dialog').element.open).toBe(false);await open(v);expect(v.get('[data-feedback-guidance]').element.value).toBe('')
})
it('clears authority and ignores late saves after account or course changes',async()=>{
 const v=view();await open(v);let finish;api.mockImplementationOnce(()=>new Promise(resolve=>{finish=resolve}));await v.get('[data-action="save-teaching-rules"]').trigger('click');auth.user={id:'different'};await flushPromises();expect(v.get('dialog').element.open).toBe(false);finish({...rules(),version:5});await flushPromises();expect(v.emitted('saved')).toBeUndefined()
})
it.each(['ta','student'])('does not offer guidance editing to %s',async role=>{const v=view({course:{id:'c',courseRole:role}});await flushPromises();expect(v.find('[data-action="edit-teaching-rules"]').exists()).toBe(false);expect(api).not.toHaveBeenCalled()})
it('bounds teacher guidance while allowing multiline text and preserves both inputs after a failed save',async()=>{
 const v=view();await open(v);await v.get('[data-feedback-guidance]').setValue('x'.repeat(2001));expect(v.get('[data-action="save-teaching-rules"]').element.disabled).toBe(true);await v.get('[data-feedback-guidance]').setValue('第一行\n\t第二行');expect(v.get('[data-action="save-teaching-rules"]').element.disabled).toBe(false);await v.get('[data-classification-guidance]').setValue('分類\u0085控制字元');expect(v.get('[data-action="save-teaching-rules"]').element.disabled).toBe(true);await v.get('[data-classification-guidance]').setValue('分類補充');api.mockRejectedValueOnce(new Error('連線中斷'));await v.get('[data-action="save-teaching-rules"]').trigger('click');await flushPromises();expect(v.get('[data-feedback-guidance]').element.value).toBe('第一行\n\t第二行');expect(v.get('[data-classification-guidance]').element.value).toBe('分類補充')
})
it('places a close icon in the header, keeps focus inside the modal and restores the opener',async()=>{
 const v=view();await open(v)
 expect(v.find('footer [data-action="close-teaching-rules"]').exists()).toBe(false)
 const close=v.get('header [data-action="close-teaching-rules"]'),last=v.get('[data-action="save-teaching-rules"]')
 expect(close.attributes('aria-label')).toBe('關閉');expect(close.attributes('title')).toBe('關閉');expect(close.text()).toBe('');expect(close.get('svg').attributes('aria-hidden')).toBe('true')
 expect(document.activeElement).toBe(close.element)
 await close.trigger('keydown',{key:'Tab',shiftKey:true});expect(document.activeElement).toBe(last.element)
 await last.trigger('keydown',{key:'Tab'});expect(document.activeElement).toBe(close.element)
 await close.trigger('click');expect(v.get('dialog').element.open).toBe(false);expect(document.activeElement).toBe(v.get('[data-action="edit-teaching-rules"]').element)
})
