<script setup>
import {onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {Download} from '@lucide/vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
const props=defineProps({endpoint:String,disabled:Boolean,description:String})
const emit=defineEmits(['scope-invalid'])
const busy=ref(false),error=ref('')
let generation=0,controller,destroyed=false
const pendingUrls=new Map()
function release(url){const timer=pendingUrls.get(url);if(timer)clearTimeout(timer);pendingUrls.delete(url);URL.revokeObjectURL(url)}
function cancel(){generation++;controller?.abort();busy.value=false;error.value='';for(const url of pendingUrls.keys())release(url)}
async function download(){
 if(busy.value||props.disabled||!props.endpoint||experience.student)return
 const g=++generation;controller=new AbortController();busy.value=true;error.value=''
 try{
  const result=await api(props.endpoint,{download:true,downloadMetadata:true,signal:controller.signal})
  if(destroyed||g!==generation||props.disabled||experience.student)return
  if(!(result?.blob instanceof Blob)||!result.blob.size||result.blob.type.split(';')[0]!=='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet')throw new Error('未取得有效的 Excel 報表，請重新匯出。')
  const url=URL.createObjectURL(result.blob),link=document.createElement('a')
  link.href=url;link.download=result.fileName||'個案分析_學習歷程.xlsx';document.body.append(link)
  try{link.click()}finally{link.remove();pendingUrls.set(url,setTimeout(()=>release(url),1000))}
 }catch(e){if(!destroyed&&g===generation&&e.name!=='AbortError'){error.value=e.message||'Excel 匯出失敗，請稍後再試。';if([401,403,404].includes(e.status))emit('scope-invalid',e)}}
 finally{if(g===generation)busy.value=false}
}
watch(()=>[props.endpoint,props.disabled,auth.user?.id,experience.student],cancel,{flush:'sync'})
onMounted(()=>window.addEventListener('pagehide',cancel))
onBeforeUnmount(()=>{destroyed=true;cancel();window.removeEventListener('pagehide',cancel)})
</script>
<template>
 <div class="learning-export" data-learning-export>
  <button type="button" class="button secondary" data-learning-export-button :disabled="disabled||busy||!endpoint" :aria-busy="busy" :title="description" @click="download"><Download :size="16" aria-hidden="true"/>{{busy?'匯出中…':'匯出 Excel'}}</button>
  <span v-if="busy" role="status">正在產生 Excel，請稍候…</span><small v-else>{{description}}</small>
  <p v-if="error" role="alert" class="error-text">{{error}}</p>
 </div>
</template>
<style scoped>
.learning-export{display:flex;flex-wrap:wrap;align-items:center;gap:8px 12px;margin:12px 0}.learning-export>small,.learning-export>span{font-size:.8rem;color:var(--muted)}.learning-export>p{flex-basis:100%;margin:0}
</style>
