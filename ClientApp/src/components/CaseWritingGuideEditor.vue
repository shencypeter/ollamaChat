<script setup>
import { X } from '@lucide/vue'
import {computed,nextTick,onBeforeUnmount,onMounted,ref,useId,watch} from 'vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import {stageWritingGuide,writingGuideFields} from '../utils/stageWritingGuides'
const props=defineProps({course:{type:Object,required:true},config:{type:Object,required:true},stage:{type:String,required:true}})
const emit=defineEmits(['saved'])
const phase=computed(()=>stageWritingGuide(props.stage)),authorized=computed(()=>props.course.courseRole==='teacher'&&props.config.canMaintainRules===true&&!experience.student&&!!phase.value)
const dialog=ref(null),opener=ref(null),closeButton=ref(null),titleId=useId(),opened=ref(false),loading=ref(false),saving=ref(false),loaded=ref(false),version=ref(null),fields=ref({coreQuestion:'',description:'',writingFocus:''}),topics=ref(''),error=ref(''),notice=ref(''),baseline=ref('')
const value=computed(()=>({...fields.value,topics:topics.value.split(/\r?\n/).map(line=>line.trim()).filter(Boolean)}))
const dirty=computed(()=>opened.value&&loaded.value&&JSON.stringify(value.value)!==baseline.value)
const validation=computed(()=>{
 const guide=value.value,texts=[guide.coreQuestion,guide.description,guide.writingFocus,...guide.topics]
 return !guide.coreQuestion.trim()||guide.coreQuestion.length>300||!guide.description.trim()||guide.description.length>2000||!guide.writingFocus.trim()||guide.writingFocus.length>2000||guide.topics.length<1||guide.topics.length>20||guide.topics.some(t=>t.length>200)||texts.some(t=>/[\u0000-\u0008\u000b\u000c\u000e-\u001f\u007f-\u009f]/.test(t)||!t.isWellFormed())||new TextEncoder().encode(texts.join('')).length>16000?'請填寫各欄；核心問題最多 300 字，說明及撰寫重點各 2,000 字，參考面向 1 至 20 行、每行最多 200 字，合計最多 16,000 UTF-8 bytes。':''
})
const base=computed(()=>`/courses/${props.course.id}/case-analysis/rules`)
let generation=0,controller,destroyed=false
function setFields(guide){const {topics:items,...rest}=guide;fields.value=rest;topics.value=items.join('\n')}
function accept(data){version.value=data.version;const saved=data.teachingGuidance?.[props.stage]?.writingGuide;setFields(saved||writingGuideFields(props.stage));loaded.value=true;baseline.value=JSON.stringify(value.value)}
function confirmDeparture(){return !saving.value&&(!dirty.value||window.confirm('階段說明有未儲存的修改。確定要捨棄？'))}
async function load(){
 if(!authorized.value||loading.value||saving.value||!confirmDeparture())return
 const g=++generation;controller?.abort();controller=new AbortController();loading.value=true;loaded.value=false;error.value='';notice.value=''
 try{const data=await api(base.value,{signal:controller.signal});if(!destroyed&&g===generation&&authorized.value)accept(data)}catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'階段說明載入失敗。'}finally{if(g===generation)loading.value=false}
}
async function open(trigger){if(!authorized.value||opened.value)return;opener.value=trigger;opened.value=true;await nextTick();if(!authorized.value||!opened.value||!dialog.value)return;if(typeof dialog.value.showModal==='function')dialog.value.showModal();else dialog.value.setAttribute('open','');closeButton.value?.focus();void load()}
function close(force=false){if(!opened.value||(!force&&!confirmDeparture()))return;opened.value=false;generation++;controller?.abort();loading.value=false;saving.value=false;loaded.value=false;baseline.value='';if(dialog.value?.open){if(typeof dialog.value.close==='function')dialog.value.close();else dialog.value.removeAttribute('open')}if(!force&&opener.value?.isConnected)opener.value.focus({preventScroll:true})}
async function save(){
 if(!authorized.value||!opened.value||!loaded.value||loading.value||saving.value||validation.value)return
 const g=generation;saving.value=true;error.value='';notice.value=''
 try{const data=await api(`${base.value}/guidance/${props.stage}`,{method:'PUT',signal:controller.signal,body:{expectedVersion:version.value,guide:value.value}});if(!destroyed&&g===generation&&authorized.value){accept(data);notice.value='已套用至本課的學生撰寫指引與後續 AI 回饋；既有紀錄保留原版本。';emit('saved',data)}}catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError')error.value=e.message||'階段說明儲存失敗，請重試。'}finally{if(g===generation)saving.value=false}
}
function reset(){if(confirmDeparture()){setFields(writingGuideFields(props.stage));notice.value='已帶入預設內容，儲存後才會套用。'}}
function keepFocus(event){if(event.key!=='Tab')return;const controls=[...(dialog.value?.querySelectorAll('button,input,textarea')||[])].filter(el=>!el.disabled),first=controls[0],last=controls.at(-1);if(event.shiftKey&&document.activeElement===first){event.preventDefault();last?.focus()}else if(!event.shiftKey&&document.activeElement===last){event.preventDefault();first?.focus()}}
function beforeUnload(event){if(dirty.value||saving.value){event.preventDefault();event.returnValue=''}}
function pageHide(){close(true)}
watch(()=>[props.course.id,props.course.courseRole,props.stage,authorized.value,auth.user?.id],pageHide,{flush:'sync'})
onMounted(()=>{window.addEventListener('beforeunload',beforeUnload);window.addEventListener('pagehide',pageHide)})
onBeforeUnmount(()=>{destroyed=true;pageHide();window.removeEventListener('beforeunload',beforeUnload);window.removeEventListener('pagehide',pageHide)})
defineExpose({open,confirmDeparture})
</script>
<template>
 <dialog v-if="authorized" ref="dialog" class="writing-guide-dialog" :aria-labelledby="titleId" aria-modal="true" @cancel.prevent="close()" @keydown="keepFocus">
  <header><h2 :id="titleId">{{phase.phase}} {{phase.title}} 階段說明</h2><button ref="closeButton" type="button" class="button secondary dialog-close" data-action="close-writing-guide" aria-label="關閉" title="關閉" :disabled="saving" @click="close()"><X :size="20" aria-hidden="true" /></button></header>
  <p class="field-hint">編輯本課這個階段的撰寫指引。儲存後供學生閱讀及後續 AI 回饋參考；ABCD 名稱、分類碼及模型設定不受影響。</p>
  <p v-if="loading" role="status">載入階段說明中…</p><p v-if="error" role="alert" class="error-text">{{error}}</p><p v-if="notice" role="status">{{notice}}</p>
  <template v-if="loaded"><p class="field-hint">設定版本：{{version}}</p>
   <label>核心問題<input v-model="fields.coreQuestion" data-guide-core-question maxlength="300" :disabled="saving"/></label>
   <label>階段說明<textarea v-model="fields.description" data-guide-description rows="4" maxlength="2000" :disabled="saving"/></label>
   <label>參考面向（每行一項）<textarea v-model="topics" data-guide-topics rows="8" maxlength="8000" :disabled="saving"/></label>
   <label>撰寫重點<textarea v-model="fields.writingFocus" data-guide-writing-focus rows="4" maxlength="2000" :disabled="saving"/></label>
   <p v-if="validation" role="alert" class="error-text">{{validation}}</p>
  </template>
  <footer><button type="button" class="button secondary" data-action="reload-writing-guide" :disabled="loading||saving" @click="load">重新載入</button><button type="button" class="button secondary" data-action="reset-writing-guide" :disabled="!loaded||loading||saving" @click="reset">帶入預設內容</button><button type="button" class="button primary" data-action="save-writing-guide" :disabled="!loaded||loading||saving||!!validation" @click="save">{{saving?'儲存中…':'儲存並套用至本課'}}</button></footer>
 </dialog>
</template>
<style scoped>
.writing-guide-dialog{width:min(760px,calc(100vw - 32px));max-height:calc(100dvh - 40px);overflow:auto;box-sizing:border-box;padding:24px;border:1px solid var(--line);border-radius:12px;background:var(--surface);color:var(--text)}.writing-guide-dialog::backdrop{background:#0008}.writing-guide-dialog header,.writing-guide-dialog footer{display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap}.writing-guide-dialog h2{font-size:1.2rem}.writing-guide-dialog label{display:grid;gap:8px;margin:16px 0}.writing-guide-dialog textarea,.writing-guide-dialog input{box-sizing:border-box;min-width:0;width:100%}.writing-guide-dialog textarea{resize:vertical}.error-text{color:var(--danger)}

.writing-guide-dialog header{flex-wrap:nowrap;align-items:flex-start}
.writing-guide-dialog header h2{min-width:0;overflow-wrap:anywhere}
.dialog-close{flex:none;width:44px;min-height:44px;padding:8px}
</style>
