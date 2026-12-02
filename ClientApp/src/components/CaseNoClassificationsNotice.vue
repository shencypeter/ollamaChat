<script setup>
import { computed } from 'vue'
const props = defineProps({ formal: Boolean, feedback: { type: Object, default: null } })
const visible = computed(() => props.formal && props.feedback?.role === 'assistant'
  && props.feedback.status === 'completed' && typeof props.feedback.content === 'string'
  && props.feedback.content.trim().length > 0 && Array.isArray(props.feedback.annotations)
  && props.feedback.annotations.length === 0)
</script>
<template>
  <p v-if="visible" class="no-classifications-notice" data-no-classifications role="status">AI 回饋已完成，本次沒有可辨識的分類標註。這不代表作答不合格；請參考 AI 回饋及教師指引。</p>
</template>
<style scoped>
.no-classifications-notice{padding:12px 14px;border:1px solid var(--line);border-radius:8px;background:var(--accent-soft);color:var(--text);line-height:1.8;overflow-wrap:anywhere}
</style>
