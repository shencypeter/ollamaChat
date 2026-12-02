<script setup>
import {nextTick,onBeforeUnmount,onMounted,ref,useId,watch} from 'vue'
import {Settings,ChevronDown} from '@lucide/vue'
const props=defineProps({label:{type:String,required:true},items:{type:Array,required:true},icon:{type:String,default:'chevron'},disabled:Boolean,visible:{type:Boolean,default:true}})
const emit=defineEmits(['select'])
const root=ref(null),trigger=ref(null),popup=ref(null),opened=ref(false),position=ref({}),menuId='case-settings-menu-'+useId()
function close(restore=false){opened.value=false;if(restore&&trigger.value?.isConnected)trigger.value.focus({preventScroll:true})}
function place(){
 if(!opened.value||!trigger.value)return
 const rect=trigger.value.getBoundingClientRect(),width=Math.min(224,window.innerWidth-24),height=popup.value?.getBoundingClientRect().height||props.items.length*44+16
 const below=rect.bottom+6,top=below+height<=window.innerHeight-12?below:rect.top-height-6
 position.value={left:Math.max(12,Math.min(rect.right-width,window.innerWidth-width-12))+'px',top:Math.max(12,Math.min(top,window.innerHeight-height-12))+'px',width:width+'px',maxHeight:Math.max(1,window.innerHeight-24)+'px'}
}
async function show(last=false){
 if(props.disabled||!props.visible)return
 opened.value=true;place();await nextTick();if(!opened.value)return;place()
 const buttons=[...(popup.value?.querySelectorAll('[role="menuitem"]:not(:disabled)')||[])];(last?buttons.at(-1):buttons[0])?.focus({preventScroll:true})
}
function toggle(){if(opened.value)close();else void show()}
function triggerKey(event){if(['ArrowDown','ArrowUp'].includes(event.key)){event.preventDefault();event.stopPropagation();void show(event.key==='ArrowUp')}else if(event.key==='Escape'&&opened.value){event.preventDefault();event.stopPropagation();close(true)}}
function popupKey(event){
 if(event.key==='Escape'){event.preventDefault();event.stopPropagation();close(true);return}
 if(event.key==='Tab'){close(true);return}
 if(!['ArrowDown','ArrowUp','Home','End'].includes(event.key))return
 event.preventDefault();event.stopPropagation();const buttons=[...popup.value.querySelectorAll('[role="menuitem"]:not(:disabled)')],index=buttons.indexOf(document.activeElement)
 if(!buttons.length)return
 const next=event.key==='Home'?0:event.key==='End'?buttons.length-1:(index+(event.key==='ArrowDown'?1:-1)+buttons.length)%buttons.length;buttons[next].focus({preventScroll:true})
}
function select(item){if(props.disabled||!props.visible||item.disabled)return;const opener=trigger.value;close();emit('select',{key:item.key,trigger:opener})}
function outside(event){if(!root.value?.contains(event.target)&&!popup.value?.contains(event.target))close()}
function scroll(event){if(!(event.target instanceof Node)||!popup.value?.contains(event.target))place()}
watch(()=>[props.disabled,props.visible],()=>{if(props.disabled||!props.visible)close()},{flush:'sync'})
onMounted(()=>{document.addEventListener('pointerdown',outside);document.addEventListener('focusin',outside);window.addEventListener('resize',place);window.addEventListener('scroll',scroll,true)})
onBeforeUnmount(()=>{document.removeEventListener('pointerdown',outside);document.removeEventListener('focusin',outside);window.removeEventListener('resize',place);window.removeEventListener('scroll',scroll,true)})
</script>

<template>
 <span ref="root" class="case-settings-menu">
  <button ref="trigger" type="button" class="settings-menu-trigger" data-settings-menu-trigger :aria-label="label" :title="label" aria-haspopup="menu" :aria-expanded="opened" :aria-controls="opened?menuId:undefined" :disabled="disabled" @click.stop.prevent="toggle" @keydown="triggerKey"><component :is="icon==='gear'?Settings:ChevronDown" :size="icon==='gear'?18:15" aria-hidden="true"/></button>
  <Teleport to="body"><div v-if="opened&&visible" ref="popup" :id="menuId" class="case-settings-popup" role="menu" :aria-label="label" :style="position" @keydown="popupKey"><button v-for="item in items" :key="item.key" type="button" role="menuitem" tabindex="-1" :data-action="item.action" :disabled="item.disabled" @click="select(item)">{{item.label}}</button></div></Teleport>
 </span>
</template>

<style scoped>
.case-settings-menu{display:inline-flex;align-items:stretch;flex:none}.settings-menu-trigger{display:inline-flex;align-items:center;justify-content:center;min-width:36px;min-height:40px;padding:8px;border:0;background:transparent;color:var(--muted);cursor:pointer;border-radius:5px}.settings-menu-trigger:hover,.settings-menu-trigger[aria-expanded=true]{background:var(--accent-soft);color:var(--accent)}.settings-menu-trigger:focus-visible,.case-settings-popup button:focus-visible{outline:2px solid var(--accent);outline-offset:-2px}.case-settings-popup{position:fixed;z-index:2100;box-sizing:border-box;overflow:auto;padding:6px;border:1px solid var(--line);border-radius:8px;background:var(--surface);color:var(--text);box-shadow:0 8px 24px #0003}.case-settings-popup button{display:block;box-sizing:border-box;width:100%;min-height:40px;padding:10px 12px;border:0;border-radius:5px;background:transparent;color:var(--text);font:inherit;font-size:.85rem;text-align:start;white-space:normal;cursor:pointer}.case-settings-popup button:hover,.case-settings-popup button:focus{background:var(--accent-soft);color:var(--accent)}.case-settings-popup button:disabled{color:var(--muted);cursor:default;opacity:.55}
</style>
