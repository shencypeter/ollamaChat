import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import CaseClassificationRules from './CaseClassificationRules.vue'
import {api} from '../api'
import {experience} from '../composables/experience'
import {categoryDefinition} from '../utils/categoryDefinitions'
vi.mock('../api',()=>({api:vi.fn()}))
let wrapper
const initial=()=>({version:3,definitions:[{code:'A1',label:'人口學資料',phase:'A',description:'',keywords:[],enabled:true},{code:'A1f',label:'利手',phase:'A',description:'',keywords:[],enabled:true},{code:'A1a',label:'教授自訂標題',phase:'A',description:'',keywords:[],enabled:true},{code:'C7',label:'課內新類別',phase:'C',description:'',keywords:[],enabled:true}]})
beforeEach(()=>{experience.student=false;api.mockReset().mockImplementation(async(path,options)=>options?.method==='PUT'?{version:4,definitions:options.body.definitions}:initial())})
afterEach(()=>{wrapper?.unmount();vi.restoreAllMocks()})
async function editor(){wrapper=mount(CaseClassificationRules,{attachTo:document.body,props:{course:{id:'course',courseRole:'teacher'},config:{canMaintainRules:true}}});await wrapper.get('[data-action="edit-rules"]').trigger('click');await flushPromises();return wrapper}
it('prefills the displayed default description and saves professor changes as actual course rule text',async()=>{
 const v=await editor();await v.get('[data-edit-rule="A1f"]').trigger('click');await flushPromises();const description=v.get('.rule-definition textarea')
 expect(description.element.value).toContain('慣用手（handedness）')
 await description.setValue('教授修改：依原始資料確認慣用手。');await v.get('[data-action="save-rules"]').trigger('click');await flushPromises()
 const saved=api.mock.calls.find(([,options])=>options?.method==='PUT');expect(saved[0]).toBe('/courses/course/case-analysis/rules');expect(saved[1].body.expectedVersion).toBe(3)
 const rule=saved[1].body.definitions.find(rule=>rule.code==='A1f');expect(rule.description).toBe('教授修改：依原始資料確認慣用手。');expect(categoryDefinition(rule)).toBe(rule.description);expect(v.emitted('saved').at(-1)[0].definitions.find(rule=>rule.code==='A1f').description).toBe(rule.description)
})
it('preserves existing professor wording and does not invent defaults for renamed or custom categories',async()=>{
 const data=initial();data.definitions[1].description='已保存的教授說明';api.mockResolvedValueOnce(data);const v=await editor()
 await v.get('[data-edit-rule="A1f"]').trigger('click');await flushPromises();expect(v.get('.rule-definition textarea').element.value).toBe('已保存的教授說明')
 await v.get('[data-action="back-rules"]').trigger('click');await v.get('[data-edit-rule="A1a"]').trigger('click');await flushPromises();expect(v.get('.rule-definition textarea').element.value).toBe('')
 await v.get('[data-action="back-rules"]').trigger('click');await v.get('[data-edit-rule="C7"]').trigger('click');await flushPromises();expect(v.get('.rule-definition textarea').element.value).toBe('')
 expect(api.mock.calls.some(([,options])=>options?.method==='PUT')).toBe(false)
})
it('uses one header close icon, keeps modal focus and restores the opener',async()=>{
 const v=await editor()
 const close=v.get('header [data-action="cancel-rules"]'),last=v.get('[data-action="reload-rules"]')
 expect(v.find('footer [data-action="cancel-rules"]').exists()).toBe(false)
 expect(v.findAll('[data-action="cancel-rules"]')).toHaveLength(1)
 expect(close.attributes('aria-label')).toBe('關閉');expect(close.attributes('title')).toBe('關閉');expect(close.text()).toBe('');expect(close.get('svg').attributes('aria-hidden')).toBe('true')
 expect(document.activeElement).toBe(close.element)
 for(const control of v.findAll('dialog button'))vi.spyOn(control.element,'getClientRects').mockReturnValue([{}])
 await close.trigger('keydown',{key:'Tab',shiftKey:true});expect(document.activeElement).toBe(last.element)
 await last.trigger('keydown',{key:'Tab'});expect(document.activeElement).toBe(close.element)
 await close.trigger('click');expect(v.get('dialog').element.open).toBe(false);expect(document.activeElement).toBe(v.get('[data-action="edit-rules"]').element)
})
