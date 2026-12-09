<script setup>
import {computed,nextTick,onMounted,onBeforeUnmount,ref,useId,watch} from 'vue'
import {onBeforeRouteLeave,onBeforeRouteUpdate} from 'vue-router'
import {MessagesSquare,RotateCcw,Send,UsersRound,PencilLine,ClipboardCheck,Files,Settings,ArrowUpLeft} from '@lucide/vue'
import {api as requestApi} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import ChatPerformanceDialog from './ChatPerformanceDialog.vue'
import ReplyDiagnostics from './ReplyDiagnostics.vue'
import AnswerRevisionDiff from './AnswerRevisionDiff.vue'
import RevisionHistoryList from './RevisionHistoryList.vue'
import TutorAvatar from './TutorAvatar.vue'
import PhaseAnnotatedAnswer from './PhaseAnnotatedAnswer.vue'
import CaseClassificationDefinitions from './CaseClassificationDefinitions.vue'
import AiReplyWaiting from './AiReplyWaiting.vue'
import CaseFormalSubmissions from './CaseFormalSubmissions.vue'
import CaseFormalPackages from './CaseFormalPackages.vue'
import CaseStudentDraftHistory from './CaseStudentDraftHistory.vue'
import CaseLearningStatistics from './CaseLearningStatistics.vue'
import CaseLearningHistory from './CaseLearningHistory.vue'
import CaseClassificationRules from './CaseClassificationRules.vue'
import CaseModelPrompts from './CaseModelPrompts.vue'
import CaseStageGuidance from './CaseStageGuidance.vue'
import CasePhaseOverview from './CasePhaseOverview.vue'
import CaseTeachingRules from './CaseTeachingRules.vue'
import CaseSettingsMenu from './CaseSettingsMenu.vue'
import CaseWritingGuideEditor from './CaseWritingGuideEditor.vue'
import CaseNoClassificationsNotice from './CaseNoClassificationsNotice.vue'
import {caseDashboardTarget} from '../utils/caseDashboardTarget'
import {assignmentScope,withAssignment,caseLearningQuery} from '../utils/caseAssignmentScope'
import {caseChatRequestGuide} from '../utils/caseChatRequestGuide'
import {feedbackHistory,mergeFeedbackPages} from '../utils/caseFeedbackHistory'
const props=defineProps({course:{type:Object,required:true},navigation:{type:Object,default:()=>({})},engineering:Boolean})
const emit=defineEmits(['reload','navigate'])
const assignmentId=computed(()=>assignmentScope(props.navigation).id),assignments=ref([]),assignmentError=ref(''),assignmentsLoading=ref(false)
const scopeCanWrite=computed(()=>!assignmentId.value||assignments.value.find(item=>item.id===assignmentId.value)?.canWrite===true)
function api(path,options){path=withAssignment(path,assignmentId.value);return requestApi(props.engineering?`${path}${path.includes('?')?'&':'?'}engineering=true`:path,options)}
function changeAssignment(event){const id=event.target.value;event.target.value=assignmentId.value||'';if(id===(assignmentId.value||'')||busy.value||loading.value)return;emit('navigate',caseLearningQuery(id,tab.value==='review'&&['statistics','history'].includes(reviewView.value)?{caseView:'statistics'}:{}))}
async function loadAssignments(g){assignmentsLoading.value=true;assignmentError.value='';try{const result=await requestApi(`/courses/${props.course.id}/case-analysis/assignments${props.engineering?'?engineering=true':''}`,options());if(current(g))assignments.value=result.assignments||[]}catch(e){if(current(g)&&e.name!=='AbortError')assignmentError.value=e.message||'作業清單載入失敗。'}finally{if(current(g))assignmentsLoading.value=false}}
const linkTarget=ref(caseDashboardTarget(props.navigation)),navigationError=ref('')
const formalHistoryTarget=computed(()=>linkTarget.value?.mode==='formal')
const packageTarget=computed(()=>linkTarget.value?.mode==='package')
const packageView=ref(false),stageDrafts=ref({}),packageEnvelope=ref({packages:[]}),packageReady=ref(false)
const studentPackages=computed(()=>props.course.courseRole==='student'&&!experience.student&&!config.value?.isPractice)
const base=`/courses/${props.course.id}/case-analysis`
const config=ref(null),mode=ref('raw'),tab=ref('chat'),draft=ref(''),error=ref(''),loading=ref(true),busy=ref(false)
const failureDiagnostic=ref(null),failureInspection=ref(null),focusedTab=ref('raw'),tabPrefix=`chat-modes-${useId()}`
const selectedModelProfile=ref('')
const modelPromptEditor=ref(null),teachingRuleEditor=ref(null),classificationEditor=ref(null),writingGuideEditor=ref(null),settingsStage=ref('premorbid')
const enterToSend=ref(false),composing=ref(false),reviewPackage=ref(null)
const chatRoot=ref(null),latestResult=ref(null),replyPending=ref(false),replyFailure=ref(null)
const workspaceView=ref('write'),lastStage=ref('premorbid'),focusedWorkspace=ref('raw')
const teacherTabId=key=>`${tabPrefix}-teacher-${key}`
const staffWorkspace=computed(()=>['teacher','ta'].includes(props.course.courseRole)&&!experience.student)
const teacherFocus=ref('chat')
watch(tab,value=>{teacherFocus.value=value})
async function choosePractice(){if(tab.value==='review'&&!loading.value&&!busy.value)await chooseMode(lastStage.value,'write')}
const workspaceTabId=key=>`${tabPrefix}-workspace-${key}`
const activeWorkspace=computed(()=>tab.value==='review'?'view':mode.value==='raw'?'raw':workspaceView.value)
watch(activeWorkspace,key=>{focusedWorkspace.value=key})
function selectWorkspace(key){if(busy.value||loading.value||!['write','view'].includes(key)||(key==='write'&&!canViewWriting.value))return;packageView.value=false;workspaceView.value=key}
async function chooseWorkspace(key){
 if(loading.value||(busy.value&&mode.value!=='raw'))return
 if(formalHistoryTarget.value){linkTarget.value=null;await loadStage(generation,false);if(loading.value)return}
 if(key==='raw'){if(canUseTesting.value)await chooseMode('raw');return}
 if(!['write','view'].includes(key))return
 if(tab.value==='review'||mode.value==='raw')await chooseMode(lastStage.value,key)
 else selectWorkspace(key)
}
function chooseStage(key){
 if(tab.value==='review'){if(linkTarget.value?.mode==='review'&&key!==linkTarget.value.stage){linkTarget.value=null;reviewView.value='legacy'}reviewStage.value=key;return}
 const linkedPackage=packageTarget.value;if(linkTarget.value&&key!==linkTarget.value.stage)linkTarget.value=null;packageView.value=false;if(linkedPackage&&mode.value===key){void loadStage(generation,false);return}void chooseMode(key,workspaceView.value)
}
function choosePackage(){if(!studentPackages.value||busy.value||loading.value)return;linkTarget.value=null;workspaceView.value='write';packageView.value=true}
function initializeWorkspace(){workspaceView.value=studentPreview.value?'write':selectedRound.value||readonly.value?'view':'write'}
function navigateWorkspace(event){
 if(!['ArrowLeft','ArrowRight','Home','End'].includes(event.key))return
 const tabs=[...event.currentTarget.querySelectorAll('[role="tab"]')].filter(element=>!element.disabled),index=tabs.indexOf(event.target.closest('[role="tab"]'));if(index<0)return
 event.preventDefault();const next=event.key==='Home'?0:event.key==='End'?tabs.length-1:(index+(event.key==='ArrowRight'?1:-1)+tabs.length)%tabs.length
 tabs[next].focus()
}
const activeTab=computed(()=>tab.value==='review'?reviewStage.value:packageView.value?'package':mode.value)
watch(activeTab,key=>{focusedTab.value=key})
function navigateTabs(event){
 if(!['ArrowLeft','ArrowRight','Home','End'].includes(event.key))return
 const tabs=[...event.currentTarget.querySelectorAll('[role="tab"]')],index=tabs.indexOf(event.target.closest('[role="tab"]'));if(index<0)return
 event.preventDefault();const next=event.key==='Home'?0:event.key==='End'?tabs.length-1:(index+(event.key==='ArrowRight'?1:-1)+tabs.length)%tabs.length
 tabs[next].focus()
}
function openFailureRequest(inspection=failureInspection.value){if(canInspectRequests.value&&inspection)performance.value={initialTab:'request',title:'失敗請求診斷',metrics:null,modelName:inspection.requests?.[0]?.payload?.model||currentModelName.value,promptVersion:inspection.promptVersion,requestInspection:inspection}}
function openFailurePerformance(diagnostic,inspection=null){if(showDiagnostics.value&&diagnostic)performance.value={initialTab:'statistics',title:'未完成回覆效能',metrics:diagnostic.performanceMetrics||null,modelName:diagnostic.modelName||null,requestInspection:canInspectRequests.value?inspection:null}}
const rawId=ref(null),rawMessages=ref([]),expired=ref(false),rawCapacityReached=ref(false),history=ref({sessions:[],activeSessionId:null}),historyModel=ref('')
const historyLoading=ref(false),historyError=ref('')
const records=ref(null),studentId=ref(''),reviewStage=ref('premorbid'),attempt=ref(null)
const reviewView=ref('formal'),reviewRoster=ref([]),reviewPackageStudents=ref(new Set())
const reviewStudents=computed(()=>{const students=new Map((records.value?.students||[]).map(s=>[s.id,s]));for(const s of reviewRoster.value)students.set(s.id,{...students.get(s.id),...s});return [...students.values()]})
function packagesLoaded(data){reviewPackageStudents.value=new Set((data.packages||[]).map(item=>item.studentId));reviewRoster.value=data.students||[];if(!studentId.value){studentId.value=data.packages?.slice().sort((a,b)=>String(b.submittedAt||'').localeCompare(String(a.submittedAt||''))||b.version-a.version)[0]?.studentId||reviewStudents.value.find(s=>s.isEnrolled!==false)?.id||reviewStudents.value[0]?.id||''}}
const annotationDisplayMode=ref('underline')
const selectedRoundId=ref(''),revisionParent=ref(null),revisionParentNumber=ref(null),performance=ref(null),trashView=ref(false)
const allowedStages=['premorbid','illnessCourse','functionalAssessment','psychosocial']
const requestHints=computed(()=>caseChatRequestGuide(mode.value,config.value?.classifications||[]))
const canReviewFormal=computed(()=>['teacher','ta'].includes(props.course.courseRole)&&!experience.student&&(config.value?.canReviewFormal??config.value?.canReview)===true)
const canReview=computed(()=>(config.value?.canReview||canReviewFormal.value)&&['teacher','ta'].includes(props.course.courseRole)&&!experience.student)
const canReviewDrafts=computed(()=>config.value?.canReviewDrafts===true&&props.course.courseRole==='teacher'&&!experience.student)
const canInspectRequests=computed(()=>props.engineering&&config.value?.canInspectRequests===true&&config.value?.canUseTesting!==false&&['teacher','ta'].includes(props.course.courseRole)&&!experience.student&&tab.value==='chat')
const canUseTesting=computed(()=>['teacher','ta'].includes(props.course.courseRole)&&!experience.student&&config.value?.canUseTesting===true)
const studentPreview=computed(()=>experience.student&&(props.course.canPractice===true||['teacher','ta'].includes(props.course.courseRole)))
const canTrialStages=computed(()=>['teacher','ta'].includes(props.course.courseRole)&&!experience.student)
const composingStage=computed(()=>formal.value&&tab.value==='chat'&&workspaceView.value==='write'&&!packageView.value&&!formalHistoryTarget.value)
const showDiagnostics=computed(()=>canTrialStages.value&&tab.value==='chat')
const canChooseModel=computed(()=>config.value?.canChooseModel===true&&canTrialStages.value&&tab.value==='chat')
const modelProfiles=computed(()=>canChooseModel.value?config.value?.modelProfiles||[]:[])
const currentModelName=computed(()=>modelProfiles.value.find(p=>p.key===selectedModelProfile.value)?.modelName||config.value?.modelName)
function selectedModelBody(){return canChooseModel.value&&selectedModelProfile.value?{modelProfile:selectedModelProfile.value}:{}}
function rulesSaved(data){config.value={...config.value,classifications:(data.definitions||[]).filter(item=>item.enabled!==false),teachingGuidance:data.teachingGuidance||{},writingGuidance:Object.fromEntries(Object.entries(data.teachingGuidance||{}).filter(([,value])=>value.writingGuide).map(([key,value])=>[key,value.writingGuide]))};attempt.value=null}
function modelPromptsSaved(data){config.value={...config.value,ruleVersion:data.version}}
// Captures belong only to this mounted page. Never attach them to messages/history or a request body.
const requestSnapshots=new Map()
const stageSnapshotKey=(sessionId,replyTo)=>`stage:${sessionId}:${replyTo}`
const rawSnapshotKey=(sessionId,index)=>`raw:${sessionId}:${index}`
function clearRequestSnapshots(){requestSnapshots.clear();performance.value=null}
function clearRawRequestSnapshots(id){for(const key of requestSnapshots.keys())if(key.startsWith(`raw:${id}:`))requestSnapshots.delete(key);performance.value=null}
function saveStageInspection(data,requestId){
 if(!canInspectRequests.value||!data.requestInspection||!requestId)return
 for(const s of data.sessions||[])if(s.messages?.some(m=>m.role==='assistant'&&m.replyTo===requestId))requestSnapshots.set(stageSnapshotKey(s.id,requestId),structuredClone(data.requestInspection))
}
const stages=computed(()=>(config.value?.stages||[]).filter(s=>allowedStages.includes(s.key)))
const entries=computed(()=>feedbackHistory(history.value.sessions))
const historyModels=computed(()=>[...new Map((history.value.pagination?.models||entries.value.map(entry=>({key:entry.modelKey,modelName:entry.modelName}))).map(item=>[item.key,{key:item.key,label:item.modelName?(config.value?.modelProfiles||[]).find(p=>p.modelName===item.modelName)?.label||item.modelName:'未記錄模型'}])).values()])
const matchingEntries=computed(()=>entries.value.filter(entry=>!historyModel.value||entry.modelKey===historyModel.value))
const messages=computed(()=>tab.value==='chat'&&mode.value==='raw'?rawMessages.value:history.value.sessions.flatMap(s=>s.messages||[]))
const activeStage=computed(()=>tab.value==='review'?reviewStage.value:mode.value)
const formal=computed(()=>tab.value==='review'||mode.value!=='raw')
const canMaintainPhaseRules=computed(()=>tab.value==='chat'&&formal.value&&props.course.courseRole==='teacher'&&config.value?.canMaintainRules===true&&!experience.student)
async function openPhaseSettings(stage,selection){
 if(!canMaintainPhaseRules.value||busy.value||loading.value||!allowedStages.includes(stage)||!['prompt','teaching','guide'].includes(selection.key))return
 const courseId=props.course.id,userId=auth.user?.id
 if(selection.key==='guide'&&!(await chooseMode(stage,'write')))return
 const g=generation
 settingsStage.value=stage;await nextTick()
 if(!current(g)||props.course.id!==courseId||auth.user?.id!==userId||!canMaintainPhaseRules.value||busy.value||loading.value||(selection.key==='guide'&&mode.value!==stage))return
 if(selection.key==='prompt')await modelPromptEditor.value?.open(selection.trigger)
 else if(selection.key==='teaching')await teachingRuleEditor.value?.open(selection.trigger)
 else await writingGuideEditor.value?.open(selection.trigger)
}

const rounds=computed(()=>entries.value.map(entry=>entry.round))
const trashedRounds=computed(()=>matchingEntries.value.map(entry=>entry.round).filter(m=>m.trashedAt))
const historyTotal=computed(()=>history.value.pagination?.totalCount??visibleRounds.value.length)
const trashTotal=computed(()=>history.value.pagination?.trashCount??trashedRounds.value.length)
const visibleRounds=computed(()=>matchingEntries.value.map(entry=>entry.round).filter(m=>Boolean(m.trashedAt)===trashView.value))
const displayRounds=computed(()=>matchingEntries.value.filter(({round})=>Boolean(round.trashedAt)===trashView.value).slice().reverse())
const selectedRound=computed(()=>visibleRounds.value.find(m=>m.id===selectedRoundId.value)||visibleRounds.value.at(-1))
const selectedEntry=computed(()=>entries.value.find(entry=>entry.round.id===selectedRound.value?.id))
const session=computed(()=>history.value.sessions.find(s=>s.id===(selectedEntry.value?.sessionId||history.value.activeSessionId)))
const feedback=computed(()=>selectedEntry.value?.feedback)
const roundClassifications=computed(()=>feedback.value?.ruleSnapshot||selectedRound.value?.ruleSnapshot||config.value?.classifications||[])
const shownMessages=computed(()=>formal.value?[selectedRound.value,feedback.value].filter(Boolean):messages.value)
const revisions=computed(()=>history.value.sessions.flatMap(s=>(s.messages||[]).filter(m=>m.role==='user').map(m=>({id:m.id,label:date(m.createdAt),content:m.content,trashedAt:m.trashedAt})).filter(m=>!m.trashedAt)))
const roundOptions=computed(()=>displayRounds.value.map(({round,number})=>({id:round.id,title:`#${number}`,details:[date(round.createdAt)],removable:canTrashRound(round),removeDisabled:round.status==='pending'})))
const diffScope=computed(()=>`${tab.value}:${studentId.value}:${tab.value==='review'?reviewStage.value:mode.value}`)
const canManageRounds=computed(()=>formal.value&&tab.value==='chat'&&config.value?.canChat===true&&scopeCanWrite.value&&!experience.student&&['teacher','ta','student'].includes(props.course.courseRole))
const submittedRoundIds=computed(()=>new Set(packageEnvelope.value.packages.flatMap(item=>(item.stages||[]).map(stage=>stage.analysisMessageId))))
function canTrashRound(round){return Boolean(round&&canManageRounds.value&&!trashView.value&&!round.trashedAt&&!submittedRoundIds.value.has(round.id)&&(props.course.courseRole!=='student'||packageReady.value))}
const readonly=computed(()=>experience.student||tab.value==='review'||!config.value?.canChat||!scopeCanWrite.value||(formal.value&&trashView.value))
const canViewWriting=computed(()=>!readonly.value||studentPreview.value)
const showComposerError=computed(()=>config.value?.enabled&&tab.value==='chat'&&!packageView.value&&canViewWriting.value&&(!formal.value||workspaceView.value==='write'))
const rawAtRisk=computed(()=>tab.value==='chat'&&mode.value==='raw'&&(rawMessages.value.length>0||busy.value||draft.value.length>0))
const formalDraftAtRisk=computed(()=>tab.value==='chat'&&mode.value!=='raw'&&(draft.value.length>0||revisionParent.value!==null||Object.values(stageDrafts.value).some(s=>s.draft.length>0||s.revisionParent!==null)))
const maxCharacters=computed(()=>config.value?.maximumMessageCharacters||8000)
function canRetryMessage(message){if(history.value.pagination)return history.value.pagination.activeLastMessageId===message.id;const active=history.value.sessions.find(s=>s.id===history.value.activeSessionId);return active?.status==='active'&&active.messages?.at(-1)?.id===message.id}
function matchesDraftModel(message){
 if(!canChooseModel.value||!message.modelName)return true
 if(message.modelName!==currentModelName.value)return false
 // Several profiles can share a model tag. The current request ID survives only within the same selection.
 return attempt.value?.requestId===message.id||modelProfiles.value.filter(profile=>profile.modelName===message.modelName).length<2
}
const failedDraft=computed(()=>mode.value!=='raw'&&messages.value.find(m=>m.role==='user'&&!m.trashedAt&&m.status==='failed'&&canRetryMessage(m)&&m.content===draft.value&&(m.revisesMessageId||null)===revisionParent.value&&matchesDraftModel(m)))
let generation=0,controller=null,destroyed=false,lifecycleCleanup=Promise.resolve(),historyGeneration=0,historyController=null
function resetHistoryFetch(){historyGeneration++;historyController?.abort();historyLoading.value=false;historyError.value=''}
function invalidate(){resetHistoryFetch();latestResult.value=null;replyPending.value=false;replyFailure.value=null;failureDiagnostic.value=null;failureInspection.value=null;trashView.value=false;historyModel.value='';generation++;controller?.abort();controller=new AbortController();busy.value=false;loading.value=false;clearRequestSnapshots();return generation}
function options(options={}){return {...options,signal:controller?.signal}}
function current(g){return !destroyed&&g===generation}
function date(value){return value?new Date(value).toLocaleString('zh-TW'):'尚無紀錄'}
function stageLabel(key){return stages.value.find(s=>s.key===key)?.label||key}
function report(e){failureDiagnostic.value=showDiagnostics.value?e.diagnostic||null:null;failureInspection.value=canInspectRequests.value?e.requestInspection||null:null;error.value=e.status===413?(mode.value==='raw'?'對話已達模型上下文或訊息長度上限，既有對話已保留。請縮短內容或另開新對話；系統不會自動刪除歷史。':'本次作答與階段提示超過目前設定的輸入預算，尚未送至模型。請縮短本次作答；歷次作答仍保留於資料庫，不會送入模型；篩選歷史不會改變本次容量。'):e.message||'連線失敗，請稍後重試。';if(mode.value==='raw'&&e.status===404){expired.value=true;clearRawRequestSnapshots(rawId.value)}}
function reportReplyFailure(e){report(e);replyFailure.value={message:error.value,diagnostic:failureDiagnostic.value,inspection:failureInspection.value};error.value=''}
function setHistory(data,preferred){history.value={sessions:data.sessions||[],activeSessionId:data.activeSessionId||null,pagination:data.pagination||null};if(data.pagination){historyModel.value=data.pagination.modelKey||'';trashView.value=data.pagination.trashed===true}if(historyModel.value&&!historyModels.value.some(item=>item.key===historyModel.value))historyModel.value='';if(preferred&&!data.pagination&&!visibleRounds.value.some(round=>round.id===preferred))historyModel.value='';selectedRoundId.value=visibleRounds.value.some(round=>round.id===preferred)?preferred:visibleRounds.value.at(-1)?.id||'';performance.value=null}
function historyUrl(path,cursor=null,unfiltered=false,target=null){const query=new URLSearchParams({paged:'true'});if(!unfiltered){if(historyModel.value)query.set('model',historyModel.value);if(trashView.value)query.set('trashed','true')}if(cursor!==null)query.set('before',String(cursor));if(target)query.set('target',target);return `${path}?${query}`}
function mutationUrl(path,unfiltered=false){return history.value.pagination?historyUrl(path,null,unfiltered):path}
function mergeMutation(data,preferred,removed=null){
 resetHistoryFetch()
 if(!data.pagination||!history.value.pagination||data.pagination.focused||history.value.pagination.focused||data.pagination.modelKey!==historyModel.value||data.pagination.trashed!==trashView.value){setHistory(data,preferred);return}
 if(removed)history.value={...history.value,sessions:history.value.sessions.map(s=>({...s,messages:s.messages.filter(m=>m.id!==removed&&m.replyTo!==removed)}))}
 const previousIds=new Set(displayRounds.value.map(e=>e.round.id)),incoming=feedbackHistory(data.sessions)
 if(previousIds.size&&incoming.length&&!incoming.some(e=>previousIds.has(e.round.id))){setHistory(data,preferred);return}
 const merged=mergeFeedbackPages(history.value,data);setHistory(merged,preferred)
 const loaded=displayRounds.value.map(entry=>entry.number)
 history.value.pagination={...history.value.pagination,nextCursor:loaded.length<historyTotal.value&&loaded.length?Math.min(...loaded):null}
}
async function loadMoreHistory(){
 const cursor=history.value.pagination?.nextCursor
 if(cursor==null||historyLoading.value||loading.value||busy.value)return
 const g=generation,h=historyGeneration;historyLoading.value=true;historyError.value='';historyController?.abort();historyController=new AbortController()
 try{const data=await api(historyUrl(`${base}/stages/${mode.value}`,cursor),{signal:historyController.signal});if(current(g)&&h===historyGeneration)history.value=mergeFeedbackPages(history.value,data)}
 catch(e){if(current(g)&&h===historyGeneration&&e.name!=='AbortError')historyError.value=e.message||'載入更多歷程失敗，請重試。'}
 finally{if(current(g)&&h===historyGeneration)historyLoading.value=false}
}
function clearComposer(){draft.value='';revisionParent.value=null;revisionParentNumber.value=null;attempt.value=null;replyFailure.value=null}
function filterHistory(event){const key=event.target.value;if(busy.value||loading.value||(key&&!historyModels.value.some(item=>item.key===key))){event.target.value=historyModel.value;return}const previous=selectedRoundId.value;historyModel.value=key;selectedRoundId.value=visibleRounds.value.at(-1)?.id||'';performance.value=null;if(history.value.pagination)void loadStage(generation,false,previous)}
function selectRound(id){if(busy.value||loading.value||!visibleRounds.value.some(round=>round.id===id))return;selectedRoundId.value=id;performance.value=null;workspaceView.value='view'}
function toggleTrash(){if(busy.value||loading.value)return;const previous=selectedRoundId.value;trashView.value=!trashView.value;selectedRoundId.value=visibleRounds.value.at(-1)?.id||'';performance.value=null;workspaceView.value='view';if(history.value.pagination)void loadStage(generation,false,previous)}
function removeRound(id){const round=visibleRounds.value.find(item=>item.id===id);if(round)void moveRound(false,round)}
async function moveRound(restore=false,round=selectedRound.value){
 if(!canManageRounds.value||busy.value||loading.value||!round||round.status==='pending'||Boolean(round.trashedAt)!==restore||(!restore&&!canTrashRound(round)))return
 if(!restore&&!window.confirm(`刪除 #${entries.value.find(e=>e.round.id===round.id)?.number} 作答及配對 AI 回饋？內容仍會保留，可隨時從「已刪除」還原；正式學習統計不變。`))return
 const g=generation,sessionId=entries.value.find(entry=>entry.round.id===round.id)?.sessionId,previousSelected=selectedRound.value?.id,oldRounds=[...visibleRounds.value],oldIndex=oldRounds.findIndex(m=>m.id===round.id),fromCard=document.activeElement?.hasAttribute('data-remove-round')
 busy.value=true;error.value=''
 try{
  const data=await api(mutationUrl(`${base}/stages/${mode.value}/messages/${round.id}/${restore?'restore':'trash'}`),options({method:'POST'}))
  if(!current(g))return
  mergeMutation(data,previousSelected,round.id)
  if(!restore&&revisionParent.value===round.id){revisionParent.value=null;revisionParentNumber.value=null;attempt.value=null}
  latestResult.value=null;performance.value=null;failureDiagnostic.value=null;failureInspection.value=null;requestSnapshots.delete(stageSnapshotKey(sessionId,round.id))
  if(restore&&!trashTotal.value){trashView.value=false;if(data.pagination)await loadStage(g,false,undefined,round.id,false);if(!current(g))return;selectedRoundId.value=visibleRounds.value.some(m=>m.id===round.id)?round.id:visibleRounds.value.at(-1)?.id||''}
  else selectedRoundId.value=previousSelected!==round.id&&visibleRounds.value.some(item=>item.id===previousSelected)?previousSelected:visibleRounds.value[Math.min(oldIndex,visibleRounds.value.length-1)]?.id||''
 }catch(e){if(current(g)&&e.name!=='AbortError')report(e)}finally{if(current(g)){busy.value=false;if(fromCard){await nextTick();if(current(g)){const target=[...(chatRoot.value?.querySelectorAll('[data-round]')||[])].find(element=>element.dataset.round===selectedRound.value?.id);(target||chatRoot.value?.querySelector('[data-action="toggle-trash"]'))?.focus({preventScroll:true})}}}}
}
function resultAnchor(message,index){return `${tabPrefix}-reply-${message.id||`${rawId.value}-${index}`}`}
function rememberStageResult(data,requestId){
 for(const saved of data.sessions||[]){
  const reply=saved.messages?.find(m=>m.role==='assistant'&&m.replyTo===requestId)
  if(reply){latestResult.value={anchor:resultAnchor(reply,1),roundId:requestId,number:entries.value.find(entry=>entry.round.id===requestId)?.number};return}
 }
}
async function visitLatestResult(){
 const result=latestResult.value;if(!result||busy.value)return
 if(result.roundId){if(!visibleRounds.value.some(round=>round.id===result.roundId)){historyModel.value='';trashView.value=false;if(history.value.pagination)await loadStage(generation,false,undefined,result.roundId)}if(latestResult.value!==result)return;selectRound(result.roundId)}
 await nextTick();if(latestResult.value!==result)return
 const behavior=window.matchMedia?.('(prefers-reduced-motion: reduce)').matches?'auto':'smooth'
 const target=[...(chatRoot.value?.querySelectorAll('[data-result-anchor]')||[])].find(el=>el.id===result.anchor)
 if(target){target.focus({preventScroll:true});target.scrollIntoView({behavior,block:'start'})}
}
async function reviseAnswer(){
 if(readonly.value||busy.value||loading.value||selectedRound.value?.status!=='completed')return
 const round=selectedRound.value,hasDraft=draft.value.length>0||revisionParent.value!==null
 if(hasDraft&&(draft.value!==round.content||(revisionParent.value!==null&&revisionParent.value!==round.id))&&!window.confirm('目前尚有未送出的作答或修改。改用這次作答會取代草稿，確定繼續？'))return
 draft.value=round.content;revisionParent.value=round.id;revisionParentNumber.value=selectedEntry.value?.number;attempt.value=null;workspaceView.value='write'
 await nextTick()
 const editor=chatRoot.value?.querySelector('#case-chat-draft')
 if(editor){editor.focus({preventScroll:true});editor.scrollIntoView?.({behavior:window.matchMedia?.('(prefers-reduced-motion: reduce)').matches?'auto':'smooth',block:'center'})}
}
function cancelRevision(){if(confirmDeparture())clearComposer()}
function openPerformance(message,initialTab='statistics'){const key=formal.value?stageSnapshotKey(session.value?.id,message.replyTo):rawSnapshotKey(rawId.value,rawMessages.value.indexOf(message));performance.value={initialTab,metrics:message.metrics||null,title:formal.value?`第 ${selectedEntry.value?.number} 輪AI 回覆效能`:'AI 回覆效能',modelName:message.modelName||null,promptVersion:message.promptVersion,requestInspection:canInspectRequests.value?requestSnapshots.get(key)||null:null}}
async function disposeRaw(strict=false){const id=rawId.value;if(id)try{await api(`${base}/raw/sessions/${id}`,{method:'DELETE'})}catch(e){if(strict&&e.status!==404)throw e}clearRawRequestSnapshots(id);if(rawId.value===id){rawId.value=null;rawMessages.value=[];expired.value=false}}
async function startRaw(g=generation){
 if(!config.value?.canChat){if(current(g))loading.value=false;return}
 loading.value=true
 try{const data=await api(`${base}/raw/sessions`,options({method:'POST'}));if(current(g)){rawId.value=data.id;expired.value=false;rawCapacityReached.value=false}else if(data.id){void api(`${base}/raw/sessions/${data.id}`,{method:'DELETE'}).catch(()=>{})}}
 catch(e){if(current(g)&&e.name!=='AbortError'){rawCapacityReached.value=e.status===429;report(e)}}finally{if(current(g))loading.value=false}
}
function confirmRaw(){return !rawAtRisk.value||window.confirm('離開純 AI 聊天後，這段暫存對話將清除且無法恢復。確定離開？')}
function confirmDeparture(){
 if(reviewPackage.value?.confirmDeparture()===false)return false
 if(modelPromptEditor.value?.confirmDeparture()===false||writingGuideEditor.value?.confirmDeparture()===false)return false
 return mode.value==='raw'&&tab.value==='chat'?confirmRaw():!formalDraftAtRisk.value||window.confirm('目前尚有未送出的作答或修改。離開後草稿將清除，確定繼續？')
}
async function chooseModel(event){
 const key=event.target.value,restore=()=>{event.target.value=selectedModelProfile.value}
 if(!canChooseModel.value||busy.value||loading.value||(key&&!modelProfiles.value.some(p=>p.key===key))){restore();return}
 if(key===selectedModelProfile.value)return
 selectedModelProfile.value=key;attempt.value=null;error.value='';replyFailure.value=null;failureDiagnostic.value=null;failureInspection.value=null;performance.value=null
}
async function loadStage(g=generation,initialize=false,previous=selectedRoundId.value,target=null,unfilteredTarget=true){
 if(tab.value==='review'){loading.value=false;return false}
 const oldPage=history.value.pagination;resetHistoryFetch();const h=historyGeneration,path=historyUrl(`${base}/stages/${mode.value}`,null,Boolean(target)&&unfilteredTarget,target)
 historyController=new AbortController();loading.value=true
 try{const data=await api(path,{signal:historyController.signal});if(current(g)&&h===historyGeneration){setHistory(data,target);if(initialize)initializeWorkspace();return true}}catch(e){if(current(g)&&h===historyGeneration&&e.name!=='AbortError'){if(oldPage){historyModel.value=oldPage.modelKey;trashView.value=oldPage.trashed;selectedRoundId.value=previous}if(!target||e.status!==404)report(e)}}finally{if(current(g)&&h===historyGeneration)loading.value=false}
 return false
}
async function chooseMode(key,workspace=null){
 if(mode.value===key&&tab.value==='chat'&&!(workspace==='write'&&trashView.value)){if(workspace)selectWorkspace(workspace);return true}
 const retain=studentPackages.value&&tab.value==='chat'&&allowedStages.includes(mode.value)&&allowedStages.includes(key)
 if(!retain&&!confirmDeparture())return false
 if(retain)stageDrafts.value[mode.value]={draft:draft.value,revisionParent:revisionParent.value,revisionParentNumber:revisionParentNumber.value,attempt:attempt.value}
 const saved=retain?stageDrafts.value[key]:null
 if(retain)delete stageDrafts.value[key]
 linkTarget.value=null
 packageView.value=false
 const g=invalidate();loading.value=true;try{await disposeRaw(true)}catch(e){if(current(g)){loading.value=false;report(e)}return false}if(!current(g))return false
 tab.value='chat';mode.value=key;if(key!=='raw')lastStage.value=key;clearComposer();error.value='';setHistory({sessions:[],activeSessionId:null})
 if(saved){draft.value=saved.draft;revisionParent.value=saved.revisionParent;revisionParentNumber.value=saved.revisionParentNumber;attempt.value=saved.attempt}
 if(key==='raw')await startRaw(g);else{const loaded=await loadStage(g,workspace===null);if(current(g)&&workspace)workspaceView.value=workspace==='write'&&!canViewWriting.value?'view':workspace;if(!loaded)return false}
 return current(g)&&tab.value==='chat'&&mode.value===key
}
async function clearRaw(){
 if(rawAtRisk.value&&!window.confirm('清除這段純 AI 聊天並重新開始？清除後無法恢復。'))return
 const g=invalidate();error.value='';try{await disposeRaw(true);if(current(g)){draft.value='';await startRaw(g)}}catch(e){if(current(g))report(e)}
}
async function recoverRawCapacity(){
 if(!window.confirm('將清除本帳號所有課程與分頁的純 AI 聊天暫存，無法恢復，確定？'))return
 const g=invalidate();loading.value=true
 try{
  await api(`${base}/raw/sessions`,options({method:'DELETE',keepalive:false}))
  if(!current(g))return
  rawId.value=null;rawMessages.value=[];draft.value='';attempt.value=null;expired.value=false;rawCapacityReached.value=false;error.value=''
  await startRaw(g)
 }catch(e){if(current(g)&&e.name!=='AbortError')report(e)}finally{if(current(g))loading.value=false}
}
function composerKeydown(event){
 if(mode.value!=='raw'||!enterToSend.value||event.key!=='Enter'||event.shiftKey||event.ctrlKey||event.metaKey||event.altKey||event.isComposing||event.keyCode===229||composing.value)return
 event.preventDefault()
 if(!event.repeat)void send()
}
async function send(){
 if(busy.value||loading.value||readonly.value||!draft.value.trim()||draft.value.length>maxCharacters.value||expired.value)return
 if(formal.value)workspaceView.value='write'
 if(failedDraft.value){await retryMessage(failedDraft.value);return}
 const g=generation,content=draft.value
 busy.value=true;replyPending.value=true;latestResult.value=null;replyFailure.value=null;failureDiagnostic.value=null;failureInspection.value=null;error.value=''
 try{
  if(mode.value==='raw'){
   if(!rawId.value)throw new Error('請先重新開始純 AI 聊天。')
   const sentSessionId=rawId.value,previousLength=rawMessages.value.length
   const data=await api(`${base}/raw/sessions/${sentSessionId}/messages`,options({method:'POST',body:{content,...selectedModelBody()}}))
   if(current(g)){
    if(canInspectRequests.value&&data.requestInspection&&data.sessionId===sentSessionId){const index=data.messages.length-1;if(index>=previousLength&&data.messages[index]?.role==='assistant')requestSnapshots.set(rawSnapshotKey(sentSessionId,index),structuredClone(data.requestInspection))}
    rawMessages.value=data.messages.map((message,index)=>{
     const modelName=message.modelName||rawMessages.value[index]?.modelName||(index>=previousLength?data.modelName:null)
     return modelName?{...message,modelName}:message
    });draft.value=''
    const index=rawMessages.value.length-1;if(data.sessionId===sentSessionId&&index>=previousLength&&rawMessages.value[index]?.role==='assistant')latestResult.value={anchor:resultAnchor(rawMessages.value[index],index)}
   }
  }else{
   if(attempt.value?.content!==content||attempt.value?.revisesMessageId!==revisionParent.value)attempt.value={requestId:crypto.randomUUID(),content,revisesMessageId:revisionParent.value}
   const requestId=attempt.value.requestId
   const data=await api(mutationUrl(`${base}/stages/${mode.value}/messages`,true),options({method:'POST',body:{...attempt.value,...selectedModelBody()}}))
   if(current(g)){saveStageInspection(data,requestId);mergeMutation(data,requestId);clearComposer();rememberStageResult(data,requestId)}
  }
 }catch(e){if(current(g)&&e.name!=='AbortError'){reportReplyFailure(e);if(mode.value!=='raw')await loadStage(g,false,undefined,history.value.pagination?attempt.value?.requestId:null)}}finally{if(current(g)){busy.value=false;replyPending.value=false}}
}
async function retryMessage(message){
 if(busy.value||loading.value||readonly.value||message.trashedAt||!canRetryMessage(message))return
 if(formal.value)workspaceView.value='write'
 const g=generation;busy.value=true;replyPending.value=true;latestResult.value=null;replyFailure.value=null;failureDiagnostic.value=null;failureInspection.value=null;error.value=''
 try{const data=await api(mutationUrl(`${base}/stages/${mode.value}/messages/${message.id}/retry`,true),options({method:'POST'}));if(current(g)){saveStageInspection(data,message.id);mergeMutation(data,message.id);if(draft.value===message.content)clearComposer();attempt.value=null;rememberStageResult(data,message.id)}}
 catch(e){if(current(g)&&e.name!=='AbortError'){reportReplyFailure(e);await loadStage(g,false,undefined,history.value.pagination?message.id:null)}}finally{if(current(g)){busy.value=false;replyPending.value=false}}
}
async function loadParticipation(g){
 records.value=null
 if(config.value?.canReview){const data=await api(`${base}/records`,options());if(current(g))records.value=data}
 if(canReviewFormal.value){const data=await api(`${base}/packages`,options());if(current(g))packagesLoaded(data)}else if(!studentId.value)studentId.value=reviewStudents.value[0]?.id||''
}
async function review(){
 if(tab.value==='review'||!canReview.value||!confirmDeparture())return
 const g=invalidate();try{await disposeRaw(true)}catch(e){if(current(g))report(e);return}if(!current(g))return
 tab.value='review';clearComposer();error.value='';setHistory({sessions:[],activeSessionId:null});loading.value=true
 try{await loadParticipation(g)}catch(e){if(current(g)&&e.name!=='AbortError')report(e)}finally{if(current(g))loading.value=false}
}
function selectStudent(id){studentId.value=id;if(['review','package'].includes(linkTarget.value?.mode)&&id!==linkTarget.value.studentId)linkTarget.value=null}
async function chooseReviewView(value){if(value==='statistics'){emit('navigate',caseLearningQuery(assignmentId.value,{caseView:'statistics'}));return}const needsRoster=['statistics','history'].includes(reviewView.value);if(['review','history','statistics'].includes(linkTarget.value?.mode)&&value!=='legacy')linkTarget.value=null;reviewView.value=value;if(needsRoster){const g=generation;loading.value=true;try{await loadParticipation(g)}catch(e){if(current(g)&&e.name!=='AbortError')report(e)}finally{if(current(g))loading.value=false}}}
function beforeUnload(event){if(rawAtRisk.value||formalDraftAtRisk.value){event.preventDefault();event.returnValue=''}}
function clearRawForPageLifecycle(){
 const id=rawId.value
 // Clear synchronously so BFcache cannot restore a previous Raw conversation or draft.
 rawId.value=null;rawMessages.value=[];clearComposer();expired.value=false;performance.value=null
 if(id){
  // Creation established the CSRF token. keepalive lets this DELETE outlive the document.
  // Browsers may still refuse it or lose connectivity; server idle expiry is the fallback.
  lifecycleCleanup=api(`${base}/raw/sessions/${id}`,{method:'DELETE',keepalive:true}).catch(()=>{})
 }
}
function pageHide(){invalidate();records.value=null;reviewRoster.value=[];reviewPackageStudents.value=new Set();stageDrafts.value={};if(tab.value==='chat')clearComposer();if(tab.value==='chat'&&mode.value==='raw')clearRawForPageLifecycle()}
async function pageShow(event){
 if(!event.persisted)return
 const g=invalidate();error.value='';loading.value=true
 if(tab.value==='chat'&&mode.value==='raw')clearRawForPageLifecycle()
 await lifecycleCleanup
 if(!current(g))return
 if(tab.value==='chat'&&mode.value==='raw')await startRaw(g)
 else if(formalHistoryTarget.value||packageView.value)loading.value=false
 else if(tab.value==='review'){try{await loadParticipation(g)}catch(e){if(current(g)&&e.name!=='AbortError')report(e)}finally{if(current(g))loading.value=false}}
 else if(tab.value==='chat')await loadStage(g)
 else loading.value=false
}
onBeforeRouteLeave(()=>confirmDeparture())
onBeforeRouteUpdate((to,from)=>to.params.courseId===from.params.courseId&&to.query.section===from.query.section&&['assignment','caseView','stage','student','submission','package','message','trashed'].every(key=>to.query[key]===from.query[key])?true:confirmDeparture())
async function openDashboardTarget(g){
 const target=linkTarget.value;if(!target)return false
 if(target.invalid)throw new Error('活動連結格式無效，請從首頁重新開啟。')
 if(['statistics','history'].includes(target.mode)){
  if(!canReviewDrafts.value)throw new Error('你沒有此課程的學生學習歷程查閱權限。')
  tab.value='review';reviewView.value=target.mode;studentId.value=target.studentId||'';reviewStage.value=target.stage||'premorbid';return true
 }
 if(target.mode==='package'){
  studentId.value=target.studentId||''
  if(staffWorkspace.value){if(!canReviewFormal.value)throw new Error('你沒有此課程的正式作答審閱權限。');tab.value='review';reviewView.value='formal';await loadParticipation(g)}
  else{if(!studentPackages.value)throw new Error('此作答連結僅供正式修課學生本人使用。');tab.value='chat';mode.value=stages.value[0]?.key||'premorbid';workspaceView.value='write';packageView.value=true}
  return true
 }
 if(target.mode==='review'){
  if(!canReview.value)throw new Error('你沒有此課程的正式作答審閱權限。')
  tab.value='review';reviewView.value='legacy';reviewStage.value=target.stage;studentId.value=target.studentId;await loadParticipation(g);return true
 }
 if(props.course.courseRole!=='student'||experience.student)throw new Error('此作答連結僅供正式修課學生本人使用。')
 tab.value='chat';mode.value=target.stage;lastStage.value=target.stage;focusedTab.value=target.stage
 if(target.mode==='write')linkTarget.value={...target,mode:'formal'}
 workspaceView.value='view';return true
}
async function loadConfiguration(){
 const g=invalidate();loading.value=true;navigationError.value=''
 try{if(assignmentScope(props.navigation).invalid)throw new Error('作業連結格式無效。');const [data]=await Promise.all([api(base,options()),loadAssignments(g)]);if(!current(g))return;config.value=data;if(data.enabled){if(await openDashboardTarget(g))return;if(!props.engineering&&canReview.value){tab.value='review';reviewStage.value=stages.value[0]?.key||'premorbid';await loadParticipation(g)}else if(props.engineering&&canUseTesting.value)await startRaw(g);else{mode.value=stages.value[0]?.key||'premorbid';focusedTab.value=mode.value;await loadStage(g,true)}}}catch(e){if(current(g)&&e.name!=='AbortError'){if(linkTarget.value||assignmentId.value)navigationError.value=e.message;report(e)}}finally{if(current(g))loading.value=false}
}
onMounted(()=>{window.addEventListener('beforeunload',beforeUnload);window.addEventListener('pagehide',pageHide);window.addEventListener('pageshow',pageShow);void loadConfiguration()})
watch(()=>[auth.user?.id,experience.student,props.course.id,props.course.courseRole],()=>{invalidate();records.value=null;reviewRoster.value=[];reviewPackageStudents.value=new Set();studentId.value='';stageDrafts.value={};clearComposer();packageEnvelope.value={packages:[]};packageReady.value=false;selectedModelProfile.value='';attempt.value=null;if(config.value)config.value={...config.value,canInspectRequests:false,canChooseModel:false,canReviewDrafts:false,modelProfiles:[]};void disposeRaw()},{flush:'sync'})
onBeforeUnmount(()=>{destroyed=true;invalidate();window.removeEventListener('beforeunload',beforeUnload);window.removeEventListener('pagehide',pageHide);window.removeEventListener('pageshow',pageShow);void disposeRaw()})
</script>

<template>
 <section ref="chatRoot" class="surface case-analysis" aria-label="個案分析 AI 助教">
  <div class="section-title"><h2><MessagesSquare :size="22" aria-hidden="true"/> 個案分析 AI 助教</h2><span v-if="canTrialStages&&tab==='chat'&&currentModelName" class="muted" data-current-model>模型：{{currentModelName}}</span></div>
  <div v-if="error&&!showComposerError&&!navigationError" data-chat-error="page" class="error-box" role="alert"><p>{{error}}</p><div v-if="showDiagnostics&&failureDiagnostic" data-failure-diagnostic><div class="failure-diagnostic-title"><strong>教師診斷：{{failureDiagnostic.code}}</strong><ReplyDiagnostics :model-name="failureDiagnostic.modelName||''" @performance="openFailurePerformance(failureDiagnostic,failureInspection)"/></div><p>{{failureDiagnostic.reason}}</p><p v-if="failureDiagnostic.upstreamStatus">模型服務 HTTP {{failureDiagnostic.upstreamStatus}}</p><small>診斷僅保留於本頁，不寫入聊天歷史；模型未提供的原因不會推測。</small></div><button v-if="canInspectRequests&&failureInspection" class="button secondary" type="button" data-action="failed-request" @click="openFailureRequest()">查看失敗請求</button></div>
  <p v-if="!config&&loading" role="status">載入 AI 助教中…</p>
  <button v-if="!config&&!loading" class="button secondary" @click="loadConfiguration">重新載入 AI 助教</button>
  <p v-if="config&&!config.enabled" class="empty-inline">此課程尚未啟用個案分析 AI 助教。</p>
  <p v-if="navigationError" role="alert" class="error-box">{{navigationError}} <button class="button secondary" @click="loadConfiguration">重新載入</button></p>
  <template v-if="config?.enabled&&!navigationError">
   <div class="case-assignment-scope"><label>個案分析作業<select data-case-assignment :value="assignmentId||''" :disabled="busy||loading||assignmentsLoading" @change="changeAssignment"><option value="">舊版／未指定作業</option><option v-if="assignmentId&&!assignments.some(item=>item.id===assignmentId)" :value="assignmentId">指定作業</option><option v-for="item in assignments" :key="item.id" :value="item.id">{{item.title}}{{item.canWrite?'':' · 唯讀'}}</option></select></label><RouterLink v-if="canTrialStages" :to="{path:`/courses/${course.id}`,query:{section:'home'}}" class="button secondary">管理課程作業</RouterLink><p v-if="assignmentError" class="error-text" role="alert">{{assignmentError}} <button class="button secondary" @click="loadAssignments(generation)">重試作業清單</button></p><p v-if="!scopeCanWrite" class="field-hint">此作業目前僅供查閱歷史紀錄。</p></div>
   <nav v-if="staffWorkspace&&!engineering" class="workspace-tabs teacher-workspace-tabs" role="tablist" aria-label="教師功能" data-teacher-workspace-navigation @keydown="navigateWorkspace">
    <button :id="teacherTabId('review')" type="button" role="tab" class="mode-tab" data-teacher-workspace="students" :aria-selected="tab==='review'" :aria-controls="`${tabPrefix}-teacher-panel`" :tabindex="teacherFocus==='review'?0:-1" :disabled="loading||busy||!canReview" @focus="teacherFocus='review'" @click="review"><UsersRound :size="18" aria-hidden="true"/>學習歷程</button>
    <button :id="teacherTabId('chat')" type="button" role="tab" class="mode-tab" data-teacher-workspace="practice" :aria-selected="tab==='chat'" :aria-controls="`${tabPrefix}-teacher-panel`" :tabindex="teacherFocus==='chat'?0:-1" :disabled="loading||busy" @focus="teacherFocus='chat'" @click="choosePractice"><Settings :size="18" aria-hidden="true" data-settings-icon/>AI 助教設定</button>
   </nav>
   <div :id="`${tabPrefix}-teacher-panel`" :role="staffWorkspace&&!engineering?'tabpanel':undefined" :aria-labelledby="staffWorkspace&&!engineering?teacherTabId(tab):undefined">
   <p v-if="config.isPractice&&!studentPreview&&tab==='chat'" class="practice-notice">教師／助教 AI 助教設定：可測試各階段回應並調整提示詞與教學規則；測試紀錄不計入正式學生統計。各階段提示詞目前由 AI 協助擬定，尚未經過專業調教與驗證。</p>
   <div v-if="studentPreview" class="practice-notice" data-student-writing-preview><p>學生作答預覽：可查看各階段作答要求，無法在此輸入或送出內容。模型測試請返回教學模式。</p><a class="button primary" data-action="return-teaching" :href="`/courses/${course.id}?section=case-analysis&view=teaching`">返回教學模式做模型測試</a></div>
   <p v-else-if="!config.canChat" class="practice-notice">目前為唯讀檢視，無法傳送訊息或建立對話。</p>
   <nav v-if="tab!=='review'" class="workspace-tabs" role="tablist" aria-label="作答與歷史" data-workspace-navigation @keydown="navigateWorkspace">
    <button v-for="item in [{key:'write',label:'作答'},{key:'view',label:'歷史'}]" :key="item.key" :id="workspaceTabId(item.key)" type="button" role="tab" class="mode-tab" :data-workspace-tab="item.key" :aria-selected="activeWorkspace===item.key" :aria-controls="`${tabPrefix}-workspace-panel`" :tabindex="focusedWorkspace===item.key?0:-1" :disabled="loading||(busy&&mode!=='raw')||(item.key==='write'&&!canViewWriting)" @focus="focusedWorkspace=item.key" @click="chooseWorkspace(item.key)"><component :is="item.key==='write'?PencilLine:ClipboardCheck" class="workspace-tab-icon" :size="17" aria-hidden="true"/>{{item.label}}</button>
    <button v-if="canUseTesting" :id="workspaceTabId('raw')" type="button" role="tab" class="mode-tab" data-mode="raw" :aria-selected="activeWorkspace==='raw'" :aria-controls="`${tabPrefix}-workspace-panel`" :tabindex="focusedWorkspace==='raw'?0:-1" :disabled="busy||loading" @focus="focusedWorkspace='raw'" @click="chooseWorkspace('raw')"><MessagesSquare class="workspace-tab-icon" :size="17" aria-hidden="true"/>模型測試</button>
   </nav>
   <div :id="`${tabPrefix}-workspace-panel`" :role="tab==='review'?'region':'tabpanel'" :aria-label="tab==='review'?'學生作答內容':undefined" :aria-labelledby="tab==='review'?undefined:workspaceTabId(activeWorkspace)" class="workspace-panel">
   <label v-if="tab==='review'&&!['statistics','history'].includes(reviewView)&&(canReviewFormal||canReviewDrafts)" class="review-student-select">選擇學生<select data-review-student-select :value="studentId" :disabled="loading||busy" @change="selectStudent($event.target.value)"><option value="" disabled>請選擇學生</option><option v-if="studentId&&!reviewStudents.some(s=>s.id===studentId)" :value="studentId">指定學生</option><option v-for="student in reviewStudents" :key="student.id" :value="student.id" :disabled="reviewView==='formal'&&!reviewPackageStudents.has(student.id)">{{student.studentNumber}} {{student.displayName}}{{student.isEnrolled===false?' · 原修課學生':''}}</option></select></label>
   <template v-if="tab==='review'">    <nav v-if="canReviewFormal||canReviewDrafts" aria-label="學生作答查閱方式" class="review-view-actions"><button v-if="canReviewFormal" type="button" class="button secondary" data-review-view="formal" :aria-pressed="reviewView==='formal'" @click="chooseReviewView('formal')">繳交紀錄</button><button v-if="canReviewDrafts" type="button" class="button secondary" data-review-view="drafts" :aria-pressed="reviewView==='drafts'" @click="chooseReviewView('drafts')">歷史作答</button><button v-if="canReviewDrafts" type="button" class="button secondary" data-review-view="statistics" :aria-pressed="['statistics','history'].includes(reviewView)" @click="chooseReviewView('statistics')">學習歷程統計</button></nav></template>
   <p v-if="formal&&course.courseRole==='student'&&!config.isPractice" v-show="composingStage" class="case-question" data-case-question>問題一：請依照以下個案分析架構進行作答，並形成個案概念化</p>
   <nav v-if="formal&&(tab!=='review'||['drafts','legacy'].includes(reviewView)||linkTarget?.mode==='review')" class="chat-modes" role="tablist" aria-label="分析階段" data-phase-navigation @keydown="navigateTabs">
    <div v-for="stage in stages" :key="stage.key" class="stage-tab-group"><button class="mode-tab" role="tab" :id="`${tabPrefix}-${stage.key}`" :aria-label="stage.label" :aria-controls="`${tabPrefix}-panel`" :tabindex="focusedTab===stage.key?0:-1" @focus="focusedTab=stage.key" :data-mode="stage.key" :aria-selected="activeTab===stage.key" @click="chooseStage(stage.key)"><span class="phase-tab-badge" :style="{'--stage-badge-color':`var(--code-${stage.label[0]})`}">{{stage.label[0]}}</span>{{' '}}<span>{{stage.label.slice(1).trim()}}</span><CasePhaseOverview v-if="composingStage&&activeTab===stage.key" :stage="stage.key" :writing-guidance="config.writingGuidance||{}"/></button><CaseSettingsMenu v-if="canMaintainPhaseRules" :data-phase-settings="stage.key" :label="stage.label+' 設定'" :disabled="busy||loading" :items="[{key:'prompt',label:'模型提示詞',action:'edit-model-prompts',disabled:!modelPromptEditor?.canOpen},{key:'teaching',label:'教學規則',action:'edit-teaching-rules'},{key:'guide',label:'修改階段說明',action:'edit-writing-guide'}]" @select="openPhaseSettings(stage.key,$event)"/></div>
    <button v-if="studentPackages" type="button" class="mode-tab" role="tab" :id="`${tabPrefix}-package`" data-mode="package" :aria-selected="packageView" :aria-controls="`${tabPrefix}-panel`" :tabindex="focusedTab==='package'?0:-1" :disabled="busy||loading" @focus="focusedTab='package'" @click="choosePackage"><Files class="workspace-tab-icon" :size="17" aria-hidden="true"/>繳交預覽</button>
   </nav>
   <div :role="formal?'tabpanel':undefined" :tabindex="formal?0:undefined" :id="`${tabPrefix}-panel`" :aria-labelledby="formal?`${tabPrefix}-${activeTab}`:undefined" class="mode-panel">
   <CaseFormalPackages :assignment-id="assignmentId" :can-write="scopeCanWrite" v-if="studentPackages&&!formalHistoryTarget" v-show="packageView" :active="packageView" :course="course" :config="config" :student-id="packageTarget?linkTarget.studentId:''" :initial-package-id="packageTarget?linkTarget.packageId:''" :busy="busy||loading" @loaded="packageEnvelope=$event" @ready="packageReady=$event"/>
   <CaseStageGuidance v-if="formal&&tab==='chat'" v-show="composingStage" :stage="mode" :teacher="canTrialStages" :classifications="config.classifications||[]" :visible="composingStage" single-phase :show-categories="false" :show-comparison="false" :writing-guidance="config.writingGuidance||{}"><template v-if="canMaintainPhaseRules" #header-actions><CaseSettingsMenu data-guidance-settings icon="gear" label="階段說明設定" :disabled="busy||loading" :visible="composingStage" :items="[{key:'guide',label:'編輯階段說明',action:'edit-writing-guide'}]" @select="openPhaseSettings(mode,$event)"/></template></CaseStageGuidance>
   <CaseClassificationDefinitions v-if="formal&&tab==='chat'" v-show="composingStage" data-compose-classifications :classifications="config.classifications||[]" :visible="composingStage"><template v-if="canMaintainPhaseRules" #header-actions><CaseSettingsMenu data-definition-settings icon="gear" label="分類定義設定" :disabled="busy||loading" :visible="composingStage" :items="[{key:'classification',label:'編輯分類定義',action:'edit-rules'}]" @select="classificationEditor?.open($event.trigger)"/></template></CaseClassificationDefinitions>

   <template v-if="tab==='review'">
    <p class="field-hint">{{canReviewDrafts?'可直接查閱本課學生的 AI 作答歷程，或檢閱學生選定的正式繳交版本。':'可查閱本課學生正式繳交的作答與 AI 回饋。'}}</p>

    <CaseLearningStatistics v-if="canReviewDrafts&&reviewView==='statistics'" :course="course" :assignment-id="assignmentId" :enabled="canReviewDrafts"/>
    <CaseLearningHistory v-if="canReviewDrafts&&reviewView==='history'" :course="course" :assignment-id="assignmentId" :student-id="studentId" :stage="reviewStage" :enabled="canReviewDrafts" :initial-message-id="linkTarget?.messageId" :initial-trashed="linkTarget?.trashed" :classifications="config.classifications||[]"/>
    <CaseStudentDraftHistory :assignment-id="assignmentId" v-if="canReviewDrafts&&reviewView==='drafts'" :course="course" :student-id="studentId" :stage="reviewStage" :enabled="canReviewDrafts" :classifications="config.classifications||[]"/>

    <CaseFormalSubmissions :assignment-id="assignmentId" v-if="canReviewFormal&&(reviewView==='legacy'||linkTarget?.mode==='review')" :course="course" :config="config" :stage="reviewStage" :student-id="studentId" :initial-submission-id="linkTarget?.mode==='review'?linkTarget.submissionId:''" review read-only @select-student="selectStudent"/>
    <CaseFormalPackages ref="reviewPackage" :assignment-id="assignmentId" :can-write="scopeCanWrite" @loaded="packagesLoaded" v-else-if="canReviewFormal&&(!canReviewDrafts||reviewView==='formal')" :course="course" :config="config" :student-id="studentId" :initial-package-id="packageTarget?linkTarget.packageId:''" review @select-student="selectStudent"/>
    <p v-else-if="!canReviewFormal" class="field-hint">目前沒有查看學生作答的權限。</p>
   </template>
   <template v-else-if="formalHistoryTarget"><CaseFormalSubmissions :assignment-id="assignmentId" :course="course" :config="config" :stage="mode" :initial-submission-id="linkTarget.submissionId" :student-id="linkTarget.studentId" history-only read-only/></template>
   <template v-else-if="mode==='raw'">
    <button v-if="config.canChat" type="button" class="button secondary" data-action="clear-raw" @click="clearRaw"><RotateCcw :size="16" aria-hidden="true"/> {{expired?'對話已逾時，重新開始':'清除並重新開始'}}</button>
    <button v-if="config.canChat&&rawCapacityReached" type="button" class="button secondary" data-action="recover-raw" :disabled="loading||busy" @click="recoverRawCapacity">清除本帳號的暫存聊天並重新開始</button>
   </template>
   <template v-else-if="!packageView">
    <p class="field-hint">{{stageLabel(mode)}}的每份作答與配對 AI 回饋各自保留，可依模型篩選。每次只將本次作答與當前階段提示送給 AI，歷次版本不會再次送入模型。</p>
   </template>
   <p v-if="loading" role="status">載入對話中…</p>
   <div v-else-if="tab==='chat'&&!formalHistoryTarget" v-show="!packageView" :class="{'feedback-workspace':formal,'is-writing':formal&&workspaceView==='write'}">
     <label v-if="formal&&(entries.length||historyModels.length)" v-show="workspaceView==='view'" class="history-select">模型篩選<select data-history-model-filter :value="historyModel" :disabled="busy||loading" @change="filterHistory"><option value="">全部模型</option><option v-for="item in historyModels" :key="item.key" :value="item.key">{{item.label}}</option></select></label>
    <div v-if="formal" v-show="workspaceView==='view'" class="feedback-rail">
    <aside class="round-sidebar" aria-label="回饋輪次">
     <h3>{{trashView?'已刪除':'作答版本'}} <span class="muted">{{historyTotal}}</span></h3>
     <RevisionHistoryList :options="roundOptions" :model-value="selectedRound?.id||''" :disabled="busy||loading" @update:model-value="selectRound" @remove="removeRound"/>
     <p v-if="history.pagination&&historyTotal" class="muted" role="status">已載入 {{visibleRounds.length}} / {{historyTotal}} 筆</p>
     <p v-if="historyError" data-history-error class="error-text" role="alert">{{historyError}}</p>
     <button v-if="history.pagination?.nextCursor!=null" type="button" class="button primary" data-action="load-more-history" :disabled="busy||loading||historyLoading" @click="loadMoreHistory">{{historyLoading?'載入中…':historyError?'重試載入更多':'載入更多（5 筆）'}}</button>
     <p v-if="!visibleRounds.length" class="empty-inline">{{trashView?'此篩選下目前沒有已刪除的作答。':historyModel?'此模型尚無作答紀錄。':'完成 AI 分析後，版本會列在這裡。'}}</p>
     <AnswerRevisionDiff v-if="!trashView" :key="diffScope" :revisions="revisions"/>
     <button type="button" class="button secondary trash-toggle" data-action="toggle-trash" :aria-pressed="trashView" :disabled="busy||loading" @click="toggleTrash">{{trashView?'返回回饋輪次':'已刪除'}}（{{trashTotal}}）</button>
     <p class="muted trash-notice">已刪除的作答與回饋仍會保留，可隨時還原；正式學習統計不變。</p>
    </aside>
    </div>
    <div class="round-detail">
    <section v-show="!formal||workspaceView==='view'" :id="formal?`${workspaceTabId('view')}-panel`:undefined"  class="feedback-reading">

     <div v-if="formal&&selectedRound" class="round-heading"><h3>#{{selectedEntry?.number}}</h3><span class="muted">{{date(selectedRound.createdAt)}}</span><button v-if="canManageRounds&&trashView" type="button" class="button secondary" data-action="restore-round" :disabled="busy||loading||selectedRound.status==='pending'" @click="moveRound(true)">還原此輪作答</button></div>
     <div class="chat-log" role="log" aria-live="polite" aria-label="對話內容" :aria-busy="busy">
      <p v-if="!shownMessages.length&&!busy" class="empty-inline">{{formal?'尚無回饋，請切換至「作答」完成 AI 分析。':'尚無訊息。'}}</p>
      <article v-for="(message,index) in shownMessages" :key="message.id||index" :id="message.role==='assistant'?resultAnchor(message,index):undefined" :data-result-anchor="message.role==='assistant'?'':undefined" :tabindex="message.role==='assistant'?-1:undefined" class="chat-message" :class="message.role==='user'?'from-user':'from-assistant has-diagnostics'"><div class="message-author"><TutorAvatar v-if="message.role==='assistant'"/><strong>{{message.role==='user'?(formal?'學生作答':'使用者'):(formal?'AI 回饋':'AI 助教')}}</strong></div><PhaseAnnotatedAnswer v-model:display-mode="annotationDisplayMode" v-if="formal&&message.role==='user'" :key="`${diffScope}:${session?.id}:${message.id}`" :content="message.content" :stage="activeStage" :has-feedback="feedback?.status==='completed'" :annotations="feedback?.annotations||[]" :classifications="roundClassifications"><template v-if="!readonly" #actions><button type="button" class="button secondary" data-action="revise-answer" :disabled="busy||loading||selectedRound.status!=='completed'" @click="reviseAnswer" title="將此版本帶回作答框修改"><PencilLine :size="16" aria-hidden="true"/>修改此版本<ArrowUpLeft :size="16" aria-hidden="true"/></button></template></PhaseAnnotatedAnswer><p v-else class="message-content">{{message.content}}</p><CaseNoClassificationsNotice :formal="formal" :feedback="message"/><CaseClassificationDefinitions v-if="canTrialStages&&formal&&message.role==='user'" :classifications="roundClassifications" :visible="workspaceView==='view'"/><small v-if="message.createdAt" class="muted">{{date(message.createdAt)}}</small><span v-if="message.status==='pending'" role="status"> 等待回覆中</span><span v-if="message.status==='failed'" class="error-text"> 回覆失敗，原訊息已保留</span><button v-if="message.role==='user'&&message.status==='failed'&&!readonly&&canRetryMessage(message)" class="button secondary" :disabled="busy" data-action="retry-message" @click="retryMessage(message)">重試回覆</button><ReplyDiagnostics v-if="message.role==='assistant'&&showDiagnostics" :model-name="message.modelName||''" :can-inspect-requests="canInspectRequests" @performance="openPerformance(message)" @request="openPerformance(message,'request')"/></article>
     </div>
    </section>
   <form v-if="tab==='chat'&&canViewWriting" v-show="!formal||workspaceView==='write'" :id="formal?`${workspaceTabId('write')}-panel`:undefined"  class="chat-composer" @submit.prevent="send">
    <h3 v-if="formal" class="phase-composer-title">{{stageLabel(mode)}} · 作答與 AI 分析</h3>
    <p v-if="formal&&course.courseRole==='student'&&!config.isPractice&&!studentPreview" class="field-hint">先取得 AI 分析並修改作答；再切換「歷史」檢閱，準備完成後至「繳交預覽」確認各階段最新作答並繳交。</p>
    <p v-if="revisionParent" class="revision-notice">以 #{{revisionParentNumber}} 為基礎撰寫新版本；分析後保留既有版本。<button type="button" class="button secondary" :disabled="busy" @click="cancelRevision">取消修改</button></p>
    <label for="case-chat-draft">{{formal?'本階段作答':'訊息'}}<textarea id="case-chat-draft" v-model="draft" :rows="formal?10:4" :maxlength="maxCharacters" :disabled="readonly||busy||loading||expired" :placeholder="studentPreview?'學生將在此輸入本階段作答（預覽無法輸入）':formal?'請輸入本階段的個案內容':'模型測試用對話，不套用各階段教學提示詞與分類規則。教學分析逾時時，可在此切換模型、簡短提問，確認模型是否能正常回應。'" @keydown="composerKeydown" @compositionstart="composing=true" @compositionend="composing=false" @blur="composing=false" /></label>
    <div class="composer-input-options"><small class="muted">{{draft.length}} / {{maxCharacters}} 字</small><label v-if="mode==='raw'" class="choice-label enter-send-toggle" title="開啟後按 Enter 傳送，Shift+Enter 換行"><input v-model="enterToSend" type="checkbox" role="switch" aria-label="Enter 傳送" data-enter-send :disabled="readonly||busy||loading||expired"/><span>Enter 傳送</span><small v-if="enterToSend" class="muted">Shift+Enter 換行</small></label></div>
    <div v-if="error&&showComposerError" data-chat-error="composer" class="error-box" role="alert"><p>{{error}}</p><div v-if="showDiagnostics&&failureDiagnostic" data-failure-diagnostic><div class="failure-diagnostic-title"><strong>教師診斷：{{failureDiagnostic.code}}</strong><ReplyDiagnostics :model-name="failureDiagnostic.modelName||''" @performance="openFailurePerformance(failureDiagnostic,failureInspection)"/></div><p>{{failureDiagnostic.reason}}</p><p v-if="failureDiagnostic.upstreamStatus">模型服務 HTTP {{failureDiagnostic.upstreamStatus}}</p><small>診斷僅保留於本頁，不寫入聊天歷史；模型未提供的原因不會推測。</small></div><button v-if="canInspectRequests&&failureInspection" class="button secondary" type="button" data-action="failed-request" @click="openFailureRequest()">查看失敗請求</button></div>
    <div v-if="replyPending||latestResult||replyFailure" class="composer-feedback">
     <AiReplyWaiting :class="replyPending||replyFailure?'chat-message from-assistant':'reply-ready'" :formal="formal" :hints="requestHints" :failed="!!replyFailure" :completed="!replyPending&&!replyFailure&&!!latestResult" :result-href="latestResult?`#${latestResult.anchor}`:undefined" :result-label="`${formal?'查看最新回饋':'查看最新回覆'}${latestResult?.number?`（#${latestResult.number}）`:''}`" @view-result="visitLatestResult"><template #failure><div v-if="replyFailure" class="reply-failure-details"><p>{{replyFailure.message}}</p><div v-if="showDiagnostics&&replyFailure.diagnostic" data-failure-diagnostic><div class="failure-diagnostic-title"><strong>教師診斷：{{replyFailure.diagnostic.code}}</strong><ReplyDiagnostics :model-name="replyFailure.diagnostic.modelName||''" @performance="openFailurePerformance(replyFailure.diagnostic,replyFailure.inspection)"/></div><p>{{replyFailure.diagnostic.reason}}</p><p v-if="replyFailure.diagnostic.upstreamStatus">模型服務 HTTP {{replyFailure.diagnostic.upstreamStatus}}</p><small>診斷僅保留於本頁，不寫入聊天歷史；模型未提供的原因不會推測。</small></div><div class="reply-failure-actions"><button type="button" class="button primary" data-action="retry-reply" :disabled="readonly||busy||loading||expired||!draft.trim()||draft.length>maxCharacters" @click="send">{{formal&&failedDraft?'重試回覆':'重新送出'}}</button><button v-if="canInspectRequests&&replyFailure.inspection" type="button" class="button secondary" data-action="failed-request" @click="openFailureRequest(replyFailure.inspection)">查看失敗請求</button></div></div></template></AiReplyWaiting>
    </div>
    <div class="composer-actions">
     <label v-if="canChooseModel" class="model-select">本次回覆模型<select data-model-select :value="selectedModelProfile" :disabled="busy||loading||expired" @change="chooseModel"><option value="">環境預設（{{config.modelName}}）</option><option v-for="profile in modelProfiles" :key="profile.key" :value="profile.key">{{profile.label}} · {{profile.modelName}}</option></select></label>
     <button type="submit" class="button primary" :disabled="readonly||busy||loading||expired||!draft.trim()||draft.length>maxCharacters"><Send :size="16" aria-hidden="true"/> {{busy?'AI 回覆中…':failedDraft?'重試這則訊息':attempt?'重送同一則訊息':formal?(canTrialStages?'驗證調整後的 AI 回饋內容':'取得 AI 回饋'):'傳送'}}</button>
    </div>
    <small v-if="canChooseModel" class="field-hint">每次送出只傳給所選模型；切換保留草稿與對話，歷次回饋保留當時模型。</small>
   </form>

    </div>
   </div>
   <template v-if="canMaintainPhaseRules">
    <CaseWritingGuideEditor ref="writingGuideEditor" :course="course" :config="config" :stage="settingsStage" @saved="rulesSaved"/>
    <CaseModelPrompts ref="modelPromptEditor" headless :course="course" :stage="settingsStage" :can-maintain-rules="config.canMaintainRules" :model-profiles="modelProfiles" :default-model-profile="config.defaultModelProfile" :selected-model-profile="selectedModelProfile" :disabled="busy||loading" @saved="modelPromptsSaved"/>
    <CaseTeachingRules ref="teachingRuleEditor" headless :course="course" :config="config" :stage="settingsStage" @saved="rulesSaved"/>
    <CaseClassificationRules ref="classificationEditor" headless :course="course" :config="config" @saved="rulesSaved"/>
   </template>
   <ChatPerformanceDialog :open="!!performance" :metrics="performance?.metrics||null" :title="performance?.title" :model-name="performance?.modelName" :prompt-version="performance?.promptVersion" :initial-tab="performance?.initialTab" :can-inspect-requests="canInspectRequests" :request-inspection="canInspectRequests?performance?.requestInspection||null:null" @close="performance=null"/>
   </div>
   </div>
   </div>
  </template>
 </section>
</template>

<style scoped>
.case-assignment-scope{display:flex;align-items:end;gap:12px;flex-wrap:wrap;margin:16px 0}.case-assignment-scope label{display:flex;flex-direction:column;gap:6px;min-width:0;max-width:100%}.case-assignment-scope select{min-height:44px;max-width:100%;box-sizing:border-box}.case-assignment-scope p{flex-basis:100%;margin:0}

.stage-tab-group{display:flex;align-items:stretch;flex:0 0 auto;min-width:0}
.teacher-workspace-tabs{margin-bottom:20px}.teacher-workspace-tabs .mode-tab{display:inline-flex;align-items:center;gap:8px}.teacher-workspace-tabs [data-teacher-workspace=practice]{margin-inline-start:auto}

.review-view-actions{display:flex;gap:8px;flex-wrap:wrap;margin:16px 0}.review-view-actions [aria-pressed=true]{background:var(--action);color:#fff;border-color:var(--action)}.review-student-select{display:grid;gap:8px;max-width:560px;margin:16px 0}.review-student-select select{min-width:0;width:100%}
.reply-failure-details{line-height:1.8}.reply-failure-details p{margin:8px 0}.reply-failure-details [data-failure-diagnostic]{border-top:1px solid var(--line);padding-top:12px;margin-top:12px}.reply-failure-details small{display:block;color:var(--muted)}.reply-failure-actions{display:flex;gap:8px;flex-wrap:wrap;margin-top:16px}
.workspace-tab-icon{flex:none}
.composer-input-options{display:flex;align-items:center;justify-content:space-between;gap:8px 16px;flex-wrap:wrap;margin-top:8px}.enter-send-toggle{display:flex;align-items:center;gap:8px;flex-wrap:wrap;min-height:36px;font-size:.8rem;font-weight:500;cursor:pointer}.enter-send-toggle input{margin:0}.enter-send-toggle small{font-size:.75rem;font-weight:400}
.phase-tab-badge{display:inline-flex;align-items:center;justify-content:center;flex:none;min-width:26px;height:26px;padding:2px 6px;border-radius:6px;background:var(--stage-badge-color);color:#fff;font-size:.85rem;font-weight:700;line-height:1}
.trash-toggle{display:flex;min-height:44px;margin-top:12px}.trash-notice{font-size:.8rem;line-height:1.7;margin:10px 0}

.model-select{display:grid;gap:8px;margin:18px 0;max-width:650px}.model-select select{width:100%;min-width:0}.feedback-workspace{display:grid;grid-template-columns:minmax(200px,240px) minmax(0,1fr);gap:20px;margin:20px 0;align-items:start}.round-sidebar,.category-sidebar{min-width:0;border:1px solid var(--line);border-radius:10px;padding:14px;background:var(--surface)}.round-sidebar h3,.category-sidebar h3,.round-heading h3{margin:0;font-size:1rem}.round-sidebar select{width:100%;min-width:0;max-width:100%}.round-detail{min-width:0}.round-heading{display:flex;gap:12px;align-items:center;flex-wrap:wrap}.round-heading .button{margin-left:auto}.feedback-workspace .chat-log{max-height:none;margin:16px 0;overflow:visible}.feedback-workspace .chat-message{width:100%;max-width:100%;box-sizing:border-box}.revision-notice{padding:12px;background:var(--accent-soft);overflow-wrap:anywhere}.revision-notice .button{margin-left:8px}@media(max-width:1050px){.feedback-workspace{grid-template-columns:minmax(0,1fr)}.round-heading .button{margin-left:0}.round-sidebar{padding:12px}}
.case-analysis{padding:24px;min-width:0}.section-title,.chat-modes,.chat-history-actions,.composer-actions{display:flex;align-items:center;gap:10px;flex-wrap:wrap}.section-title{justify-content:space-between}.section-title h2{display:flex;align-items:center;gap:8px;margin:0}.chat-modes{margin:20px 0}.chat-modes .button[aria-pressed=true]{background:var(--action);color:#fff;border-color:var(--action)}.practice-notice{padding:12px 16px;background:var(--accent-soft);border-left:4px solid var(--accent);border-radius:6px}.chat-log{display:flex;flex-direction:column;gap:14px;margin:20px 0;max-height:65vh;overflow-y:auto;overflow-wrap:anywhere}.chat-message{padding:14px 16px;border:1px solid var(--line);border-radius:10px;background:var(--surface);max-width:95%;min-width:0}.from-user{align-self:flex-end;background:var(--accent-soft)}.from-assistant{align-self:flex-start;background:color-mix(in srgb,#438b88 12%,var(--surface));border-color:color-mix(in srgb,#438b88 30%,var(--line));border-radius:18px 18px 18px 5px}.message-author{display:flex;align-items:center;gap:12px}.from-assistant .message-content{line-height:1.9}.from-assistant .message-author{margin-bottom:12px}.message-content{white-space:pre-wrap;overflow-wrap:anywhere;margin:8px 0}.chat-message .button{margin:8px}.chat-composer{border-top:1px solid var(--line);padding-top:16px}.chat-composer label,.history-select,.review-stage{display:grid;gap:8px}.chat-composer textarea{resize:vertical;min-height:100px}.feedback-workspace .chat-composer textarea{min-height:260px;line-height:1.8}.case-question{margin:0 0 16px;line-height:1.8;overflow-wrap:anywhere}.phase-composer-title{margin:0 0 12px;font-size:1.1rem}.round-detail>.category-sidebar{margin:18px 0}.composer-actions{justify-content:space-between;margin-top:10px}.history-select,.review-stage{margin:16px 0;max-width:450px}.error-text{color:var(--danger)}.data-table td{vertical-align:top}.button{white-space:normal}.table-scroll{max-width:100%;overflow-x:auto}@media(max-width:600px){.case-analysis{padding:16px}.chat-modes{display:grid;grid-template-columns:1fr 1fr}.chat-modes button:first-child{grid-column:1/-1}.chat-modes .button{min-height:44px}.chat-message{max-width:100%}.section-title{align-items:flex-start;flex-direction:column}}

.chat-modes{display:flex;flex-wrap:nowrap;gap:0;overflow-x:auto;max-width:100%;margin:20px 0 0;border-bottom:1px solid var(--line);scrollbar-width:thin}.mode-tab{display:inline-flex;align-items:center;justify-content:center;gap:7px;flex-shrink:0;min-height:48px;padding:12px 16px;border:0;border-bottom:3px solid transparent;background:transparent;color:var(--muted);font:inherit;font-weight:600;white-space:nowrap;cursor:pointer}.mode-tab[aria-selected=true]{border-bottom-color:var(--accent);color:var(--accent);background:var(--accent-soft)}.mode-tab:hover{color:var(--text)}.mode-tab:focus-visible,.mode-panel:focus-visible{outline:2px solid var(--accent);outline-offset:-3px}.mode-panel{padding-top:18px;min-width:0}.error-box p{margin:6px 0}.error-box [data-failure-diagnostic]{border-top:1px solid currentColor;margin-top:10px;padding-top:10px;overflow-wrap:anywhere}.error-box .button{margin-top:10px}
.composer-actions{align-items:end}.model-select{flex:1 1 280px;min-width:0;max-width:540px}.model-select select{width:100%;min-width:0}.chat-composer>.field-hint{display:block;margin-top:8px}@media(max-width:600px){.model-select{max-width:none;flex-basis:100%}.composer-actions>.button{width:100%}}
.composer-feedback .chat-message{max-width:100%}.reply-ready{padding:12px 14px;border:1px solid var(--line);border-radius:8px;background:var(--accent-soft);line-height:1.8}.from-assistant[data-result-anchor]{scroll-margin-top:100px}.from-assistant[data-result-anchor]:focus{outline:2px solid var(--accent);outline-offset:3px}

.feedback-rail{display:grid;gap:14px;min-width:0;align-self:start}.category-empty{font-size:.85rem;line-height:1.7;margin:12px 0 0}.category-host{min-width:0}
@media(max-width:1050px){.feedback-rail{position:static;max-height:none;overflow:visible}}
.failure-diagnostic-title{display:flex;align-items:center;justify-content:space-between;gap:12px}
.chat-message.has-diagnostics{position:relative;padding-right:72px}.has-diagnostics>.reply-diagnostics{position:absolute;top:14px;right:12px}
@media(max-width:600px){.chat-message.has-diagnostics{min-height:125px;padding-right:76px}}

.feedback-workspace>.history-select{grid-column:1/-1;width:min(100%,52rem);min-width:0;max-width:none;margin:0}
.feedback-workspace>.history-select select{width:100%;min-width:0;max-width:100%;box-sizing:border-box}
.workspace-tabs{display:flex;gap:0;overflow-x:auto;max-width:100%;border-bottom:1px solid var(--line);min-width:0;margin-top:20px;scrollbar-width:thin}.workspace-panel{min-width:0}.workspace-tabs .mode-tab{flex:0 0 auto;min-width:100px}.feedback-workspace.is-writing{grid-template-columns:minmax(0,1fr)}.feedback-reading{min-width:0}.feedback-reading>.category-sidebar{margin:18px 0}.workspace-tabs .mode-tab:disabled{cursor:default}.workspace-tabs [data-mode=raw]{margin-inline-start:auto}.workspace-tabs [data-mode=raw]:not([aria-selected=true]){font-weight:400;color:var(--muted)}
</style>
