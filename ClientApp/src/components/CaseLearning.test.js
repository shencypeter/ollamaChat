import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import CaseLearningStatistics from './CaseLearningStatistics.vue'
import CaseLearningHistory from './CaseLearningHistory.vue'
import CaseLearningExportButton from './CaseLearningExportButton.vue'
import CaseStudentDraftHistory from './CaseStudentDraftHistory.vue'
import CaseAnalysisChat from './CaseAnalysisChat.vue'
import {onBeforeRouteUpdate} from 'vue-router'
vi.mock('../api',()=>({api:vi.fn()}))
vi.mock('vue-router',()=>({onBeforeRouteLeave:vi.fn(),onBeforeRouteUpdate:vi.fn()}))
const assignment='11111111-1111-1111-1111-111111111111',student='22222222-2222-2222-2222-222222222222',message='33333333-3333-3333-3333-333333333333',previous='44444444-4444-4444-4444-444444444444'
const course={id:'c',courseRole:'teacher'},stages=['premorbid','illnessCourse','functionalAssessment','psychosocial'].map((stage,i)=>({stage,versionCount:i+2,analyzedVersionCount:i+1}))
const stats=()=>({assignmentId:assignment,assignmentTitle:'第一份作業',summary:{enrolled:4,missing:1,handed:2,pendingReview:1,returned:1,completed:1},students:[{id:student,displayName:'合成學生',studentNumber:'S001',status:'returned',formalSubmissionCount:2,returnCount:1,stages:stages.map(s=>({...s,latestAnalysis:{messageId:message,number:2,modelName:'test-model',identified:1,total:2,percentage:50}})),totalVersionCount:14,analyzedVersionCount:10,draftVersionCount:4,lastUpdatedAt:'2026-12-01T00:00:00Z'}],page:1,pageSize:20,total:21,hasMore:true})
const history=()=>({student:{id:student,displayName:'合成學生',studentNumber:'S001',isEnrolled:true},assignmentId:assignment,assignmentTitle:'第一份作業',stages,events:['submitted','accepted','returned','resubmitted'].map((kind,i)=>({id:'event'+i,kind,packageId:previous,formalVersion:i===3?2:1,at:`2026-12-01T0${i}:00:00Z`,reviewerName:i===1?'合成教師':null})),analyses:[{id:message,stage:'premorbid',number:2,status:'completed',createdAt:'2026-12-01T00:00:00Z',completedAt:'2026-12-01T00:00:05Z',modelName:'new-model',modelProfile:'qwen',ruleVersion:2,promptVersion:'v2',coverage:{identified:0,total:2,percentage:0},contentRelation:'unchanged',comparedMessageId:previous,comparedNumber:1,modelChanged:true},{id:previous,stage:'premorbid',number:1,status:'failed',trashedAt:'2026-12-01',coverage:null,contentRelation:'initial'}],page:1,pageSize:20,total:2,hasMore:false})
let wrappers=[]
const links={props:['to'],template:'<a :data-target="JSON.stringify(to)"><slot/></a>'}
function view(component,props={}){const v=mount(component,{attachTo:document.body,props:{course,assignmentId:assignment,enabled:true,...props},global:{stubs:{RouterLink:links}}});wrappers.push(v);return v}
beforeEach(()=>{auth.user={id:'teacher'};experience.student=false;api.mockReset();vi.spyOn(window,'confirm').mockReturnValue(true)})
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks()})
it('exports all pages using the last applied class filters rather than unsent form edits',async()=>{
 api.mockResolvedValue(stats());const v=view(CaseLearningStatistics);await flushPromises()
 const query=()=>new URL(v.getComponent(CaseLearningExportButton).props('endpoint'),'https://test.invalid').searchParams
 expect(Object.fromEntries(query())).toEqual({search:'',status:'hasSubmission',assignmentId:assignment})
 await v.get('[data-learning-search]').setValue('  S001  ');await v.get('[data-learning-status]').setValue('returned')
 expect(Object.fromEntries(query())).toEqual({search:'',status:'hasSubmission',assignmentId:assignment})
 await v.get('form').trigger('submit');await flushPromises();expect(Object.fromEntries(query())).toEqual({search:'S001',status:'returned',assignmentId:assignment})
 await v.findAll('.learning-pagination button')[1].trigger('click');await flushPromises();expect(query().has('page')).toBe(false);expect(query().has('pageSize')).toBe(false)
 await v.get('[data-learning-group="missing"]').trigger('click');await flushPromises();expect(query().get('status')).toBe('missing');expect(query().get('search')).toBe('S001')
})
it('exports the individual full ABCD history with an exact student and assignment scope',async()=>{
 api.mockResolvedValue(history());const v=view(CaseLearningHistory,{studentId:student});await flushPromises()
 const button=v.getComponent(CaseLearningExportButton),url=new URL(button.props('endpoint'),'https://test.invalid')
 expect(url.pathname).toBe('/courses/c/case-analysis/learning-export');expect(Object.fromEntries(url.searchParams)).toEqual({studentId:student,assignmentId:assignment});expect(button.props('description')).toContain('全部 A／B／C／D')
 await v.setProps({enabled:false});await flushPromises();expect(v.findComponent(CaseLearningExportButton).exists()).toBe(false)
})
it.each([[CaseLearningStatistics,403],[CaseLearningStatistics,404],[CaseLearningHistory,403],[CaseLearningHistory,404]])('clears displayed learner metadata when export loses scope (%s, %s)',async(component,status)=>{
 api.mockImplementation(async path=>{if(path.includes('/learning-export'))throw Object.assign(new Error('匯出權限或作業範圍已失效'),{status});return component===CaseLearningStatistics?stats():history()})
 const v=view(component,{studentId:student});await flushPromises();expect(v.text()).toContain('合成學生')
 await v.get('[data-learning-export-button]').trigger('click');await flushPromises()
 expect(v.text()).not.toContain('合成學生');expect(v.find('[data-learning-student]').exists()).toBe(false);expect(v.find('[data-analysis-version]').exists()).toBe(false);expect(v.find('[data-learning-timeline]').exists()).toBe(false)
 expect(v.get('[data-learning-export-button]').element.disabled).toBe(true);expect(v.get('[role=alert]').text()).toContain('匯出權限或作業範圍已失效')
})
it('renders isolated class counts and explicit overlap without student-body or model requests, and pages server results',async()=>{
 api.mockResolvedValue(stats());const v=view(CaseLearningStatistics);await flushPromises()
 expect(api.mock.lastCall[0]).toContain('status=hasSubmission');expect(v.get('[data-learning-group="hasSubmission"]').text()).toContain('3 人');expect(v.get('[data-learning-group="missing"]').text()).toContain('1 人');expect(v.get('[data-learning-group="hasSubmission"]').attributes('aria-pressed')).toBe('true')
 expect(v.get('[data-summary="handed"]').text()).toBe('2');expect(v.text()).toContain('已繳交＝待審閱＋已完成');expect(v.text()).toContain('含已刪除');expect(v.text()).toContain('1/2 · 50%');expect(v.text()).toContain('可能不是最新作答')
 const link=JSON.parse(v.get('[data-learning-student] a').attributes('data-target'));expect(link.query).toMatchObject({assignment,caseView:'history',student})
 await v.get('[data-learning-search]').setValue(' S001 ');await v.get('form').trigger('submit');await flushPromises();expect(api.mock.lastCall[0]).toContain('search=S001');expect(api.mock.lastCall[0]).toContain('assignmentId='+assignment)
 await v.findAll('.learning-pagination button')[1].trigger('click');await flushPromises();expect(api.mock.lastCall[0]).toContain('page=2');expect(api.mock.calls.every(([p,o])=>p.includes('/learning-statistics?')&&!o.method)).toBe(true)
})
it('switches the whole roster group before pagination, keeps search and resets the status and page',async()=>{
 const missing={...stats().students[0],id:previous,displayName:'合成尚未繳交學生',status:'missing',formalSubmissionCount:0,returnCount:0,totalVersionCount:14,draftVersionCount:14}
 api.mockImplementation(async path=>{const query=new URL(path,'https://test.invalid').searchParams;return {...stats(),students:query.get('status')==='missing'?[missing]:stats().students,total:query.get('status')==='missing'?1:21,hasMore:query.get('status')!=='missing'}})
 const v=view(CaseLearningStatistics);await flushPromises();expect(v.text()).toContain('已退回');expect(v.text()).toContain('至少正式繳交過一次')
 await v.findAll('.learning-pagination button')[1].trigger('click');await flushPromises();expect(api.mock.lastCall[0]).toContain('page=2')
 await v.get('[data-learning-search]').setValue(' S001 ');await v.get('[data-learning-status]').setValue('returned')
 await v.get('[data-learning-group="missing"]').trigger('click');await flushPromises()
 const query=new URL(api.mock.lastCall[0],'https://test.invalid').searchParams;expect(Object.fromEntries(query)).toMatchObject({page:'1',status:'missing',search:'S001',assignmentId:assignment})
 expect(v.get('[data-learning-group="missing"]').attributes('aria-pressed')).toBe('true');expect(v.find('[data-learning-status]').exists()).toBe(false);expect(v.get('[data-learning-student]').text()).toContain('合成尚未繳交學生');expect(v.get('[data-learning-student]').text()).toContain('0 次／0 次');expect(v.text()).toContain('未正式繳交的作答版本 14')
 expect(v.get('[data-learning-search]').element.value).toBe(' S001 ');expect(v.text()).toContain('全班人數')
 await v.get('[data-learning-group="hasSubmission"]').trigger('click');await flushPromises();expect(api.mock.lastCall[0]).toContain('status=hasSubmission');expect(v.get('[data-learning-status]').element.value).toBe('all');expect(v.get('[data-learning-student]').text()).toContain('已退回')
 expect(api.mock.calls.every(([path,options])=>path.includes('/learning-statistics?')&&!options.method)).toBe(true)
})
it('discards the prior group response and resets grouping when assignment changes',async()=>{
 let resolve;api.mockImplementationOnce(()=>new Promise(r=>resolve=r)).mockResolvedValue({...stats(),students:[],total:0,hasMore:false})
 const v=view(CaseLearningStatistics);await flushPromises();await v.get('[data-learning-group="missing"]').trigger('click');await flushPromises()
 resolve(stats());await flushPromises();expect(v.find('[data-learning-student]').exists()).toBe(false);expect(v.text()).toContain('尚未繳交作業的名單中沒有符合條件的學生')
 await v.setProps({assignmentId:previous});await flushPromises();expect(api.mock.lastCall[0]).toContain('status=hasSubmission');expect(api.mock.lastCall[0]).toContain('assignmentId='+previous);expect(v.get('[data-learning-group="hasSubmission"]').attributes('aria-pressed')).toBe('true')
})
it('explains package-only formal counts without exposing the retired single-phase entry',async()=>{
 api.mockResolvedValue({...stats(),assignmentId:null,assignmentTitle:null});const v=view(CaseLearningStatistics,{assignmentId:undefined});await flushPromises();expect(v.text()).toContain('以 ABCD 整份繳交計算');expect(v.text()).not.toContain('舊版正式繳交');expect(api.mock.lastCall[0]).not.toContain('assignmentId=')
})
it('clears statistics on scope or permission changes and rejects late responses',async()=>{
 let resolve;api.mockImplementationOnce(()=>new Promise(r=>resolve=r)).mockResolvedValue(stats());const v=view(CaseLearningStatistics);await flushPromises();await v.setProps({assignmentId:previous});await flushPromises();expect(api.mock.lastCall[0]).toContain('assignmentId='+previous)
 await v.setProps({enabled:false});resolve(stats());await flushPromises();expect(v.text()).not.toContain('合成學生');expect(v.find('[data-learning-statistics]').exists()).toBe(false)
})
it.each([CaseLearningStatistics,CaseLearningHistory])('forgets learner data on pagehide and reauthorizes BFcache restoration',async component=>{
 api.mockResolvedValue(component===CaseLearningStatistics?stats():history());const v=view(component,{studentId:student});await flushPromises();expect(v.text()).toContain('合成學生')
 window.dispatchEvent(new Event('pagehide'));await flushPromises();expect(v.text()).not.toContain('合成學生')
 api.mockRejectedValueOnce(Object.assign(new Error('權限已撤銷'),{status:403}));const event=new Event('pageshow');Object.defineProperty(event,'persisted',{value:true});window.dispatchEvent(event);await flushPromises();expect(v.text()).toContain('權限已撤銷');expect(v.text()).not.toContain('合成學生')
})
it.each(['student','ta'])('does not fetch class or individual data for %s even with enabled payload',async role=>{
 view(CaseLearningStatistics,{course:{id:'c',courseRole:role}});view(CaseLearningHistory,{course:{id:'c',courseRole:role},studentId:student});await flushPromises();expect(api).not.toHaveBeenCalled()
})
it('shows immutable formal events, model metadata and zero vs unfinished; fetches only clicked Diff pair',async()=>{
 api.mockImplementation(async p=>p.includes('/compare?')?{revisions:[{id:previous,label:'#1',content:'相同合成文字'},{id:message,label:'#2',content:'相同合成文字'}]}:history());const v=view(CaseLearningHistory,{studentId:student});await flushPromises()
 expect(v.text()).toContain('0/2 · 0%');expect(v.text()).toContain('尚未分析');expect(v.text()).toContain('相同內容再次送出／分析');expect(v.text()).not.toContain('new-model');expect(api).toHaveBeenCalledTimes(1)
 await v.get('[aria-label="作答 #2 分析資訊"]').trigger('click');await flushPromises();expect(document.querySelector('[data-learning-model-tooltip]').textContent).toContain('new-model');document.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape'}));await flushPromises()
 const button=v.findAll('[data-analysis-version] button').find(b=>b.text().startsWith('比較'));button.element.focus();await button.trigger('click');await flushPromises();expect(api.mock.lastCall[0]).toContain(`left=${previous}&right=${message}&assignmentId=${assignment}`);expect(v.get('dialog').attributes('open')).toBeDefined();expect(v.text()).toContain('兩個版本內容相同。')
 await v.get('[aria-label="關閉作答版本比較"]').trigger('click');expect(document.activeElement).toBe(button.element)
 const deleted=JSON.parse(v.get(`[data-analysis-version="${previous}"] a`).attributes('data-target'));expect(deleted.query).toMatchObject({assignment,message:previous,trashed:'true'})
 expect(api.mock.calls.every(([,o])=>!o.method)).toBe(true)
})
it('replaces the formal event list with timeline details and preserves every scoped submission link',async()=>{
 const result=history();result.events[2].comment='合成退回原因\n請補充資料';result.events[3].packageId=message
 result.timeline={firstAttemptAt:'2026-11-21T00:00:00Z',lastAttemptAt:'2026-12-01T00:00:00Z',buckets:[{stage:'premorbid',firstAttemptAt:'2026-11-21T00:00:00Z',lastAttemptAt:'2026-11-21T00:00:00Z',count:1}]}
 api.mockImplementation(async()=>structuredClone(result));const v=view(CaseLearningHistory,{studentId:student});await flushPromises()
 expect(v.find('[aria-label="正式繳交時間序列"]').exists()).toBe(false);expect(v.find('[data-learning-event]').exists()).toBe(false)
 const markers=v.findAll('[data-timeline-event-marker]');expect(markers).toHaveLength(4)
 expect(markers.map(el=>el.attributes('data-event-kind'))).toEqual(['submitted','accepted','returned','resubmitted'])
 for(const [i,marker] of markers.entries()){
  await marker.trigger('click');await flushPromises();expect(v.findAll('[data-learning-event]')).toHaveLength(1)
  const row=v.get('[data-learning-event]');expect(row.attributes('data-learning-event')).toBe(result.events[i].kind)
  expect(JSON.parse(row.get('a').attributes('data-target'))).toEqual({path:'/courses/c',query:{section:'case-analysis',caseView:'package',student,package:result.events[i].packageId,assignment}})
  if(i===1)expect(row.text()).toContain('合成教師');if(i===2)expect(row.text()).toContain('合成退回原因\n請補充資料')
 }
 expect(v.get('[data-learning-event="resubmitted"]').text()).toContain('第 2 版');expect(api).toHaveBeenCalledTimes(1)
 await v.get('[data-history-stage="illnessCourse"]').trigger('click');await flushPromises();expect(v.findAll('[data-learning-event]')).toHaveLength(1);expect(v.get('[data-learning-event]').attributes('data-learning-event')).toBe('resubmitted')
 await v.setProps({enabled:false});await flushPromises();expect(v.find('[data-learning-event]').exists()).toBe(false)
})
it('renders zero-denominator coverage as inapplicable and discards a late comparison after permission revocation',async()=>{
 const result=history();result.analyses[0].coverage={identified:0,total:0,percentage:null};result.analyses[0].modelChanged=null
 let resolve;api.mockImplementation(p=>p.includes('/compare?')?new Promise(r=>resolve=r):Promise.resolve(result));const v=view(CaseLearningHistory,{studentId:student});await flushPromises();expect(v.text()).toContain('0/0 · 不適用');expect(v.text()).not.toContain('模型紀錄相同');expect(v.text()).not.toContain('模型紀錄不同')
 await v.findAll('[data-analysis-version] button').find(b=>b.text().startsWith('比較')).trigger('click');await v.setProps({enabled:false});resolve({revisions:[{id:previous,label:'#1',content:'不可回填的舊資料'},{id:message,label:'#2',content:'不可回填的舊資料'}]});await flushPromises();expect(v.text()).not.toContain('不可回填的舊資料');expect(v.find('dialog[open]').exists()).toBe(false)
})
it('changes history stages locally while retaining the header and discarding a slower prior stage',async()=>{
 let resolveB;api.mockImplementation(path=>path.includes('stage=illnessCourse')?new Promise(r=>resolveB=r):Promise.resolve(history()))
 const v=view(CaseLearningHistory,{studentId:student});await flushPromises();const heading=v.get('h3').element
 await v.get('[data-history-stage="illnessCourse"]').trigger('click');await flushPromises();expect(v.get('h3').element).toBe(heading);expect(v.text()).toContain('合成學生');expect(v.find('[data-analysis-version]').exists()).toBe(false);expect(api.mock.lastCall[0]).toContain('stage=illnessCourse&page=1')
 await v.get('[data-history-stage="psychosocial"]').trigger('click');await flushPromises();expect(v.get('[data-history-stage="psychosocial"]').attributes('aria-pressed')).toBe('true');expect(api.mock.lastCall[0]).toContain('stage=psychosocial')
 resolveB({...history(),analyses:[{...history().analyses[0],id:'late-wrong-stage'}]});await flushPromises();expect(v.find('[data-analysis-version="late-wrong-stage"]').exists()).toBe(false);expect(v.get('h3').element).toBe(heading);expect(v.findAll('.history-phases a')).toHaveLength(0)
 expect(api.mock.calls.every(([path])=>path.includes(`/learning-history/${student}?`)&&path.includes('assignmentId='+assignment))).toBe(true)
})
it.each([401,403,404])('clears retained history data if a stage request loses access (%s)',async status=>{
 api.mockResolvedValueOnce(history()).mockRejectedValue(Object.assign(new Error('無法查閱此歷程'),{status}));const v=view(CaseLearningHistory,{studentId:student});await flushPromises()
 await v.get('[data-timeline-event-marker]').trigger('click');expect(v.find('[data-learning-event]').exists()).toBe(true)
 await v.get('[data-history-stage="illnessCourse"]').trigger('click');await flushPromises();expect(v.text()).not.toContain('合成學生');expect(v.find('[data-learning-event]').exists()).toBe(false);expect(v.text()).toContain('無法查閱此歷程')
})
it('closes a deep-linked original version when switching stage without requesting it in the wrong stage',async()=>{
 api.mockImplementation(path=>Promise.resolve(path.includes('/records/')?{sessions:[]}:history()));const v=view(CaseLearningHistory,{studentId:student,initialMessageId:message});await flushPromises();expect(api.mock.calls.some(([path])=>path.includes('/records/'))).toBe(true)
 await v.get('[data-history-stage="illnessCourse"]').trigger('click');await flushPromises();expect(v.findComponent(CaseStudentDraftHistory).exists()).toBe(false);expect(api.mock.calls.some(([path])=>path.includes('/records/')&&path.includes('illnessCourse'))).toBe(false)
 await v.get('[data-history-stage="premorbid"]').trigger('click');await flushPromises();expect(v.findComponent(CaseStudentDraftHistory).exists()).toBe(false)
})
it('seeks an exact deleted version and never substitutes latest when the target is missing',async()=>{
 api.mockResolvedValue({sessions:[{id:'session',messages:[{id:previous,role:'user',content:'不可替代的最新作答',status:'completed'}]}]});const v=view(CaseStudentDraftHistory,{studentId:student,stage:'premorbid',initialMessageId:message,initialTrashed:true});await flushPromises()
 expect(api.mock.lastCall[0]).toContain(`trashed=true&target=${message}&assignmentId=${assignment}`);expect(v.text()).toContain('找不到可存取的指定作答版本');expect(v.text()).not.toContain('不可替代的最新作答')
})
it('opens statistics directly without roster or body loads and keeps scope in every request',async()=>{
 const config={enabled:true,canChat:true,canReview:true,canReviewFormal:true,canReviewDrafts:true,stages:stages.map((s,i)=>({key:s.stage,label:'ABCD'[i]+' 階段'}))}
 api.mockImplementation(async p=>p.includes('/assignments')?{assignments:[{id:assignment,title:'第一份作業',canWrite:true}]}:p.includes('/learning-statistics')?stats():config)
 const v=view(CaseAnalysisChat,{navigation:{assignment,caseView:'statistics'}});await flushPromises();expect(v.find('[data-learning-statistics]').exists()).toBe(true);expect(v.find('[data-review-student-select]').exists()).toBe(false);expect(api.mock.calls.filter(([p])=>!p.includes('/assignments')).every(([p])=>p.includes('assignmentId='+assignment))).toBe(true);expect(api.mock.calls.some(([p])=>/\/records|\/packages|\/stages/.test(p))).toBe(false)
 await v.get('[data-case-assignment]').setValue('');expect(v.emitted('navigate').at(-1)[0]).toEqual({section:'case-analysis',caseView:'statistics'})
 const guard=onBeforeRouteUpdate.mock.calls.at(-1)[0];expect(guard({params:{courseId:'c'},query:{section:'case-analysis',assignment:previous}},{params:{courseId:'c'},query:{section:'case-analysis',assignment}})).toBe(true)
})
it('protects unsent answers when changing assignment and rejects malformed scope before loading data',async()=>{
 const config={enabled:true,canChat:true,canReview:false,stages:stages.map((s,i)=>({key:s.stage,label:'ABCD'[i]+' 階段'}))}
 api.mockImplementation(async p=>p.includes('/assignments')?{assignments:[{id:assignment,title:'作業一',canWrite:true}]}:p.includes('/stages/')?{sessions:[],activeSessionId:null}:p.includes('/packages')?{packages:[],latest:[]}:config)
 const v=view(CaseAnalysisChat,{course:{id:'c',courseRole:'student'},navigation:{assignment}});await flushPromises();await v.get('textarea').setValue('不可遺失的未送作答')
 const guard=onBeforeRouteUpdate.mock.calls.at(-1)[0],from={params:{courseId:'c'},query:{section:'case-analysis',assignment}},to={...from,query:{...from.query,assignment:previous}}
 window.confirm.mockReturnValueOnce(false);expect(guard(to,from)).toBe(false);expect(v.get('textarea').element.value).toBe('不可遺失的未送作答');expect(api.mock.calls.some(([p])=>p.includes('assignmentId='+previous))).toBe(false)
 const count=api.mock.calls.length;const invalid=view(CaseAnalysisChat,{navigation:{assignment:''}});await flushPromises();expect(api.mock.calls.length).toBe(count);expect(invalid.text()).toContain('作業連結格式無效')
})
