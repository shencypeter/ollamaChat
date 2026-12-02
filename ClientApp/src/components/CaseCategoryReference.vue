<script setup>
import {computed,nextTick,onBeforeUnmount,onMounted,ref,useId,watch} from 'vue'
import {classificationCatalog,phaseForStage,phaseNames} from '../utils/caseAnnotations'
import {categoryDefinition} from '../utils/categoryDefinitions'

const props=defineProps({stage:String,showTitle:{type:Boolean,default:true},vertical:{type:Boolean,default:false},classifications:{type:Array,default:()=>[]},visible:{type:Boolean,default:true}})
const root=ref(null),tooltip=ref(null),activeCode=ref(null),position=ref({}),tooltipId=`writing-definition-${useId()}`
let trigger=null,closeTimer=null,restoringFocus=false
const currentPhase=computed(()=>phaseForStage(props.stage))
const codes=computed(()=>[...classificationCatalog(props.classifications).values()].filter(item=>item.enabled!==false&&item.phase===currentPhase.value))
const definition=computed(()=>codes.value.find(code=>code.code===activeCode.value))
function cancelClose(){clearTimeout(closeTimer)}
function close(){cancelClose();activeCode.value=null;trigger=null}
function place(){
 if(!trigger||!definition.value)return
 const rect=trigger.getBoundingClientRect(),code=activeCode.value,width=Math.min(340,window.innerWidth-32)
 position.value={left:`${Math.max(16,Math.min(rect.left,window.innerWidth-width-16))}px`,top:'16px',width:`${width}px`,maxHeight:`${Math.max(1,window.innerHeight-32)}px`}
 void nextTick(()=>{
  if(activeCode.value!==code)return
  const height=tooltip.value?.getBoundingClientRect().height||0,below=rect.bottom+8,top=below+height<=window.innerHeight-16?below:rect.top-height-8
  position.value={...position.value,top:`${Math.max(16,Math.min(top,window.innerHeight-height-16))}px`}
 })
}
function show(code,event){if(!props.visible||restoringFocus)return;cancelClose();activeCode.value=code;trigger=event.currentTarget;place()}
async function inspect(code,event){show(code,event);await nextTick();if(props.visible&&activeCode.value===code)tooltip.value?.focus({preventScroll:true})}
function hasFocus(){return trigger===document.activeElement||tooltip.value?.contains(document.activeElement)}
function leave(){cancelClose();if(!hasFocus())closeTimer=setTimeout(()=>{if(!hasFocus())close()},150)}
function focusOutside(event){if(event.target!==trigger&&!tooltip.value?.contains(event.target))close()}
function pointerOutside(event){if(!root.value?.contains(event.target)&&!tooltip.value?.contains(event.target))close()}
function keydown(event){if(event.key==='Escape'&&activeCode.value){const target=tooltip.value?.contains(document.activeElement)?trigger:null;close();if(target?.isConnected){restoringFocus=true;target.focus({preventScroll:true});restoringFocus=false}}}
function scroll(event){if(!tooltip.value?.contains(event.target))place()}
watch(()=>[props.stage,props.classifications,props.visible],close,{flush:'sync'})
onMounted(()=>{document.addEventListener('pointerdown',pointerOutside);document.addEventListener('focusin',focusOutside);document.addEventListener('keydown',keydown);window.addEventListener('resize',place);window.addEventListener('scroll',scroll,true)})
onBeforeUnmount(()=>{close();document.removeEventListener('pointerdown',pointerOutside);document.removeEventListener('focusin',focusOutside);document.removeEventListener('keydown',keydown);window.removeEventListener('resize',place);window.removeEventListener('scroll',scroll,true)})
</script>

<template>
 <section ref="root" class="writing-category-reference" :class="{'vertical-reference':vertical}" :aria-label="`${currentPhase} 分類定義參考`" :data-reference-phase="currentPhase" data-writing-category-reference>
  <h5 v-if="showTitle">分類定義</h5>
  <p class="definition-titles"><strong>{{currentPhase}} {{phaseNames[currentPhase]}}：</strong><template v-for="(code,index) in codes" :key="code.code"><template v-if="index&&!vertical">、</template><button type="button" :data-reference-code="code.code" :aria-label="`${code.code} ${code.label}，查看分類定義`" :aria-describedby="activeCode===code.code?tooltipId:undefined" @mouseenter="show(code.code,$event)" @mouseleave="leave" @focus="show(code.code,$event)" @click="inspect(code.code,$event)">{{code.code}} {{code.label}}</button></template><span v-if="!codes.length">尚未提供分類定義。</span></p>
  <Teleport to="body"><div v-if="definition&&visible" ref="tooltip" :id="tooltipId" role="tooltip" tabindex="0" class="writing-definition-tip" data-writing-definition-tip :style="position" @mouseenter="cancelClose" @mouseleave="leave"><strong>{{definition.code}} — {{definition.label}}</strong><p>{{categoryDefinition(definition)}}</p></div></Teleport>
 </section>
</template>

<style scoped>
.writing-category-reference{min-width:0;padding-inline-start:18px}.writing-category-reference h5{margin:0;font-size:.85rem}.definition-titles button:focus-visible,.writing-definition-tip:focus-visible{outline:2px solid var(--accent);outline-offset:2px}.writing-category-reference .definition-titles{margin:8px 0 0;font-size:.85rem;line-height:2;overflow-wrap:anywhere}.definition-titles button{display:inline;min-width:0;min-height:0;max-width:100%;margin:0;border:0;border-radius:0;padding:0;font:inherit;line-height:inherit;white-space:normal;overflow-wrap:anywhere;text-align:inherit;vertical-align:baseline;background:transparent;color:var(--muted);text-decoration:underline dotted;text-underline-offset:3px;cursor:help}.definition-titles button:hover{color:var(--definition-ink,var(--accent))}.writing-definition-tip{position:fixed;z-index:2000;box-sizing:border-box;overflow:auto;overflow-wrap:anywhere;padding:14px;border:1px solid var(--line);border-radius:10px;background:var(--surface);color:var(--text);box-shadow:0 6px 24px #0003;font-size:.85rem;line-height:1.8}.writing-definition-tip p{margin:8px 0 0}@media(max-width:1000px){.writing-category-reference{padding-inline-start:0}}
.vertical-reference .definition-titles>strong{display:block;margin-bottom:8px;color:var(--text)}.vertical-reference .definition-titles button{display:block;width:fit-content;text-align:start;margin-bottom:6px;line-height:1.7}
</style>
