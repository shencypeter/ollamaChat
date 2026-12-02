<script setup>
import {computed,ref,watch} from 'vue'
import guidance from '../../../Configuration/CaseAnalysis/stage-guidance.json'
import CaseCategoryReference from './CaseCategoryReference.vue'
import {stageWritingGuide} from '../utils/stageWritingGuides'
const props=defineProps({stage:String,writingGuidance:{type:Object,default:()=>({})},teacher:Boolean,singlePhase:Boolean,showCategories:{type:Boolean,default:true},showComparison:{type:Boolean,default:true},classifications:{type:Array,default:()=>[]},visible:{type:Boolean,default:true}})
const expanded=ref(false),phaseOpen=ref({})
watch(()=>props.stage,()=>{phaseOpen.value={}})
const current=computed(()=>stageWritingGuide(props.stage,props.writingGuidance))
const visibleStages=computed(()=>props.teacher&&!props.singlePhase?guidance.stages.map(item=>stageWritingGuide(item.key,props.writingGuidance)):current.value?[current.value]:[])
</script>

<template>
 <details class="stage-guidance" :class="{'single-phase':singlePhase}" data-stage-guidance :data-guidance-audience="teacher?'teacher':'student'" @toggle.self="expanded=$event.target.open">
  <summary><span class="guide-summary-label">{{teacher?'教師階段說明':'本階段撰寫指引'}}<span v-if="current">{{current.phase}} {{current.title}}</span></span><span v-if="$slots['header-actions']" class="guide-header-actions" @click.stop @keydown.stop><slot name="header-actions"/></span></summary>
  <p class="guidance-source">{{writingGuidance?.[stage]?'本課教師已調整本階段撰寫指引。供教學參考，不代表臨床內容已驗證。':guidance.sourceNote}}</p>
  <div v-if="teacher&&!singlePhase" class="guide-column-headings" aria-hidden="true"><span>階段</span><span>核心問題與撰寫指引</span></div>
  <template v-for="item in visibleStages" :key="item.key">
   <details v-if="teacher&&!singlePhase" class="phase-guide" :data-guide-phase="item.phase" :open="item.key===stage" @toggle="phaseOpen[item.key]=$event.target.open">
    <summary class="phase-summary"><span class="phase-title">{{item.phase}} {{item.title}}<small>{{item.englishTitle}}</small></span><span class="phase-core-question">{{item.coreQuestion}}</span></summary>
    <div class="phase-guide-content"><div class="guide-resources"><div class="guide-topics"><p>{{item.description}}</p><ul><li v-for="(topic,index) in item.topics" :key="index">{{topic}}</li></ul></div><CaseCategoryReference v-if="showCategories" :stage="item.key" :classifications="classifications" :visible="visible&&expanded&&(phaseOpen[item.key]??item.key===stage)"/></div>
    <p class="writing-focus"><strong>撰寫重點：</strong>{{item.writingFocus}}</p></div>
   </details>
   <section v-else class="phase-guide" :data-guide-phase="item.phase" :aria-label="`${item.phase} ${item.title}撰寫指引`">
    <h4>{{item.phase}} {{item.title}}<span>{{item.englishTitle}}</span></h4><p v-if="singlePhase" class="phase-core-question">{{item.coreQuestion}}</p>
    <div class="guide-resources"><div class="guide-topics"><p>{{item.description}}</p><ul><li v-for="(topic,index) in item.topics" :key="index">{{topic}}</li></ul></div><CaseCategoryReference v-if="showCategories" :stage="item.key" :classifications="classifications" :visible="visible&&expanded"/></div>
    <p class="writing-focus"><strong>撰寫重點：</strong>{{item.writingFocus}}</p>
   </section>
  </template>
  <table v-if="!teacher&&showComparison" class="phase-comparison"><caption>四階段的核心差異</caption><thead><tr><th scope="col">階段</th><th scope="col">學生需要回答的核心問題</th></tr></thead><tbody><tr v-for="item in guidance.stages.map(stage=>stageWritingGuide(stage.key,writingGuidance))" :key="item.key"><th scope="row">{{item.phase}} {{item.title}}</th><td>{{item.coreQuestion}}</td></tr></tbody></table>
 </details>
</template>

<style scoped>
.stage-guidance>summary{display:flex;align-items:center;gap:8px;list-style:none}.stage-guidance>summary::-webkit-details-marker{display:none}.stage-guidance>summary::before{content:'▸';display:inline-block}.stage-guidance[open]>summary::before{transform:rotate(90deg)}.stage-guidance summary .guide-summary-label{margin:0;font:inherit;color:inherit}.stage-guidance summary .guide-header-actions{margin-inline-start:auto;display:inline-flex;flex:none}

.single-phase .guide-resources{grid-template-columns:minmax(0,1fr)}
.guide-resources{display:grid;grid-template-columns:minmax(0,1fr) minmax(0,1fr);gap:20px;align-items:start;margin:8px 0}.phase-guide-content>.guide-resources{margin-top:0}.phase-guide .guide-topics>p{margin:0 0 10px}.phase-guide[open]>.phase-summary{padding-bottom:0}.phase-guide .guide-topics>ul{margin-top:0;margin-bottom:0}@media(max-width:1000px){.guide-resources{grid-template-columns:minmax(0,1fr);gap:12px}}
.phase-guide-content{margin-inline-start:calc(24% + 24px);min-width:0}@media(max-width:650px){.phase-guide-content{margin-inline-start:16px}}
.guide-column-headings,.phase-guide>.phase-summary{display:grid;grid-template-columns:minmax(0,24%) minmax(0,1fr);column-gap:24px;align-items:start}.guide-column-headings{margin-top:16px;padding:12px 0;background:var(--surface-header);font-size:.8rem;font-weight:600;color:var(--muted)}.guide-column-headings>span:first-child{padding-left:16px}.phase-guide>.phase-summary{list-style:none}.phase-summary::-webkit-details-marker{display:none}.phase-summary::marker{content:''}.stage-guidance .phase-summary>.phase-title,.stage-guidance .phase-summary>.phase-core-question{display:block;margin:0;font-size:.9rem;color:var(--text)}.phase-summary>.phase-title{position:relative;padding-left:16px;font-weight:600}.phase-title::before{content:'▸';position:absolute;left:0;top:0;display:inline-block}.phase-guide[open]>.phase-summary>.phase-title::before{transform:rotate(90deg)}.phase-title small{display:block;font-size:.8rem;font-weight:400;color:var(--muted);line-height:1.7}.phase-summary>.phase-core-question{font-weight:400}@media(max-width:650px){.guide-column-headings{display:none}.phase-guide>.phase-summary{grid-template-columns:minmax(0,1fr);row-gap:4px}.phase-summary>.phase-core-question{padding-left:16px}}
.stage-guidance{margin:18px 0;padding:14px;border:1px solid var(--line);border-radius:10px;min-width:0;overflow-wrap:anywhere;background:var(--surface)}.stage-guidance summary{cursor:pointer;min-height:44px;line-height:1.6;padding:8px 0;box-sizing:border-box}.stage-guidance summary:focus-visible{outline:2px solid var(--accent);outline-offset:2px}.stage-guidance summary span,.phase-guide h4 span{display:inline-block;margin-left:10px;font-size:.8rem;color:var(--muted);font-weight:400}.guidance-source{font-size:.8rem;line-height:1.8;color:var(--muted);padding:10px 12px;border-left:3px solid var(--accent);background:var(--accent-soft)}.phase-guide{border-top:1px solid var(--line);padding:6px 0;font-size:.9rem;line-height:1.8}.phase-guide h4{font-size:1rem;margin:10px 0}.phase-guide p{margin:10px 0}.phase-guide ul{padding-left:24px;margin:10px 0}.phase-guide li+li{margin-top:4px}.writing-focus{padding:10px 12px;background:var(--accent-soft);border-radius:6px}.phase-comparison{width:100%;border-collapse:collapse;table-layout:fixed;font-size:.85rem;line-height:1.7;margin-top:16px}.phase-comparison caption{text-align:left;font-size:.95rem;font-weight:600;padding:8px 0}.phase-comparison th,.phase-comparison td{text-align:left;vertical-align:top;border-bottom:1px solid var(--line);padding:10px 8px;overflow-wrap:anywhere}.phase-comparison th:first-child{width:36%}.phase-comparison thead{background:var(--accent-soft)}
</style>
