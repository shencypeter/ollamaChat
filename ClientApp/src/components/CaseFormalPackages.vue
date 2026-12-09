<script setup>
import {computed,onBeforeUnmount,onMounted,ref,useId,watch} from 'vue'
import {api as requestApi} from '../api'
import {withAssignment} from '../utils/caseAssignmentScope'
import {Check,X} from '@lucide/vue'
import {caseSubmissionState,caseSubmissionLabel} from '../utils/caseSubmissionStatus'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import PhaseAnnotatedAnswer from './PhaseAnnotatedAnswer.vue'
import CaseClassificationCoverageBadge from './CaseClassificationCoverageBadge.vue'
import CaseClassificationDefinitions from './CaseClassificationDefinitions.vue'
const props=defineProps({course:{type:Object,required:true},assignmentId:String,canWrite:{type:Boolean,default:true},config:{type:Object,required:true},review:Boolean,studentId:{type:String,default:''},initialPackageId:{type:String,default:''},active:{type:Boolean,default:true},busy:Boolean})
function api(path,options){return requestApi(withAssignment(path,props.assignmentId),options)}
const emit=defineEmits(['loaded','ready','select-student'])
const selectedPhase=ref('premorbid'),phasePrefix=`package-phases-${useId()}`
function navigatePhases(event){if(!['ArrowLeft','ArrowRight','Home','End'].includes(event.key))return;const tabs=[...event.currentTarget.querySelectorAll('[role=tab]')],index=tabs.indexOf(event.target);if(index<0)return;event.preventDefault();const next=event.key==='Home'?0:event.key==='End'?tabs.length-1:(index+(event.key==='ArrowRight'?1:-1)+tabs.length)%tabs.length;tabs[next].focus();tabs[next].click()}
const phases=[{key:'premorbid',label:'A 病前功能'},{key:'illnessCourse',label:'B 疾病病程'},{key:'functionalAssessment',label:'C 功能評估結果'},{key:'psychosocial',label:'D 心理社會條件'}]
const empty=()=>({packages:[],students:[],latest:[]})
const envelope=ref(empty()),loaded=ref(false),loading=ref(false),saving=ref(false),error=ref(''),targetError=ref(false),selectedId=ref(''),rosterStudent=ref(''),comment=ref(''),search=ref(''),filter=ref('all'),notice=ref(''),displayMode=ref('underline')
let generation=0,controller,request=null,destroyed=false
const base=computed(()=>`/courses/${props.course.id}/case-analysis/packages`)
const staff=computed(()=>['teacher','ta'].includes(props.course.courseRole)&&!experience.student)
const canRead=computed(()=>!experience.student&&(props.review?staff.value&&(props.config.canReviewFormal??props.config.canReview)===true:props.course.courseRole==='student'&&!props.config.isPractice))
const students=computed(()=>envelope.value.students)
const reviewStudent=computed(()=>props.studentId||rosterStudent.value||envelope.value.packages.slice().sort((a,b)=>String(b.submittedAt||'').localeCompare(String(a.submittedAt||''))||b.version-a.version)[0]?.studentId||students.value.find(s=>s.isEnrolled!==false)?.id||students.value[0]?.id||'')
const person=computed(()=>students.value.find(s=>s.id===reviewStudent.value))
const versions=computed(()=>envelope.value.packages.filter(p=>!props.review&&!props.studentId||p.studentId===reviewStudent.value).slice().sort((a,b)=>b.version-a.version))
const latest=computed(()=>versions.value[0])
const selected=computed(()=>targetError.value?undefined:versions.value.find(p=>p.id===selectedId.value)||versions.value[0])
// The current return reason is already displayed above the phase snapshots.
const reviewEvents=computed(()=>{
 const item=selected.value,reviews=item?.reviews||[],latestReturn=reviews.find(event=>event.action==='returned')
 return item?.status==='returned'&&latestReturn?.comment===item.returnReason?reviews.filter(event=>event!==latestReturn):reviews
})
const historical=computed(()=>selected.value&&selected.value.id!==latest.value?.id)
const canSubmit=computed(()=>canRead.value&&props.canWrite&&!props.review&&props.config.canChat===true&&props.config.canSubmitFormal!==false&&!historical.value&&!targetError.value)
const ready=computed(()=>canSubmit.value&&loaded.value&&!loading.value&&!saving.value&&!props.busy&&phases.every(p=>latestFor(p.key)?.isEligible===true)&&(!latest.value||latest.value.status==='returned'))
const canReview=computed(()=>props.review&&canRead.value&&loaded.value&&!historical.value&&!targetError.value&&props.config.canChat!==false&&selected.value)
const rosterLatest=computed(()=>{const map=new Map();for(const p of envelope.value.packages)if(!map.has(p.studentId)||map.get(p.studentId).version<p.version)map.set(p.studentId,p);return map})
const status=student=>rosterLatest.value.get(student.id)?.status||'missing'
const statusLabel=value=>caseSubmissionLabel(typeof value==='string'?{status:value}:value)
const enrolled=computed(()=>students.value.filter(s=>s.isEnrolled!==false))
const totals=computed(()=>({total:enrolled.value.length,handed:enrolled.value.filter(s=>['submitted','accepted'].includes(status(s))).length,missing:enrolled.value.filter(s=>status(s)==='missing').length,returned:enrolled.value.filter(s=>status(s)==='returned').length}))
const visibleStudents=computed(()=>students.value.filter(s=>(!search.value.trim()||`${s.displayName} ${s.studentNumber||''}`.toLocaleLowerCase().includes(search.value.trim().toLocaleLowerCase()))&&(filter.value==='all'||filter.value==='handed'&&['submitted','accepted'].includes(status(s))||status(s)===filter.value)).slice().sort((a,b)=>Number(a.isEnrolled===false)-Number(b.isEnrolled===false)||Number(status(a)==='missing')-Number(status(b)==='missing')||String(a.studentNumber||'').localeCompare(String(b.studentNumber||''),'zh-TW')||a.displayName.localeCompare(b.displayName,'zh-TW')))
const latestFor=key=>envelope.value.latest.find(item=>item.stage===key)
const canDraft=computed(()=>canReview.value&&selected.value?.status==='submitted')
const draftVersion=computed(()=>selected.value?.reviewDraft?.version||0)
const snapshotFor=key=>selected.value?.stages?.find(s=>s.stage===key)
const date=value=>value?new Date(value).toLocaleString('zh-TW'):'尚無紀錄'
const reviewLabel=value=>({comment:'教師評語',accepted:'確認完成',returned:'退回修改'}[value]||value)
function accept(data,preferred=''){envelope.value={packages:data.packages||[],students:data.students||[],latest:data.latest||[]};selectedId.value=preferred;emit('loaded',envelope.value)}
function selectStudent(id){if(id===reviewStudent.value||!rosterLatest.value.has(id))return;rosterStudent.value=id;selectedId.value='';targetError.value=false;comment.value='';request=null;emit('select-student',id)}
function selectVersion(event){selectedId.value=event.target.value;targetError.value=false;comment.value='';request=null}
async function load(preserveVersion=false,force=false){
 if(!force&&loaded.value&&props.review&&comment.value!==(selected.value?.reviewDraft?.comment||'')&&!window.confirm('目前有尚未暫存的教師評語。確定捨棄並重新載入？'))return
 const previousId=preserveVersion?selectedId.value:''
 const g=++generation;controller?.abort();controller=new AbortController();loaded.value=false;loading.value=true;saving.value=false;error.value='';notice.value='';targetError.value=false;selectedId.value='';comment.value='';request=null;accept(empty())
 if(!canRead.value){loading.value=false;return}
 try{const data=await api(base.value,{signal:controller.signal});if(!destroyed&&g===generation){accept(data,previousId);loaded.value=true;if(props.review&&!props.studentId&&reviewStudent.value)emit('select-student',reviewStudent.value);if(props.initialPackageId){if(versions.value.some(p=>p.id===props.initialPackageId&&(!props.studentId||p.studentId===props.studentId)))selectedId.value=props.initialPackageId;else{targetError.value=true;error.value='找不到可存取的指定繳交版本，請確認課程與學生。'}}}}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'繳交預覽載入失敗。'}finally{if(!destroyed&&g===generation)loading.value=false}
}
async function submit(){
 if(!ready.value||!window.confirm('確認以 A、B、C、D 各階段最新作答繳交給老師？未送出的內容不會一起繳交；繳交後需教師退回才能重新繳交。'))return
 const body={expectedLatest:Object.fromEntries(phases.map(p=>[p.key,latestFor(p.key).messageId])),expectedPreviousId:latest.value?.id||null},key=JSON.stringify(body);if(request?.key!==key)request={key,id:crypto.randomUUID()}
 await mutate('',{requestId:request.id,...body})
}
async function reviewPackage(action){
 if(!canReview.value||saving.value||props.busy||!['accept','return'].includes(action)||action==='accept'&&selected.value.status!=='submitted'||action==='return'&&!['submitted','accepted'].includes(selected.value.status)||action!=='accept'&&!comment.value.trim())return
 const id=selected.value.id,text=comment.value.trim(),key=JSON.stringify([id,action,text,draftVersion.value]);if(request?.key!==key)request={key,id:crypto.randomUUID()}
 await mutate(`/${id}/${action}`,action==='return'?{reason:text,expectedDraftVersion:draftVersion.value}:{requestId:request.id,comment:text,expectedDraftVersion:draftVersion.value},id)
}
async function saveDraft(){
 if(!canDraft.value||saving.value||props.busy)return
 await mutate(`/${selected.value.id}/draft`,{comment:comment.value,expectedVersion:draftVersion.value},selected.value.id,'PUT')
}
async function mutate(path,body,preferred='',method='POST'){
 const g=generation;saving.value=true;error.value='';notice.value=''
 try{const data=await api(`${base.value}${path}`,{method,signal:controller.signal,body});if(!destroyed&&g===generation){accept(data,preferred);if(method==='PUT')notice.value='評語已暫存，學生尚無法查看；請確認完成或退回後發布。';request=null}}
 catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'繳交或審閱處理失敗，請重試。'}finally{if(!destroyed&&g===generation)saving.value=false}
}
watch(()=>[selected.value?.id,selected.value?.reviewDraft?.version],()=>{comment.value=props.review?selected.value?.reviewDraft?.comment||'':''})
watch(loaded,value=>emit('ready',value),{immediate:true,flush:'sync'})
watch(()=>[props.course.id,props.assignmentId,props.course.courseRole,auth.user?.id,experience.student,props.review,canRead.value,props.initialPackageId],()=>{rosterStudent.value='';void load(false,true)},{immediate:true,flush:'sync'})
watch(()=>props.studentId,()=>{selectedId.value='';request=null;if(props.initialPackageId&&!versions.value.some(p=>p.id===props.initialPackageId))targetError.value=true})
watch(()=>props.active,(value,previous)=>{if(value&&!previous)void load(true)})
function forget(){generation++;controller?.abort();loaded.value=false;loading.value=false;saving.value=false;comment.value='';request=null;accept(empty())}
function restored(event){if(event.persisted&&!destroyed)void load()}
function confirmDeparture(){return !props.review||comment.value===(selected.value?.reviewDraft?.comment||'')||window.confirm('目前有尚未暫存的教師評語。確定捨棄並離開？')}
defineExpose({confirmDeparture})
onMounted(()=>{window.addEventListener('pagehide',forget);window.addEventListener('pageshow',restored)})
onBeforeUnmount(()=>{destroyed=true;forget();window.removeEventListener('pagehide',forget);window.removeEventListener('pageshow',restored)})
</script>

<template>
 <section v-if="canRead" class="formal-packages" data-case-package aria-label="繳交預覽">
  <h3>{{review?'學生繳交與審閱':'繳交預覽'}}</h3>
  <p class="field-hint">{{review?'選擇學生後查看四階段作答及審閱紀錄。暫存評語僅供教師查看；確認完成或退回時才發布。':'系統將以各階段最新作答版本作為本次繳交內容。如需修改，請返回對應階段進行修訂。'}}</p>
  <p v-if="error" role="alert" class="error-text">{{error}} <button class="button secondary" type="button" :disabled="saving" @click="load()">重新整理繳交內容</button></p>
  <p v-if="loading" role="status">載入繳交內容中…</p><p v-if="notice" role="status">{{notice}}</p>
  <div :class="{'package-review-layout':review&&loaded}">
   <aside v-if="review&&loaded" aria-label="繳交名冊" class="package-roster">
    <h4>繳交情形</h4><p data-package-roster-summary>全班 {{totals.total}} 人 · 已交 {{totals.handed}} · 未交 {{totals.missing}} · 已退回 {{totals.returned}}</p>
    <p class="field-hint">已交包含待審閱與已確認完成；AI 草稿不算繳交。</p>
    <label>搜尋學生<input v-model="search" type="search" data-package-roster-search placeholder="姓名或學號"></label>
    <label>繳交狀態<select v-model="filter" data-package-roster-status><option value="all">全部學生</option><option value="handed">已交</option><option value="missing">未交</option><option value="returned">已退回</option></select></label>
    <div class="package-roster-list"><button v-for="student in visibleStudents" :key="student.id" type="button" class="package-student case-submission-state" :data-submission-state="caseSubmissionState(rosterLatest.get(student.id))" :data-package-student="student.id" :aria-pressed="reviewStudent===student.id" :disabled="saving||busy||!rosterLatest.has(student.id)" :title="!rosterLatest.has(student.id)?'尚未繳交，無正式作答可查看':undefined" @click="selectStudent(student.id)"><strong>{{student.displayName}}</strong><span class="package-student-meta"><span>{{student.studentNumber}}</span><span class="case-status-badge">{{caseSubmissionLabel(rosterLatest.get(student.id))}}</span></span><small v-if="student.isEnrolled===false">原修課學生</small></button><p v-if="!visibleStudents.length">無符合條件的學生。</p></div>
   </aside>
   <div class="package-detail">
    <h4 v-if="review&&person">{{person.displayName}} <small>{{person.studentNumber}}</small></h4>
    <label v-if="versions.length">繳交紀錄<select data-package-version :value="selected?.id||''" :disabled="saving||busy" @change="selectVersion"><option v-if="targetError" value="" disabled>指定版本無法存取</option><option v-for="item in versions" :key="item.id" :value="item.id">第 {{item.version}} 版 · {{date(item.submittedAt)}} · {{statusLabel(item)}}</option></select></label>
    <p v-if="historical" class="field-hint" data-package-readonly>目前檢視歷史版本，僅供查閱。請選擇最新版本進行處理。</p>
    <div v-if="canSubmit" class="package-selection">
     <div class="package-choice-grid">
      <div v-for="phase in phases" :key="phase.key" class="package-choice">
       <h4>{{phase.label}}</h4>
       <template v-if="latestFor(phase.key)"><p class="field-hint">作答 #{{latestFor(phase.key).number}} · {{date(latestFor(phase.key).createdAt)}}</p><p :data-package-answer="phase.key" class="selected-answer">{{latestFor(phase.key).answer}}</p><p v-if="!latestFor(phase.key).isEligible" class="field-hint" :data-package-incomplete="phase.key">{{latestFor(phase.key).status==='pending'?'最新作答正在取得 AI 回饋，請稍後重新整理。':'最新作答尚未完成 AI 分析，請返回本階段重試或修訂。'}}</p></template>
       <p v-else class="field-hint" :data-package-incomplete="phase.key">此階段尚無作答，請先完成 AI 分析。</p>
      </div>
     </div>
     <p v-if="latest&&latest.status!=='returned'" class="field-hint">目前已繳交{{latest.status==='accepted'?'並確認完成':''}}；需教師退回後才能重新繳交。</p>
     <button type="button" class="button primary" data-action="submit-package" :disabled="!ready" @click="submit">{{saving?'繳交中…':'確認繳交'}}</button>
    </div>
    <article v-if="selected" :key="selected.id" :data-package="selected.id" class="package-snapshot">
     <h4>第 {{selected.version}} 版 · <span class="case-submission-state case-status-badge" :data-submission-state="caseSubmissionState(selected)">{{statusLabel(selected)}}</span></h4><p class="muted">{{date(selected.submittedAt)}}</p>
     <p v-if="selected.status==='returned'" class="return-reason">退回時間：{{date(selected.returnedAt)}}<br>退回原因：{{selected.returnReason}}</p>
     <nav class="package-phase-tabs" role="tablist" aria-label="正式快照階段" @keydown="navigatePhases"><button v-for="phase in phases" :key="phase.key" type="button" class="button secondary" role="tab" :id="`${phasePrefix}-${phase.key}`" :data-package-phase-tab="phase.key" :aria-selected="selectedPhase===phase.key" :aria-controls="`${phasePrefix}-${phase.key}-panel`" :tabindex="selectedPhase===phase.key?0:-1" @click="selectedPhase=phase.key">{{phase.label}} <CaseClassificationCoverageBadge :stage="phase.key" :content="snapshotFor(phase.key)?.answer||''" :annotations="snapshotFor(phase.key)?.annotations||[]" :classifications="snapshotFor(phase.key)?.ruleSnapshot||config.classifications||[]" :has-feedback="!!snapshotFor(phase.key)"/></button></nav>
     <section v-for="phase in phases" v-show="selectedPhase===phase.key" :key="phase.key" role="tabpanel" :id="`${phasePrefix}-${phase.key}-panel`" :aria-labelledby="`${phasePrefix}-${phase.key}`" :data-package-stage="phase.key"><h4 class="package-section-heading">學生作答</h4><template v-if="snapshotFor(phase.key)"><PhaseAnnotatedAnswer v-model:display-mode="displayMode" :content="snapshotFor(phase.key).answer" :stage="phase.key" has-feedback :annotations="snapshotFor(phase.key).annotations||[]" :classifications="snapshotFor(phase.key).ruleSnapshot||config.classifications||[]"/><CaseClassificationDefinitions v-if="staff" :classifications="snapshotFor(phase.key).ruleSnapshot||config.classifications||[]" :visible="active&&selectedPhase===phase.key"/><h5 class="package-section-heading">AI 回饋</h5><p class="feedback">{{snapshotFor(phase.key).feedback}}</p></template></section>
     <section v-if="reviewEvents.length" aria-label="教師評語與處理紀錄"><h4 class="package-section-heading">教師評語與處理紀錄</h4><article v-for="event in reviewEvents" :key="event.id" class="package-review-event case-submission-state" :data-submission-state="event.action" :aria-label="reviewLabel(event.action)"><strong v-if="event.action!=='returned'">{{reviewLabel(event.action)}}</strong><small>{{event.reviewerName}} · {{date(event.createdAt)}}</small><span v-if="event.comment" class="review-comment case-status-badge">{{event.comment}}</span></article></section>
     <div v-if="canReview" class="return-editor"><label><span class="package-section-heading">教師評語</span><textarea v-model="comment" rows="3" maxlength="2000" :disabled="saving||busy"/></label><p class="field-hint">暫存不會發布給學生；確認完成或退回時會發布目前評語。確認完成時可留白，退回時須填寫原因；不會自動公布成績。</p><div class="package-actions"><button type="button" class="button secondary" v-if="canDraft" data-action="save-package-comment" :disabled="saving||busy" @click="saveDraft">暫存評語</button><div class="package-decision-actions"><button v-if="selected.status==='submitted'" type="button" class="button success" data-action="accept-package" :disabled="saving||busy" @click="reviewPackage('accept')"><Check :size=17 aria-hidden="true" data-accept-icon/>確認完成</button><button v-if="['submitted','accepted'].includes(selected.status)" type="button" class="button danger" data-action="return-package" :disabled="saving||busy||!comment.trim()" @click="reviewPackage('return')"><X :size=17 aria-hidden="true" data-return-icon/>退回</button></div></div></div>
    </article>
    <p v-else-if="!loading&&!targetError" class="empty-inline" data-package-missing>{{review?`${person?.displayName||'此學生'} 尚未繳交。`:'尚無繳交紀錄。'}}</p>
   </div>
  </div>
 </section>
</template>

<style scoped>
.package-actions .button.success{background:#166534;border-color:#166534;color:#fff}.package-actions .button.success:hover:not(:disabled){background:#14532d;border-color:#14532d}.package-actions .button.danger{border-color:var(--danger-action)}.package-actions .button.danger:hover:not(:disabled){background:color-mix(in srgb,var(--danger-action),#000 15%);border-color:color-mix(in srgb,var(--danger-action),#000 15%)}

.package-selection{container:package-selection / inline-size}.package-choice-grid{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:14px;align-items:start}.package-choice{min-width:0}.package-choice h4{margin:0 0 8px;font-size:.95rem}.package-choice label{margin-top:0}.package-choice .selected-answer{margin-bottom:0}@container package-selection (max-width:1100px){.package-choice-grid{grid-template-columns:repeat(2,minmax(0,1fr))}}@container package-selection (max-width:620px){.package-choice-grid{grid-template-columns:minmax(0,1fr)}}

.package-section-heading{margin:16px 0 10px;font-size:1rem;font-weight:600;line-height:1.6}.package-section-heading small{font-size:.8rem;font-weight:400;color:var(--muted);margin-inline-start:8px}.return-editor label>.package-section-heading{margin:0}

.package-phase-tabs{display:flex;flex-wrap:wrap;gap:8px;margin:16px 0}.package-phase-tabs [aria-selected=true]{background:var(--accent-soft);border-color:var(--action)}.formal-packages{min-width:0;margin:20px 0}.formal-packages h3{margin-top:0}.formal-packages label{display:grid;gap:8px;margin:12px 0}.formal-packages select,.formal-packages input,.formal-packages textarea{width:100%;min-width:0;box-sizing:border-box}.formal-packages textarea{resize:vertical}.package-review-layout{display:grid;grid-template-columns:minmax(230px,300px) minmax(0,1fr);gap:20px;align-items:start}.package-detail{min-width:0}.package-roster,.package-choice{border:1px solid var(--line);border-radius:10px;padding:14px}.package-roster-list{max-height:560px;overflow-y:auto;display:grid;gap:8px}.package-student{text-align:left;display:grid;gap:5px;padding:12px;border:1px solid var(--line);border-radius:8px;background:var(--surface);color:var(--text);cursor:pointer}.package-student[aria-pressed=true]{border-color:var(--action);background:var(--accent-soft)}.package-selection{display:grid;gap:14px;margin:18px 0}.package-snapshot{border-top:1px solid var(--line);padding-top:12px;overflow-wrap:anywhere}.package-snapshot details{margin:12px 0;border-bottom:1px solid var(--line);padding-bottom:12px}.formal-packages summary{cursor:pointer;padding:10px 0;font-weight:600}.selected-answer,.feedback,.return-reason{white-space:pre-wrap;line-height:1.8;overflow-wrap:anywhere}.return-reason{background:var(--accent-soft);padding:12px}.package-actions{display:flex;align-items:center;flex-wrap:wrap;gap:12px}.package-decision-actions{display:flex;justify-content:flex-end;flex-wrap:wrap;gap:8px;max-width:100%;margin-inline-start:auto}.package-review-event{display:flex;align-items:baseline;flex-wrap:wrap;gap:8px 12px;border-bottom:1px solid var(--line);padding:12px 0}.package-review-event small{color:var(--muted)}.package-review-event .review-comment{white-space:pre-wrap;min-width:0;font-weight:400}.error-text{color:var(--danger)}.package-student-meta{display:flex;align-items:center;justify-content:space-between;gap:8px;flex-wrap:wrap}.package-student.case-submission-state{border-inline-start:4px solid var(--submission-color)}.package-student:disabled{background:var(--surface-soft);color:var(--muted);cursor:not-allowed}.package-student:focus-visible{outline:2px solid var(--focus);outline-offset:2px}@media(max-width:900px){.package-review-layout{grid-template-columns:minmax(0,1fr)}.package-roster-list{max-height:320px}}
</style>
