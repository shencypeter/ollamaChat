import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import CaseFormalPackages from './CaseFormalPackages.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
const keys=['premorbid','illnessCourse','functionalAssessment','psychosocial'],base='/courses/c/case-analysis/packages'
const choices=keys.map((stage,i)=>({stage,messageId:`m${i}`,number:i+1,createdAt:'2026-11-27T00:00:00Z',answer:`${stage} 最新原文`,status:'completed',isEligible:true}))
const record=(extra={})=>({id:'p1',studentId:'student',studentName:'合成學生',version:1,status:'submitted',stages:keys.map(stage=>({stage,answer:`${stage} 合成作答`,feedback:'合成回饋',annotations:[]})),reviews:[],...extra})
let wrappers=[]
function view(extra={}){const v=mount(CaseFormalPackages,{props:{course:{id:'c',courseRole:'student'},config:{canChat:true,canSubmitFormal:true},...extra}});wrappers.push(v);return v}
beforeEach(()=>{auth.user=null;experience.student=false;vi.spyOn(window,'confirm').mockReturnValue(true);api.mockReset().mockImplementation(async path=>path.includes('/choices/')?{answer:'合成選版作答',feedback:'合成選版回饋',annotations:[]}:{packages:[],students:[],latest:choices})})
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks()})

it.each(['teacher','student'])('shows identical saved classification coverage in every package phase and version for %s',async role=>{
 const source='合成原文'
 const stages=keys.map((stage,index)=>{
  const phase='ABCD'[index],ruleSnapshot=[`${phase}1`,`${phase}1a`,`${phase}1b`].map(code=>({code,phase,label:code,enabled:true}))
  const codes=index===0?['A1a','A1b']:index===1?[]:[`${phase}1a`]
  return {stage,answer:source,feedback:'合成回饋',ruleSnapshot,annotations:codes.length?[{annotationId:phase,start:0,end:source.length,text:source,codes,status:'unverified'},{annotationId:phase+'-repeat',start:0,end:source.length,text:source,codes:[codes[0]],status:'unverified'}]:[]}
 })
 const previous=record({stages}),latest=record({id:'p2',version:2,stages:stages.map(item=>({...item,annotations:[],ruleSnapshot:item.ruleSnapshot.slice(0,2)}))})
 api.mockResolvedValueOnce({packages:[previous,latest],students:[{id:'student',displayName:'合成學生'}],latest:[]})
 const v=view({course:{id:'c',courseRole:role},review:role==='teacher',studentId:'student',initialPackageId:'p1',config:{canChat:true,canReviewFormal:true,classifications:[{code:'A9',phase:'A',label:'不應取代快照',enabled:true}]}});await flushPromises()
 for(const [index,stage] of keys.entries()){
  const phase='ABCD'[index],badge=v.get(`[data-package-phase-tab="${stage}"] [data-classification-coverage="${phase}"]`)
  expect(badge.attributes('data-analysis-state')).toBe('analyzed');expect(badge.text()).toBe(`${index===0?2:index===1?0:1}/3`)
 }
 const heading=()=>v.get('[data-package-stage="premorbid"] [data-answer-stage-heading] [data-classification-coverage="A"]')
 expect(heading().text()).toBe('2/3');expect(heading().isVisible()).toBe(true)
 await v.get('[data-package-stage="premorbid"] [data-annotation-mode="badges"]').trigger('click');expect(heading().isVisible()).toBe(true);expect(heading().text()).toBe('2/3')
 await v.get('[data-package-version]').setValue('p2')
 for(const [index,stage] of keys.entries())expect(v.get(`[data-package-phase-tab="${stage}"] [data-classification-coverage="${'ABCD'[index]}"]`).text()).toBe('0/2')
 expect(heading().attributes('data-analysis-state')).toBe('analyzed');expect(heading().text()).toBe('0/2')
 expect(api).toHaveBeenCalledTimes(1);expect(api.mock.calls.every(([,options])=>!options?.method||options.method==='GET')).toBe(true)
})
it('switches official phase snapshots without multiplying whole-package review actions or losing the comment',async()=>{
 api.mockResolvedValueOnce({packages:[record()],students:[{id:'student',displayName:'合成學生'}],choices:[]});const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises();expect(v.emitted('select-student')?.at(-1)).toEqual(['student']);await v.get('textarea').setValue('整份評語保留');await v.get('[data-package-phase-tab="illnessCourse"]').trigger('click');expect(v.get('[data-package-stage="illnessCourse"]').isVisible()).toBe(true);expect(v.get('[data-package-stage="premorbid"]').isVisible()).toBe(false);expect(v.get('textarea').element.value).toBe('整份評語保留');expect(v.findAll('[data-action="accept-package"]')).toHaveLength(1)
})
it('reviews one complete package with a class roster including students with no submission',async()=>{
 const students=[{id:'student',displayName:'合成學生',isEnrolled:true},{id:'missing',displayName:'尚未繳交學生',isEnrolled:true}];api.mockResolvedValueOnce({packages:[record()],students,choices:[]});const v=view({review:true,course:{id:'c',courseRole:'ta'},config:{canReviewFormal:true,canChat:true}});await flushPromises();expect(v.get('[data-package-roster-summary]').text()).toContain('未交 1');expect(v.findAll('[data-package-stage]')).toHaveLength(4);expect(v.findAll('[data-action="accept-package"]')).toHaveLength(1)
 expect(v.get('[data-package-student="missing"]').element.disabled).toBe(true);await v.get('[data-package-student="missing"]').trigger('click');expect(v.get('[data-package]').attributes('data-package')).toBe('p1')
 await v.get('[data-package-student="student"]').trigger('click');await v.get('textarea').setValue('整份評語');api.mockResolvedValueOnce({packages:[record({status:'accepted'})],students,choices:[]});await v.get('[data-action="accept-package"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)).toEqual([base+'/p1/accept',expect.objectContaining({body:{requestId:expect.any(String),comment:'整份評語',expectedDraftVersion:0}})])
})
it('returns the whole package once with a required reason and records comments without accepting returned work',async()=>{
 api.mockResolvedValueOnce({packages:[record()],choices:[]});const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises();expect(v.get('[data-action="return-package"]').element.disabled).toBe(true)
 await v.get('textarea').setValue('請補充 B 階段依據，整份重新繳交。');api.mockResolvedValueOnce({packages:[record({status:'returned',returnReason:'請補充 B 階段依據，整份重新繳交。'})],choices:[]});await v.get('[data-action="return-package"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)).toEqual([base+'/p1/return',expect.objectContaining({method:'POST',body:{reason:'請補充 B 階段依據，整份重新繳交。',expectedDraftVersion:0}})]);expect(v.find('[data-action="accept-package"]').exists()).toBe(false);expect(v.find('[data-action="return-package"]').exists()).toBe(false)
 expect(v.find('[data-action="save-package-comment"]').exists()).toBe(false)
})
it('never falls back from an unavailable or wrong-student exact package target',async()=>{
 api.mockResolvedValueOnce({packages:[record()],choices});const v=view({initialPackageId:'missing',studentId:'student'});await flushPromises();expect(v.find('[data-package]').exists()).toBe(false);expect(v.get('[role="alert"]').text()).toContain('指定繳交版本')
})
it('keeps historical packages and archived review read only',async()=>{
 api.mockResolvedValueOnce({packages:[record(),record({id:'latest',version:2})],choices:[]});const v=view({review:true,initialPackageId:'p1',studentId:'student',course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises();expect(v.find('[data-action="accept-package"]').exists()).toBe(false);await v.get('[data-package-version]').setValue('latest');expect(v.find('[data-action="return-package"]').exists()).toBe(true);await v.setProps({config:{canReviewFormal:true,canChat:false}});expect(v.find('textarea').exists()).toBe(false)
})
it('drops snapshots on identity and page lifecycle changes and ignores late responses',async()=>{
 let finish;api.mockImplementationOnce(()=>new Promise(resolve=>{finish=resolve}));const v=view();await flushPromises();api.mockResolvedValueOnce({packages:[],choices:[]});auth.user={id:'other'};await flushPromises();finish({packages:[record()],choices});await flushPromises();expect(v.find('[data-package]').exists()).toBe(false)
 window.dispatchEvent(new Event('pagehide'));await flushPromises();expect(v.find('[data-package]').exists()).toBe(false)
})

it('distinguishes first submission, resubmission, return, completion and missing without changing server states',async()=>{
 const list=[record({studentId:'first'}),record({id:'p2',studentId:'again',version:2}),record({id:'p3',studentId:'returned',status:'returned'}),record({id:'p4',studentId:'done',status:'accepted'})]
 api.mockResolvedValueOnce({packages:list,students:['first','again','returned','done','missing'].map(id=>({id,displayName:id})),choices:[]});const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises()
 for(const [id,state] of [['first','submitted'],['again','resubmitted'],['returned','returned'],['done','accepted'],['missing','missing']])expect(v.get(`[data-package-student="${id}"]`).attributes('data-submission-state')).toBe(state)
 expect(v.get('[data-package-student="again"]').text()).toContain('重新繳交');expect(v.get('[data-package-student="first"]').text()).toContain('已繳交');expect(v.get('[data-package-student="missing"]').element.disabled).toBe(true)
})

it('shows teacher terminology from each official snapshot and clears its tooltip when switching phases',async()=>{
 const saved=record();saved.stages[0].ruleSnapshot=[{code:'A1f',phase:'A',label:'利手',description:'正式快照慣用手定義'}]
 api.mockResolvedValueOnce({packages:[saved],students:[{id:'student',displayName:'合成學生'}],choices:[]})
 const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true,classifications:[]}});await flushPromises()
 expect(v.find('[data-phase-alignment]').exists()).toBe(false)
 const definitions=v.get('[data-package-stage="premorbid"] [data-classification-definitions]');expect(definitions.element.open).toBe(false)
 definitions.element.open=true;await definitions.trigger('toggle');await definitions.get('[data-reference-code="A1f"]').trigger('mouseenter');await flushPromises()
 expect(document.querySelector('[data-writing-definition-tip]').textContent).toContain('正式快照慣用手定義')
 await v.get('[data-package-phase-tab="illnessCourse"]').trigger('click');expect(document.querySelector('[data-writing-definition-tip]')).toBeNull();expect(v.findAll('[data-action="accept-package"]')).toHaveLength(1)
})

it('omits only the current return event already shown above and preserves distinct review history',async()=>{
 const current={id:'current-return',action:'returned',comment:'不接受',createdAt:'2026-11-30T05:35:33Z',reviewerName:'合成教師'}
 api.mockResolvedValueOnce({packages:[record({status:'returned',returnReason:'不接受',returnedAt:current.createdAt,reviews:[current]})],choices:[]})
 const v=view();await flushPromises();expect(v.get('.return-reason').text()).toContain('不接受');expect(v.find('[aria-label="教師評語與處理紀錄"]').exists()).toBe(false)
 const older={...current,id:'older-return',createdAt:'2026-11-29T05:35:33Z'},comment={...current,id:'comment',action:'comment',comment:'請補充資料'}
 api.mockResolvedValueOnce({packages:[record({status:'returned',returnReason:'不接受',returnedAt:current.createdAt,reviews:[comment,current,older]})],choices:[]})
 const another=view();await flushPromises();expect(another.findAll('.package-review-event')).toHaveLength(2);expect(another.get('[aria-label="教師評語與處理紀錄"]').text()).toContain('請補充資料');expect(another.findAll('.review-comment').map(node=>node.text())).toEqual(['請補充資料','不接受'])
 expect(api.mock.calls.every(([,options])=>!options?.method||options.method==='GET')).toBe(true)
})

it('previews the server-resolved latest ABCD without editable version selectors and submits only freshness ids',async()=>{
 const latest=keys.map((stage,i)=>({stage,messageId:`new-${i}`,number:i+3,createdAt:'2026-12-01T03:00:00Z',answer:`${stage} 最新原文`,status:'completed',isEligible:true}))
 api.mockResolvedValueOnce({packages:[],latest});const v=view();await flushPromises()
 expect(v.find('[data-package-choice]').exists()).toBe(false)
 for(const item of latest)expect(v.get(`[data-package-answer="${item.stage}"]`).text()).toBe(item.answer)
 expect(v.get('[data-action="submit-package"]').element.disabled).toBe(false)
 api.mockResolvedValueOnce({packages:[record()],latest});await v.get('[data-action="submit-package"]').trigger('click');await flushPromises()
 const body=api.mock.calls.at(-1)[1].body;expect(body.expectedLatest).toEqual(Object.fromEntries(latest.map(item=>[item.stage,item.messageId])));expect(body).not.toHaveProperty('selections')
})
it('upserts a private teacher draft and publishes current textarea only with a decision',async()=>{
 api.mockResolvedValueOnce({packages:[record({reviewDraft:{comment:'暫存中',version:2}})],students:[],latest:[]})
 const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises()
 expect(v.get('textarea').element.value).toBe('暫存中');await v.get('textarea').setValue('繼續修訂');api.mockResolvedValueOnce({packages:[record({reviewDraft:{comment:'繼續修訂',version:3}})],latest:[]});await v.get('[data-action="save-package-comment"]').trigger('click');await flushPromises()
 expect(api.mock.calls.at(-1)).toEqual([base+'/p1/draft',expect.objectContaining({method:'PUT',body:{comment:'繼續修訂',expectedVersion:2}})]);expect(v.find('.package-review-event').exists()).toBe(false);expect(v.get('textarea').element.value).toBe('繼續修訂')
 await v.get('[data-package-phase-tab="illnessCourse"]').trigger('click');expect(v.get('textarea').element.value).toBe('繼續修訂');await v.get('textarea').setValue('直接發布最新內容');api.mockResolvedValueOnce({packages:[record({status:'accepted'})]});await v.get('[data-action="accept-package"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[1].body).toMatchObject({comment:'直接發布最新內容',expectedDraftVersion:3})
})

it('blocks a missing or unsuccessful latest attempt and preserves request identity after a transport failure',async()=>{
 api.mockResolvedValueOnce({packages:[],latest:choices.map((c,i)=>i===3?{...c,isEligible:false,status:'failed'}:c)})
 const v=view();await flushPromises();expect(v.get('[data-action="submit-package"]').element.disabled).toBe(true);expect(v.get('[data-package-incomplete="psychosocial"]').text()).toContain('重試')
 await v.setProps({active:false});api.mockResolvedValueOnce({packages:[],latest:choices});await v.setProps({active:true});await flushPromises();api.mockRejectedValueOnce(new Error('連線失敗'));await v.get('[data-action="submit-package"]').trigger('click');await flushPromises();const body=api.mock.calls.at(-1)[1].body
 api.mockResolvedValueOnce({packages:[record()],latest:choices});await v.get('[data-action="submit-package"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[1].body).toEqual(body);expect(v.get('[data-action="submit-package"]').element.disabled).toBe(true)
})
it('refreshes preview after revising A only and preserves older official snapshots',async()=>{
 const first=record({status:'returned'});api.mockResolvedValueOnce({packages:[first],latest:choices});const v=view();await flushPromises();await v.setProps({active:false})
 const newest=choices.map((c,i)=>i===0?{...c,messageId:'new-A',number:9,answer:'修改後A原文'}:c);api.mockResolvedValueOnce({packages:[first],latest:newest});await v.setProps({active:true});await flushPromises()
 expect(v.get('[data-package-answer="premorbid"]').text()).toBe('修改後A原文');expect(v.get('[data-package-stage="premorbid"]').text()).toContain('premorbid 合成作答');api.mockResolvedValueOnce({packages:[first,record({id:'p2',version:2})],latest:newest});await v.get('[data-action="submit-package"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[1].body).toMatchObject({expectedPreviousId:'p1',expectedLatest:{premorbid:'new-A',illnessCourse:'m1',functionalAssessment:'m2',psychosocial:'m3'}})
})
it('keeps conflicting teacher draft edits visible and does not expose draft controls to students',async()=>{
 api.mockResolvedValueOnce({packages:[record({reviewDraft:{comment:'已暫存',version:2}})]});const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises();await v.get('textarea').setValue('本頁修改');api.mockRejectedValueOnce(new Error('評語已有新版本'));await v.get('[data-action="save-package-comment"]').trigger('click');await flushPromises();expect(v.get('textarea').element.value).toBe('本頁修改');expect(v.get('[role="alert"]').text()).toContain('新版本')
 api.mockResolvedValueOnce({packages:[record({reviewDraft:{comment:'不得顯示的暫存',version:2}})],latest:choices});const student=view();await flushPromises();expect(student.text()).not.toContain('不得顯示的暫存');expect(student.find('textarea').exists()).toBe(false)
})

it('retains a loaded or unsaved comment when the parent adopts the already selected student and confirms reload discard',async()=>{
 api.mockResolvedValueOnce({packages:[record({reviewDraft:{comment:'已儲存的評語',version:2}})],students:[{id:'student',displayName:'合成學生'}]});const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises()
 await v.setProps({studentId:'student'});expect(v.get('textarea').element.value).toBe('已儲存的評語')
 await v.get('textarea').setValue('本頁未保存的修改');api.mockRejectedValueOnce(new Error('版本衝突'));await v.get('[data-action="save-package-comment"]').trigger('click');await flushPromises();window.confirm.mockReturnValueOnce(false);await v.get('[role="alert"] button').trigger('click');await flushPromises();expect(v.get('textarea').element.value).toBe('本頁未保存的修改')
})

it('prefills an unpublished legacy comment as an editable draft without adding a history item',async()=>{
 api.mockResolvedValueOnce({packages:[record({reviewDraft:{comment:'舊暫存評語',version:0}})],students:[]})
 const v=view({review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises();expect(v.get('textarea').element.value).toBe('舊暫存評語');expect(v.find('.package-review-event').exists()).toBe(false)
 await v.get('textarea').setValue('覆蓋後的評語');api.mockResolvedValueOnce({packages:[record({reviewDraft:{comment:'覆蓋後的評語',version:1}})]});await v.get('[data-action="save-package-comment"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[1].body).toEqual({comment:'覆蓋後的評語',expectedVersion:0});expect(v.get('textarea').element.value).toBe('覆蓋後的評語');expect(v.find('.package-review-event').exists()).toBe(false)
})
