<script setup>
import { X } from '@lucide/vue'
import {computed,nextTick,onBeforeUnmount,ref,useId,watch} from 'vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
const props=defineProps({course:{type:Object,required:true},config:{type:Object,required:true},stage:{type:String,required:true},headless:Boolean})
const emit=defineEmits(['saved'])
const phases={premorbid:'A 病前功能',illnessCourse:'B 疾病病程',functionalAssessment:'C 功能評估結果',psychosocial:'D 心理社會條件'}
const authorized=computed(()=>props.course.courseRole==='teacher'&&props.config.canMaintainRules===true&&!experience.student&&Boolean(phases[props.stage]))
const dialog=ref(null),opener=ref(null),closeButton=ref(null),titleId=useId(),opened=ref(false),loading=ref(false),saving=ref(false),loaded=ref(false),version=ref(null),feedbackGuidance=ref(''),classificationGuidance=ref(''),error=ref(''),notice=ref('')
const base=computed(()=>`/courses/${props.course.id}/case-analysis/rules`)
const validation=computed(()=>[feedbackGuidance.value,classificationGuidance.value].some(value=>value.length>2000||new TextEncoder().encode(value).length>8000||/[\u0000-\u0008\u000b\u000c\u000e-\u001f\u007f-\u009f]/.test(value))?'每個欄位最多 2,000 字，且不得包含控制字元。':'')
let generation=0,controller,destroyed=false
function accept(data){version.value=data.version;const guidance=data.teachingGuidance?.[props.stage]||{};feedbackGuidance.value=guidance.feedbackGuidance||'';classificationGuidance.value=guidance.classificationGuidance||'';loaded.value=true}
async function load(){
 if(!authorized.value||loading.value||saving.value)return
 const g=++generation;controller?.abort();controller=new AbortController();loading.value=true;loaded.value=false;error.value='';notice.value=''
 try{const data=await api(base.value,{signal:controller.signal});if(!destroyed&&g===generation&&authorized.value)accept(data)}catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'教學規則載入失敗。'}finally{if(g===generation)loading.value=false}
}
async function open(trigger){if(!authorized.value||opened.value)return;if(typeof trigger?.focus==='function')opener.value=trigger;opened.value=true;await nextTick();if(!authorized.value||!opened.value||!dialog.value)return;if(typeof dialog.value.showModal==='function')dialog.value.showModal();else dialog.value.setAttribute('open','');closeButton.value?.focus();void load()}
function close(force=false){if(saving.value&&!force)return;opened.value=false;generation++;controller?.abort();loading.value=false;saving.value=false;loaded.value=false;version.value=null;feedbackGuidance.value='';classificationGuidance.value='';error.value='';notice.value='';if(dialog.value?.open){if(typeof dialog.value.close==='function')dialog.value.close();else dialog.value.removeAttribute('open')}if(opener.value?.isConnected)opener.value.focus({preventScroll:true})}
async function save(){
 if(!authorized.value||!opened.value||!loaded.value||loading.value||saving.value||validation.value)return
 const g=generation;saving.value=true;error.value='';notice.value=''
 try{const data=await api(`${base.value}/teaching/${props.stage}`,{method:'PUT',signal:controller.signal,body:{expectedVersion:version.value,feedbackGuidance:feedbackGuidance.value,classificationGuidance:classificationGuidance.value}});if(!destroyed&&g===generation&&authorized.value){accept(data);notice.value='已套用至本課，學生下一次 AI 分析及教師試用立即使用新版本；既有回饋保留原快照。';emit('saved',data)}}catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'教學規則儲存失敗，請重試。'}finally{if(g===generation)saving.value=false}
}
function keepFocus(event){if(event.key!=='Tab')return;const controls=[...(dialog.value?.querySelectorAll('button,textarea')||[])].filter(el=>!el.disabled),first=controls[0],last=controls.at(-1);if(event.shiftKey&&document.activeElement===first){event.preventDefault();last?.focus()}else if(!event.shiftKey&&document.activeElement===last){event.preventDefault();first?.focus()}}
watch(()=>[props.course.id,props.course.courseRole,props.stage,authorized.value,auth.user?.id],()=>close(true),{flush:'sync'})
onBeforeUnmount(()=>{destroyed=true;generation++;controller?.abort()})
defineExpose({open})
</script>
<template>
 <div v-if="authorized" class="teaching-rules-entry" :class="{'headless-entry':headless}">
  <button v-if="!headless" ref="opener" type="button" class="button secondary" data-action="edit-teaching-rules" @click="open">編輯 {{phases[stage]}} 教學規則</button>
  <dialog ref="dialog" class="teaching-rules-dialog" :aria-labelledby="titleId" aria-modal="true" @cancel.prevent="close()" @keydown="keepFocus">
   <header><h2 :id="titleId">{{phases[stage]}} 教學規則</h2><button ref="closeButton" type="button" class="button secondary dialog-close" data-action="close-teaching-rules" aria-label="關閉" title="關閉" :disabled="saving" @click="close()"><X :size="20" aria-hidden="true" /></button></header>
   <p class="field-hint">分別補充 AI 回饋與分類標註的教學要求。儲存後直接套用本課所有模型的本階段學生分析與教師試用；不影響其他課程。留白沿用既有規則；分類項目與關鍵字請使用分類規則編輯。</p>
   <p v-if="loaded" class="field-hint">規則版本：{{version}}</p>
   <p v-if="loading" role="status">載入教學規則中…</p><p v-if="error" role="alert" class="error-text">{{error}}</p><p v-if="notice" role="status">{{notice}}</p>
   <template v-if="loaded"><label>AI 回饋補充指引<textarea v-model="feedbackGuidance" data-feedback-guidance rows="6" maxlength="2000" :disabled="saving"/></label><label>分類標註補充指引<textarea v-model="classificationGuidance" data-classification-guidance rows="6" maxlength="2000" :disabled="saving"/></label></template>
   <p v-if="validation" role="alert" class="error-text">{{validation}}</p>
   <footer><button type="button" class="button secondary" data-action="reload-teaching-rules" :disabled="loading||saving" @click="load">重新載入規則</button><button type="button" class="button primary" data-action="save-teaching-rules" :disabled="!loaded||loading||saving||!!validation" @click="save">{{saving?'套用中…':'儲存並套用至本課'}}</button></footer>
  </dialog>
 </div>
</template>
<style scoped>
.headless-entry{display:contents}

.teaching-rules-entry{margin:12px 0}.teaching-rules-dialog{width:min(720px,calc(100vw - 40px));max-height:calc(100dvh - 48px);overflow:auto;box-sizing:border-box;padding:24px;border:1px solid var(--line);border-radius:12px;background:var(--surface);color:var(--text)}.teaching-rules-dialog::backdrop{background:#0008}.teaching-rules-dialog header,.teaching-rules-dialog footer{display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap}.teaching-rules-dialog h2{font-size:1.2rem}.teaching-rules-dialog label{display:grid;gap:8px;margin:16px 0}.teaching-rules-dialog textarea{box-sizing:border-box;min-width:0;width:100%;resize:vertical}.error-text{color:var(--danger)}

.teaching-rules-dialog header{flex-wrap:nowrap;align-items:flex-start}
.teaching-rules-dialog header h2{min-width:0;overflow-wrap:anywhere}
.dialog-close{flex:none;width:44px;min-height:44px;padding:8px}
</style>
