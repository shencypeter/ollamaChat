<script setup>
import {computed} from 'vue'
import {Send,RotateCcw,CheckCheck,ClipboardCheck} from '@lucide/vue'
import {caseText,caseStageText,caseEventDate} from '../utils/caseDashboardLocale'
const props=defineProps({activity:{type:Object,required:true},teaching:Boolean,locale:{type:String,default:'zh-TW'},task:Boolean})
const t=(key,values)=>caseText(props.locale,key,values)
const icon=computed(()=>({submitted:Send,resubmitted:RotateCcw,accepted:CheckCheck,returned:RotateCcw,revise:ClipboardCheck}[props.activity.eventType]||ClipboardCheck))
</script>
<template><span class="case-activity" :data-case-event-type="activity.eventType">
 <span class="case-event-heading"><component :is="icon" :size="17" aria-hidden="true"/><strong>{{t(activity.eventType)}}</strong><span class="case-state" :data-state="activity.status">{{t('status'+String(activity.status||'submitted')[0].toUpperCase()+String(activity.status||'submitted').slice(1))}}</span></span>
 <span>{{activity.courseTitle}} · {{caseStageText(locale,activity.stage)}} · {{t('version',{n:activity.version})}}</span>
 <small v-if="activity.readOnly && !activity.isPackage">{{t('legacyHistory')}}</small>
 <small v-if="teaching">{{activity.studentName}} · {{activity.studentNumber||t('numberMissing')}}</small>
 <small>{{caseEventDate(locale,activity.occurredAt)}}<template v-if="activity.reviewerName"> · {{t('reviewer')}}：{{activity.reviewerName}}</template></small>
 <span v-if="activity.returnReason" class="case-return-reason">{{t('reason')}}：{{activity.returnReason}}</span>
 <strong v-if="task" class="case-task-action">{{t(teaching?'review':'edit')}} →</strong>
</span></template>
<style scoped>
.case-activity{display:grid;gap:7px;min-width:0;line-height:1.7;overflow-wrap:anywhere}.case-event-heading{display:flex;gap:8px;align-items:center;flex-wrap:wrap}.case-event-heading svg{color:var(--accent);flex:none}.case-state{font-size:.75rem;border:1px solid var(--line);padding:1px 7px;border-radius:5px;color:var(--accent)}.case-state[data-state=accepted]{color:var(--green)}.case-state[data-state=returned]{color:var(--code-line-B)}.case-activity small{color:var(--muted);font-size:.78rem}.case-return-reason{white-space:pre-wrap;border-left:3px solid var(--code-line-B);padding-left:10px;font-size:.85rem}.case-task-action{color:var(--accent);font-size:.85rem}
</style>
