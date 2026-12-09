<script setup>
import {computed,nextTick,onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import {withAssignment,caseLearningQuery} from '../utils/caseAssignmentScope'
import CaseStudentDraftHistory from './CaseStudentDraftHistory.vue'
import AnswerRevisionDiff from './AnswerRevisionDiff.vue'
import LearningModelDetails from './LearningModelDetails.vue'
import CaseLearningTimeline from './CaseLearningTimeline.vue'
import CaseLearningExportButton from './CaseLearningExportButton.vue'
const props=defineProps({course:{type:Object,required:true},assignmentId:String,studentId:String,stage:{type:String,default:'premorbid'},initialMessageId:String,initialTrashed:Boolean,enabled:Boolean,classifications:{type:Array,default:()=>[]}})
const allowed=computed(()=>props.enabled&&props.course.courseRole==='teacher'&&!experience.student)
const exportEndpoint=computed(()=>props.studentId?withAssignment(`/courses/${props.course.id}/case-analysis/learning-export?${new URLSearchParams({studentId:props.studentId})}`,props.assignmentId):'')
const data=ref(null),loading=ref(false),error=ref(''),page=ref(1),comparison=ref([]),comparing=ref(false),compareError=ref(''),diff=ref(null)
const selectedStage=ref(props.stage),versions=ref(null),detailMessageId=ref(props.initialMessageId),stageResults=ref(null),minimumHeight=ref(0)
const phases=[['premorbid','A 病前功能'],['illnessCourse','B 疾病病程'],['functionalAssessment','C 功能評估結果'],['psychosocial','D 心理社會條件']]
const date=value=>value?new Date(value).toLocaleString('zh-TW'):'未記錄'
const query=extra=>caseLearningQuery(props.assignmentId,extra)
const target=extra=>({path:`/courses/${props.course.id}`,query:query(extra)})
const versionTarget=row=>target({caseView:'history',student:props.studentId,stage:row.stage,message:row.id,...(row.trashedAt?{trashed:'true'}:{})})
const relation=row=>({initial:'首次作答',revised:'修改內容',unchanged:'相同內容再次送出／分析',repeated:'與更早版本相同內容',different:'內容與前版不同'}[row.contentRelation]||'內容關係未記錄')
const coverage=row=>!row.coverage?'尚未分析':row.coverage.percentage==null?`${row.coverage.identified}/${row.coverage.total} · 不適用`:`${row.coverage.identified}/${row.coverage.total} · ${row.coverage.percentage}%`
let generation=0,controller,compareController,destroyed=false
function clear(keepSummary=false){generation++;controller?.abort();compareController?.abort();if(!keepSummary){data.value=null;minimumHeight.value=0}versions.value=null;comparison.value=[];comparing.value=false;compareError.value='';diff.value?.dismiss()}
function reserveViewport(){const bounds=stageResults.value?.getBoundingClientRect();if(bounds)minimumHeight.value=Math.max(0,Math.ceil(window.innerHeight-bounds.top))}
async function load(nextPage=1,keepSummary=false){
 clear(keepSummary);const g=generation;controller=new AbortController();page.value=nextPage;error.value=''
 if(!allowed.value||!props.studentId){loading.value=false;return}
 loading.value=true
 const params=new URLSearchParams({stage:selectedStage.value,page:String(nextPage),pageSize:'20'})
 try{const result=await api(withAssignment(`/courses/${props.course.id}/case-analysis/learning-history/${props.studentId}?${params}`,props.assignmentId),{signal:controller.signal});if(!destroyed&&g===generation&&allowed.value){data.value=result;versions.value=result}}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError'){if([401,403,404].includes(e.status)){data.value=null;minimumHeight.value=0}error.value=e.message||'個別學習歷程載入失敗。'}}finally{if(g===generation)loading.value=false}
}
function chooseStage(key){if(key===selectedStage.value||!phases.some(([value])=>value===key))return;reserveViewport();selectedStage.value=key;detailMessageId.value=null;void load(1,true)}
function changePage(nextPage){reserveViewport();void load(nextPage,true)}
async function compare(row,event){
 if(!allowed.value||comparing.value||!row.comparedMessageId)return
 const g=generation,trigger=event.currentTarget;compareController?.abort();compareController=new AbortController();comparing.value=true;compareError.value='';comparison.value=[]
 const params=new URLSearchParams({stage:row.stage,left:row.comparedMessageId,right:row.id})
 try{const result=await api(withAssignment(`/courses/${props.course.id}/case-analysis/learning-history/${props.studentId}/compare?${params}`,props.assignmentId),{signal:compareController.signal});if(destroyed||g!==generation||!allowed.value)return;comparison.value=result.revisions||[];if(comparison.value.length!==2)throw new Error('找不到可比較的兩份指定版本。');await nextTick();if(g===generation&&allowed.value)await diff.value?.show(trigger)}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')compareError.value=e.message||'版本比較載入失敗。'}finally{if(g===generation)comparing.value=false}
}
watch(()=>[props.course.id,props.assignmentId,props.studentId,props.stage,allowed.value,auth.user?.id],()=>{selectedStage.value=props.stage;detailMessageId.value=props.initialMessageId;void load()},{immediate:true,flush:'sync'})
function forget(){clear();error.value='';loading.value=false}
function exportScopeInvalid(cause){forget();detailMessageId.value=null;error.value=cause.message||'課程、作業或學生權限已變更，請重新查詢。'}
function restored(event){if(event.persisted)void load(page.value)}
onMounted(()=>{window.addEventListener('pagehide',forget);window.addEventListener('pageshow',restored)})
onBeforeUnmount(()=>{destroyed=true;forget();window.removeEventListener('pagehide',forget);window.removeEventListener('pageshow',restored)})
</script>
<template>
 <section v-if="allowed" class="learning-history" aria-label="個別學習歷程" data-learning-history>
  <RouterLink :to="target({caseView:'statistics'})" class="button secondary">返回學習歷程統計</RouterLink>
  <h3>個別學習歷程<span v-if="data"> · {{data.student.displayName}} {{data.student.studentNumber}}</span></h3>
  <CaseLearningExportButton :endpoint="exportEndpoint" :disabled="loading||!data" description="匯出此學生全部 A／B／C／D 階段與版本，並於同一份 Excel 納入其在本課程的測驗與一般作業紀錄。" @scope-invalid="exportScopeInvalid"/>
  <p v-if="data" class="field-hint">{{data.assignmentTitle||'舊版／未指定作業'}}<span v-if="!data.student.isEnrolled"> · 原修課學生</span></p>
  <p v-if="!assignmentId" class="field-hint">正式繳交次數與事件以 ABCD 整份繳交計算。</p>
  <p class="field-hint">版本數含已刪除、等待及失敗作答；同一作答重試不增加版本。失敗重試的逐次時間與模型明細未另行保存。</p>
  <p class="field-hint">分類涵蓋率僅供觀察，不代表正確率、成績或學習進步／退步；不同模型與分類設定的數字不作排名。</p>
  <template v-if="data">
   <dl class="history-stage-counts"><div v-for="[key,label] in phases" :key="key"><dt>{{label}}</dt><dd>{{data.stages.find(item=>item.stage===key)?.versionCount??0}} 版／AI 完成 {{data.stages.find(item=>item.stage===key)?.analyzedVersionCount??0}}</dd></div></dl>
   <CaseLearningTimeline :timeline="data.timeline" :events="data.events" :active-stage="selectedStage">
    <template #event-link="{event}"><RouterLink :to="target({caseView:'package',student:studentId,package:event.packageId})">檢視正式繳交版本</RouterLink></template>
   </CaseLearningTimeline>
   <nav class="history-phases" aria-label="歷程分析階段"><button v-for="[key,label] in phases" :key="key" type="button" class="button secondary" :data-history-stage="key" :aria-pressed="selectedStage===key" @click="chooseStage(key)">{{label}}</button></nav>
  </template>
  <div ref="stageResults" data-history-stage-results :style="minimumHeight?{minHeight:`${minimumHeight}px`}:undefined" :aria-busy="loading">
   <p v-if="loading" role="status">載入個別學習歷程中…</p><p v-if="error" role="alert" class="error-box">{{error}} <button class="button secondary" @click="load(page,Boolean(data))">重試</button></p>
   <template v-if="versions">
    <ol class="analysis-versions"><li v-for="row in versions.analyses" :key="row.id" :data-analysis-version="row.id"><div class="analysis-version-heading"><strong>#{{row.number}} · {{row.status==='completed'?'已分析':row.status==='pending'?'等待回覆':'回覆未完成'}}{{row.trashedAt?' · 已刪除':''}}</strong><span>{{coverage(row)}}</span><LearningModelDetails :analysis="row" :label="`作答 #${row.number} 分析資訊`"/></div><p>送出 {{date(row.createdAt)}}<span v-if="row.completedAt"> · 完成 {{date(row.completedAt)}}</span></p><p>{{relation(row)}}<span v-if="row.comparedNumber"> · 比對 #{{row.comparedNumber}}</span></p><div class="analysis-version-actions"><RouterLink :to="versionTarget(row)" class="button secondary">原文與 AI 回饋</RouterLink><button v-if="row.comparedMessageId" class="button secondary" :disabled="comparing" @click="compare(row,$event)">比較 #{{row.comparedNumber}} 與 #{{row.number}}</button></div></li></ol>
    <p v-if="!versions.analyses.length">此階段尚無作答版本。</p><p v-if="compareError" role="alert" class="error-box">{{compareError}}</p><AnswerRevisionDiff ref="diff" :revisions="comparison" hide-trigger/>
    <nav class="history-pagination" aria-label="分析版本分頁"><button class="button secondary" :disabled="loading||page<=1" @click="changePage(page-1)">上一頁</button><span>第 {{page}} 頁 · 共 {{versions.total}} 版</span><button class="button secondary" :disabled="loading||!versions.hasMore" @click="changePage(page+1)">下一頁</button></nav>
    <CaseStudentDraftHistory v-if="detailMessageId" :key="`${selectedStage}:${detailMessageId}`" :course="course" :assignment-id="assignmentId" :student-id="studentId" :stage="selectedStage" :enabled="allowed" :classifications="classifications" :initial-message-id="detailMessageId" :initial-trashed="initialTrashed"/>
   </template>
  </div>
 </section>
</template>
<style scoped>
.learning-history{overflow-anchor:none}.history-phases [aria-pressed=true]{border-color:var(--accent);background:var(--accent-soft)}
.learning-history{min-width:0;overflow-wrap:anywhere}.history-stage-counts{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:12px}.history-stage-counts>div,.analysis-versions>li{padding:14px;border:1px solid var(--line);border-radius:10px}.history-stage-counts dd{margin:8px 0 0}.history-phases,.history-pagination,.analysis-version-actions{display:flex;gap:10px;flex-wrap:wrap;margin:16px 0;align-items:center}.history-phases [aria-current=page]{border-color:var(--accent);background:var(--accent-soft)}.analysis-versions{list-style:none;padding:0;display:grid;gap:12px}.analysis-version-heading{display:flex;justify-content:space-between;gap:12px;flex-wrap:wrap}.analysis-versions p{margin:8px 0}.analysis-version-actions{margin-bottom:0}@media(max-width:700px){.history-stage-counts{grid-template-columns:repeat(2,minmax(0,1fr))}}
</style>
