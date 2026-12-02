<script setup>
import {computed} from 'vue'
import {stageWritingGuide} from '../utils/stageWritingGuides'
const props=defineProps({stage:String,writingGuidance:{type:Object,default:()=>({})}})
const current=computed(()=>stageWritingGuide(props.stage,props.writingGuidance))
</script>

<template>
 <span v-if="current" class="phase-tab-question" data-phase-question :data-question-phase="current.phase">{{current.coreQuestion}}</span>
</template>

<style scoped>
.phase-tab-question{display:inline-block;max-width:clamp(140px,18vw,280px);margin-inline-start:8px;padding-inline-start:12px;border-inline-start:1px solid var(--line);font-size:.8rem;font-weight:400;line-height:1.5;white-space:normal;text-align:start;overflow-wrap:anywhere;color:var(--text)}
</style>
