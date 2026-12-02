<script setup>
import {onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import CaseActivityItem from './CaseActivityItem.vue'
import {caseText} from '../utils/caseDashboardLocale'
const props=defineProps({teaching:Boolean,courseId:String,locale:{type:String,default:'zh-TW'}}),emit=defineEmits(['close'])
const dialog=ref(null),items=ref([]),total=ref(0),page=ref(1),size=ref(5),busy=ref(false),error=ref('')
const t=(key,values)=>caseText(props.locale,key,values)
let generation=0,controller
async function load(){const g=++generation;controller?.abort();controller=new AbortController();busy.value=true;error.value='';items.value=[]
 try{const query=new URLSearchParams({view:props.teaching?'teaching':'student',page:String(page.value),pageSize:String(size.value)});if(props.courseId)query.set('courseId',props.courseId);const data=await api(`/case-dashboard/activities?${query}`,{signal:controller.signal});if(g===generation){items.value=data.items||[];total.value=data.total||0}}
 catch(e){if(g===generation&&e.name!=='AbortError')error.value=t('loadError')}finally{if(g===generation)busy.value=false}
}
function move(n){page.value=n;void load()}
watch(()=>[props.teaching,props.courseId,auth.user?.id,experience.student],()=>move(1),{immediate:true})
function forget(){generation++;controller?.abort();items.value=[];total.value=0;busy.value=false}
function restore(event){if(event.persisted)void load()}
onMounted(()=>{window.addEventListener('pagehide',forget);window.addEventListener('pageshow',restore);dialog.value.showModal();dialog.value.querySelector('button')?.focus()})
onBeforeUnmount(()=>{generation++;controller?.abort();window.removeEventListener('pagehide',forget);window.removeEventListener('pageshow',restore);dialog.value?.close()})
</script>
<template><dialog ref="dialog" :lang="locale==='en'?'en':'zh-Hant'" class="case-history-dialog" :aria-label="t('history')" @cancel.prevent="emit('close')" @click="event=>{if(event.target===dialog)emit('close')}">
 <header><h2>{{t('history')}}</h2><button type="button" class="icon-button" :aria-label="t('close')" @click="emit('close')">×</button></header><p class="field-hint">{{t('historyHint')}}</p><p>{{t('count',{n:total})}}</p>
 <p v-if="busy" role="status">{{t('loading')}}</p><p v-else-if="error" role="alert" class="error-box">{{error}}</p><ul v-else-if="items.length"><li v-for="item in items" :key="item.id"><RouterLink :to="item.url" @click="emit('close')"><CaseActivityItem :activity="item" :teaching="teaching" :locale="locale"/></RouterLink></li></ul><p v-else>{{t('emptyHistory')}}</p>
 <nav class="history-pages" :aria-label="t('history')"><label>{{t('perPage')}}<select v-model.number="size" :aria-label="t('perPage')" :disabled="busy" @change="move(1)"><option v-for="n in [5,10,20,50]" :key="n" :value="n">{{n}}</option></select></label><button class="button secondary" :disabled="busy||page===1" @click="move(page-1)">{{t('previous')}}</button><span>{{t('page',{n:page})}}</span><button class="button secondary" :disabled="busy||page*size>=total" @click="move(page+1)">{{t('next')}}</button></nav>
</dialog></template>
<style scoped>
.case-history-dialog{width:min(850px,calc(100vw - 32px));max-height:90vh;overflow:auto;border:1px solid var(--line);border-radius:12px;background:var(--surface);color:var(--text);padding:24px;box-sizing:border-box}.case-history-dialog::backdrop{background:#071b3280}.case-history-dialog header{display:flex;align-items:center;justify-content:space-between;gap:18px}.case-history-dialog h2{font-size:1.15rem}.case-history-dialog ul{list-style:none;margin:16px 0;padding:0}.case-history-dialog li+li{border-top:1px solid var(--line)}.case-history-dialog a{display:block;padding:16px 0;color:inherit;text-decoration:none}.case-history-dialog a:hover{background:var(--surface-soft)}.history-pages{display:flex;gap:10px;align-items:center;flex-wrap:wrap}.history-pages label{display:flex;gap:7px;align-items:center}.history-pages select{width:65px}.field-hint{font-size:.85rem;line-height:1.7;color:var(--muted)}@media(max-width:600px){.case-history-dialog{padding:18px}}
</style>
