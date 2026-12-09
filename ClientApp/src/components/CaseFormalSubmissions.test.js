import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import CaseFormalSubmissions from './CaseFormalSubmissions.vue'
import PhaseAnnotatedAnswer from './PhaseAnnotatedAnswer.vue'
import AnswerRevisionDiff from './AnswerRevisionDiff.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
const base='/courses/c/case-analysis/submissions'
const snapshot=(extra={})=>({id:'f1',studentId:'student',studentName:'合成學生',stage:'premorbid',version:1,status:'submitted',submittedAt:'2026-11-20T00:00:00Z',analysisMessageId:'u1',answer:'合成答案',feedback:'合成回饋',annotations:[],...extra})
let wrappers=[]
it('makes legacy single-stage snapshots explicitly read only without any phase writes',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot()]});const v=view({readOnly:true,review:true,course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true,canChat:true}});await flushPromises();expect(v.get('[data-submission]').exists()).toBe(true);expect(v.find('textarea').exists()).toBe(false);expect(v.find('[data-action="accept-formal"]').exists()).toBe(false)
})
function view(extra={}){const v=mount(CaseFormalSubmissions,{props:{course:{id:'c',courseRole:'student'},config:{canChat:true,canSubmitFormal:true},stage:'premorbid',selectedRound:{id:'u1',status:'completed',content:'合成答案'},...extra}});wrappers.push(v);return v}
beforeEach(()=>{experience.student=false;auth.user=null;vi.spyOn(window,'confirm').mockReturnValue(true);api.mockReset().mockResolvedValue({submissions:[],assignments:[]})})
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks()})

it.each(['teacher','student'])('keeps legacy formal classification coverage on the selected immutable version for %s',async role=>{
 const source='合成原文',rules=['A1','A1a','A1b'].map(code=>({code,phase:'A',label:code,enabled:true}))
 const previous=snapshot({answer:source,ruleSnapshot:rules,annotations:[{annotationId:'saved',start:0,end:source.length,text:source,codes:['A1a'],status:'unverified'}]})
 const latest=snapshot({id:'f2',version:2,answer:source,ruleSnapshot:rules.slice(0,2),annotations:[]})
 api.mockResolvedValueOnce({submissions:[previous,latest],students:[{id:'student',displayName:'合成學生'}],assignments:[]})
 const v=view({course:{id:'c',courseRole:role},review:role==='teacher',readOnly:true,historyOnly:true,studentId:'student',initialSubmissionId:'f1',config:{canChat:true,canReviewFormal:true,classifications:[{code:'A9',phase:'A',label:'目前分類',enabled:true}]}});await flushPromises()
 const badge=()=>v.get('[data-submission] [data-answer-stage-heading] [data-classification-coverage="A"]')
 expect(badge().attributes('data-analysis-state')).toBe('analyzed');expect(badge().text()).toBe('1/3')
 await v.get('.formal-version-select select').setValue('f2');expect(badge().attributes('data-analysis-state')).toBe('analyzed');expect(badge().text()).toBe('0/2')
 expect(api).toHaveBeenCalledTimes(1);expect(api.mock.calls.every(([,options])=>!options?.method||options.method==='GET')).toBe(true)
})
it.each(['teacher','ta'])('hides student submission reminders in personal teaching practice (%s)',async role=>{
 const v=view({course:{id:'c',courseRole:role},config:{canChat:true,isPractice:true}});await flushPromises();expect(v.find('.formal-submissions').exists()).toBe(false);expect(v.text()).not.toMatch(/尚.*正式繳交|正式繳交與版本/);expect(api).not.toHaveBeenCalled()
})
it('does not enable formal submission when the existing version envelope failed to load',async()=>{
 api.mockRejectedValueOnce(new Error('載入失敗'));const v=view();await flushPromises();expect(v.get('[role="alert"]').text()).toContain('載入失敗');expect(v.get('[data-action="submit-formal"]').element.disabled).toBe(true)
})
it('confirms an immutable selected analysis with its assignment and keeps retry identity after ambiguous failure',async()=>{
 api.mockResolvedValueOnce({submissions:[],assignments:[{id:'assignment',title:'合成個人作業'}]});const v=view();await flushPromises();await v.get('.assignment-select select').setValue('assignment')
 window.confirm.mockReturnValueOnce(false);await v.get('[data-action="submit-formal"]').trigger('click');expect(api.mock.calls.filter(([,o])=>o?.method==='POST')).toHaveLength(0)
 api.mockRejectedValueOnce(new TypeError('連線中斷'));await v.get('[data-action="submit-formal"]').trigger('click');await flushPromises();expect(v.get('[role="alert"]').text()).toContain('連線中斷')
 const body=api.mock.calls.at(-1)[1].body;expect(body).toEqual({requestId:expect.stringMatching(/^[0-9a-f-]{36}$/),messageId:'u1',assignmentId:'assignment',expectedPreviousId:null})
 api.mockResolvedValueOnce({submissions:[snapshot()],assignments:[]});await v.get('[data-action="submit-formal"]').trigger('click');await flushPromises()
 expect(api.mock.calls.at(-1)[1].body).toEqual(body);expect(v.get('[data-submission="f1"]').text()).toContain('第 1 版');expect(v.get('[data-action="submit-formal"]').element.disabled).toBe(true)
 expect(v.emitted('loaded').at(-1)[0].submissions[0].answer).toBe('合成答案')
})
it('submits only the selected completed snapshot while preserving separate unsent edits',async()=>{
 const v=view({draft:'變更後答案'});await flushPromises();expect(v.get('[data-formal-draft-warning]').text()).toContain('不會一起繳交');expect(v.get('[data-action="submit-formal"]').element.disabled).toBe(false)
 await v.setProps({draft:'合成答案'});expect(v.get('[data-action="submit-formal"]').element.disabled).toBe(false)
 await v.setProps({draft:'合成答案 '});expect(v.get('[data-action="submit-formal"]').element.disabled).toBe(false)
 await v.setProps({draft:'',selectedRound:{id:'u1',status:'failed',content:'合成答案'}});expect(v.get('[data-action="submit-formal"]').element.disabled).toBe(true)
 await v.setProps({selectedRound:{id:'u1',status:'completed',content:'合成答案',trashedAt:'2026-11-20'}});expect(v.get('[data-action="submit-formal"]').element.disabled).toBe(true)
})
it('sends the selected version directly without linking an assignment or including unsent text',async()=>{
 api.mockResolvedValueOnce({submissions:[],assignments:[{id:'a',title:'本課其他測驗'}]});const v=view({selectedNumber:7,draft:'尚未送出的不同草稿'});await flushPromises();expect(v.get('[data-formal-selected-answer]').text()).toContain('#7');expect(v.get('.assignment-link-option').attributes('open')).toBeUndefined()
 api.mockResolvedValueOnce({submissions:[snapshot()]});await v.get('[data-action="submit-formal"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[1].body).toMatchObject({messageId:'u1',assignmentId:null});expect(api.mock.calls.at(-1)[1].body).not.toHaveProperty('content');expect(window.confirm).toHaveBeenCalledWith(expect.stringContaining('作答 #7'));expect(v.props('draft')).toBe('尚未送出的不同草稿')
})
it('clears an unavailable assignment after refresh so a rejected link cannot trap subsequent submissions',async()=>{
 api.mockResolvedValueOnce({submissions:[],assignments:[{id:'closed',title:'即將關閉的作業'}]});const v=view();await flushPromises();await v.get('.assignment-select select').setValue('closed')
 api.mockRejectedValueOnce(new Error('所選作業已截止'));await v.get('[data-action="submit-formal"]').trigger('click');await flushPromises()
 api.mockResolvedValueOnce({submissions:[],assignments:[]});await v.get('[role="alert"] button').trigger('click');await flushPromises();expect(v.find('.assignment-select').exists()).toBe(false)
 api.mockResolvedValueOnce({submissions:[snapshot()],assignments:[]});await v.get('[data-action="submit-formal"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[1].body.assignmentId).toBeNull()
})
it.each([{course:{id:'c',courseRole:'teacher'}},{course:{id:'c',courseRole:'ta'}},{config:{canChat:true,canSubmitFormal:false}},{config:{canChat:true,isPractice:true}},{config:{canChat:false}}])('keeps practice and unavailable membership out of formal writes (%j)',async extra=>{
 const v=view(extra);await flushPromises();expect(v.find('[data-action="submit-formal"]').exists()).toBe(false)
})
it('makes student experience read only even if a permissive config arrives',async()=>{
 experience.student=true;const v=view();await flushPromises();expect(v.find('[data-action="submit-formal"]').exists()).toBe(false)
})
it('uses the latest returned version as the explicit predecessor and retains older immutable snapshots',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot({id:'old',status:'returned',returnReason:'舊理由',version:1}),snapshot({id:'latest',status:'returned',returnReason:'補充依據',returnedAt:'2026-11-20T01:00:00Z',version:2})]});const v=view();await flushPromises()
 expect(v.get('.formal-version-select select').element.value).toBe('latest');expect(v.get('[data-submission]').text()).toContain('補充依據');expect(v.get('.formal-snapshot>h4').text()).toBe(new Date('2026-11-20T00:00:00Z').toLocaleString('zh-TW'));expect(v.get('.formal-snapshot').text()).toContain('第 2 版')
 await v.get('.formal-version-select select').setValue('old');expect(v.get('[data-submission]').text()).toContain('舊理由')
 api.mockResolvedValueOnce({submissions:[snapshot({id:'v3',version:3})]});await v.get('[data-action="submit-formal"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)[1].body.expectedPreviousId).toBe('latest')
})
it('returns only the current formal version with a required reason and keeps teacher annotations on the snapshot catalog',async()=>{
 const catalog=[{code:'A1a',phase:'A',label:'快照名稱'}];api.mockResolvedValueOnce({submissions:[snapshot({ruleSnapshot:catalog})]})
 const v=view({course:{id:'c',courseRole:'teacher'},config:{canReview:true},review:true});await flushPromises();expect(v.getComponent(PhaseAnnotatedAnswer).props('classifications')).toEqual(catalog)
 expect(v.get('[data-action="return-formal"]').element.disabled).toBe(true);await v.get('textarea').setValue('   ');expect(v.get('[data-action="return-formal"]').element.disabled).toBe(true)
 await v.get('textarea').setValue(' 請補充依據 ');api.mockResolvedValueOnce({submissions:[snapshot({status:'returned',returnReason:'請補充依據',returnedAt:'2026-11-20T01:00:00Z'})]})
 await v.get('[data-action="return-formal"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)).toEqual([base+'/f1/return',expect.objectContaining({method:'POST',body:{reason:'請補充依據'}})])
 expect(v.text()).toContain('請補充依據');expect(v.find('[data-action="return-formal"]').exists()).toBe(false);expect(v.find('[data-action="submit-formal"]').exists()).toBe(false)
})
it('accepts a submitted version without requiring a return reason and shows the persisted review to the student',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot()]});const v=view({course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true},review:true});await flushPromises();expect(v.get('[data-action="accept-formal"]').element.disabled).toBe(false);expect(v.get('[data-action="return-formal"]').element.disabled).toBe(true)
 const reviews=[{id:'r',action:'accepted',comment:'',reviewerName:'合成老師',createdAt:'2026-11-26T01:00:00Z'}];api.mockResolvedValueOnce({submissions:[snapshot({status:'accepted',reviews})]});await v.get('[data-action="accept-formal"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)).toEqual([base+'/f1/accept',expect.objectContaining({method:'POST',body:{requestId:expect.any(String),comment:''}})]);expect(v.text()).toContain('已確認完成');expect(v.get('[data-action="return-formal"]').exists()).toBe(true)
 api.mockResolvedValueOnce({submissions:[snapshot({status:'accepted',reviews})]});const learner=view();await flushPromises();expect(learner.text()).toContain('已確認完成');expect(learner.get('[data-action="submit-formal"]').element.disabled).toBe(true)
})
it('saves teacher comments without returning or accepting the version and preserves retry identity',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot()]});const v=view({course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true},review:true});await flushPromises();expect(v.get('[data-action="save-formal-comment"]').element.disabled).toBe(true);expect(v.get('[data-action="accept-formal"]').text()).toBe('確認完成');expect(v.text()).toContain('不代表評分合格，也不會自動公布成績')
 await v.get('textarea').setValue('已掌握重點，可再補充時點。');api.mockRejectedValueOnce(new Error('回應中斷'));await v.get('[data-action="save-formal-comment"]').trigger('click');await flushPromises();const body=api.mock.calls.at(-1)[1].body;api.mockResolvedValueOnce({submissions:[snapshot({reviews:[{id:'c',action:'comment',comment:body.comment,reviewerName:'合成老師'}]})]});await v.get('[data-action="save-formal-comment"]').trigger('click');await flushPromises();expect(api.mock.calls.at(-1)).toEqual([base+'/f1/comments',expect.objectContaining({body})]);expect(v.text()).toContain('已掌握重點');expect(v.text()).toContain('已正式繳交')
})
it('filters formal snapshots by stage and student while keeping older submitted versions unreturnable',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot({id:'old',version:1}),snapshot({id:'latest',version:2}),snapshot({id:'other-stage',stage:'illnessCourse',version:8}),snapshot({id:'other-student',studentId:'s2',version:9})]})
 const v=view({course:{id:'c',courseRole:'teacher'},config:{canReview:true},review:true,studentId:'student'});await flushPromises();expect(v.get('.formal-version-select select').findAll('option')).toHaveLength(2)
 expect(v.get('.formal-version-select select').element.value).toBe('latest');await v.get('.formal-version-select select').setValue('old');expect(v.find('[data-action="return-formal"]').exists()).toBe(false)
})
it('compares only the selected learner formal snapshots without adding other learners or private draft rounds',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot({id:'one',version:1,status:'returned'}),snapshot({id:'two',version:2}),snapshot({id:'other',studentId:'s2',version:9})]})
 const v=view({course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true},review:true,studentId:'student'});await flushPromises()
 expect(v.getComponent(AnswerRevisionDiff).props('revisions')).toEqual([{id:'one',label:new Date('2026-11-20T00:00:00Z').toLocaleString('zh-TW'),content:'合成答案'},{id:'two',label:new Date('2026-11-20T00:00:00Z').toLocaleString('zh-TW'),content:'合成答案'}])
})
it('defaults course review to the most recently submitted snapshot across students',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot({id:'old-high',version:10,submittedAt:'2026-11-19T00:00:00Z'}),snapshot({id:'new-student',studentId:'s2',version:1,submittedAt:'2026-11-20T00:00:00Z'})]})
 const v=view({course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true},review:true});await flushPromises();expect(v.get('.formal-version-select select').element.value).toBe('new-student')
})
it('lets grading-authorized TA return formal work independently of statistics permission',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot()]});const v=view({course:{id:'c',courseRole:'ta'},config:{canReview:false,canReviewFormal:true},review:true});await flushPromises();expect(v.find('[data-action="return-formal"]').exists()).toBe(true)
})
it('keeps archived formal work readable while hiding return writes',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot()]});const v=view({course:{id:'c',courseRole:'teacher'},config:{canChat:false,canReviewFormal:true},review:true});await flushPromises();expect(v.find('[data-submission="f1"]').exists()).toBe(true);expect(v.find('[data-action="return-formal"]').exists()).toBe(false)
})
it.each([{course:{id:'c',courseRole:'teacher'},review:false},{course:{id:'c',courseRole:'ta'},review:true,config:{canReview:true,canReviewFormal:false}}])('does not fetch course formal work in practice or restricted grading (%j)',async extra=>{
 const v=view(extra);await flushPromises();expect(api).not.toHaveBeenCalled();expect(v.find('[data-submission]').exists()).toBe(false)
})
it('drops private snapshots and ignores late responses after account or experience changes',async()=>{
 let finish;api.mockImplementationOnce(()=>new Promise(resolve=>{finish=resolve}));const v=view();await flushPromises();auth.user={id:'different'};api.mockResolvedValueOnce({submissions:[]});await flushPromises()
 finish({submissions:[snapshot({answer:'舊帳號內容'})]});await flushPromises();expect(v.text()).not.toContain('舊帳號內容')
})

it('shows the complete class roster with per-stage status and never falls back to another learner when missing',async()=>{
 const students=[{id:'student',displayName:'合成已交學生',studentNumber:'T01',isEnrolled:true},{id:'missing',displayName:'合成未交學生',studentNumber:'T02',isEnrolled:true},{id:'historic',displayName:'合成歷史學生',isEnrolled:false}]
 const submissions=[snapshot(),snapshot({id:'b1',stage:'illnessCourse',status:'accepted'}),snapshot({id:'h1',studentId:'historic',status:'returned'})]
 api.mockResolvedValueOnce({submissions,students});const v=view({course:{id:'c',courseRole:'teacher'},config:{canReviewFormal:true},review:true});await flushPromises()
 expect(v.get('[aria-label="作答繳交情形"]').text()).toContain('合成未交學生');expect(v.get('[data-roster-summary]').text()).toContain('已交 1');expect(v.get('[data-roster-summary]').text()).toContain('未交 1');expect(v.get('[data-roster-summary]').text()).toContain('全班 2')
 expect(v.get('[data-formal-student="student"] [data-roster-phase="B"]').text()).toContain('已確認完成');await v.get('.return-editor textarea').setValue('尚未儲存的評語');await v.get('[data-formal-student="student"]').trigger('click');expect(v.get('.return-editor textarea').element.value).toBe('尚未儲存的評語')
 expect(v.get('[data-formal-student="missing"]').element.disabled).toBe(true);await v.get('[data-formal-student="missing"]').trigger('click');expect(v.get('[data-submission]').attributes('data-submission')).toBe('f1')
 await v.get('[data-formal-student="student"]').trigger('click');expect(v.get('[data-submission]').attributes('data-submission')).toBe('f1')
 await v.get('[data-formal-student="historic"]').trigger('click');expect(v.get('[data-submission]').attributes('data-submission')).toBe('h1');expect(v.get('[aria-label="作答繳交情形"]').text()).toContain('原修課學生')
})
it('keeps missing learners visible with grading-only TA access and filters the roster independently of snapshots',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot()],students:[{id:'student',displayName:'合成已交學生',isEnrolled:true},{id:'missing',displayName:'合成未交學生',isEnrolled:true}]})
 const v=view({course:{id:'c',courseRole:'ta'},config:{canReview:false,canReviewFormal:true},review:true});await flushPromises()
 await v.get('[data-roster-status]').setValue('missing');expect(v.findAll('[data-formal-student]')).toHaveLength(1);expect(v.get('[data-formal-student="missing"]').exists()).toBe(true)
 await v.get('[data-formal-student="missing"]').trigger('click');await v.setProps({stage:'illnessCourse'});expect(v.get('[data-formal-missing]').text()).toContain('B 疾病病程');expect(v.find('[data-action="accept-formal"]').exists()).toBe(false)
 await v.get('[data-roster-search]').setValue('找不到');expect(v.findAll('[data-formal-student]')).toHaveLength(0);expect(v.get('[data-roster-summary]').text()).toContain('全班 2')
})

it('opens an explicitly linked historical snapshot in read-only student history and rejects unavailable targets',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot({id:'first',version:1,status:'returned',answer:'歷史第一版'}),snapshot({id:'latest',version:2,status:'accepted',answer:'最新第二版'})]});const v=view({initialSubmissionId:'first',historyOnly:true});await flushPromises();expect(v.get('[data-submission]').attributes('data-submission')).toBe('first');expect(v.find('[data-action="submit-formal"]').exists()).toBe(false)
 api.mockResolvedValueOnce({submissions:[snapshot({id:'latest',answer:'不能當作目標'})]});const missing=view({initialSubmissionId:'not-owned',historyOnly:true});await flushPromises();expect(missing.find('[data-submission]').exists()).toBe(false);expect(missing.get('[role="alert"]').text()).toContain('指定繳交版本')
})

it('clears linked snapshots on pagehide and reauthorizes before restoring from browser history',async()=>{
 api.mockResolvedValueOnce({submissions:[snapshot()]});const v=view({initialSubmissionId:'f1',historyOnly:true});await flushPromises();expect(v.find('[data-submission]').exists()).toBe(true);window.dispatchEvent(new Event('pagehide'));await flushPromises();expect(v.find('[data-submission]').exists()).toBe(false);api.mockRejectedValueOnce(new Error('已失去課程權限'));const restored=new Event('pageshow');Object.defineProperty(restored,'persisted',{value:true});window.dispatchEvent(restored);await flushPromises();expect(v.find('[data-submission]').exists()).toBe(false);expect(v.text()).toContain('已失去課程權限')
})
