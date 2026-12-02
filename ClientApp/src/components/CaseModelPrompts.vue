<script setup>
import { X } from '@lucide/vue'
import { computed, nextTick, onBeforeUnmount, onMounted, ref, useId, watch } from 'vue'
import { api } from '../api'
import { auth } from '../composables/auth'
import { experience } from '../composables/experience'

const props = defineProps({
  course: { type: Object, required: true },
  stage: { type: String, required: true },
  canMaintainRules: Boolean,
  modelProfiles: { type: Array, default: () => [] },
  defaultModelProfile: { type: String, default: '' },
  selectedModelProfile: { type: String, default: '' },
  disabled: Boolean,
  headless: Boolean,
})
const emit = defineEmits(['saved'])
const phases = new Map([
  ['premorbid', 'A 病前功能'], ['illnessCourse', 'B 疾病病程'],
  ['functionalAssessment', 'C 功能評估結果'], ['psychosocial', 'D 心理社會條件'],
])
const profileKeys = new Set(['llama3', 'qwen', 'breeze', 'qwen25-omni'])
const maxCharacters = 12000
const maxBytes = 48000
const encoder = new TextEncoder()

const profiles = computed(() => props.modelProfiles.filter(profile => profileKeys.has(profile.key)))
const phase = computed(() => phases.get(props.stage))
const authorized = computed(() => Boolean(auth.user?.id && phase.value && profiles.value.length &&
  props.course.courseRole === 'teacher' && props.canMaintainRules && !experience.student))

const opener = ref(null)
const dialog = ref(null)
const closeButton = ref(null)
const progress = ref(null)
const titleId = useId()
const scopeId = useId()
const teachingHintId = useId()
const classificationHintId = useId()
const contextHintId = useId()
const opened = ref(false)
const profileKey = ref('')
const activeProfile = computed(() => profiles.value.find(profile => profile.key === profileKey.value))
const snapshot = ref(null)
const teachingPrompt = ref('')
const classificationPrompt = ref('')
const loading = ref(false)
const saving = ref(false)
const conflicted = ref(false)
const error = ref('')
const notice = ref('')

const dirty = computed(() => Boolean(snapshot.value && (
  teachingPrompt.value !== snapshot.value.teachingPrompt || classificationPrompt.value !== snapshot.value.classificationPrompt
)))
const teachingError = computed(() => validate(teachingPrompt.value))
const classificationError = computed(() => validate(classificationPrompt.value))
const canSave = computed(() => dirty.value && !loading.value && !saving.value && !conflicted.value &&
  !teachingError.value && !classificationError.value)
const canReset = computed(() => snapshot.value && !loading.value && !saving.value && !conflicted.value &&
  (!snapshot.value.usingDefault || dirty.value))

let controller

function validate(value) {
  if (!value.trim()) return '請輸入提示詞。'
  if (value.length > maxCharacters || encoder.encode(value).length > maxBytes) return '提示詞上限為 12,000 字元及 48,000 UTF-8 位元組。'
  if (/[\u0000-\u0008\u000b\u000c\u000e-\u001f\u007f-\u009f\ud800-\udfff]/u.test(value)) return '提示詞含有無效字元。請保留一般文字、換行或定位字元。'
  return ''
}

function accept(data) {
  if (data?.stage !== props.stage || data?.modelProfile !== profileKey.value ||
      !Number.isInteger(data.version) || typeof data.usingDefault !== 'boolean' ||
      typeof data.teachingPrompt !== 'string' || typeof data.classificationPrompt !== 'string') {
    throw new Error('無法取得此模型與階段的提示詞，請重新載入。')
  }
  snapshot.value = data
  teachingPrompt.value = data.teachingPrompt
  classificationPrompt.value = data.classificationPrompt
  conflicted.value = false
}

function clearPrompts() {
  snapshot.value = null
  teachingPrompt.value = ''
  classificationPrompt.value = ''
  conflicted.value = false
  error.value = ''
  notice.value = ''
}

function beginRequest() {
  controller?.abort()
  controller = new AbortController()
  error.value = ''
  notice.value = ''
  return controller
}

function current(request) {
  return request === controller && opened.value && authorized.value && Boolean(activeProfile.value)
}

function promptPath() {
  return `/courses/${encodeURIComponent(props.course.id)}/case-analysis/rules/prompts/${props.stage}/${profileKey.value}`
}

async function load() {
  if (!authorized.value || !opened.value || !activeProfile.value || saving.value) return
  const request = beginRequest()
  loading.value = true
  try {
    const data = await api(promptPath(), { signal: request.signal })
    if (current(request)) accept(data)
  } catch (failure) {
    if (current(request) && failure.name !== 'AbortError') error.value = failure.message || '提示詞載入失敗。'
  } finally {
    if (current(request)) loading.value = false
  }
}

async function open(trigger) {
  if (!authorized.value || props.disabled || opened.value) return
  if(typeof trigger?.focus==='function')opener.value=trigger
  profileKey.value = [props.selectedModelProfile, props.defaultModelProfile, profiles.value[0].key]
    .find(key => profiles.value.some(profile => profile.key === key))
  opened.value = true
  await nextTick()
  if (!opened.value || !authorized.value || !dialog.value) return
  if (typeof dialog.value.showModal === 'function') dialog.value.showModal()
  else dialog.value.setAttribute('open', '')
  closeButton.value?.focus()
  void load()
}

function confirmDeparture() {
  if (saving.value) return false
  return !dirty.value || window.confirm('提示詞有未儲存的修改。確定要捨棄？')
}

function close(force = false) {
  if (!opened.value || (!force && !confirmDeparture())) return
  opened.value = false
  controller?.abort()
  controller = null
  loading.value = false
  saving.value = false
  profileKey.value = ''
  clearPrompts()
  if (dialog.value?.open) {
    if (typeof dialog.value.close === 'function') dialog.value.close()
    else dialog.value.removeAttribute('open')
  }
  if (!force && opener.value?.isConnected) opener.value.focus({ preventScroll: true })
}

function chooseProfile(event) {
  const key = event.target.value
  if (key === profileKey.value) return
  if (!profiles.value.some(profile => profile.key === key) || !confirmDeparture()) {
    event.target.value = profileKey.value
    return
  }
  profileKey.value = key
  clearPrompts()
  void load()
}

function reload() {
  if (!loading.value && confirmDeparture()) void load()
}

async function persist(useDefault) {
  if (!authorized.value || !opened.value || (useDefault ? !canReset.value : !canSave.value)) return
  if (useDefault) {
    const question = snapshot.value.usingDefault
      ? '捨棄未儲存的提示詞修改，還原預設內容？'
      : '確定要還原本課此模型及階段的預設提示詞？還原後立即套用。'
    if (!window.confirm(question)) return
    if (snapshot.value.usingDefault) {
      accept(snapshot.value)
      error.value = ''
      notice.value = ''
      return
    }
  }

  const request = beginRequest()
  const body = { expectedVersion: snapshot.value.version, useDefault }
  if (!useDefault) Object.assign(body, { teachingPrompt: teachingPrompt.value, classificationPrompt: classificationPrompt.value })
  saving.value = true
  void nextTick(() => { if (saving.value && current(request)) progress.value?.focus() })
  try {
    const data = await api(promptPath(), { method: 'PUT', body, signal: request.signal })
    if (!current(request)) return
    accept(data)
    notice.value = `已套用至本課的 ${activeProfile.value.label}、${phase.value}。學生與教師的下一次 AI 分析會使用此版本。`
    emit('saved', data)
  } catch (failure) {
    if (!current(request) || failure.name === 'AbortError') return
    if (failure.status === 409) {
      conflicted.value = true
      error.value = '本課規則已更新。請先保留編輯中的文字，再重新載入最新版本。'
    } else {
      error.value = failure.message || '提示詞儲存失敗，請重試。'
    }
  } finally {
    if (current(request)) {
      const restoreFocus = document.activeElement === progress.value
      saving.value = false
      if (restoreFocus) void nextTick(() => { if (current(request)) closeButton.value?.focus() })
    }
  }
}

function keepFocus(event) {
  if (event.key !== 'Tab') return
  const controls = [...dialog.value.querySelectorAll('button:not(:disabled), select:not(:disabled), textarea:not(:disabled)')]
  if (!controls.length) event.preventDefault()
  else if (event.shiftKey && document.activeElement === controls[0]) {
    event.preventDefault()
    controls.at(-1).focus()
  } else if (!event.shiftKey && document.activeElement === controls.at(-1)) {
    event.preventDefault()
    controls[0].focus()
  }
}

function beforeUnload(event) {
  if (!opened.value || (!dirty.value && !saving.value)) return
  event.preventDefault()
  event.returnValue = ''
}

function pageHide() { close(true) }

watch([() => props.course.id, () => props.course.courseRole, () => props.stage, () => auth.user?.id, authorized], pageHide, { flush: 'sync' })
watch(activeProfile, profile => { if (!profile && opened.value) close(true) }, { flush: 'sync' })
onMounted(() => {
  window.addEventListener('beforeunload', beforeUnload)
  window.addEventListener('pagehide', pageHide)
})
onBeforeUnmount(() => {
  pageHide()
  window.removeEventListener('beforeunload', beforeUnload)
  window.removeEventListener('pagehide', pageHide)
})
defineExpose({ confirmDeparture, open, canOpen: authorized })
</script>

<template>
  <div v-if="authorized" class="model-prompts-entry" :class="{'headless-entry':headless}">
    <button v-if="!headless" ref="opener" type="button" class="button primary" data-action="edit-model-prompts" :disabled="disabled" @click="open">
      編輯 {{ phase }} 模型提示詞
    </button>
    <dialog ref="dialog" class="model-prompts-dialog" :aria-labelledby="titleId" :aria-describedby="scopeId" aria-modal="true" @cancel.prevent="close()" @keydown="keepFocus">
      <header>
        <h2 :id="titleId">{{ phase }} 模型提示詞</h2>
        <button ref="closeButton" type="button" class="button secondary dialog-close" data-action="close-model-prompts" aria-label="關閉" title="關閉" :disabled="saving" @click="close()"><X :size="20" aria-hidden="true" /></button>
      </header>
      <p :id="scopeId" class="field-hint">儲存後立即套用至本課所選模型及階段，供學生下一次 AI 分析及教師試用。</p>
      <label class="prompt-model-select">
        適用模型
        <select data-model-prompt-profile :value="profileKey" :disabled="saving" @change="chooseProfile">
          <option v-for="profile in profiles" :key="profile.key" :value="profile.key">{{ profile.label }} · {{ profile.modelName }}</option>
        </select>
      </label>
      <p v-if="snapshot" class="field-hint">{{ snapshot.usingDefault ? '預設提示詞' : '本課自訂提示詞' }} · 規則版本 {{ snapshot.version }}</p>
      <p v-if="loading" role="status">載入提示詞中…</p>
      <p v-if="saving" ref="progress" role="status" tabindex="-1">套用提示詞中…</p>
      <p v-if="error" role="alert" class="error-text">{{ error }}</p>
      <p v-if="notice" role="status">{{ notice }}</p>
      <div v-if="snapshot" class="prompt-fields" :aria-busy="loading || saving">
        <label>
          AI 教學與回饋提示詞
          <textarea v-model="teachingPrompt" data-model-teaching-prompt rows="12" :disabled="loading || saving" :aria-invalid="Boolean(teachingError)" :aria-describedby="`${teachingHintId} ${contextHintId}`" />
          <span :id="teachingHintId" class="field-hint" :class="{ 'error-text': teachingError }">{{ teachingError || `${teachingPrompt.length} / 12,000 字元` }}</span>
        </label>
        <label>
          分類與標註提示詞
          <textarea v-model="classificationPrompt" data-model-classification-prompt rows="12" :disabled="loading || saving" :aria-invalid="Boolean(classificationError)" :aria-describedby="`${classificationHintId} ${contextHintId}`" />
          <span :id="classificationHintId" class="field-hint" :class="{ 'error-text': classificationError }">{{ classificationError || `${classificationPrompt.length} / 12,000 字元` }}</span>
        </label>
      </div>
      <p v-if="snapshot" :id="contextHintId" class="field-hint">兩欄提示詞、分類目錄與學生作答共用所選模型的上下文容量。提示詞越長，可容納的作答就越短。</p>
      <footer>
        <div class="prompt-secondary-actions">
          <button type="button" class="button secondary" data-action="reset-model-prompts" :disabled="!canReset" @click="persist(true)">還原預設提示詞</button>
          <button type="button" class="button secondary" data-action="reload-model-prompts" :disabled="loading || saving" @click="reload">重新載入</button>
        </div>
        <button type="button" class="button primary" data-action="save-model-prompts" :disabled="!canSave" @click="persist(false)">儲存並套用至本課</button>
      </footer>
    </dialog>
  </div>
</template>

<style scoped>
.headless-entry{display:contents}

.model-prompts-entry { margin-block: 12px; }
.model-prompts-dialog {
  box-sizing: border-box;
  width: min(1040px, calc(100vw - 32px));
  max-height: calc(100dvh - 32px);
  overflow: auto;
  padding: clamp(16px, 3vw, 28px);
  border: 1px solid var(--line);
  border-radius: 12px;
  background: var(--surface);
  color: var(--text);
}
.model-prompts-dialog::backdrop { background: #0008; }
.model-prompts-dialog header, .model-prompts-dialog footer, .prompt-secondary-actions {
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 8px;
}
.model-prompts-dialog header, .model-prompts-dialog footer { justify-content: space-between; }
.model-prompts-dialog h2 { margin: 0; font-size: 1.2rem; }
.model-prompts-dialog footer { margin-top: 20px; }
.prompt-model-select, .prompt-fields label { display: grid; gap: 6px; min-width: 0; }
.prompt-model-select { width: min(100%, 380px); }
.prompt-model-select select { width: 100%; min-width: 0; }
.prompt-fields { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 16px; }
.prompt-fields textarea { box-sizing: border-box; width: 100%; min-width: 0; line-height: 1.55; resize: vertical; }
.error-text { color: var(--danger); }
@media (max-width: 720px) {
  .prompt-fields { grid-template-columns: minmax(0, 1fr); }
  .prompt-fields textarea { height: 11rem; }
}

.model-prompts-dialog header{flex-wrap:nowrap;align-items:flex-start}
.model-prompts-dialog header h2{min-width:0;overflow-wrap:anywhere}
.dialog-close{flex:none;width:44px;min-height:44px;padding:8px}
</style>
