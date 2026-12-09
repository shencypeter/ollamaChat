<script setup>
import {computed,onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import {feedbackHistory,mergeFeedbackPages} from '../utils/caseFeedbackHistory'
import RevisionHistoryList from './RevisionHistoryList.vue'
import PhaseAnnotatedAnswer from './PhaseAnnotatedAnswer.vue'
import CaseClassificationDefinitions from './CaseClassificationDefinitions.vue'
import {withAssignment} from '../utils/caseAssignmentScope'
const props=defineProps({course:{type:Object,required:true},assignmentId:String,studentId:String,stage:String,initialMessageId:String,initialTrashed:Boolean,enabled:Boolean,classifications:{type:Array,default:()=>[]}})
const allowed=computed(()=>props.enabled&&props.course.courseRole==='teacher'&&!experience.student)
const history=ref({sessions:[]}),selectedId=ref(''),loading=ref(false),error=ref(''),trashed=ref(false),displayMode=ref('underline')
let generation=0,controller,destroyed=false
const entries=computed(()=>feedbackHistory(history.value.sessions||[]))
const selected=computed(()=>entries.value.find(entry=>entry.round.id===selectedId.value)||(props.initialMessageId?undefined:entries.value.at(-1)))
const options=computed(()=>entries.value.slice().reverse().map(entry=>({id:entry.round.id,title:`#${entry.number}`,details:[date(entry.round.createdAt),entry.round.status==='completed'?'已分析':entry.round.status==='pending'?'等待回覆':'回覆未完成']})))
const catalog=computed(()=>selected.value?.feedback?.ruleSnapshot||selected.value?.round?.ruleSnapshot||props.classifications)
function date(value){return value?new Date(value).toLocaleString('zh-TW'):'日期未記錄'}
async function load(cursor=null){
 if(!allowed.value||!props.studentId||loading.value)return
 const g=generation;controller=new AbortController();loading.value=true;error.value=''
 const query=new URLSearchParams({paged:'true'});if(trashed.value)query.set('trashed','true');if(cursor!==null)query.set('before',String(cursor))
 if(cursor===null&&props.initialMessageId)query.set('target',props.initialMessageId)
 try{const data=await api(withAssignment(`/courses/${props.course.id}/case-analysis/records/${props.studentId}/${props.stage}?${query}`,props.assignmentId),{signal:controller.signal});if(destroyed||g!==generation||!allowed.value)return;history.value=cursor===null?data:mergeFeedbackPages(history.value,data);if(cursor===null&&props.initialMessageId){selectedId.value=props.initialMessageId;if(!entries.value.some(entry=>entry.round.id===props.initialMessageId)){history.value={sessions:[]};error.value='找不到可存取的指定作答版本。'}}else if(!entries.value.some(entry=>entry.round.id===selectedId.value))selectedId.value=entries.value.at(-1)?.round.id||''}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'學生 AI 作答載入失敗。'}finally{if(g===generation)loading.value=false}
}
function reset(){generation++;controller?.abort();history.value={sessions:[]};selectedId.value='';displayMode.value='underline';error.value='';loading.value=false}
function toggleDeleted(){if(loading.value)return;reset();trashed.value=!trashed.value;void load()}
function pageHide(){reset()}
function pageShow(event){if(event.persisted){reset();void load()}}
watch(()=>[props.course.id,props.course.courseRole,props.assignmentId,props.studentId,props.stage,props.initialMessageId,props.initialTrashed,allowed.value,auth.user?.id],()=>{reset();trashed.value=props.initialTrashed;void load()},{immediate:true,flush:'sync'})
onMounted(()=>{window.addEventListener('pagehide',pageHide);window.addEventListener('pageshow',pageShow)})
onBeforeUnmount(()=>{destroyed=true;reset();window.removeEventListener('pagehide',pageHide);window.removeEventListener('pageshow',pageShow)})
</script>
<template>
 <section v-if="allowed" class="student-draft-history" aria-label="學生 AI 草稿">
  <p class="field-hint">本課學生的 AI 作答與回饋，包含尚未正式繳交的版本。此處僅供查閱，正式交件請切換「正式繳交」。</p>
  <p v-if="!studentId" class="empty-inline">請先選擇學生以查看 AI 作答。</p>
  <p v-if="error" role="alert" class="error-box">{{error}} <button type="button" class="button secondary" :disabled="loading" @click="load(history.pagination?.nextCursor??null)">重試載入</button></p>
  <div v-if="studentId" class="student-draft-workspace" data-student-draft-workspace>
   <aside aria-label="學生作答版本"><h3>{{trashed?'已刪除':'AI 作答版本'}}</h3><RevisionHistoryList :options="options" v-model="selectedId" :disabled="loading"/>
    <p v-if="history.pagination" class="field-hint">已載入 {{entries.length}} / {{history.pagination.totalCount}} 筆</p>
    <button v-if="history.pagination?.nextCursor!=null" type="button" class="button secondary" data-action="load-more-student-drafts" :disabled="loading" @click="load(history.pagination.nextCursor)">{{loading?'載入中…':'載入更多（5 筆）'}}</button>
    <button v-if="!initialMessageId" type="button" class="button secondary deleted-filter" :aria-pressed="trashed" :disabled="loading" @click="toggleDeleted">{{trashed?'返回 AI 作答':'已刪除'}}（{{history.pagination?.trashCount||0}}）</button>
   </aside>
   <article v-if="selected" class="student-draft-reading" :key="selected.round.id"><h3>作答 #{{selected.number}}</h3><p class="muted">{{date(selected.round.createdAt)}}</p>
    <PhaseAnnotatedAnswer v-model:display-mode="displayMode" :content="selected.round.content" :stage="stage" :has-feedback="selected.feedback?.status==='completed'" :annotations="selected.feedback?.annotations||[]" :classifications="catalog"/><CaseClassificationDefinitions :classifications="catalog"/>
    <section v-if="selected.feedback" class="student-draft-feedback"><h3>AI 回饋</h3><p>{{selected.feedback.content}}</p></section>
    <p v-else class="field-hint">本版本尚無完整 AI 回饋。</p>
   </article>
   <p v-else-if="!loading" class="empty-inline">{{trashed?'此階段沒有已刪除的 AI 作答。':'此學生在本階段尚無 AI 作答。'}}</p>
  </div><p v-if="loading" role="status">載入學生 AI 作答中…</p>
 </section>
</template>
<style scoped>
.student-draft-workspace{display:grid;grid-template-columns:minmax(180px,240px) minmax(0,1fr);gap:20px;margin-top:16px}.student-draft-workspace>aside,.student-draft-reading{min-width:0}.student-draft-workspace h3{font-size:1rem}.deleted-filter{display:flex;margin-top:12px}.student-draft-feedback{padding:16px;margin-top:16px;background:var(--accent-soft);border:1px solid var(--line);border-radius:10px}.student-draft-feedback>p{white-space:pre-wrap;overflow-wrap:anywhere;line-height:1.9}@media(max-width:760px){.student-draft-workspace{grid-template-columns:minmax(0,1fr)}}
</style>
