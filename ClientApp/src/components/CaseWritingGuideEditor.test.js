import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import Editor from './CaseWritingGuideEditor.vue'
import Guidance from './CaseStageGuidance.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
const wrappers=[],rules=()=>({version:4,teachingGuidance:{}})
function view(extra={}){const v=mount(Editor,{attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'},config:{canMaintainRules:true},stage:'functionalAssessment',...extra}});wrappers.push(v);return v}
async function open(v){await v.vm.open(document.createElement('button'));await flushPromises()}
beforeEach(()=>{auth.user={id:'teacher'};experience.student=false;api.mockReset().mockResolvedValue(rules());vi.spyOn(window,'confirm').mockReturnValue(true)})
afterEach(()=>{wrappers.splice(0).forEach(v=>v.unmount());vi.restoreAllMocks()})
it('prefills original text, preserves edits after conflict and reloads only after discard confirmation',async()=>{
 const v=view();await open(v);expect(v.get('[data-guide-topics]').element.value).toContain('注意力');expect(v.get('[data-guide-core-question]').element.value).toBe('個案現在的功能如何？');await v.get('[data-guide-description]').setValue('未保存的教授說明')
 api.mockRejectedValueOnce(new Error('已有新版本'));await v.get('[data-action="save-writing-guide"]').trigger('click');await flushPromises();expect(v.get('[role="alert"]').text()).toContain('新版本');expect(v.get('[data-guide-description]').element.value).toBe('未保存的教授說明')
 window.confirm.mockReturnValueOnce(false);await v.get('[data-action="close-writing-guide"]').trigger('click');expect(v.get('dialog').element.open).toBe(true);await v.get('[data-action="reload-writing-guide"]').trigger('click');await flushPromises();expect(v.get('[data-guide-description]').element.value).not.toBe('未保存的教授說明')
})
it('loads saved course wording, bounds topics and discards late responses after account changes',async()=>{
 api.mockResolvedValueOnce({version:7,teachingGuidance:{functionalAssessment:{writingGuide:{coreQuestion:'教授問題',description:'教授說明',topics:['教授面向'],writingFocus:'教授重點'}}}})
 const v=view();await open(v);expect(v.get('[data-guide-core-question]').element.value).toBe('教授問題');await v.get('[data-guide-topics]').setValue('x'.repeat(201));expect(v.get('[data-action="save-writing-guide"]').element.disabled).toBe(true);await v.get('[data-guide-topics]').setValue('第一項\n第二項')
 let finish;api.mockImplementationOnce(()=>new Promise(resolve=>{finish=resolve}));await v.get('[data-action="save-writing-guide"]').trigger('click');auth.user={id:'other'};await flushPromises();expect(v.get('dialog').element.open).toBe(false);finish(rules());await flushPromises();expect(v.emitted('saved')).toBeUndefined()
})
it.each(['student','ta'])('cannot open editor for %s',async role=>{const v=view({course:{id:'c',courseRole:role}});await open(v);expect(v.find('dialog').exists()).toBe(false);expect(api).not.toHaveBeenCalled()})
it('renders saved directions as plain text and preserves fixed phase titles',()=>{
 const v=mount(Guidance,{props:{stage:'functionalAssessment',singlePhase:true,writingGuidance:{functionalAssessment:{coreQuestion:'<img src=x>',description:'<script>alert(1)</script>',topics:['<b>面向</b>'],writingFocus:'教師重點',title:'不可改名'}}}});wrappers.push(v);expect(v.find('img,script,b').exists()).toBe(false);expect(v.text()).toContain('功能評估結果');expect(v.text()).toContain('<script>alert(1)</script>')
})
it('puts a close icon in the header and preserves focus cycling and return',async()=>{
 const v=view(),opener=document.createElement('button');document.body.append(opener)
 try{
  await v.vm.open(opener);await flushPromises();expect(v.find('footer [data-action="close-writing-guide"]').exists()).toBe(false)
  const close=v.get('header [data-action="close-writing-guide"]'),last=v.get('[data-action="save-writing-guide"]')
  expect(close.attributes('aria-label')).toBe('關閉');expect(close.attributes('title')).toBe('關閉');expect(close.text()).toBe('');expect(close.get('svg').attributes('aria-hidden')).toBe('true')
  expect(document.activeElement).toBe(close.element)
  await close.trigger('keydown',{key:'Tab',shiftKey:true});expect(document.activeElement).toBe(last.element)
  await last.trigger('keydown',{key:'Tab'});expect(document.activeElement).toBe(close.element)
  await close.trigger('click');expect(v.get('dialog').element.open).toBe(false);expect(document.activeElement).toBe(opener)
 }finally{opener.remove()}
})
