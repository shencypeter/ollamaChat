<script setup>
import {computed,nextTick,onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {Bell,CalendarDays,RefreshCw} from '@lucide/vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import {formatDate} from '../utils/assignments'
import PortalPanel from './PortalPanel.vue'
import CaseActivityItem from './CaseActivityItem.vue'
import CaseActivityHistoryDialog from './CaseActivityHistoryDialog.vue'
import {caseText,dashboardLanguage} from '../utils/caseDashboardLocale'
const props=defineProps({teaching:Boolean,courses:{type:Array,default:()=>[]},term:{type:String,default:''},year:{type:String,default:''},semester:{type:String,default:''},locale:{type:String,default:'zh-TW'}})
const panelScope=computed(()=>props.teaching?'teaching':'student')
const courseId=ref(''),page=ref(1),feed=ref([]),agenda=ref([]),hasMore=ref(false),agendaMore=ref(false),busy=ref(false),feedError=ref(''),agendaError=ref(''),historyOpen=ref(false),historyButton=ref(null)
const feedSize=ref(5)
const t=key=>caseText(props.locale,key)
const date=value=>props.locale==='en'?(value?new Date(value).toLocaleString('en-US'):'Not set'):formatDate(value)
const ui=computed(()=>dashboardLanguage(props.locale)==='en'?{title:'Course activities and schedule',course:'Course',all:'All courses',filter:'Activity course',refresh:'Refresh activities and schedule',inbox:'Recent activities',description:'Course updates and recorded case analysis submissions and reviews, newest first.',loading:'Loading activities…',empty:'No course activities yet.',agenda:'Upcoming schedule',agendaDescription:'Assignment deadlines and exam dates follow course settings.',emptyAgenda:'No upcoming scheduled activities.',hint:'Undated exams are not listed; see tasks for overdue work.',more:'Showing the nearest 100 events. Select a course to see others.'}:{title:'課程動態與行程',course:'課程',all:'全部課程',filter:'訊息與行程課程',refresh:'重新載入訊息與行程',inbox:'近期活動',description:'跨課訊息與個案分析正式交件、教師審閱事件，依最新活動排列。',loading:'正在載入訊息…',empty:'目前沒有課程訊息。',agenda:'即將到來的行程',agendaDescription:'作業截止與課程考試時間，以各課程設定為準。',emptyAgenda:'目前沒有已排定的行程。',hint:'未設定日期的考試不會列入行程；逾期未交請查看學習待辦。',more:'目前顯示最近 100 項，請選擇課程查看其餘行程。'})
const labels=computed(()=>dashboardLanguage(props.locale)==='en'?{announcement:'Announcement',material:'Material',assignment:'Assignment',quiz:'Quiz',report:'File assignment',grade:'Published grade',discussion:'Discussion update',exam:'Exam',midterm:'Midterm',final:'Final'}:{announcement:'課程公告',material:'教材',assignment:'作業',quiz:'測驗',report:'檔案作業',grade:'已公布成績',discussion:'討論更新',exam:'課程考試',midterm:'期中考',final:'期末考'})
function groupDays(items){const groups=new Map();for(const item of items){const date=new Date(item.dueAt||item.opensAt);const key=Number.isNaN(date.getTime())?'—':date.toLocaleDateString(props.locale==='en'?'en-US':'zh-TW',{year:'numeric',month:'long',day:'numeric',weekday:'short'});if(!groups.has(key))groups.set(key,[]);groups.get(key).push(item)}return [...groups].map(([label,items])=>({label,items}))}
let generation=0,controller
async function load({feedOnly=false}={}){
 const current=++generation;controller?.abort();controller=new AbortController();busy.value=true;feedError.value='';if(!feedOnly)agendaError.value=''
 const params=new URLSearchParams({view:props.teaching?'teaching':'student'});if(courseId.value)params.set('courseId',courseId.value)
 if(props.term)params.set('term',props.term);if(props.year)params.set('year',props.year);if(props.semester)params.set('semester',props.semester)
 const results=await Promise.allSettled([api(`/portal-feed?${params}&page=${page.value}&pageSize=${feedSize.value}`,{signal:controller.signal}),...(feedOnly?[]:[api(`/portal-feed/agenda?${params}`,{signal:controller.signal})])])
 if(current!==generation)return
 const [messages,events]=results
 if(messages.status==='fulfilled'){feed.value=messages.value.items||[];hasMore.value=messages.value.hasMore}else{feed.value=[];hasMore.value=false;feedError.value=messages.reason.message}
 if(events?.status==='fulfilled'){agenda.value=events.value.items||[];agendaMore.value=events.value.hasMore}else if(events){agenda.value=[];agendaError.value=events.reason.message}
 busy.value=false
}
watch(()=>[props.teaching,auth.user?.id,experience.student],()=>{feed.value=[];agenda.value=[];historyOpen.value=false;courseId.value='';page.value=1;feedSize.value=5;load()},{immediate:true})
watch(courseId,()=>{page.value=1;load()})
watch(()=>[props.term,props.year,props.semester],()=>{courseId.value='';page.value=1;load()})
function changeFeed(paging){page.value=paging.page;feedSize.value=paging.pageSize;load({feedOnly:true})}
async function closeHistory(){historyOpen.value=false;await nextTick();historyButton.value?.focus()}
function refresh(){if(!busy.value)void load()}
function forget(){generation++;controller?.abort();feed.value=[];agenda.value=[];busy.value=false;historyOpen.value=false}
onMounted(()=>{window.addEventListener('pagehide',forget);window.addEventListener('focus',refresh);window.addEventListener('pageshow',refresh)})
onBeforeUnmount(()=>{generation++;controller?.abort();window.removeEventListener('pagehide',forget);window.removeEventListener('focus',refresh);window.removeEventListener('pageshow',refresh)})
</script>
<template>
 <section class="portal-activity" :lang="locale==='en'?'en':'zh-Hant'" :aria-label="ui.title">
  <header class="activity-toolbar"><h2>{{ui.title}}</h2><div><label>{{ui.course}}<select v-model="courseId" :aria-label="ui.filter"><option value="">{{ui.all}}</option><option v-for="course in courses" :key="course.id" :value="course.id">{{course.title}}</option></select></label><button class="icon-button" :aria-label="ui.refresh" :title="ui.refresh" :disabled="busy" @click="load"><RefreshCw :size="17"/></button></div></header>
  <div class="activity-columns">
   <PortalPanel panel-key="inbox" :scope="panelScope" heading="h3" :title="ui.inbox" :locale="locale" :icon="Bell" :count="feedError?'—':busy?t('loading'):(locale==='en'?`On this page: ${feed.length}`:`本頁 ${feed.length} 則`)" :items="feed" remote :remote-page="page" :remote-size="feedSize" :has-more="hasMore" :busy="busy" @page-change="changeFeed" :description="ui.description">
    <template #actions><button ref="historyButton" type="button" class="button secondary" data-all-case-activities @click="historyOpen=true">{{t('all')}}</button></template>
    <template #default="{ items }"><p v-if="feedError" class="error-box" role="alert">{{feedError}}</p><p v-else-if="busy" role="status">{{ui.loading}}</p><ul v-else-if="feed.length" class="activity-list"><li v-for="item in items" :key="`${item.kind}:${item.id}`"><RouterLink :to="item.url"><CaseActivityItem v-if="item.caseActivity" :activity="item.caseActivity" :teaching="teaching" :locale="locale"/><template v-else><span class="activity-context">{{item.courseTitle}} · {{labels[item.kind]||item.kind}}</span><strong>{{item.title}}</strong><small>{{item.authorName ? item.authorName+' · ' : ''}}{{date(item.occurredAt)}}</small></template></RouterLink></li></ul><p v-else class="empty-inline">{{ui.empty}}</p></template>
   </PortalPanel>
   <PortalPanel panel-key="agenda" :scope="panelScope" heading="h3" :title="ui.agenda" :locale="locale" :icon="CalendarDays" :count="agendaError?'—':busy?t('loading'):`${agenda.length}${agendaMore?'+':''}`" :items="agenda" :description="ui.agendaDescription"><template #default="{ items }"><p v-if="agendaError" class="error-box" role="alert">{{agendaError}}</p><p v-else-if="busy" role="status">{{t('loading')}}</p><div v-else-if="items.length" class="agenda-days"><section v-for="day in groupDays(items)" :key="day.label"><h4>{{day.label}}</h4><ul class="activity-list"><li v-for="item in day.items" :key="`${item.kind}:${item.id}`"><RouterLink :to="item.url"><span class="activity-context">{{item.courseTitle}} · {{labels[item.kind]||item.kind}}</span><strong>{{item.title}}</strong><small>{{date(item.dueAt||item.opensAt)}}</small></RouterLink></li></ul></section></div><p v-else class="empty-inline">{{ui.emptyAgenda}}</p><p class="field-hint">{{ui.hint}}</p><p v-if="agendaMore" class="field-hint">{{ui.more}}</p></template></PortalPanel>
  </div>
  <CaseActivityHistoryDialog v-if="historyOpen" :teaching="teaching" :course-id="courseId" :locale="locale" @close="closeHistory"/>
 </section>
</template>
<style scoped>
.portal-activity{display:grid;gap:15px}.activity-toolbar,.activity-toolbar>div{display:flex;align-items:center;gap:12px;justify-content:space-between}.activity-toolbar h2{font-size:20px}.activity-toolbar label{white-space:nowrap;display:flex;gap:8px;align-items:center;font-size:12px}.activity-toolbar select{max-width:240px}.activity-columns{align-items:start;display:grid;grid-template-columns:minmax(0,1.2fr) minmax(0,1fr);gap:22px}.activity-list{margin:0;padding:0;list-style:none}.activity-list li+li{border-top:1px solid var(--line)}.activity-list a{display:grid;gap:6px;padding:13px 0;text-decoration:none;color:var(--text);overflow-wrap:anywhere}.activity-list a:hover strong{color:var(--accent)}.activity-context{color:var(--accent);font-size:11px}.activity-list strong{font-size:14px;line-height:1.6}.activity-list small{font-size:11px;color:var(--muted)}.agenda-days{max-height:480px;overflow:auto}.agenda-days h4{font-size:12px;padding:10px 0;border-bottom:1px solid var(--line)}.feed-pages{display:flex;justify-content:center;align-items:center;gap:14px;margin-top:15px;font-size:12px}.field-hint{margin-top:14px;line-height:1.7}@media(max-width:850px){.activity-columns{grid-template-columns:1fr}.activity-toolbar{align-items:flex-start;flex-wrap:wrap}.activity-toolbar select{max-width:190px}}
</style>
