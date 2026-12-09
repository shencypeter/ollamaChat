<script setup>
import {computed,onBeforeUnmount,onMounted,ref,useId,watch} from 'vue'
import {Bot,Send,Undo2,Check} from '@lucide/vue'
import {phaseNames} from '../utils/caseAnnotations'
const props=defineProps({timeline:Object,activeStage:String,events:{type:Array,default:()=>[]}})
const phases=[['premorbid','A'],['illnessCourse','B'],['functionalAssessment','C'],['psychosocial','D']]
const stageCodes=Object.fromEntries(phases),viewport=ref(null),viewportWidth=ref(600),selected=ref(null),detailId=`learning-time-detail-${useId()}`
const date=value=>new Date(value).toLocaleString('zh-TW')
const pad=value=>String(value).padStart(2,'0')
function calendar(value){const d=new Date(value);return {key:`${d.getFullYear()}-${pad(d.getMonth()+1)}-${pad(d.getDate())}`,ordinal:Date.UTC(d.getFullYear(),d.getMonth(),d.getDate()),label:`${pad(d.getMonth()+1)}/${pad(d.getDate())}`}}
const eventTypes={submitted:{label:'正式繳交',shortLabel:'繳交',icon:Send},resubmitted:{label:'重新繳交',shortLabel:'重交',icon:Send},returned:{label:'退回修改',shortLabel:'退回',icon:Undo2},accepted:{label:'確認完成',shortLabel:'完成',icon:Check}}
const attemptDomain=computed(()=>{
 const start=Date.parse(props.timeline?.firstAttemptAt),end=Date.parse(props.timeline?.lastAttemptAt)
 return Number.isFinite(start)&&Number.isFinite(end)&&end>=start?{start,end,startAt:props.timeline.firstAttemptAt,endAt:props.timeline.lastAttemptAt}:null
})
const formalEvents=computed(()=>{
 const seen=new Set()
 return (props.events||[]).flatMap((event,index)=>{
  const timestamp=Date.parse(event?.at)
  if(!event||typeof event.id!=='string'||!event.id.trim()||seen.has(event.id)||!Object.hasOwn(eventTypes,event.kind)||!Number.isFinite(timestamp))return []
  seen.add(event.id)
  return [{...event,timestamp,inputOrder:index,formalVersion:Number.isInteger(event.formalVersion)&&event.formalVersion>0?event.formalVersion:null,reviewerName:typeof event.reviewerName==='string'?event.reviewerName:null,comment:typeof event.comment==='string'?event.comment:null}]
 }).sort((a,b)=>a.timestamp-b.timestamp||a.inputOrder-b.inputOrder)
})
const domain=computed(()=>{
 const points=formalEvents.value.map(event=>({time:event.timestamp,at:event.at}))
 if(attemptDomain.value)points.unshift({time:attemptDomain.value.start,at:attemptDomain.value.startAt},{time:attemptDomain.value.end,at:attemptDomain.value.endAt})
 if(!points.length)return null
 const first=points.reduce((a,b)=>b.time<a.time?b:a),last=points.reduce((a,b)=>b.time>a.time?b:a)
 return {start:first.time,end:last.time,span:last.time-first.time,startAt:first.at,endAt:last.at}
})
const expanded=computed(()=>attemptDomain.value&&domain.value&&(domain.value.start<attemptDomain.value.start||domain.value.end>attemptDomain.value.end))
const buckets=computed(()=>attemptDomain.value?(props.timeline?.buckets||[]).flatMap(bucket=>{
 const start=Date.parse(bucket?.firstAttemptAt),end=Date.parse(bucket?.lastAttemptAt)
 return bucket&&Object.hasOwn(stageCodes,bucket.stage)&&Number.isInteger(bucket.count)&&bucket.count>0&&Number.isFinite(start)&&Number.isFinite(end)&&start<=end&&start>=attemptDomain.value.start&&end<=attemptDomain.value.end?[{...bucket,start,end}]:[]
}):[])
const total=computed(()=>buckets.value.reduce((sum,bucket)=>sum+bucket.count,0))
const submissionTotal=computed(()=>formalEvents.value.filter(event=>event.kind==='submitted'||event.kind==='resubmitted').length)
const hasActivity=computed(()=>total.value>0||formalEvents.value.length>0)
const recordedAttempts=computed(()=>{
 const supplied=props.timeline?.attempts,range=attemptDomain.value
 if(!range||!Array.isArray(supplied)||supplied.length!==total.value)return null
 const ids=new Set(),versions=new Set(),stageCounts=new Map(),records=[]
 for(const item of supplied){
  const start=Date.parse(item?.createdAt),version=`${item?.stage}:${item?.number}`
  if(!item||typeof item.messageId!=='string'||!item.messageId.trim()||ids.has(item.messageId)||versions.has(version)||!Object.hasOwn(stageCodes,item.stage)||!Number.isInteger(item.number)||item.number<1||!Number.isFinite(start)||start<range.start||start>range.end)return null
  ids.add(item.messageId);versions.add(version);stageCounts.set(item.stage,(stageCounts.get(item.stage)||0)+1)
  const coverage=item.coverage,identified=item.status==='completed'&&Number.isInteger(coverage?.identified)&&Number.isInteger(coverage?.total)&&coverage.identified>=0&&coverage.total>=coverage.identified?coverage.identified:null
  records.push({...item,start,identified})
 }
 for(const [stage] of phases)if((stageCounts.get(stage)||0)!==buckets.value.filter(bucket=>bucket.stage===stage).reduce((sum,bucket)=>sum+bucket.count,0))return null
 const previousByVersion=new Map(records.map(item=>[`${item.stage}:${item.number}`,item]))
 return records.sort((a,b)=>a.start-b.start||a.number-b.number).map(item=>{
  const previous=previousByVersion.get(`${item.stage}:${item.number-1}`),delta=item.identified!==null&&previous?.identified!=null?item.identified-previous.identified:null
  return {...item,type:'attempt',key:`attempt:${item.messageId}`,firstAttemptAt:item.createdAt,lastAttemptAt:item.createdAt,count:1,legacy:false,day:calendar(item.createdAt),delta,direction:delta===null?null:delta>0?'up':delta<0?'down':'flat'}
 })
})
const attempts=computed(()=>{
 if(recordedAttempts.value!==null)return recordedAttempts.value
 const items=buckets.value.flatMap(bucket=>{
  const supplied=bucket.attemptTimes
  let times=Array.isArray(supplied)&&supplied.length===bucket.count&&supplied.every(at=>typeof at==='string'&&Number.isFinite(Date.parse(at))&&Date.parse(at)>=bucket.start&&Date.parse(at)<=bucket.end)?[...supplied].sort((a,b)=>Date.parse(a)-Date.parse(b)):null
  if(times&&(Date.parse(times[0])!==bucket.start||Date.parse(times.at(-1))!==bucket.end))times=null
  if(!times&&bucket.count===1)times=[bucket.firstAttemptAt]
  if(!times&&bucket.count===2)times=[bucket.firstAttemptAt,bucket.lastAttemptAt]
  if(times)return times.map(at=>({stage:bucket.stage,firstAttemptAt:at,lastAttemptAt:at,start:Date.parse(at),count:1,legacy:false}))
  return [{stage:bucket.stage,firstAttemptAt:bucket.firstAttemptAt,lastAttemptAt:bucket.lastAttemptAt,start:bucket.start,count:bucket.count,legacy:true}]
 }).sort((a,b)=>a.start-b.start)
 const occurrences=new Map()
 return items.map(item=>{
  // Full-stage timestamp ordinals survive server rebucketing and retain duplicates.
  const identity=item.legacy?`${item.stage}:range:${item.start}:${Date.parse(item.lastAttemptAt)}:${item.count}`:`${item.stage}:${item.start}`
  const ordinal=occurrences.get(identity)||0;occurrences.set(identity,ordinal+1)
  return {...item,type:'attempt',key:`${identity}:${ordinal}`,day:calendar(item.firstAttemptAt)}
 })
})
const eventMarkers=computed(()=>formalEvents.value.map(event=>({type:'formal',key:`formal:${event.id}`,id:event.id,kind:event.kind,icon:eventTypes[event.kind].icon,firstAttemptAt:event.at,lastAttemptAt:event.at,count:1,events:[event],day:calendar(event.at)})))
const allMarkers=computed(()=>[...attempts.value,...eventMarkers.value])
const layout=computed(()=>{
 const days=new Map()
 for(const marker of allMarkers.value){
  if(!days.has(marker.day.key))days.set(marker.day.key,{...marker.day,counts:new Map()})
  const day=days.get(marker.day.key),row=marker.type==='formal'?'formal':marker.stage
  day.counts.set(row,(day.counts.get(row)||0)+1)
 }
 const columns=[...days.values()].sort((a,b)=>a.ordinal-b.ordinal).map(day=>({...day,width:Math.max(44,Math.max(...day.counts.values())*52-8)}))
 const minimum=columns.reduce((sum,day)=>sum+day.width,0)+Math.max(0,columns.length-1)*24
 // The scroll viewport is independent of the canvas minimum width, avoiding feedback.
 const width=Math.max(44,minimum,viewportWidth.value-188),extra=width-minimum
 const span=columns.length>1?columns.at(-1).ordinal-columns[0].ordinal:0
 let left=columns.length===1?extra/2:0
 return {width,columns:columns.map((day,index)=>{
  const column={...day,left,center:left+day.width/2}
  left+=day.width
  if(index<columns.length-1)left+=24+extra*(columns[index+1].ordinal-day.ordinal)/span
  return column
 })}
})
function dateGroups(items){
 const byDay=new Map()
 for(const marker of items){if(!byDay.has(marker.day.key))byDay.set(marker.day.key,[]);byDay.get(marker.day.key).push(marker)}
 return layout.value.columns.flatMap(column=>{
  const markers=byDay.get(column.key);if(!markers)return []
  const itemWidth=markers.length*52-8,start=(column.width-itemWidth)/2
  const first=markers.reduce((a,b)=>Date.parse(b.firstAttemptAt)<Date.parse(a.firstAttemptAt)?b:a).firstAttemptAt,last=markers.reduce((a,b)=>Date.parse(b.lastAttemptAt)>Date.parse(a.lastAttemptAt)?b:a).lastAttemptAt
  const dates=[{at:first,label:calendar(first).label}];if(calendar(first).key!==calendar(last).key)dates.push({at:last,label:calendar(last).label})
  return [{...column,dates,legacy:markers.some(marker=>marker.legacy),total:markers.reduce((sum,marker)=>sum+marker.count,0),markers:markers.map((marker,index)=>({...marker,position:(column.left+start+index*52+22)/layout.value.width*100}))}]
 })
}
const lanes=computed(()=>phases.map(([stage,code])=>{
 const markers=attempts.value.filter(item=>item.stage===stage)
 return {stage,code,label:`${code} ${phaseNames[code]}`,groups:dateGroups(markers),hasLegacy:markers.some(marker=>marker.legacy),total:markers.reduce((sum,marker)=>sum+marker.count,0)}
}))
const eventGroups=computed(()=>dateGroups(eventMarkers.value))
const hasLegacy=computed(()=>attempts.value.some(marker=>marker.legacy))
const spanLabel=computed(()=>{
 if(!domain.value)return ''
 if(!domain.value.span)return total.value+formalEvents.value.length===1?(total.value?'僅一筆作答':'僅一筆正式事件'):'活動集中於同一時間'
 let seconds=Math.floor(domain.value.span/1000);if(!seconds)return '跨度少於 1 秒'
 const parts=[]
 for(const [size,label] of [[86400,'天'],[3600,'小時'],[60,'分鐘'],[1,'秒']]){const n=Math.floor(seconds/size);seconds%=size;if(n)parts.push(`${n} ${label}`);if(parts.length===2)break}
 return `跨度 ${parts.join(' ')}`
})
const arrows={up:'↑',down:'↓',flat:'→'}
const analysisState=marker=>marker.status==='pending'?'等待分析':marker.status==='failed'?'分析未完成':marker.status==='completed'?'分析結果未記錄':'尚未分析'
const comparisonDescription=marker=>marker.identified===null?analysisState(marker):marker.delta===null?(marker.number===1?'首次作答，無前一版可比較':'前一版無可比較的分析結果'):`較前一版 #${marker.number-1} ${marker.delta===0?'持平':marker.delta>0?`增加 ${marker.delta}`:`減少 ${-marker.delta}`}`
const description=marker=>`${stageCodes[marker.stage]} ${phaseNames[stageCodes[marker.stage]]} · ${marker.count} 次作答${marker.legacy?'（彙整範圍，個別時間未記錄）':''} · ${date(marker.firstAttemptAt)}${marker.firstAttemptAt===marker.lastAttemptAt?'':` 至 ${date(marker.lastAttemptAt)}`}${marker.messageId?` · 作答 #${marker.number}${marker.trashedAt?'（已刪除）':''} · AI 分類辨識數：${marker.identified??'—'} · ${comparisonDescription(marker)}；分類設定或模型不同可能影響數量，不代表成績或學習成效。`:''}`
const eventDescription=marker=>`${eventTypes[marker.kind].label} · ${marker.events[0].formalVersion?`第 ${marker.events[0].formalVersion} 版 · `:''}${date(marker.firstAttemptAt)}`
let observer
function measure(){const width=viewport.value?.getBoundingClientRect().width;if(width>0)viewportWidth.value=width}
watch(viewport,element=>{observer?.disconnect();measure();if(element&&typeof ResizeObserver!=='undefined'){observer=new ResizeObserver(entries=>{if(entries[0]?.contentRect.width>0)viewportWidth.value=entries[0].contentRect.width});observer.observe(element)}},{flush:'post'})
watch(allMarkers,value=>{if(selected.value)selected.value=value.find(marker=>marker.key===selected.value.key)||null},{flush:'sync'})
function revealMarker(event){
 const scroller=viewport.value;if(!scroller)return
 const bounds=scroller.getBoundingClientRect(),target=event.currentTarget.getBoundingClientRect()
 if(target.left<bounds.left+80)scroller.scrollLeft-=bounds.left+80-target.left
 else if(target.right>bounds.right-88)scroller.scrollLeft+=target.right-(bounds.right-88)
}
onMounted(()=>window.addEventListener('resize',measure))
onBeforeUnmount(()=>{observer?.disconnect();window.removeEventListener('resize',measure)})
</script>
<template>
 <section class="learning-attempt-timeline" aria-label="學習歷程時間軸" data-learning-timeline>
  <div class="timeline-heading"><h4>學習歷程時間軸</h4><span v-if="hasActivity">共 {{total}} 次作答<span v-if="formalEvents.length"> · {{formalEvents.length}} 筆正式事件</span> · {{spanLabel}}</span></div>
  <p class="timeline-explanation">每次作答與正式事件逐筆顯示，依日期順序排列；同日並列，間距依筆數調整。活動時間不代表成績或學習成效。</p>
  <p v-if="recordedAttempts?.length" class="timeline-explanation" data-timeline-coverage-guide>數字為 AI 分類辨識數；↑／↓／→ 表示較同階段前一版增加／減少／持平，— 表示尚無分析結果。不代表成績或學習進步／退步。</p>
  <template v-if="hasActivity">
   <ul v-if="formalEvents.length" class="timeline-event-legend" data-timeline-event-legend aria-label="正式事件圖例"><li v-for="(type,kind) in eventTypes" :key="kind"><span class="timeline-event-symbol" aria-hidden="true"><component :is="type.icon" :size="14"/><sub v-if="kind==='resubmitted'">2</sub></span>{{type.label}}</li></ul>
   <div ref="viewport" class="timeline-scroll" data-timeline-scroll :data-content-width="layout.width+188" tabindex="0" role="group" aria-label="各階段與繳交紀錄，共用日期欄，可橫向捲動">
    <div class="timeline-canvas" :style="{minWidth:`${layout.width+188}px`}">
     <div class="timeline-chart">
      <div v-for="lane in (total?lanes:[])" :key="lane.stage" class="timeline-row" :data-timeline-row="lane.stage" :data-active="activeStage===lane.stage">
       <div class="timeline-row-label"><span class="timeline-phase" :title="lane.label" :aria-label="lane.label">{{lane.code}}</span></div>
       <div class="timeline-track"><div class="timeline-plot" :style="lane.hasLegacy?{height:'90px'}:undefined">
        <div class="timeline-baseline" aria-hidden="true"/><span v-if="!lane.groups.length" class="timeline-no-attempt">尚無作答</span>
        <div v-for="group in lane.groups" :key="group.key" class="timeline-day-group" data-timeline-day-group data-timeline-day-column :data-day="group.key" :data-day-width="group.width" :data-day-center="group.center" :data-wide="group.width>Math.max(44,viewportWidth-188)" :data-legacy="group.legacy" :style="{left:`${group.left}px`,width:`${group.width}px`}">
         <div class="timeline-day-items">
          <button v-for="marker in group.markers" :key="marker.key" type="button" class="timeline-marker timeline-ai-marker" :class="{'timeline-scored-marker':marker.messageId}" data-timeline-marker :data-message-id="marker.messageId" :data-position="marker.position" :data-at="marker.legacy?undefined:marker.firstAttemptAt" :data-count="marker.count" :aria-label="description(marker)" :title="description(marker)" :aria-controls="detailId" :aria-pressed="selected?.key===marker.key" @focus="revealMarker" @click="selected=marker"><Bot :size="marker.messageId?14:20" data-timeline-tutor-icon aria-hidden="true"/><span v-if="marker.messageId" class="timeline-identified-value" :data-analyzed="marker.identified!==null" aria-hidden="true"><span data-timeline-identified>{{marker.identified??'—'}}</span><span v-if="marker.direction" data-timeline-change :data-direction="marker.direction">{{arrows[marker.direction]}}</span></span><span v-else-if="marker.legacy" class="timeline-aggregate-count" aria-hidden="true">{{marker.count}}</span></button>
         </div>
         <span class="timeline-marker-date" data-timeline-marker-date aria-hidden="true"><template v-if="group.legacy">範圍 · {{group.total}} 次<br/></template><span v-for="(day,index) in group.dates" :key="day.at"><template v-if="index"> – </template><time :datetime="day.at">{{day.label}}</time></span></span>
        </div>
       </div></div>
       <span class="timeline-total" :data-timeline-stage-total="lane.stage" :data-count="lane.total" :aria-label="`${lane.total} 次作答`"><strong>{{lane.total}}</strong><span>次作答</span></span>
      </div>
     </div>
     <div class="timeline-row timeline-formal-row" data-timeline-formal-row>
      <div class="timeline-row-label"><span class="timeline-formal-label">繳交次數</span></div>
      <div class="timeline-track"><div class="timeline-plot timeline-event-plot" data-timeline-event-strip data-timeline-event-plot role="group" aria-label="正式事件，依日期順序，同日並列">
       <div class="timeline-baseline" aria-hidden="true"/><span v-if="!eventGroups.length" class="timeline-no-attempt">尚無正式事件</span>
       <div v-for="group in eventGroups" :key="group.key" class="timeline-day-group" data-timeline-day-group data-timeline-day-column :data-day="group.key" :data-day-width="group.width" :data-day-center="group.center" :data-wide="group.width>Math.max(44,viewportWidth-188)" :style="{left:`${group.left}px`,width:`${group.width}px`}">
        <div class="timeline-day-items">
         <div v-for="marker in group.markers" :key="marker.key" class="timeline-event-block" data-timeline-event-block :data-position="marker.position" data-event-row="0">
          <button type="button" class="timeline-event-marker" data-timeline-event-marker :data-event-id="marker.id" :data-event-kind="marker.kind" :data-position="marker.position" data-event-row="0" data-count="1" :aria-label="eventDescription(marker)" :title="eventDescription(marker)" :aria-controls="detailId" :aria-pressed="selected?.key===marker.key" @focus="revealMarker" @click="selected=marker"><component :is="marker.icon" :size="17" aria-hidden="true"/><sub v-if="marker.kind==='resubmitted'&&marker.events[0].formalVersion>1" class="timeline-formal-version" data-timeline-formal-version aria-hidden="true">{{marker.events[0].formalVersion}}</sub></button>
          <span class="timeline-event-kind">{{eventTypes[marker.kind].shortLabel}}</span>
         </div>
        </div>
        <span class="timeline-marker-date" data-timeline-marker-date aria-hidden="true"><time :datetime="group.dates[0].at">{{group.dates[0].label}}</time></span>
       </div>
      </div></div>
      <span class="timeline-total" data-timeline-submission-total :data-count="submissionTotal" :aria-label="`${submissionTotal} 次正式繳交`"><strong>{{submissionTotal}}</strong><span>次正式繳交</span></span>
     </div>
    </div>
   </div>
   <div class="timeline-axis"><span>活動開始<time data-timeline-start :datetime="domain.startAt">{{date(domain.startAt)}}</time></span><span>最後活動<time data-timeline-end :datetime="domain.endAt">{{date(domain.endAt)}}</time></span></div>
   <p v-if="expanded" class="timeline-explanation" data-timeline-attempt-range>作答範圍：首次作答 {{date(attemptDomain.startAt)}} · 最後作答 {{date(attemptDomain.endAt)}}。</p>
   <p class="timeline-explanation">日期欄保留先後與日期距離概念，間距依筆數調整，不代表精確時間比例。空間不足時可整張橫向捲動；點選方塊查看完整時間與詳情。<template v-if="hasLegacy">舊彙整紀錄只顯示範圍與次數，個別時間未記錄。</template></p>
   <div :id="detailId" class="timeline-detail" data-timeline-detail :data-formal="selected?.type==='formal'" :data-first-at="selected?.firstAttemptAt" :data-last-at="selected?.lastAttemptAt" aria-live="polite" aria-atomic="true">
    <template v-if="selected?.type==='formal'"><strong>正式繳交與審閱</strong><ol class="timeline-formal-events" data-timeline-event-details tabindex="0" aria-label="正式事件詳細紀錄"><li v-for="event in selected.events" :key="event.id" :data-learning-event="event.kind"><div class="timeline-formal-heading"><component :is="eventTypes[event.kind].icon" :size="15" aria-hidden="true"/><strong>{{eventTypes[event.kind].label}}</strong><span>{{event.formalVersion?`第 ${event.formalVersion} 版`:'版本未記錄'}}</span></div><time :datetime="event.at">{{date(event.at)}}</time><p v-if="event.reviewerName">教師：{{event.reviewerName}}</p><p v-if="event.comment" class="timeline-event-comment">{{event.comment}}</p><slot name="event-link" :event="event"/></li></ol></template>
    <template v-else-if="selected"><strong>{{stageCodes[selected.stage]}} {{phaseNames[stageCodes[selected.stage]]}} · {{selected.messageId?`作答 #${selected.number}${selected.trashedAt?'（已刪除）':''}`:`${selected.count} 次作答`}}</strong><p v-if="selected.messageId">AI 分類辨識數：{{selected.identified??'—'}} {{arrows[selected.direction]||''}} · {{comparisonDescription(selected)}}</p><p v-if="selected.legacy">彙整範圍，個別時間未記錄</p><p>{{date(selected.firstAttemptAt)}}<template v-if="selected.firstAttemptAt!==selected.lastAttemptAt"> 至 {{date(selected.lastAttemptAt)}}</template></p></template>
    <p v-else>選取時間軸上的標記，查看作答時間或正式事件詳情。</p>
   </div>
  </template>
  <p v-else class="timeline-empty">尚無作答時間紀錄或正式繳交事件。</p>
 </section>
</template>
<style scoped>
.learning-attempt-timeline{--text:#262626;--muted:#737373;--line:#d4d4d4;--surface:#fff;--surface-soft:#f5f5f5;--accent:#404040;--accent-soft:#f5f5f5;--timeline-score:#dc2626;color:var(--text);background:var(--surface)}
[data-theme='dark'] .learning-attempt-timeline{--text:#e5e5e5;--muted:#a3a3a3;--line:#525252;--surface:#171717;--surface-soft:#262626;--accent:#d4d4d4;--accent-soft:#262626;--timeline-score:#f87171}
.learning-attempt-timeline{min-width:0;padding:16px;border:1px solid var(--line);border-radius:10px;margin:16px 0;overflow-wrap:anywhere}.timeline-heading{display:flex;justify-content:space-between;align-items:center;gap:8px;flex-wrap:wrap}.timeline-heading>span,.timeline-explanation,.timeline-axis{font-size:.8rem;color:var(--muted)}.timeline-explanation{margin:10px 0;line-height:1.7}
.timeline-event-legend{display:flex;align-items:center;gap:8px 14px;flex-wrap:wrap;list-style:none;margin:8px 0 0;padding:0;font-size:.75rem}.timeline-event-legend li,.timeline-formal-heading{display:flex;align-items:center;gap:5px}.timeline-event-legend svg,.timeline-formal-heading svg{color:var(--text);flex:none}.timeline-event-symbol{position:relative;display:inline-flex;align-items:center;width:20px;height:18px}.timeline-event-symbol sub{position:absolute;right:0;bottom:-1px;font-size:8px;line-height:1;color:var(--text)}
.timeline-scroll{max-width:100%;min-width:0;overflow-x:auto;overscroll-behavior-x:contain;scroll-padding-inline:80px 88px;margin-top:14px;padding-bottom:6px;scrollbar-width:thin}.timeline-canvas{width:100%}.timeline-chart{display:grid;gap:6px}.timeline-row{display:grid;grid-template-columns:56px minmax(0,1fr) 64px;gap:10px;align-items:start;min-height:78px;border-radius:7px;background:var(--surface)}.timeline-row[data-active=true]{background:var(--accent-soft);box-shadow:inset 0 0 0 1px var(--line)}.timeline-row-label,.timeline-total{position:sticky;z-index:2;min-height:76px;background:var(--surface)}.timeline-row[data-active=true] .timeline-row-label,.timeline-row[data-active=true] .timeline-total{background:var(--accent-soft)}.timeline-row-label{left:0;display:flex;justify-content:center;align-items:flex-start;padding-top:5px}.timeline-phase{display:inline-flex;align-items:center;justify-content:center;width:26px;height:26px;background:transparent;color:var(--text);font-weight:700;font-size:.8rem}.timeline-formal-label{font-size:.7rem;font-weight:700;padding-top:5px;white-space:nowrap}.timeline-total{right:0;text-align:right;padding:4px 4px 0 0;font-size:.68rem;line-height:1.5;color:var(--muted)}.timeline-total strong{display:block;font-size:.95rem;color:var(--text);font-variant-numeric:tabular-nums}.timeline-total>span{display:block}
.timeline-track{min-width:0;padding-inline:24px}.timeline-plot{position:relative;height:76px}.timeline-baseline{position:absolute;inset-inline:0;top:18px;height:1px;background:var(--line)}.timeline-no-attempt{position:absolute;top:18px;left:50%;transform:translate(-50%,-50%);background:var(--surface);color:var(--muted);padding:2px 8px;font-size:.75rem;white-space:nowrap}.timeline-day-group{position:absolute;top:0;text-align:center}.timeline-day-items{display:flex;justify-content:center;align-items:flex-start;gap:8px}.learning-attempt-timeline .timeline-marker,.learning-attempt-timeline .timeline-event-marker{position:relative;display:inline-flex;align-items:center;justify-content:center;flex:0 0 44px;width:44px;min-width:44px;height:36px;min-height:36px;padding:0;border:2px solid var(--line);border-radius:7px;background:var(--surface);color:var(--text);line-height:1;scroll-margin-inline:4px}.learning-attempt-timeline .timeline-marker:hover,.learning-attempt-timeline .timeline-marker[aria-pressed=true]{background:var(--surface-soft);border-color:var(--muted);color:var(--text)}.learning-attempt-timeline .timeline-event-marker:hover,.learning-attempt-timeline .timeline-event-marker[aria-pressed=true]{background:var(--surface-soft);border-color:var(--muted);color:var(--text)}.timeline-marker:focus-visible,.timeline-event-marker:focus-visible,.timeline-scroll:focus-visible,.timeline-formal-events:focus-visible{outline:2px solid var(--text);outline-offset:2px}.timeline-aggregate-count{font-size:.6rem;margin-left:2px}.timeline-marker-date{display:block;margin-top:4px;font-size:.68rem;line-height:14px;color:var(--muted);font-variant-numeric:tabular-nums;white-space:nowrap}.timeline-event-block{flex:0 0 44px;width:44px;display:flex;flex-direction:column;align-items:center;gap:4px}.timeline-event-kind{font-size:.68rem;line-height:14px;color:var(--muted)}.timeline-event-marker[data-event-kind=resubmitted]>svg{transform:translate(-3px,-1px)}.timeline-formal-version{position:absolute;right:4px;bottom:3px;font-size:10px;line-height:1;font-weight:700}.timeline-formal-row{margin-top:10px;border-top:1px dashed var(--line);padding-top:8px}
.timeline-axis{display:flex;justify-content:space-between;gap:12px;margin:8px 0;line-height:1.7}.timeline-axis>span{max-width:50%;min-width:0}.timeline-axis>span:last-child{text-align:right}.timeline-axis time{display:block}.timeline-detail{box-sizing:border-box;min-height:88px;padding:12px;border:1px solid var(--line);border-radius:7px;background:var(--surface)}.timeline-detail p{margin:4px 0 0;line-height:1.7;font-size:.8rem}.timeline-detail>p{color:var(--muted)}.timeline-detail[data-formal=true]{max-height:260px;overflow:auto;overscroll-behavior:contain}.timeline-formal-events{list-style:none;margin:8px 0 0;padding:0}.timeline-formal-events li{padding:10px 0;border-top:1px solid var(--line)}.timeline-formal-heading{flex-wrap:wrap;font-size:.8rem}.timeline-formal-events time{font-size:.75rem;color:var(--muted)}.timeline-formal-events :deep(a){display:block;width:fit-content;max-width:100%;margin-top:5px;font-size:.8rem;color:var(--accent);text-decoration:underline}.timeline-event-comment{white-space:pre-wrap}.timeline-empty{margin:16px 0 4px;color:var(--muted)}@media(max-width:500px){.learning-attempt-timeline{padding:12px}.timeline-axis{font-size:.72rem}.timeline-detail{min-height:105px}}
.timeline-chart:not(:empty){padding-top:12px}.timeline-chart .timeline-row{padding-block:12px}.timeline-chart .timeline-plot{height:54px}.timeline-chart .timeline-row-label,.timeline-chart .timeline-total{min-height:0;align-self:stretch}
.timeline-marker-date{text-align:center}.timeline-day-group[data-wide=true]>.timeline-marker-date{position:sticky;left:80px;width:max-content;max-width:100%;margin-left:6px}.timeline-day-group[data-legacy=true]>.timeline-marker-date{font-size:.6rem}.timeline-day-group[data-legacy=true]>.timeline-marker-date>span{display:block}
.learning-attempt-timeline .timeline-scored-marker{flex-direction:column;gap:1px}.timeline-scored-marker>svg{flex-shrink:0}.timeline-identified-value{display:inline-flex;align-items:center;justify-content:center;gap:3px;max-width:38px;height:14px;flex-shrink:0;padding:0;border:0;border-radius:0;background:transparent;color:var(--text);font:700 12px/14px sans-serif;white-space:nowrap;font-variant-numeric:tabular-nums}.timeline-identified-value[data-analyzed=true] [data-timeline-identified]{color:var(--timeline-score)}.timeline-identified-value[data-analyzed=false]{color:var(--muted)}
</style>
