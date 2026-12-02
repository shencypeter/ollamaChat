<script setup>
import {computed,ref} from 'vue'
import {caseSubmissionState,caseSubmissionLabel} from '../utils/caseSubmissionStatus'
const props=defineProps({students:{type:Array,default:()=>[]},submissions:{type:Array,default:()=>[]},stage:String,selected:String,busy:Boolean})
const emit=defineEmits(['select'])
const search=ref(''),filter=ref('all')
const phases=[{key:'premorbid',letter:'A',label:'病前功能'},{key:'illnessCourse',letter:'B',label:'疾病病程'},{key:'functionalAssessment',letter:'C',label:'功能評估結果'},{key:'psychosocial',letter:'D',label:'心理社會條件'}]
const currentPhase=computed(()=>phases.find(p=>p.key===props.stage))
const latest=computed(()=>{const map=new Map();for(const item of props.submissions){const key=`${item.studentId}:${item.stage}`;if(!map.has(key)||map.get(key).version<item.version)map.set(key,item)}return map})
const entry=(student,stage=props.stage)=>latest.value.get(`${student.id}:${stage}`)
const status=(student,stage=props.stage)=>entry(student,stage)?.status||'missing'
const label=value=>({submitted:'待審閱',accepted:'已確認完成',returned:'已退回',missing:'未交'}[value]||value)
const enrolled=computed(()=>props.students.filter(s=>s.isEnrolled!==false))
const totals=computed(()=>({total:enrolled.value.length,handed:enrolled.value.filter(s=>['submitted','accepted'].includes(status(s))).length,missing:enrolled.value.filter(s=>status(s)==='missing').length,returned:enrolled.value.filter(s=>status(s)==='returned').length}))
const visible=computed(()=>props.students.filter(s=>(!search.value.trim()||`${s.studentNumber||''} ${s.displayName}`.toLocaleLowerCase().includes(search.value.trim().toLocaleLowerCase()))&&(filter.value==='all'||filter.value==='handed'&&['submitted','accepted'].includes(status(s))||status(s)===filter.value)).sort((a,b)=>Number(a.isEnrolled===false)-Number(b.isEnrolled===false)||Number(status(a)==='missing')-Number(status(b)==='missing')||String(a.studentNumber||'').localeCompare(String(b.studentNumber||''),'zh-TW')||a.displayName.localeCompare(b.displayName,'zh-TW')||a.id.localeCompare(b.id)))
const groups=computed(()=>[{label:'本課學生',students:visible.value.filter(s=>s.isEnrolled!==false)},{label:'原修課學生',students:visible.value.filter(s=>s.isEnrolled===false)}].filter(g=>g.students.length))
function date(value){return value?new Date(value).toLocaleString('zh-TW'):''}
</script>

<template>
 <aside class="formal-roster" aria-label="作答繳交情形">
  <h4>作答繳交情形 <small>{{currentPhase?.letter}} {{currentPhase?.label}}</small></h4>
  <p class="roster-summary" data-roster-summary>全班 {{totals.total}} 人 · 已交 {{totals.handed}} · 未交 {{totals.missing}} · 已退回 {{totals.returned}}</p>
  <p class="field-hint">已交包含待審閱與已確認完成；AI 草稿不算正式繳交。</p>
  <label>搜尋學生<input v-model="search" type="search" data-roster-search placeholder="姓名或學號"></label>
  <label>交件狀態<select v-model="filter" data-roster-status><option value="all">全部學生</option><option value="handed">已交</option><option value="missing">未交</option><option value="returned">已退回</option></select></label>
  <div class="roster-entries">
  <section v-for="group in groups" :key="group.label" class="roster-group"><h5>{{group.label}}</h5>
   <button v-for="student in group.students" :key="student.id" type="button" class="roster-student case-submission-state" :data-submission-state="caseSubmissionState(entry(student))" :class="{selected:selected===student.id}" :data-formal-student="student.id" :aria-pressed="selected===student.id" :disabled="busy||!entry(student)" @click="emit('select',student.id)">
    <strong>{{student.displayName}}</strong><small class="muted">{{student.studentNumber||'未設定學號'}}</small>
    <span class="roster-state case-status-badge">{{caseSubmissionLabel(entry(student))}}</span>
    <small v-if="entry(student)" class="roster-date">{{date(entry(student).submittedAt)}}</small>
    <span class="roster-phases"><span v-for="phase in phases" :key="phase.key" class="roster-phase" :class="{current:stage===phase.key}" :data-roster-phase="phase.letter" :data-state="status(student,phase.key)" :title="`${phase.letter} ${phase.label}：${label(status(student,phase.key))}`">{{phase.letter}} {{label(status(student,phase.key))}}</span></span>
   </button>
  </section>
  </div>
  <p v-if="!visible.length" class="empty-inline">{{students.length?'沒有符合條件的學生。':'本課目前沒有學生或過往繳交紀錄。'}}</p>
  <p v-if="students.some(s=>s.isEnrolled===false)" class="field-hint">原修課學生保留原繳交紀錄，不計入全班人數。</p>
 </aside>
</template>

<style scoped>
.roster-entries{max-height:65vh;overflow:auto;padding:2px 3px 3px}.formal-roster{min-width:0;border:1px solid var(--line);border-radius:8px;padding:14px;align-self:start;background:var(--surface)}.formal-roster h4{margin:0 0 8px}.formal-roster h4 small{display:block;font-size:.85rem;margin-top:6px;color:var(--muted)}.roster-summary{font-weight:700;font-size:.85rem;line-height:1.7;margin:8px 0}.formal-roster label{display:grid;gap:6px;margin-top:10px;font-size:.85rem}.formal-roster input,.formal-roster select{width:100%;min-width:0;min-height:40px}.roster-group h5{margin:18px 0 8px;font-size:.85rem;color:var(--muted)}.roster-student{position:relative;display:grid;grid-template-columns:minmax(0,1fr) auto;gap:6px;width:100%;min-height:44px;margin-top:8px;padding:12px;border:1px solid var(--line);border-radius:7px;background:var(--surface);color:var(--text);font:inherit;text-align:left;cursor:pointer;overflow-wrap:anywhere}.roster-student.selected{border:2px solid var(--accent);padding:11px;background:var(--accent-soft)}.roster-student:focus-visible{outline:2px solid var(--accent);outline-offset:2px}.roster-student>strong{grid-column:1}.roster-student>.muted{grid-column:1}.roster-state{grid-column:2;grid-row:1 / span 2;align-self:center;font-size:.78rem;font-weight:700}.roster-date{grid-column:1/-1;color:var(--muted)}.roster-phases{grid-column:1/-1;display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:5px;margin-top:4px}.roster-phase{font-size:.72rem;border:1px solid var(--line);border-radius:4px;padding:4px;line-height:1.4}.roster-phase.current{outline:1px solid var(--accent);outline-offset:1px}.roster-state[data-state=missing],.roster-phase[data-state=missing]{color:var(--muted)}.roster-state[data-state=submitted],.roster-phase[data-state=submitted]{color:var(--accent)}.roster-state[data-state=accepted],.roster-phase[data-state=accepted]{color:var(--green)}.roster-state[data-state=returned],.roster-phase[data-state=returned]{color:var(--code-line-B)}
.roster-student:disabled{color:var(--muted);background:var(--surface-soft);cursor:not-allowed}@media(max-width:900px){.roster-entries{max-height:45vh}}
</style>
