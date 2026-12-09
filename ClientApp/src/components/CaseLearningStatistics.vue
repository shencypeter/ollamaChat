<script setup>
import {computed,onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import {withAssignment,caseLearningQuery} from '../utils/caseAssignmentScope'
import LearningModelDetails from './LearningModelDetails.vue'
import CaseLearningExportButton from './CaseLearningExportButton.vue'
const props=defineProps({course:{type:Object,required:true},assignmentId:String,enabled:Boolean})
const allowed=computed(()=>props.enabled&&props.course.courseRole==='teacher'&&!experience.student)
const data=ref(null),loading=ref(false),error=ref(''),search=ref(''),status=ref('all'),page=ref(1)
const submissionGroup=ref('hasSubmission')
const appliedFilters=ref(null)
const exportEndpoint=computed(()=>appliedFilters.value?withAssignment(`/courses/${props.course.id}/case-analysis/learning-export?${new URLSearchParams(appliedFilters.value)}`,props.assignmentId):'')
const groupLabels={hasSubmission:'已繳交作業',missing:'尚未繳交作業'}
const groupCounts=computed(()=>data.value?{hasSubmission:data.value.summary.enrolled-data.value.summary.missing,missing:data.value.summary.missing}:null)
const phases=[['premorbid','A'],['illnessCourse','B'],['functionalAssessment','C'],['psychosocial','D']]
const summaryLabels={enrolled:'學生總數',missing:'尚未繳交',handed:'目前已繳交',pendingReview:'待審閱',returned:'已退回',completed:'已完成'}
const statusLabel=value=>({missing:'尚未繳交',submitted:'待審閱',pendingReview:'待審閱',returned:'已退回',accepted:'已完成',completed:'已完成'}[value]||value)
const stage=(student,key)=>student.stages?.find(item=>item.stage===key)
const coverage=value=>!value?'尚無有效分析':value.percentage==null?`${value.identified}/${value.total} · 不適用`:`${value.identified}/${value.total} · ${value.percentage}%`
const date=value=>value?new Date(value).toLocaleString('zh-TW'):'尚無紀錄'
const target=student=>({path:`/courses/${props.course.id}`,query:caseLearningQuery(props.assignmentId,{caseView:'history',student:student.id})})
let generation=0,controller,destroyed=false
async function load(nextPage=1){
 const g=++generation;controller?.abort();controller=new AbortController();data.value=null;appliedFilters.value=null;error.value='';page.value=nextPage
 if(!allowed.value){loading.value=false;return}
 loading.value=true
 const filter=submissionGroup.value==='missing'?'missing':status.value==='all'?'hasSubmission':status.value
 const filters={search:search.value.trim(),status:filter},query=new URLSearchParams({page:String(nextPage),pageSize:'20',...filters})
 try{const result=await api(withAssignment(`/courses/${props.course.id}/case-analysis/learning-statistics?${query}`,props.assignmentId),{signal:controller.signal});if(!destroyed&&g===generation&&allowed.value){data.value=result;appliedFilters.value=filters}}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'學習歷程統計載入失敗。'}finally{if(g===generation)loading.value=false}
}
function chooseGroup(value){if(submissionGroup.value===value)return;submissionGroup.value=value;status.value='all';void load()}
watch(()=>[props.course.id,props.assignmentId,allowed.value,auth.user?.id],()=>{search.value='';status.value='all';submissionGroup.value='hasSubmission';void load()},{immediate:true,flush:'sync'})
function forget(){generation++;controller?.abort();data.value=null;appliedFilters.value=null;error.value='';loading.value=false}
function exportScopeInvalid(cause){forget();error.value=cause.message||'課程或作業權限已變更，請重新查詢。'}
function restored(event){if(event.persisted)void load(page.value)}
onMounted(()=>{window.addEventListener('pagehide',forget);window.addEventListener('pageshow',restored)})
onBeforeUnmount(()=>{destroyed=true;forget();window.removeEventListener('pagehide',forget);window.removeEventListener('pageshow',restored)})
</script>
<template>
 <section v-if="allowed" class="learning-statistics" aria-label="學習歷程統計" data-learning-statistics>
  <h3>學習歷程統計</h3>
  <CaseLearningExportButton :endpoint="exportEndpoint" :disabled="loading||!data" description="依已查詢條件匯出全部分頁，並於同一份 Excel 納入這批學生在本課程的測驗與一般作業紀錄。" @scope-invalid="exportScopeInvalid"/>
  <p class="field-hint">{{data?.assignmentTitle||'舊版／未指定作業'}}。目前已繳交＝待審閱＋已完成，摘要數字有重疊，請勿相加。</p>
  <p v-if="!assignmentId" class="field-hint">正式繳交次數與事件以 ABCD 整份繳交計算。</p>
  <dl v-if="data" class="learning-summary"><div v-for="(label,key) in summaryLabels" :key="key"><dt>{{label}}</dt><dd :data-summary="key">{{data.summary?.[key]??0}}</dd></div></dl>
  <div class="learning-groups" role="group" aria-label="依正式繳交紀錄分組">
   <button v-for="(label,key) in groupLabels" :key="key" type="button" class="button" :class="{primary:submissionGroup===key,secondary:submissionGroup!==key}" :aria-pressed="submissionGroup===key" :data-learning-group="key" @click="chooseGroup(key)">{{label}}<span class="learning-group-count">{{groupCounts?`${groupCounts[key]} 人`:'—'}}</span></button>
  </div>
  <p class="field-hint">分組人數為本作業的全班人數。「已繳交作業」包含至少正式繳交過一次的同學，也包含目前已退回者；只有草稿或 AI 分析紀錄仍屬「尚未繳交作業」。</p>
  <form class="learning-filters" @submit.prevent="load()"><label>搜尋姓名或學號<input v-model="search" maxlength="100" data-learning-search/></label><label v-if="submissionGroup==='hasSubmission'">繳交狀態<select v-model="status" data-learning-status><option value="all">全部狀態</option><option value="submitted">待審閱</option><option value="returned">已退回</option><option value="accepted">已完成</option></select></label><button class="button secondary" :disabled="loading">查詢</button></form>
  <p class="field-hint">版本數含已刪除、等待及失敗的作答；重試同一作答不增加版本。最近有效 AI 分析為最近完成且未刪除的版本，可能不是最新作答。</p>
  <p class="field-hint">未正式繳交的作答版本只計已保存的紀錄，不包含輸入框中尚未送出的文字。</p>
  <p class="field-hint">AI 分類辨識涵蓋率僅供觀察，不代表正確率、成績或學習進步／退步。模型與分類設定不同會影響數字。</p>
  <p v-if="loading" role="status">載入學習歷程統計中…</p><p v-if="error" role="alert" class="error-box">{{error}} <button class="button secondary" @click="load(page)">重試</button></p>
  <div v-if="data" class="learning-table-scroll" tabindex="0" role="region" aria-label="學生學習歷程統計表">
   <table class="learning-table"><thead><tr><th scope="col">學生</th><th scope="col">狀態</th><th scope="col">正式繳交／退回</th><th v-for="[,label] in phases" :key="label" scope="col">{{label}} 版本／最近有效分析</th><th scope="col">版本總數／AI 完成</th><th scope="col">最後更新</th><th scope="col">檢視</th></tr></thead>
    <tbody><tr v-for="student in data.students" :key="student.id" :data-learning-student="student.id"><th scope="row">{{student.displayName}}<small>{{student.studentNumber||'學號未提供'}}</small></th><td>{{statusLabel(student.status)}}</td><td>{{student.formalSubmissionCount}} 次／{{student.returnCount}} 次</td><td v-for="[key,label] in phases" :key="key"><strong>{{stage(student,key)?.versionCount??0}} 版</strong><small>{{coverage(stage(student,key)?.latestAnalysis)}}</small><small v-if="stage(student,key)?.latestAnalysis" class="latest-analysis-info">#{{stage(student,key).latestAnalysis.number}}<LearningModelDetails :analysis="stage(student,key).latestAnalysis" :label="`${student.displayName} · ${label} 作答 #${stage(student,key).latestAnalysis.number} 分析資訊`"/></small></td><td>{{student.totalVersionCount}}／{{student.analyzedVersionCount}}<small>未正式繳交的作答版本 {{student.draftVersionCount}}</small></td><td>{{date(student.lastUpdatedAt)}}</td><td><RouterLink :to="target(student)" class="button secondary">個別學習歷程</RouterLink></td></tr></tbody>
   </table><p v-if="!data.students?.length" class="empty-inline">{{groupLabels[submissionGroup]}}的名單中沒有符合條件的學生。</p>
  </div>
  <nav v-if="data" class="learning-pagination" aria-label="學生統計分頁"><button class="button secondary" :disabled="loading||page<=1" @click="load(page-1)">上一頁</button><span>{{groupLabels[submissionGroup]}} · 第 {{page}} 頁 · 符合條件 {{data.total}} 位</span><button class="button secondary" :disabled="loading||!data.hasMore" @click="load(page+1)">下一頁</button></nav>
 </section>
</template>
<style scoped>
.learning-table .latest-analysis-info{display:flex;align-items:center;gap:4px;flex-wrap:wrap}
.learning-groups{display:flex;flex-wrap:wrap;gap:12px;margin-top:20px}.learning-groups .button{display:inline-flex;align-items:center;gap:10px;min-height:44px;max-width:100%;flex-wrap:wrap}.learning-group-count{border:1px solid currentColor;border-radius:999px;padding:2px 8px;font-size:.85rem;white-space:nowrap}
.learning-summary{display:grid;grid-template-columns:repeat(auto-fit,minmax(110px,1fr));gap:12px}.learning-summary>div{padding:12px;border:1px solid var(--line);border-radius:10px}.learning-summary dt{font-size:.9rem}.learning-summary dd{font-size:1.4rem;margin:8px 0 0}.learning-filters,.learning-pagination{display:flex;gap:12px;flex-wrap:wrap;align-items:end;margin:16px 0}.learning-filters label{display:flex;flex-direction:column;gap:6px;min-width:0}.learning-filters input,.learning-filters select{min-height:44px;max-width:100%;box-sizing:border-box}.learning-table-scroll{max-width:100%;overflow-x:auto}.learning-table{width:100%;border-collapse:collapse;min-width:1050px;text-align:left}.learning-table th,.learning-table td{padding:12px;border-bottom:1px solid var(--line);vertical-align:top}.learning-table small{display:block;overflow-wrap:anywhere;margin-top:6px}.learning-pagination{align-items:center}.learning-statistics{min-width:0}@media(max-width:600px){.learning-filters label{width:100%}.learning-summary{grid-template-columns:repeat(2,minmax(0,1fr))}}
</style>
