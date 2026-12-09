import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,it,expect,vi} from 'vitest'
import CaseAnalysisChat from './CaseAnalysisChat.vue'
import CaseFormalPackages from './CaseFormalPackages.vue'
import CaseFormalSubmissions from './CaseFormalSubmissions.vue'
import CaseStudentDraftHistory from './CaseStudentDraftHistory.vue'
import PhaseAlignmentNotice from './PhaseAlignmentNotice.vue'
import ChatPerformanceDialog from './ChatPerformanceDialog.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
vi.mock('vue-router',()=>({onBeforeRouteLeave:vi.fn(),onBeforeRouteUpdate:vi.fn()}))
const base='/courses/c/case-analysis',keys=['premorbid','illnessCourse','functionalAssessment','psychosocial']
let wrappers=[],config
function view(props={}){const v=mount(CaseAnalysisChat,{global:{stubs:{RouterLink:{template:'<a><slot/></a>'}}},props:{course:{id:'c',courseRole:'teacher'},...props}});wrappers.push(v);return v}
beforeEach(()=>{auth.user={id:'teacher',roles:['Administrator']};experience.student=false;config={enabled:true,canChat:true,canReview:true,canReviewFormal:true,canReviewDrafts:true,canUseTesting:true,canInspectRequests:true,canChooseModel:true,modelProfiles:[{key:'test',label:'測試模型',modelName:'test'}],stages:keys.map((key,i)=>({key,label:'ABCD'[i]+' 階段'}))};api.mockReset().mockImplementation(async p=>{const path=p.split('?')[0];if(path===base)return config;if(path===base+'/packages')return {students:[{id:'missing',displayName:'未交學生',isEnrolled:true},{id:'s1',displayName:'已交學生',isEnrolled:true}],packages:[{id:'p1',studentId:'s1',version:1,status:'submitted',stages:keys.map(stage=>({stage,answer:stage+' 正式作答',feedback:'原始回饋'}))}]};if(path===base+'/records')return {students:[{id:'s1',displayName:'已交學生',statistics:{studentMessages:1}}]};if(path.includes('/raw/sessions'))return {id:'raw'};if(path===base+'/submissions')return {submissions:[]};return {sessions:[],activeSessionId:null}})})
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks()})

it.each(['teacher','student'])('uses the selected round classification coverage and completion state for %s without new analysis',async role=>{
 const source='合成原文',rules=['A1','A1a','A1b'].map(code=>({code,phase:'A',label:code,enabled:true})),roundRules=rules.slice(0,2)
 config.canReview=role==='teacher';config.canReviewFormal=role==='teacher';config.canReviewDrafts=role==='teacher';config.classifications=[...rules,{code:'A9',phase:'A',label:'目前規則新增',enabled:true}]
 const messages=[
  {id:'coverage-u1',role:'user',status:'completed',content:source,historyNumber:1,ruleSnapshot:roundRules},
  {id:'coverage-a1',role:'assistant',status:'completed',replyTo:'coverage-u1',content:'第一版合成回饋',ruleSnapshot:rules,annotations:[{annotationId:'one',start:0,end:source.length,text:source,codes:['A1a'],status:'unverified'},{annotationId:'again',start:0,end:source.length,text:source,codes:['A1a'],status:'unverified'}]},
  {id:'coverage-u2',role:'user',status:'completed',content:source,historyNumber:2,ruleSnapshot:roundRules},
  {id:'coverage-a2',role:'assistant',status:'completed',replyTo:'coverage-u2',content:'第二版無分類回饋',annotations:[]},
  {id:'coverage-u3',role:'user',status:'failed',content:source,historyNumber:3,ruleSnapshot:rules}
 ]
 const fallback=api.getMockImplementation();api.mockImplementation(async(p,o)=>p.split('?')[0]===base+'/stages/premorbid'?{activeSessionId:'coverage-session',sessions:[{id:'coverage-session',status:'active',messages}]}:fallback(p,o))
 const v=view({course:{id:'c',courseRole:role}});await flushPromises()
 if(role==='teacher'){await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises()}
 await v.get('[data-workspace-tab="view"]').trigger('click');await flushPromises()
 const badge=()=>v.get('.chat-log [data-answer-stage-heading] [data-classification-coverage="A"]')
 await v.get('[data-round="coverage-u1"]').trigger('click');expect(badge().attributes('data-analysis-state')).toBe('analyzed');expect(badge().text()).toBe('1/3')
 await v.get('.chat-log [data-annotation-mode="badges"]').trigger('click');expect(badge().isVisible()).toBe(true);expect(badge().text()).toBe('1/3')
 await v.get('[data-round="coverage-u2"]').trigger('click');expect(badge().attributes('data-analysis-state')).toBe('analyzed');expect(badge().text()).toBe('0/2')
 await v.get('[data-round="coverage-u3"]').trigger('click');expect(badge().attributes('data-analysis-state')).toBe('unanalyzed');expect(badge().text()).toBe('尚未分析')
 expect(api.mock.calls.every(([,options])=>!options?.method||options.method==='GET')).toBe(true)
})
it('keeps one student selection across packages and phase drafts including missing students',async()=>{
 const v=view();await flushPromises();const select=v.get('[data-review-student-select]');expect(select.findAll('option').map(o=>o.element.value)).toContain('missing');expect(select.element.value).toBe('s1');expect(v.getComponent(CaseFormalPackages).props('studentId')).toBe('s1')
 expect(select.element.compareDocumentPosition(v.get('[data-review-view="formal"]').element)&Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy()
 await select.setValue('missing');await v.get('[data-review-view="drafts"]').trigger('click');await flushPromises();expect(v.getComponent(CaseStudentDraftHistory).props('studentId')).toBe('missing');await v.get('[data-mode="illnessCourse"]').trigger('click');await flushPromises();expect(v.getComponent(CaseStudentDraftHistory).props('studentId')).toBe('missing');expect(v.find('[data-review-view="legacy"]').exists()).toBe(false);await v.get('[data-review-view="formal"]').trigger('click');await flushPromises();expect(v.getComponent(CaseFormalPackages).props('studentId')).toBe('missing');expect(v.find('[data-package]').exists()).toBe(false)
})
it('honors an explicitly disabled Raw capability while retaining stage trials and model choices',async()=>{
 config.canUseTesting=false
 const v=view();await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();expect(v.find('[data-mode="raw"]').exists()).toBe(false);expect(v.find('[data-model-select]').exists()).toBe(true);expect(api.mock.calls.some(([p])=>p.includes('/raw/'))).toBe(false);expect(api.mock.calls.some(([p])=>p.includes('engineering=true'))).toBe(false)
})
it('preserves an exact historical package target when inspecting drafts in another phase',async()=>{
 const student='22222222-2222-2222-2222-222222222222',id='11111111-1111-1111-1111-111111111111',fallback=api.getMockImplementation();api.mockImplementation(async(p,o)=>p===base+'/packages'?{students:[{id:student,displayName:'歷史學生'}],packages:[{id,studentId:student,version:1,status:'returned',stages:[]},{id:'latest',studentId:student,version:2,status:'submitted',stages:[]}]}:fallback(p,o));const v=view({navigation:{caseView:'package',student,package:id}});await flushPromises();expect(v.get('[data-package]').attributes('data-package')).toBe(id);await v.get('[data-review-view="drafts"]').trigger('click');await flushPromises();await v.get('[data-mode="illnessCourse"]').trigger('click');await flushPromises();await v.get('[data-review-view="formal"]').trigger('click');await flushPromises();expect(v.get('[data-package]').attributes('data-package')).toBe(id);expect(v.find('[data-action="accept-package"]').exists()).toBe(false)
})
it.each(['formal','drafts'])('labels legacy deep links correctly and switches exclusively to %s while retaining the student',async target=>{
 const student='22222222-2222-2222-2222-222222222222',id='11111111-1111-1111-1111-111111111111',fallback=api.getMockImplementation();api.mockImplementation(async(p,o)=>p===base+'/submissions'?{students:[{id:student,displayName:'歷史學生'}],submissions:[{id,studentId:student,stage:'premorbid',version:1,status:'returned',answer:'舊階段原文',feedback:'舊階段回饋'}]}:fallback(p,o));const v=view({navigation:{caseView:'review',stage:'premorbid',student,submission:id}});await flushPromises();expect(v.find('[data-review-view="legacy"]').exists()).toBe(false);expect(v.get('[data-submission]').attributes('data-submission')).toBe(id)
 await v.get(`[data-review-view="${target}"]`).trigger('click');await flushPromises();expect(v.findComponent(CaseFormalSubmissions).exists()).toBe(false);expect(v.get('[data-review-student-select]').element.value).toBe(student);expect(v.findComponent(CaseFormalPackages).exists()).toBe(target==='formal');expect(v.findComponent(CaseStudentDraftHistory).exists()).toBe(target==='drafts');expect(v.get(`[data-review-view="${target}"]`).attributes('aria-pressed')).toBe('true')
})
it('opens explicit engineering in Raw without roster reads and tags root requests',async()=>{
 const v=view({engineering:true});await flushPromises();expect(v.get('[data-mode="raw"]').attributes('aria-selected')).toBe('true');expect(api.mock.calls.every(([p])=>p.includes('engineering=true'))).toBe(true);expect(api.mock.calls.some(([p])=>p.includes('/records')||p.includes('/packages'))).toBe(false)
})
it('keeps student feedback and annotations while hiding supplementary system alignment',async()=>{
 config.canReview=false;api.mockImplementation(async p=>p===base?config:p.includes('/stages/')?{sessions:[{id:'h',messages:[{id:'u',role:'user',status:'completed',content:'學生原文'},{id:'a',role:'assistant',replyTo:'u',content:'原始模型回饋'}]}]}:p.endsWith('/packages')?{packages:[],choices:[]}:{});const v=view({course:{id:'c',courseRole:'student'}});await flushPromises();expect(v.text()).toContain('原始模型回饋');expect(v.findComponent(PhaseAlignmentNotice).exists()).toBe(false);expect(v.get('[data-stage-guidance]').attributes('open')).toBeUndefined()
})

it('shows the supplied common question above every student stage composer without changing drafts',async()=>{
 config.canReview=false;config.canReviewFormal=false;config.canReviewDrafts=false;config.canChooseModel=false;config.isPractice=false
 const v=view({course:{id:'c',courseRole:'student'}});await flushPromises();await v.get('[data-workspace-tab="write"]').trigger('click');await flushPromises()
 for(const key of keys){await v.get(`[data-mode="${key}"]`).trigger('click');await flushPromises();expect(v.get('[data-case-question]').text()).toBe('問題一：請依照以下個案分析架構進行作答，並形成個案概念化');expect(v.get('[data-case-question]').isVisible()).toBe(true);expect(v.get('[data-case-question]').element.compareDocumentPosition(v.get('#case-chat-draft').element)&Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy()}
})

it('offers ordinary teachers AI chat in the right-side trial workspace without granting engineering inspection',async()=>{
 config.canUseTesting=true
 const v=view();await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();expect(v.get('[data-mode="raw"]').exists()).toBe(true);await v.get('[data-mode="raw"]').trigger('click');await flushPromises();expect(api.mock.calls.some(([p])=>p.includes('/raw/sessions'))).toBe(true);expect(v.find('.reply-diagnostics').exists()).toBe(false);expect(api.mock.calls.some(([p])=>p.includes('engineering=true'))).toBe(false)
})

it.each([['teacher','psychosocial'],['teacher','raw'],['ta','psychosocial'],['ta','raw']])('keeps saved reply performance and model details visible to ordinary %s in %s without request access',async(role,target)=>{
 auth.user={id:'ordinary-staff',roles:[]}
 const metrics={promptTokens:2031,responseTokens:812,roundTripMilliseconds:68000,tokensPerSecond:12.5,availableFields:['promptTokens','responseTokens','roundTripMilliseconds','tokensPerSecond']},fallback=api.getMockImplementation()
 const messages=[{id:'perf-u',role:'user',status:'completed',content:'合成效能測試作答'},{id:'perf-a',role:'assistant',replyTo:'perf-u',content:'合成完整回饋',modelName:'qwen2.5-omni:7b',metrics}]
 api.mockImplementation(async(p,o)=>p.split('?')[0]===base+'/stages/psychosocial'?{activeSessionId:'perf-session',sessions:[{id:'perf-session',messages}]}:p===base+'/raw/sessions/raw/messages'?{sessionId:'raw',modelName:'qwen2.5-omni:7b',messages}:fallback(p,o))
 const v=view({course:{id:'c',courseRole:role}});await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();await v.get(`[data-mode="${target}"]`).trigger('click');await flushPromises()
 if(target==='raw'){await v.get('#case-chat-draft').setValue('合成效能測試作答');await v.get('form').trigger('submit');await flushPromises()}else await v.get('[data-workspace-tab="view"]').trigger('click')
 const diagnostics=v.find('.from-assistant .reply-diagnostics');expect(diagnostics.exists()).toBe(true);expect(diagnostics.attributes('data-reply-model')).toBe('qwen2.5-omni:7b')
 const performance=diagnostics.get('[data-action="performance"]');await performance.trigger('focus');expect(v.get('[role="tooltip"]').text()).toContain('qwen2.5-omni:7b');await performance.trigger('click');await flushPromises()
 expect(v.get('.chat-performance-dialog').attributes('open')).toBeDefined();expect(v.get('.chat-performance-dialog').text()).toContain('68.00 秒');expect(v.getComponent(ChatPerformanceDialog).props('metrics')).toEqual(metrics);expect(v.getComponent(ChatPerformanceDialog).props('modelName')).toBe('qwen2.5-omni:7b')
 expect(v.find('[data-action="request-inspection"],[data-request-json],[data-tab="request"]').exists()).toBe(false);expect(v.getComponent(ChatPerformanceDialog).props('requestInspection')).toBeNull();expect(api.mock.calls.some(([p])=>p.includes('engineering=true'))).toBe(false)
 experience.student=true;await flushPromises();expect(v.find('.reply-diagnostics').exists()).toBe(false);expect(v.getComponent(ChatPerformanceDialog).props('open')).toBe(false)
})

it.each(['teacher','student'])('exposes safe failed-reply metrics only to the course teacher (%s)',async role=>{
 auth.user={id:role,roles:[]};config.canReview=role==='teacher';config.canReviewFormal=role==='teacher';config.canReviewDrafts=role==='teacher'
 const metrics={promptTokens:2031,responseTokens:8192,roundTripMilliseconds:68000,tokensPerSecond:125,doneReason:'length',availableFields:['promptTokens','responseTokens','roundTripMilliseconds','tokensPerSecond']},fallback=api.getMockImplementation()
 api.mockImplementation(async(p,o)=>{
  if(p.split('?')[0]===base+'/stages/psychosocial/messages')throw Object.assign(new Error('模型回覆達到輸出上限，原作答已保留。'),{status:502,diagnostic:{code:'output_limit',reason:'模型已生成 8192 tokens，回覆尚未完成。',modelName:'qwen2.5-omni:7b',performanceMetrics:metrics},requestInspection:{requests:[{payload:{model:'qwen2.5-omni:7b',prompt:'不應顯示的原始封包'}}]}})
  return fallback(p,o)
 })
 const v=view({course:{id:'c',courseRole:role}});await flushPromises();if(role==='teacher'){await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises()}await v.get('[data-mode="psychosocial"]').trigger('click');await flushPromises();await v.get('#case-chat-draft').setValue('保留失敗的 D 測試作答');await v.get('form').trigger('submit');await flushPromises()
 const card=v.get('[data-reply-failed]');expect(card.find('[data-failure-diagnostic]').exists()).toBe(role==='teacher');expect(v.get('#case-chat-draft').element.value).toBe('保留失敗的 D 測試作答');expect(v.find('[data-action="failed-request"],[data-action="request-inspection"]').exists()).toBe(false);expect(v.text()).not.toContain('不應顯示的原始封包')
 if(role==='teacher'){
  expect(card.text()).toContain('output_limit');expect(card.text()).toContain('模型已生成 8192 tokens');await card.get('[data-action="performance"]').trigger('focus');expect(v.get('[role="tooltip"]').text()).toContain('qwen2.5-omni:7b');await card.get('[data-action="performance"]').trigger('click');await flushPromises()
  expect(v.get('.chat-performance-dialog').attributes('open')).toBeDefined();expect(v.get('.chat-performance-dialog').text()).toContain('68.00 秒');expect(v.get('.chat-performance-dialog').text()).toContain('8192');expect(v.getComponent(ChatPerformanceDialog).props('metrics')).toEqual(metrics);expect(v.getComponent(ChatPerformanceDialog).props('modelName')).toBe('qwen2.5-omni:7b');expect(v.getComponent(ChatPerformanceDialog).props('requestInspection')).toBeNull();expect(v.find('[data-tab="request"]').exists()).toBe(false)
  experience.student=true;await flushPromises();expect(v.find('[data-failure-diagnostic]').exists()).toBe(false);expect(v.getComponent(ChatPerformanceDialog).props('open')).toBe(false)
 }else{expect(card.find('[data-action="performance"]').exists()).toBe(false);expect(card.text()).not.toContain('output_limit');expect(card.text()).not.toContain('8192')}
})

const sharedModelName='shared-model:8b'
function shareModelTag(){
 config.modelName=sharedModelName
 config.defaultModelProfile='llama3'
 config.modelProfiles=[{key:'llama3',label:'原環境預設',modelName:sharedModelName},{key:'qwen',label:'另一個模型設定',modelName:sharedModelName}]
}
const stagePath=base+'/stages/premorbid'
const failedHistory=message=>({activeSessionId:'retry-session',sessions:[{id:'retry-session',status:'active',messages:[message]}]})

it('lets the server retry the saved profile when configured profiles share a model tag',async()=>{
 shareModelTag()
 const failed={id:'failed-u',role:'user',status:'failed',content:'先前以 qwen 設定送出的作答',modelName:sharedModelName}
 const retryPath=stagePath+'/messages/failed-u/retry',fallback=api.getMockImplementation()
 api.mockImplementation(async(p,o)=>{
  const path=p.split('?')[0]
  if(path===retryPath){
   if(o.body)throw Object.assign(new Error('與原模型設定不符'),{status:409})
   const saved=failedHistory({...failed,status:'completed'})
   saved.sessions[0].messages.push({id:'retried',role:'assistant',replyTo:failed.id,content:'依 qwen 原模型設定重試成功'})
   return saved
  }
  if(path===stagePath)return failedHistory(failed)
  return fallback(p,o)
 })
 const v=view();await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises()
 await v.get('[data-action="retry-message"]').trigger('click');await flushPromises()
 const retryOptions=api.mock.calls.find(([path])=>path.split('?')[0]===retryPath)[1]
 expect(retryOptions.method).toBe('POST')
 expect(retryOptions).not.toHaveProperty('body')
 expect(v.text()).toContain('依 qwen 原模型設定重試成功')
})

it('starts a new comparison with the retained draft after selecting another profile with the same model tag',async()=>{
 shareModelTag()
 let failed
 const messagesPath=stagePath+'/messages',fallback=api.getMockImplementation(),sent=[]
 api.mockImplementation(async(p,o)=>{
  const path=p.split('?')[0]
  if(path===messagesPath&&o?.method==='POST'){
   sent.push(o.body)
   if(sent.length===1){
    failed={id:o.body.requestId,role:'user',status:'failed',content:o.body.content,modelName:sharedModelName}
    throw new Error('暫時無法取得回饋')
   }
   return failedHistory({id:o.body.requestId,role:'user',status:'completed',content:o.body.content,modelName:sharedModelName})
  }
  if(path===stagePath&&failed)return failedHistory(failed)
  return fallback(p,o)
 })
 const v=view();await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises()
 const text='用兩個設定比較這份合成作答'
 await v.get('#case-chat-draft').setValue(text);await v.get('form').trigger('submit');await flushPromises()
 expect(v.get('form button[type="submit"]').text()).toContain('重試這則訊息')
 await v.get('[data-model-select]').setValue('qwen')
 expect(v.get('#case-chat-draft').element.value).toBe(text)
 expect(v.get('form button[type="submit"]').text()).toContain('驗證調整後的 AI 回饋內容')
 await v.get('form').trigger('submit');await flushPromises()
 expect(sent).toHaveLength(2)
 expect(sent[1]).toMatchObject({content:text,modelProfile:'qwen'})
 expect(sent[1].requestId).not.toBe(sent[0].requestId)
 expect(api.mock.calls.some(([p])=>p.includes('/retry'))).toBe(false)
})

it.each(['teacher','student'])('orders overview, phase tabs, current guide, all definitions and compose field for %s',async role=>{
 config.isPractice=role==='teacher';config.canReview=role==='teacher';config.canReviewFormal=role==='teacher';config.canReviewDrafts=role==='teacher';config.classifications=[{code:'A1a',phase:'A',label:'年齡'},{code:'B6',phase:'B',label:'診斷'},{code:'C2',phase:'C',label:'肌力'},{code:'D1',phase:'D',label:'婚姻狀態'}]
 const v=view({course:{id:'c',courseRole:role}});await flushPromises();if(role==='teacher'){await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises()}await v.get('[data-workspace-tab="write"]').trigger('click');await flushPromises()
 expect(v.get('#case-chat-draft').attributes('placeholder')).toBe('請輸入本階段的個案內容');expect(v.get('form button[type="submit"]').text()).toBe(role==='teacher'?'驗證調整後的 AI 回饋內容':'取得 AI 回饋')
 const order=['[data-phase-navigation]','[data-phase-question]','[data-stage-guidance]','[data-compose-classifications]','#case-chat-draft'];for(let i=0;i<order.length-1;i++)expect(v.get(order[i]).element.compareDocumentPosition(v.get(order[i+1]).element)&Node.DOCUMENT_POSITION_FOLLOWING).toBeTruthy()
 expect(v.find('[data-phase-overview]').exists()).toBe(false);expect(v.findAll('[data-phase-question]')).toHaveLength(1);expect(v.get('[data-phase-question]').element.closest('[role=tab]').getAttribute('aria-selected')).toBe('true');expect(v.get('[data-phase-question]').text()).toContain('個案生病以前是什麼樣子？');expect(v.get('[data-stage-guidance]').findAll('[data-guide-phase]')).toHaveLength(1);expect(v.get('[data-compose-classifications]').findAll('[data-writing-category-reference]').map(node=>node.attributes('data-reference-phase'))).toEqual(['A','B','C','D'])
 await v.get('[data-mode="illnessCourse"]').trigger('click');await flushPromises();expect(v.get('[data-stage-guidance]').findAll('[data-guide-phase]')).toHaveLength(1);expect(v.get('[data-guide-phase]').attributes('data-guide-phase')).toBe('B');expect(v.get('[data-phase-question]').text()).toContain('個案經歷了什麼？');expect(v.get('[data-phase-question]').text()).not.toContain('個案生病以前');await v.get('#case-chat-draft').setValue('保留本次作答');await v.get('[data-workspace-tab="view"]').trigger('click');await v.get('[data-workspace-tab="write"]').trigger('click');expect(v.get('#case-chat-draft').element.value).toBe('保留本次作答')
})

it('switches the composer for writing guides while other phase settings preserve the active answer',async()=>{
 config.canMaintainRules=true;config.classifications=[{code:'A1f',phase:'A',label:'利手'}];config.modelProfiles=[{key:'llama3',label:'Llama',modelName:'llama3'}];config.defaultModelProfile='llama3'
 const confirm=vi.spyOn(window,'confirm').mockReturnValue(true)
 const fallback=api.getMockImplementation();api.mockImplementation(async(p,o)=>p===base+'/rules'?{version:1,definitions:config.classifications,teachingGuidance:{}}:p.includes('/rules/prompts/')?{version:1,stage:p.split('/').at(-2),modelProfile:'llama3',teachingPrompt:'合成教學提示',classificationPrompt:'合成分類提示',usingDefault:true}:fallback(p,o))
 const v=mount(CaseAnalysisChat,{global:{stubs:{RouterLink:{template:'<a><slot/></a>'}}},attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'}}});wrappers.push(v);await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises()
 expect(v.find('[data-stage-settings-tools]').exists()).toBe(false);expect(v.find('[data-action="edit-rules"],[data-action="edit-model-prompts"],[data-action="edit-teaching-rules"]').exists()).toBe(false);expect(v.findAll('[data-phase-settings]')).toHaveLength(4)
 const definitions=v.get('[data-compose-classifications]'),gear=definitions.get('[data-definition-settings] [data-settings-menu-trigger]');expect(definitions.element.open).toBe(false)
 await gear.trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-rules"]').click();await flushPromises();expect(definitions.element.open).toBe(false);expect(v.get('.case-rules-editor').attributes('open')).toBeDefined()
 await v.get('[data-action="cancel-rules"]').trigger('click');await flushPromises();expect(document.activeElement).toBe(gear.element)
 await v.get('#case-chat-draft').setValue('保留A未送出的測試作答');const phase=v.get('[data-phase-settings="illnessCourse"] [data-settings-menu-trigger]')
 await phase.trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-teaching-rules"]').click();await flushPromises();expect(v.get('.teaching-rules-dialog').text()).toContain('B 疾病病程 教學規則');expect(v.get('[data-mode="premorbid"]').attributes('aria-selected')).toBe('true');expect(v.get('#case-chat-draft').element.value).toBe('保留A未送出的測試作答')
 await v.get('[data-action="close-teaching-rules"]').trigger('click');await flushPromises();expect(document.activeElement).toBe(phase.element)
 await phase.trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-model-prompts"]').click();await flushPromises();expect(api.mock.calls.some(([path])=>path===base+'/rules/prompts/illnessCourse/llama3')).toBe(true);expect(v.get('[data-model-teaching-prompt]').element.value).toBe('合成教學提示');expect(v.get('[data-mode="premorbid"]').attributes('aria-selected')).toBe('true');expect(v.get('#case-chat-draft').element.value).toBe('保留A未送出的測試作答');expect(confirm).not.toHaveBeenCalled()
 await v.get('[data-action="close-model-prompts"]').trigger('click');await flushPromises();expect(document.activeElement).toBe(phase.element)
 const guides=[['premorbid','A 病前功能','個案生病以前是什麼樣子？'],['illnessCourse','B 疾病病程','個案經歷了什麼？'],['functionalAssessment','C 功能評估結果','個案現在的功能如何？'],['psychosocial','D 心理社會條件','哪些心理及環境因素影響個案？']]
 for(const [stage,title,question] of guides){
  const trigger=v.get(`[data-phase-settings="${stage}"] [data-settings-menu-trigger]`);await trigger.trigger('click');await flushPromises()
  const items=[...document.querySelectorAll('[role="menu"] [role="menuitem"]')];expect(items.map(item=>item.textContent)).toEqual(['模型提示詞','教學規則','修改階段說明']);expect(items[2].dataset.action).toBe('edit-writing-guide')
  items[2].click();await flushPromises();expect(v.get('.writing-guide-dialog').attributes('open')).toBeDefined();expect(v.get('.writing-guide-dialog h2').text()).toBe(`${title} 階段說明`);expect(v.get('[data-guide-core-question]').element.value).toBe(question)
  expect(v.get(`[data-mode="${stage}"]`).attributes('aria-selected')).toBe('true');expect(v.get('[data-phase-question]').text()).toBe(question);expect(v.get('#case-chat-draft').isVisible()).toBe(true);expect(v.get('#case-chat-draft').element.value).toBe(stage==='premorbid'?'保留A未送出的測試作答':'');expect(confirm).toHaveBeenCalledTimes(stage==='premorbid'?0:1)
  await v.get('[data-action="close-writing-guide"]').trigger('click');await flushPromises();expect(document.activeElement).toBe(trigger.element)
 }
 const guidanceGear=v.get('[data-guidance-settings] [data-settings-menu-trigger]');await guidanceGear.trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-writing-guide"]').click();await flushPromises()
 expect(v.get('.writing-guide-dialog h2').text()).toBe('D 心理社會條件 階段說明');expect(v.get('[data-guide-core-question]').element.value).toBe('哪些心理及環境因素影響個案？');expect(v.get('[data-mode="psychosocial"]').attributes('aria-selected')).toBe('true');expect(v.get('#case-chat-draft').element.value).toBe('')
 await v.get('[data-action="close-writing-guide"]').trigger('click');await flushPromises();expect(document.activeElement).toBe(guidanceGear.element)
 expect(api.mock.calls.some(([,options])=>['PUT','POST'].includes(options?.method))).toBe(false)
})

it('keeps the current draft and guide closed when departure for another stage writing guide is cancelled',async()=>{
 config.canMaintainRules=true
 const confirm=vi.spyOn(window,'confirm').mockReturnValue(false)
 const v=mount(CaseAnalysisChat,{global:{stubs:{RouterLink:{template:'<a><slot/></a>'}}},attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'}}});wrappers.push(v);await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();await v.get('#case-chat-draft').setValue('取消切換時保留的 A 草稿');api.mockClear()
 await v.get('[data-phase-settings="psychosocial"] [data-settings-menu-trigger]').trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-writing-guide"]').click();await flushPromises()
 expect(confirm).toHaveBeenCalledOnce();expect(v.get('[data-mode="premorbid"]').attributes('aria-selected')).toBe('true');expect(v.get('#case-chat-draft').element.value).toBe('取消切換時保留的 A 草稿');expect(v.get('.writing-guide-dialog').attributes('open')).toBeUndefined()
 expect(api.mock.calls.some(([path])=>path===base+'/rules'||path.split('?')[0]===base+'/stages/psychosocial')).toBe(false)
})

it('waits for the target stage and shows its composer before opening a writing guide from feedback view',async()=>{
 config.canMaintainRules=true
 let finishStage
 const pendingStage=new Promise(resolve=>{finishStage=resolve}),fallback=api.getMockImplementation()
 api.mockImplementation(async(p,o)=>p.split('?')[0]===base+'/stages/psychosocial'?pendingStage:p===base+'/rules'?{version:1,definitions:[],teachingGuidance:{}}:fallback(p,o))
 const v=mount(CaseAnalysisChat,{global:{stubs:{RouterLink:{template:'<a><slot/></a>'}}},attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'}}});wrappers.push(v);await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();await v.get('[data-workspace-tab="view"]').trigger('click');await flushPromises();expect(v.get('#case-chat-draft').isVisible()).toBe(false);api.mockClear()
 await v.get('[data-phase-settings="psychosocial"] [data-settings-menu-trigger]').trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-writing-guide"]').click();await flushPromises()
 expect(v.get('.writing-guide-dialog').attributes('open')).toBeUndefined();expect(v.get('[data-mode="psychosocial"]').attributes('aria-selected')).toBe('true');expect(v.get('[data-guide-phase]').attributes('data-guide-phase')).toBe('D');expect(api.mock.calls.some(([path])=>path===base+'/rules')).toBe(false)
 finishStage({sessions:[],activeSessionId:null});await flushPromises()
 expect(v.get('.writing-guide-dialog').attributes('open')).toBeDefined();expect(v.get('.writing-guide-dialog h2').text()).toBe('D 心理社會條件 階段說明');expect(v.get('[data-guide-core-question]').element.value).toBe('哪些心理及環境因素影響個案？');expect(v.get('[data-workspace-tab="write"]').attributes('aria-selected')).toBe('true');expect(v.get('#case-chat-draft').isVisible()).toBe(true)
})

it('keeps the writing guide closed and shows the stage error when the target history cannot load',async()=>{
 config.canMaintainRules=true
 const fallback=api.getMockImplementation()
 api.mockImplementation(async(p,o)=>{
  if(p.split('?')[0]===base+'/stages/psychosocial')throw new Error('D 階段歷史載入失敗')
  return p===base+'/rules'?{version:1,definitions:[],teachingGuidance:{}}:fallback(p,o)
 })
 const v=mount(CaseAnalysisChat,{global:{stubs:{RouterLink:{template:'<a><slot/></a>'}}},attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'}}});wrappers.push(v);await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();api.mockClear()
 await v.get('[data-phase-settings="psychosocial"] [data-settings-menu-trigger]').trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-writing-guide"]').click();await flushPromises()
 expect(v.get('[data-chat-error]').text()).toContain('D 階段歷史載入失敗');expect(v.get('.writing-guide-dialog').attributes('open')).toBeUndefined();expect(api.mock.calls.some(([path])=>path===base+'/rules')).toBe(false)
})

it('leaves the current stage trash view to show its composer when opening that stage writing guide',async()=>{
 config.canMaintainRules=true
 const fallback=api.getMockImplementation(),deletedAt='2026-12-02T01:00:00Z'
 api.mockImplementation(async(p,o)=>{
  if(p.split('?')[0]===base+'/stages/psychosocial'){
   const trashed=new URLSearchParams(p.split('?')[1]).get('trashed')==='true'
   return {activeSessionId:'d-history',sessions:[{id:'d-history',status:'active',messages:trashed?[{id:'d-old',role:'user',status:'completed',content:'已刪除的 D 測試作答',historyNumber:1,trashedAt:deletedAt},{id:'d-reply',role:'assistant',replyTo:'d-old',content:'已刪除的 D 測試回饋',trashedAt:deletedAt}]:[]}],pagination:{nextCursor:null,totalCount:trashed?1:0,trashCount:1,models:[],activeLastMessageId:null,modelKey:'',trashed,pageSize:5}}
  }
  return p===base+'/rules'?{version:1,definitions:[],teachingGuidance:{}}:fallback(p,o)
 })
 const v=mount(CaseAnalysisChat,{global:{stubs:{RouterLink:{template:'<a><slot/></a>'}}},attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'}}});wrappers.push(v);await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();await v.get('[data-mode="psychosocial"]').trigger('click');await flushPromises();await v.get('[data-workspace-tab="view"]').trigger('click');await v.get('[data-action="toggle-trash"]').trigger('click');await flushPromises()
 expect(v.get('[data-action="toggle-trash"]').attributes('aria-pressed')).toBe('true');expect(v.find('#case-chat-draft').exists()).toBe(false);expect(v.get('.chat-log').text()).toContain('已刪除的 D 測試回饋');api.mockClear()
 await v.get('[data-phase-settings="psychosocial"] [data-settings-menu-trigger]').trigger('click');await flushPromises();document.querySelector('[role="menu"] [data-action="edit-writing-guide"]').click();await flushPromises()
 expect(v.get('[data-action="toggle-trash"]').attributes('aria-pressed')).toBe('false');expect(v.get('[data-workspace-tab="write"]').attributes('aria-selected')).toBe('true');expect(v.get('#case-chat-draft').isVisible()).toBe(true);expect(v.get('[data-mode="psychosocial"]').attributes('aria-selected')).toBe('true')
 expect(v.get('.writing-guide-dialog').attributes('open')).toBeDefined();expect(v.get('.writing-guide-dialog h2').text()).toBe('D 心理社會條件 階段說明');expect(api.mock.calls.some(([path])=>path===base+'/stages/psychosocial?paged=true')).toBe(true)
})

it.each(['student','ta','restricted teacher'])('hides editable settings menus from %s',async role=>{
 config.canMaintainRules=role!=='restricted teacher'
 const v=view({course:{id:'c',courseRole:role==='restricted teacher'?'teacher':role}});await flushPromises()
 if(role!=='student'){await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises()}
 expect(v.find('[data-phase-settings],[data-definition-settings]').exists()).toBe(false)
})

it('edits the displayed stage writing guide and refreshes its question without touching the draft',async()=>{
 config.canMaintainRules=true
 const saved={version:2,definitions:[],teachingGuidance:{premorbid:{feedbackGuidance:'',classificationGuidance:'',writingGuide:{coreQuestion:'教授核心問題',description:'教授階段說明',topics:['教授參考面向'],writingFocus:'教授撰寫重點'}}}}
 const fallback=api.getMockImplementation();api.mockImplementation(async(p,o)=>p===base+'/rules'?(o?.method==='PUT'?saved:{version:1,definitions:[],teachingGuidance:{}}):p===base+'/rules/guidance/premorbid'?saved:fallback(p,o))
 const v=mount(CaseAnalysisChat,{global:{stubs:{RouterLink:{template:'<a><slot/></a>'}}},attachTo:document.body,props:{course:{id:'c',courseRole:'teacher'}}});wrappers.push(v);await flushPromises();await v.get('[data-teacher-workspace="practice"]').trigger('click');await flushPromises();await v.get('#case-chat-draft').setValue('保留未送出作答')
 const gear=v.get('[data-guidance-settings] [data-settings-menu-trigger]');await gear.trigger('click');await flushPromises();document.querySelector('[data-action="edit-writing-guide"]').click();await flushPromises()
 expect(v.get('[data-guide-core-question]').element.value).toBe('個案生病以前是什麼樣子？')
 await v.get('[data-guide-core-question]').setValue('教授核心問題');await v.get('[data-guide-description]').setValue('教授階段說明');await v.get('[data-guide-topics]').setValue('教授參考面向');await v.get('[data-guide-writing-focus]').setValue('教授撰寫重點')
 await v.get('[data-action="save-writing-guide"]').trigger('click');await flushPromises();await v.get('[data-action="close-writing-guide"]').trigger('click');await flushPromises()
 expect(v.get('[data-phase-question]').text()).toBe('教授核心問題');expect(v.get('[data-stage-guidance]').text()).toContain('教授階段說明');expect(v.get('#case-chat-draft').element.value).toBe('保留未送出作答');expect(document.activeElement).toBe(gear.element)
 expect(api.mock.calls.find(([p])=>p.endsWith('/rules/guidance/premorbid'))[1].body).toEqual({expectedVersion:1,guide:saved.teachingGuidance.premorbid.writingGuide})
 expect(api.mock.calls.some(([,o])=>o?.method==='POST')).toBe(false)
})
