<script setup>
import {ref} from 'vue'
import guidance from '../../../Configuration/CaseAnalysis/stage-guidance.json'
import CaseCategoryReference from './CaseCategoryReference.vue'
defineProps({classifications:{type:Array,default:()=>[]},visible:{type:Boolean,default:true}})
const expanded=ref(false)
</script>

<template>
 <details class="classification-definitions" data-classification-definitions aria-label="ABCD 分類定義" @toggle.self="expanded=$event.target.open">
  <summary><span>分類定義</span><span v-if="$slots['header-actions']" class="definition-header-actions" @click.stop @keydown.stop><slot name="header-actions"/></span></summary>
  <p class="field-hint">依 A／B／C／D 分列本課分類；滑入、聚焦或點選代碼可查看定義。</p>
  <div class="definition-columns"><CaseCategoryReference v-for="phase in guidance.stages" :key="phase.key" :stage="phase.key" :classifications="classifications" :visible="visible&&expanded" :show-title="false" vertical/></div>
 </details>
</template>

<style scoped>
.definition-header-actions{margin-inline-start:auto;display:inline-flex}.classification-definitions>summary{display:flex;align-items:center;gap:8px;list-style:none}.classification-definitions>summary::-webkit-details-marker{display:none}.classification-definitions>summary::before{content:'▸';display:inline-block}.classification-definitions[open]>summary::before{transform:rotate(90deg)}

.classification-definitions{margin:16px 0;padding:14px;border:1px solid var(--line);border-radius:10px;min-width:0;background:var(--surface)}.classification-definitions>summary{font-size:.95rem;font-weight:600;cursor:pointer}.classification-definitions>summary:focus-visible{outline:2px solid var(--accent);outline-offset:4px}.classification-definitions :deep(.writing-category-reference){padding-inline-start:0}.definition-columns{display:grid;grid-template-columns:repeat(4,minmax(0,1fr));gap:20px}.definition-columns>:not(:first-child){border-inline-start:1px solid var(--line);padding-inline-start:16px}@media(max-width:1100px){.definition-columns{grid-template-columns:repeat(2,minmax(0,1fr))}.definition-columns>:nth-child(3){border-inline-start:0;padding-inline-start:0}}@media(max-width:600px){.definition-columns{grid-template-columns:minmax(0,1fr);gap:12px}.definition-columns>:not(:first-child){border-inline-start:0;border-top:1px solid var(--line);padding-inline-start:0;padding-top:8px}}
</style>
