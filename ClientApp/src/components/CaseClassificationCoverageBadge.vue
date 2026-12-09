<script setup>
import {computed} from 'vue'
import {phaseForStage,phaseNames} from '../utils/caseAnnotations'
import {classificationCoverage} from '../utils/caseClassificationCoverage'

const props=defineProps({content:{type:String,default:''},annotations:{type:Array,default:()=>[]},classifications:{type:Array,default:()=>[]},stage:String,hasFeedback:Boolean})
const phase=computed(()=>phaseForStage(props.stage))
const coverage=computed(()=>classificationCoverage(props.content,props.annotations,props.classifications,props.stage))
const text=computed(()=>props.hasFeedback?`${coverage.value.identified}/${coverage.value.total}`:'尚未分析')
const percentFormat=new Intl.NumberFormat('zh-TW',{style:'percent',maximumFractionDigits:1})
const percentage=computed(()=>!props.hasFeedback?'':coverage.value.total>0?percentFormat.format(coverage.value.identified/coverage.value.total):'百分比不適用')
const description=computed(()=>`${phase.value?`${phase.value} ${phaseNames[phase.value]} `:''}AI 分類辨識涵蓋率：${text.value}${percentage.value?`（${percentage.value}）`:''}；不代表正確率或作業成績。`)
</script>

<template><span class="classification-coverage-badge" :data-classification-coverage="phase" :data-analysis-state="hasFeedback?'analyzed':'unanalyzed'" :title="description" :aria-label="description">{{text}}</span></template>

<style scoped>
.classification-coverage-badge{display:inline-flex;align-items:center;justify-content:center;min-width:19px;height:19px;padding:0;border:0;border-radius:0;background:transparent;color:#dc2626;font:700 11px/1 sans-serif;flex-shrink:0;vertical-align:middle;letter-spacing:0;white-space:nowrap;font-variant-numeric:tabular-nums}
[data-theme='dark'] .classification-coverage-badge[data-analysis-state="analyzed"]{color:#f87171}
.classification-coverage-badge[data-analysis-state="unanalyzed"]{color:var(--muted)}
</style>
