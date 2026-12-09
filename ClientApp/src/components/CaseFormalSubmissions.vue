<script setup>
import {computed,onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {api as requestApi} from '../api'
import {withAssignment} from '../utils/caseAssignmentScope'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import PhaseAnnotatedAnswer from './PhaseAnnotatedAnswer.vue'
import CaseClassificationDefinitions from './CaseClassificationDefinitions.vue'
import AnswerRevisionDiff from './AnswerRevisionDiff.vue'
import CaseFormalRoster from './CaseFormalRoster.vue'
const props=defineProps({course:{type:Object,required:true},assignmentId:String,config:{type:Object,required:true},stage:{type:String,required:true},selectedRound:Object,selectedNumber:Number,initialSubmissionId:{type:String,default:''},historyOnly:Boolean,readOnly:Boolean,draft:{type:String,default:''},busy:Boolean,review:Boolean,studentId:{type:String,default:''}})
function api(path,options){return requestApi(withAssignment(path,props.assignmentId),options)}
const emit=defineEmits(['loaded','ready','select-student'])
const envelope=ref({submissions:[],assignments:[]}),loading=ref(false),loaded=ref(false),saving=ref(false),error=ref(''),targetError=ref(false),selectedId=ref(''),rosterStudent=ref(''),assignmentId=ref(''),reason=ref(''),displayMode=ref('underline')
let generation=0,controller,request=null,destroyed=false
const base=computed(()=>`/courses/${props.course.id}/case-analysis/submissions`)
const staff=computed(()=>['teacher','ta'].includes(props.course.courseRole)&&!experience.student)
const teachingPractice=computed(()=>!props.review&&(props.config.isPractice===true||['teacher','ta'].includes(props.course.courseRole)))
const canRead=computed(()=>!experience.student&&(props.review?staff.value&&(props.config.canReviewFormal??props.config.canReview)===true:props.course.courseRole==='student'))
const canSubmit=computed(()=>!props.readOnly&&!props.historyOnly&&props.course.courseRole==='student'&&!experience.student&&!props.config.isPractice&&props.config.canChat===true&&props.config.canSubmitFormal!==false&&!props.review)
const students=computed(()=>{
 if(envelope.value.students)return envelope.value.students
 // Older response fixtures and rolling deployments can still show known submitters.
 const found=new Map();for(const item of envelope.value.submissions)if(!found.has(item.studentId))found.set(item.studentId,{id:item.studentId,displayName:item.studentName||item.studentId,isEnrolled:true});return [...found.values()]
})
const reviewStudent=computed(()=>props.studentId||rosterStudent.value||envelope.value.submissions.filter(s=>s.stage===props.stage).slice().sort((a,b)=>String(b.submittedAt||'').localeCompare(String(a.submittedAt||''))||b.version-a.version)[0]?.studentId||students.value.find(s=>s.isEnrolled!==false)?.id||students.value[0]?.id||'')
const reviewPerson=computed(()=>students.value.find(s=>s.id===reviewStudent.value))
const stageTitle=computed(()=>({premorbid:'A 病前功能',illnessCourse:'B 疾病病程',functionalAssessment:'C 功能評估結果',psychosocial:'D 心理社會條件'}[props.stage]||props.stage))
function selectReviewStudent(id){if(id===reviewStudent.value)return;rosterStudent.value=id;selectedId.value='';reason.value='';request=null;emit('select-student',id)}
const versions=computed(()=>envelope.value.submissions.filter(s=>s.stage===props.stage&&(!props.review||s.studentId===reviewStudent.value)).sort((a,b)=>b.version-a.version))
const selected=computed(()=>targetError.value?undefined:versions.value.find(s=>s.id===selectedId.value)||versions.value[0])
const formalRevisions=computed(()=>versions.value.filter(item=>item.studentId===selected.value?.studentId).sort((a,b)=>a.version-b.version).map(item=>({id:item.id,label:date(item.submittedAt),content:item.answer})))
const latest=computed(()=>versions.value[0])
const draftMatches=computed(()=>!props.draft||props.draft===props.selectedRound?.content)
const ready=computed(()=>canSubmit.value&&loaded.value&&!props.busy&&!loading.value&&!saving.value&&props.selectedRound?.status==='completed'&&!props.selectedRound?.trashedAt&&(!latest.value||latest.value.status==='returned'))
const canWriteReview=computed(()=>!props.readOnly&&props.review&&staff.value&&loaded.value&&props.config.canChat!==false&&(props.config.canReviewFormal??props.config.canReview)===true&&selected.value&&!versions.value.some(s=>s.studentId===selected.value.studentId&&s.version>selected.value.version))
const canReturn=computed(()=>canWriteReview.value&&['submitted','accepted'].includes(selected.value?.status))
const canAccept=computed(()=>canWriteReview.value&&selected.value?.status==='submitted')
const statusLabel=value=>({submitted:'已正式繳交',accepted:'已確認完成',returned:'已退回'}[value]||value)
const reviewLabel=value=>({comment:'教師評語',accepted:'確認完成',returned:'退回修改'}[value]||value)
const classifications=computed(()=>selected.value?.ruleSnapshot||props.config.classifications||[])
function date(value){return value?new Date(value).toLocaleString('zh-TW'):'尚無紀錄'}
function accept(data,preferred){envelope.value={submissions:data.submissions||[],assignments:data.assignments||[],students:data.students};if(!envelope.value.assignments.some(item=>item.id===assignmentId.value))assignmentId.value='';selectedId.value=preferred||'';emit('loaded',envelope.value)}
async function load(){
 const g=++generation;controller?.abort();controller=new AbortController();error.value='';loading.value=true;loaded.value=false;targetError.value=false;rosterStudent.value='';request=null;accept({})
 if(!canRead.value){loading.value=false;return}
 try{const data=await api(base.value,{signal:controller.signal});if(!destroyed&&g===generation){accept(data);loaded.value=true;if(props.initialSubmissionId){if(versions.value.some(item=>item.id===props.initialSubmissionId&&(!props.studentId||item.studentId===props.studentId)))selectedId.value=props.initialSubmissionId;else{targetError.value=true;error.value='找不到可存取的指定繳交版本，請確認課程、學生及作答階段。'}}}}catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'正式繳交載入失敗。'}finally{if(!destroyed&&g===generation)loading.value=false}
}
async function submit(){
 if(!ready.value)return
 if(!window.confirm(`確認將${props.selectedNumber?`作答 #${props.selectedNumber}`:'所選已分析作答'}正式繳交給本課教師？只繳交此版本及配對 AI 回饋，輸入框未送出的修改不會一起繳交。繳交後需教師退回才能再次繳交。`))return
 const key=JSON.stringify([props.selectedRound.id,assignmentId.value,latest.value?.id||null]);if(request?.key!==key)request={key,id:crypto.randomUUID()}
 const g=generation;saving.value=true;error.value=''
 try{const data=await api(base.value,{method:'POST',signal:controller.signal,body:{requestId:request.id,messageId:props.selectedRound.id,assignmentId:assignmentId.value||null,expectedPreviousId:latest.value?.id||null}});if(!destroyed&&g===generation){accept(data);request=null}}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'正式繳交失敗，請重試。'}finally{if(!destroyed&&g===generation)saving.value=false}
}
async function returnSubmission(){
 if(!canReturn.value||!reason.value.trim()||saving.value)return
 const g=generation,id=selected.value.id;saving.value=true;error.value=''
 try{const data=await api(`${base.value}/${id}/return`,{method:'POST',signal:controller.signal,body:{reason:reason.value.trim()}});if(!destroyed&&g===generation){accept(data,id);reason.value=''}}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'退回失敗，請重試。'}finally{if(!destroyed&&g===generation)saving.value=false}
}
async function saveReview(acceptVersion=false){
 if(!canWriteReview.value||saving.value||(acceptVersion?!canAccept.value:!reason.value.trim()))return
 const id=selected.value.id,comment=reason.value.trim(),key=JSON.stringify([id,acceptVersion,comment]);if(request?.key!==key)request={key,id:crypto.randomUUID()}
 const g=generation;saving.value=true;error.value=''
 try{const data=await api(`${base.value}/${id}/${acceptVersion?'accept':'comments'}`,{method:'POST',signal:controller.signal,body:{requestId:request.id,comment}});if(!destroyed&&g===generation){accept(data,id);reason.value='';request=null}}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'審閱儲存失敗，請重試。'}finally{if(!destroyed&&g===generation)saving.value=false}
}
watch(loaded,value=>emit('ready',value),{immediate:true,flush:'sync'})
watch(()=>[props.course.id,props.assignmentId,props.course.courseRole,auth.user?.id,experience.student,props.review,canRead.value],()=>{saving.value=false;reason.value='';void load()},{immediate:true,flush:'sync'})
watch(()=>props.selectedRound?.id,()=>{request=null})
watch(()=>[props.stage,props.studentId],()=>{selectedId.value='';targetError.value=false;reason.value='';request=null})
function forget(){generation++;controller?.abort();loaded.value=false;loading.value=false;saving.value=false;request=null;reason.value='';accept({})}
function restored(event){if(event.persisted&&!destroyed)void load()}
onMounted(()=>{window.addEventListener('pagehide',forget);window.addEventListener('pageshow',restored)})
onBeforeUnmount(()=>{destroyed=true;generation++;controller?.abort();window.removeEventListener('pagehide',forget);window.removeEventListener('pageshow',restored)})
</script>

<template>
 <section v-if="!teachingPractice&&(!readOnly||review||initialSubmissionId||envelope.submissions.length||error)" class="formal-submissions" aria-label="正式繳交">
  <h3>{{review?'學生作答繳交情形':historyOnly?'作答繳交紀錄':'將所選作答繳交給老師'}}</h3>
  <p class="field-hint">{{readOnly?'舊階段繳交紀錄僅供查閱；新作答請至繳交預覽，確認各階段最新作答後繳交。':review?'由左側名冊選擇學生，查看目前階段的正式作答與教師評語；未交者也會列出。':'本課教師可查閱 AI 作答歷程；按「確認繳交」才會保存各階段最新作答，並保留當時作答與 AI 回饋。'}}</p>
  <p v-if="error" role="alert" class="error-text">{{error}} <button type="button" class="button secondary" :disabled="saving" @click="load">重新載入繳交版本</button></p>
  <p v-if="loading" role="status">載入繳交版本中…</p>
  <template v-if="canSubmit">
   <p v-if="course.title" class="field-hint">本課程：{{course.title}}</p>
   <p v-if="selectedRound" data-formal-selected-answer><strong>選定作答{{selectedNumber?` #${selectedNumber}`:''}}</strong> · {{date(selectedRound.createdAt)}}<br>可直接繳交給本課教師，不必指定其他作業。</p>
   <p v-if="!draftMatches" class="field-hint" data-formal-draft-warning>輸入框尚有不同內容；本次只繳交選定的已分析版本，未送出的修改不會一起繳交。</p>
   <p v-else-if="selectedRound?.status!=='completed'" class="field-hint">請先完成此階段的 AI 分析並選擇要繳交的分析版本。</p>
   <p v-if="['submitted','accepted'].includes(latest?.status)" class="field-hint">{{latest.status==='accepted'?'教師已確認此版本完成；如需重新繳交，請教師先退回。':'目前已有繳交版本，需教師退回後才能重新繳交。'}}</p>
   <button type="button" class="button primary" data-action="submit-formal" :disabled="!ready" @click="submit">{{saving?'正式繳交中…':'正式繳交給老師'}}<span v-if="selectedRound">（{{selectedNumber?`作答 #${selectedNumber}`:'所選分析版本'}}）</span></button>
   <details v-if="envelope.assignments.length" class="assignment-link-option"><summary>對應作業（選填）</summary><label class="assignment-select">對應作業（選填）<select v-model="assignmentId" :disabled="saving||busy"><option value="">不對應作業</option><option v-for="item in envelope.assignments" :key="item.id" :value="item.id">{{item.title}}</option></select></label></details>
  </template>
  <p v-else-if="!review&&!historyOnly" class="field-hint">教學練習與唯讀預覽不會建立正式繳交。</p>
  <div :class="{'formal-review-layout':review&&loaded}">
  <CaseFormalRoster v-if="review&&loaded&&canRead" :students="students" :submissions="envelope.submissions" :stage="stage" :selected="reviewStudent" :busy="saving" @select="selectReviewStudent"/>
  <div class="formal-review-detail">
  <h4 v-if="review&&reviewPerson" class="formal-review-person">{{reviewPerson.displayName}} <small class="muted">{{reviewPerson.studentNumber}} · {{stageTitle}}</small></h4>
  <label v-if="versions.length" class="formal-version-select">歷次繳交紀錄<select :value="selected?.id" :disabled="saving" @change="selectedId=$event.target.value;targetError=false;reason='' "><option v-for="item in versions" :key="item.id" :value="item.id">{{review?`${item.studentName||item.studentId} · `:''}}{{date(item.submittedAt)}} · 第 {{item.version}} 版 · {{statusLabel(item.status)}}</option></select></label>
  <AnswerRevisionDiff v-if="formalRevisions.length>=2" :key="`${stage}:${selected?.studentId}`" :revisions="formalRevisions"/>
  <article v-if="selected" :key="selected.id" class="formal-snapshot" :data-submission="selected.id">
   <h4>{{date(selected.submittedAt)}}</h4>
   <p class="muted">第 {{selected.version}} 版 · {{statusLabel(selected.status)}}</p>
   <p v-if="selected.status==='returned'" class="return-reason">退回時間：{{date(selected.returnedAt)}}<br>退回原因：{{selected.returnReason}}</p>
   <details :open="review||historyOnly"><summary>查看正式作答與 AI 回饋</summary><PhaseAnnotatedAnswer v-model:display-mode="displayMode" :content="selected.answer" :stage="stage" has-feedback :annotations="selected.annotations||[]" :classifications="classifications"/><CaseClassificationDefinitions v-if="staff" :classifications="classifications"/><div class="formal-feedback"><h4>AI 回饋</h4><p>{{selected.feedback}}</p></div></details>
   <section v-if="selected.reviews?.length" class="formal-review-history" aria-label="教師評語與處理紀錄"><h4>教師評語與處理紀錄</h4><article v-for="event in selected.reviews" :key="event.id" class="formal-review-event"><strong>{{reviewLabel(event.action)}}</strong><small class="muted">{{event.reviewerName}} · {{date(event.createdAt)}}</small><p v-if="event.comment">{{event.comment}}</p></article></section>
   <div v-if="canWriteReview" class="return-editor"><label>教師評語<textarea v-model="reason" rows="3" maxlength="2000" :disabled="saving"/></label><p class="field-hint">可單獨儲存評語；確認完成時評語可留白；此操作不代表評分合格，也不會自動公布成績。退回修改時必須填寫原因。</p><div class="formal-review-actions"><button type="button" class="button secondary" data-action="save-formal-comment" :disabled="saving||!reason.trim()" @click="saveReview(false)">儲存評語</button><button v-if="canAccept" type="button" class="button primary" data-action="accept-formal" :disabled="saving" @click="saveReview(true)">確認完成</button><button v-if="canReturn" type="button" class="button secondary" data-action="return-formal" :disabled="saving||!reason.trim()" @click="returnSubmission">退回修改</button></div></div>
  </article>
  <p v-else-if="!loading" class="empty-inline" data-formal-missing>{{reviewPerson?`${reviewPerson.displayName} 尚未正式繳交 ${stageTitle}。`:'此階段尚無正式繳交。'}}</p>
  </div>
  </div>
 </section>
</template>

<style scoped>
.formal-review-layout{display:grid;grid-template-columns:minmax(240px,300px) minmax(0,1fr);gap:20px;align-items:start;margin-top:16px}.formal-review-detail{min-width:0}.formal-review-person{margin:0 0 14px}.formal-review-person small{display:block;margin-top:6px;font-weight:400}@media(max-width:900px){.formal-review-layout{grid-template-columns:minmax(0,1fr)}}

.formal-review-history{margin-top:18px;border-top:1px solid var(--line)}.formal-review-event{padding:12px 0;border-bottom:1px solid var(--line)}.formal-review-event small{display:block;margin-top:4px}.formal-review-event p{white-space:pre-wrap;overflow-wrap:anywhere;line-height:1.8}.formal-review-actions{display:flex;gap:8px;flex-wrap:wrap}
.formal-submissions{min-width:0;border:1px solid var(--line);border-radius:10px;padding:16px;margin:18px 0}.formal-submissions h3{font-size:1.05rem;margin:0 0 10px}.formal-submissions label{display:grid;gap:8px;margin:12px 0}.formal-submissions select,.formal-submissions textarea{width:100%;min-width:0;box-sizing:border-box}.formal-submissions textarea{resize:vertical}.formal-snapshot{margin-top:14px;overflow-wrap:anywhere}.formal-snapshot h4{margin:12px 0}.formal-feedback p{white-space:pre-wrap;line-height:1.8}.formal-snapshot summary{cursor:pointer;padding:10px 0}.return-reason{padding:12px;background:var(--accent-soft);white-space:pre-wrap}.return-editor{border-top:1px solid var(--line);margin-top:16px}.error-text{color:var(--danger)}
</style>
