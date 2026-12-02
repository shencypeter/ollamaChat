<script setup>
import {computed,onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {RefreshCw} from '@lucide/vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import CaseActivityItem from './CaseActivityItem.vue'
import {caseText} from '../utils/caseDashboardLocale'
const props=defineProps({teaching:Boolean,term:String,year:String,semester:String,locale:{type:String,default:'zh-TW'}})
const emit=defineEmits(['state'])
const items=ref([]),total=ref(0),page=ref(1),size=ref(5),busy=ref(false),error=ref(''),firstTaskUrl=ref(null)
const t=(key,values)=>caseText(props.locale,key,values),title=computed(()=>t(props.teaching?'teacherTasks':'studentTasks'))
let generation=0,controller
async function load(){const g=++generation;controller?.abort();controller=new AbortController();busy.value=true;error.value='';items.value=[];emit('state',{total:total.value,busy:true,error:''})
 try{const query=new URLSearchParams({view:props.teaching?'teaching':'student',page:String(page.value),pageSize:String(size.value)});for(const key of ['term','year','semester'])if(props[key])query.set(key,props[key]);const data=await api(`/case-dashboard/tasks?${query}`,{signal:controller.signal});if(g!==generation)return;total.value=data.total||0;items.value=data.items||[];firstTaskUrl.value=data.firstTaskUrl||null;if(page.value>1&&!items.value.length&&total.value){page.value=1;return load()}}
 catch(e){if(g===generation&&e.name!=='AbortError'){error.value=t('loadError');total.value=0}}
 finally{if(g===generation){busy.value=false;emit('state',{total:total.value,busy:false,error:error.value,firstTaskUrl:firstTaskUrl.value})}}
}
function move(value){page.value=value;void load()}
function refresh(){if(!busy.value)void load()}
watch(()=>[props.teaching,props.term,props.year,props.semester,auth.user?.id,experience.student],()=>{total.value=0;page.value=1;void load()},{immediate:true})
function forget(){generation++;controller?.abort();items.value=[];total.value=0;busy.value=false;emit('state',{total:0,busy:true,error:''})}
onMounted(()=>{window.addEventListener('pagehide',forget);window.addEventListener('focus',refresh);window.addEventListener('pageshow',refresh)})
onBeforeUnmount(()=>{generation++;controller?.abort();window.removeEventListener('pagehide',forget);window.removeEventListener('focus',refresh);window.removeEventListener('pageshow',refresh)})
</script>
<template><section :lang="locale==='en'?'en':'zh-Hant'" class="case-actions" :aria-label="title" data-case-action-items>
 <header><h3>{{title}} <span v-if="!error&&!busy">{{t('count',{n:total})}}</span></h3><button type="button" class="icon-button" :aria-label="t('refresh')" :title="t('refresh')" :disabled="busy" @click="refresh"><RefreshCw :size="16"/></button></header>
 <p class="field-hint">{{t(teaching?'tasksHint':'studentHint')}}</p><p v-if="busy" role="status">{{t('loading')}}</p><p v-else-if="error" class="error-box" role="alert">{{error}}</p>
 <ul v-else-if="items.length"><li v-for="item in items" :key="item.id"><RouterLink :to="item.url"><CaseActivityItem :activity="item" :teaching="teaching" :locale="locale" task/></RouterLink></li></ul><p v-else class="empty-inline">{{t('emptyTasks')}}</p>
 <nav v-if="total>0" class="case-task-pages" :aria-label="title"><label>{{t('perPage')}}<select v-model.number="size" :aria-label="title+' '+t('perPage')" :disabled="busy" @change="move(1)"><option v-for="n in [5,10,20,50]" :key="n" :value="n">{{n}}</option></select></label><button type="button" class="button secondary" :disabled="busy||page===1" @click="move(page-1)">{{t('previous')}}</button><span>{{t('page',{n:page})}}</span><button type="button" class="button secondary" :disabled="busy||page*size>=total" @click="move(page+1)">{{t('next')}}</button></nav>
</section></template>
<style scoped>
.case-actions{border-top:1px solid var(--line);padding-top:16px;margin-top:18px;min-width:0}.case-actions header{display:flex;align-items:center;justify-content:space-between;gap:12px}.case-actions h3{font-size:1rem;margin:0}.case-actions h3 span{font-size:.8rem;color:var(--accent);margin-left:8px}.case-actions ul{list-style:none;padding:0;margin:12px 0}.case-actions li+li{border-top:1px solid var(--line)}.case-actions a{display:block;padding:14px 0;text-decoration:none;color:var(--text)}.case-actions a:hover{background:var(--surface-soft)}.case-task-pages{display:flex;gap:9px;align-items:center;flex-wrap:wrap;margin-top:12px;font-size:.8rem}.case-task-pages label{display:flex;align-items:center;gap:6px}.case-task-pages select{width:65px}.field-hint{line-height:1.7;font-size:.8rem;color:var(--muted)}
</style>
