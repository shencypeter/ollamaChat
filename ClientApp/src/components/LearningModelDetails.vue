<script setup>
import {computed,nextTick,onBeforeUnmount,onMounted,ref,useId,watch} from 'vue'
import {Info} from '@lucide/vue'
const props=defineProps({analysis:{type:Object,default:()=>({})},label:{type:String,default:'分析資訊'}})
const trigger=ref(null),tooltip=ref(null),open=ref(false),position=ref({}),tooltipId=`learning-model-${useId()}`
const fields=computed(()=>[
 ['使用模型',props.analysis?.modelName],
 ...(Object.hasOwn(props.analysis||{},'modelProfile')?[['模型設定',props.analysis.modelProfile]]:[]),
 ...(Object.hasOwn(props.analysis||{},'promptVersion')?[['提示詞版本',props.analysis.promptVersion]]:[]),
 ['分類規則版本',props.analysis?.ruleVersion]
])
const recorded=value=>value===null||value===undefined||typeof value==='string'&&!value.trim()?'未記錄':value
let closeTimer,restoringFocus=false
function cancelClose(){clearTimeout(closeTimer)}
function close(){cancelClose();open.value=false}
function place(){
 if(!open.value||!trigger.value)return
 const rect=trigger.value.getBoundingClientRect(),width=Math.min(360,Math.max(1,window.innerWidth-32))
 position.value={left:`${Math.max(16,Math.min(rect.left,window.innerWidth-width-16))}px`,top:'16px',width:`${width}px`,maxHeight:`${Math.max(1,window.innerHeight-32)}px`}
 void nextTick(()=>{
  if(!open.value)return
  const height=tooltip.value?.getBoundingClientRect().height||0,below=rect.bottom+8,top=below+height<=window.innerHeight-16?below:rect.top-height-8
  position.value={...position.value,top:`${Math.max(16,Math.min(top,window.innerHeight-height-16))}px`}
 })
}
function show(){if(restoringFocus)return;cancelClose();open.value=true;place()}
async function inspect(){show();await nextTick();if(open.value)tooltip.value?.focus({preventScroll:true})}
function hasFocus(){return trigger.value===document.activeElement||tooltip.value?.contains(document.activeElement)}
function leave(){cancelClose();if(!hasFocus())closeTimer=setTimeout(()=>{if(!hasFocus())close()},150)}
function focusOutside(event){if(event.target!==trigger.value&&!tooltip.value?.contains(event.target))close()}
function pointerOutside(event){if(!trigger.value?.contains(event.target)&&!tooltip.value?.contains(event.target))close()}
function keydown(event){
 if(event.key!=='Escape'||!open.value)return
 const restore=tooltip.value?.contains(document.activeElement);close()
 if(restore&&trigger.value?.isConnected){restoringFocus=true;trigger.value.focus({preventScroll:true});restoringFocus=false}
}
function scroll(event){if(!(event.target instanceof Node&&tooltip.value?.contains(event.target)))place()}
watch(()=>props.analysis,close,{flush:'sync'})
onMounted(()=>{document.addEventListener('pointerdown',pointerOutside);document.addEventListener('focusin',focusOutside);document.addEventListener('keydown',keydown);window.addEventListener('resize',place);window.addEventListener('scroll',scroll,true);window.addEventListener('blur',close)})
onBeforeUnmount(()=>{close();document.removeEventListener('pointerdown',pointerOutside);document.removeEventListener('focusin',focusOutside);document.removeEventListener('keydown',keydown);window.removeEventListener('resize',place);window.removeEventListener('scroll',scroll,true);window.removeEventListener('blur',close)})
</script>
<template>
 <span class="learning-model-details">
  <button ref="trigger" type="button" class="learning-model-trigger" data-learning-model-details :aria-label="label" :aria-describedby="open?tooltipId:undefined" @mouseenter="show" @mouseleave="leave" @focus="show" @click="inspect"><Info :size="17" aria-hidden="true"/></button>
  <Teleport to="body"><div v-if="open" ref="tooltip" :id="tooltipId" role="tooltip" tabindex="0" class="learning-model-tooltip" data-learning-model-tooltip :style="position" @mouseenter="cancelClose" @mouseleave="leave"><strong>{{label}}</strong><dl><div v-for="[name,value] in fields" :key="name"><dt>{{name}}</dt><dd>{{recorded(value)}}</dd></div></dl><p v-if="analysis?.modelChanged===true">與比較版本的模型紀錄不同</p><p v-else-if="analysis?.modelChanged===false">與比較版本的模型紀錄相同</p></div></Teleport>
 </span>
</template>
<style scoped>
.learning-model-details{display:inline-flex;vertical-align:middle}.learning-model-details .learning-model-trigger{display:inline-flex;align-items:center;justify-content:center;min-width:44px;min-height:44px;padding:6px;border:1px solid transparent;border-radius:7px;background:transparent;color:var(--muted);cursor:help}.learning-model-details .learning-model-trigger:hover,.learning-model-details .learning-model-trigger:focus-visible{color:var(--accent);background:var(--accent-soft);border-color:var(--line)}.learning-model-tooltip{position:fixed;z-index:2000;box-sizing:border-box;overflow:auto;overflow-wrap:anywhere;padding:14px;border:1px solid var(--line);border-radius:10px;background:var(--surface);color:var(--text);box-shadow:0 6px 24px #0003;font-size:.85rem;line-height:1.8}.learning-model-tooltip:focus-visible{outline:2px solid var(--accent);outline-offset:2px}.learning-model-tooltip dl{margin:10px 0 0}.learning-model-tooltip dl>div{margin-top:8px}.learning-model-tooltip dt{color:var(--muted)}.learning-model-tooltip dd{margin:0;white-space:pre-wrap}.learning-model-tooltip p{margin:10px 0 0;font-size:inherit}
</style>
