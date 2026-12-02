<script setup>
import { computed, onBeforeUnmount, ref, watch } from 'vue'
import { ArrowRight, BookOpen, CheckCheck, ClipboardCheck, Clock3, MessageCircle, RefreshCw } from '@lucide/vue'
import { auth } from '../composables/auth'
import { experience } from '../composables/experience'
import { api } from '../api'
import { givenName } from '../utils/names'
import { formatDate } from '../utils/assignments'
import { loadDashboard } from '../utils/dashboard'
import {courseNotifications} from '../composables/notifications'
import CaseActionItems from '../components/CaseActionItems.vue'
import PortalActivity from '../components/PortalActivity.vue'
import PortalPanel from '../components/PortalPanel.vue'
import {academicYears,semesters,splitTerm,termQuery} from '../utils/academicCalendar'
import {caseText} from '../utils/caseDashboardLocale'

const locale=ref('zh-TW'),caseTasks=ref({total:0,busy:true,error:''})
const caseTaskCount=computed(()=>caseTasks.value.total||0)
const teaching = computed(() => !!auth.user?.canTeach && !experience.student)
const greeting = computed(() => `${givenName(auth.user?.displayName || '')}，歡迎回來`)
const data = ref(null), loading = ref(true)
const calendar=ref(null),calendarError=ref(''),year=ref(''),semester=ref('')
const years=computed(()=>academicYears(calendar.value?.terms||[],calendar.value?.currentTerm))
const selectedTerm=computed(()=>year.value&&semester.value?`${year.value}-${semester.value}`:'')
const workPanel = ref(null), discussionPanel = ref(null)
const panelScope = computed(() => teaching.value ? 'teaching' : 'student')
const taskPage=ref(1),taskSize=ref(5),taskBusy=ref(false),taskError=ref('')
let taskGeneration=0
async function changeTasks({page,pageSize}) {
  const request=++taskGeneration,current=generation
  taskPage.value=page;taskSize.value=pageSize;taskBusy.value=true;taskError.value=''
  try {
    const query=termQuery(year.value,semester.value)
    const result=await api(`/learning-history?todo=true&page=${page}&pageSize=${pageSize}${query?'&'+query:''}`)
    if(request!==taskGeneration||current!==generation||!data.value)return
    data.value.tasks=result.items;data.value.taskTotal=result.total;delete data.value.unavailable.tasks
    data.value.errors=data.value.errors.filter(message=>!message.startsWith('學習待辦：'))
  } catch(error) {if(request===taskGeneration&&current===generation&&data.value){data.value.tasks=[];data.value.unavailable.tasks=true;taskError.value=error.message}}
  finally {if(request===taskGeneration)taskBusy.value=false}
}
const labels = { todo: '尚未繳交', overdue: '逾期未交', upcoming: '尚未開放' }
const statuses = { draft: '草稿', active: '進行中', archived: '已封存' }
const pendingCount = computed(() => data.value?.pending.reduce((sum, item) => sum + item.count, 0) || 0)
const caseSummaryCount=computed(()=>caseTasks.value.error?undefined:!caseTasks.value.busy?caseTaskCount.value:data.value?.summary?.casePending)
const caseReviewUrl=computed(()=>caseTasks.value.error?null:!caseTasks.value.busy?caseTasks.value.firstTaskUrl:data.value?.summary?.caseReviewUrl)
const caseMetric=computed(()=>caseSummaryCount.value==null?caseText(locale.value,'unconfirmed'):caseText(locale.value,'count',{n:caseSummaryCount.value}))
const progress = computed(() => new Map((data.value?.learningCourses || []).map(course => [course.id, course])))
const courseRows = computed(() => {
  const rows = new Map((data.value?.courses || []).map(course => [course.id, course]))
  if (!teaching.value) for (const course of data.value?.learningCourses || []) if (!rows.has(course.id)) rows.set(course.id, { ...course, termCode: course.term })
  return [...rows.values()]
})
let generation = 0
async function load() {
  const current = ++generation
  caseTasks.value={total:0,busy:true,error:''}
  loading.value = true
  data.value = null
  const result = await loadDashboard(api, teaching.value,{taskPage:taskPage.value,taskPageSize:taskSize.value,year:year.value,semester:semester.value})
  if (current === generation) { data.value = result; loading.value = false }
}
async function initialize(){taskGeneration++;taskPage.value=1;taskSize.value=5;taskBusy.value=false;taskError.value='';calendarError.value='';try{calendar.value=await api('/academic-calendar');const initial=splitTerm(calendar.value?.currentTerm);year.value=initial.year;semester.value=initial.semester}catch{calendar.value=null;year.value='';semester.value='';calendarError.value='學期設定無法載入，暫顯示所有可用課程。'}await load()}
function changeTerm(){taskGeneration++;taskPage.value=1;taskBusy.value=false;taskError.value='';load()}
watch(()=>[teaching.value,auth.user?.id],initialize, { immediate: true })
onBeforeUnmount(() => { generation++ })
</script>

<template>
  <div class="personal-home">
    <section class="page-heading dashboard-heading">
      <div><p class="eyebrow">{{ teaching ? 'MY TEACHING' : 'MY LEARNING' }}</p><h1>我的首頁</h1><p class="muted">{{ greeting }}。{{ teaching ? '從待批改與課程討論開始今天的教學。' : '查看待辦、回到課程與學習紀錄。' }}</p></div>
      <label class="dashboard-language">語言 / Language<select v-model="locale" aria-label="Dashboard language"><option value="zh-TW">繁體中文</option><option value="en">English</option></select></label>
      <button class="button secondary" :disabled="loading" @click="load"><RefreshCw :size="16" />重新整理</button>
    </section>
    <section class="surface term-filters" aria-label="首頁學期篩選"><label>學年度<select v-model="year" aria-label="學年度" @change="changeTerm"><option value="">所有學年度</option><option v-for="value in years" :key="value" :value="value">{{value}} 學年度</option></select></label><label>學期<select v-model="semester" aria-label="學期" @change="changeTerm"><option value="">所有學期</option><option v-for="item in semesters" :key="item.code" :value="item.code">{{item.label}}</option></select></label><p class="field-hint">{{calendarError||(calendar?.currentTerm?`當學期：${calendar.currentTerm}`:'未設定當學期；顯示所有可用課程，可自行篩選歷年資料。')}}</p></section>
    <p v-if="loading" class="surface dashboard-loading" role="status">正在彙整{{ teaching ? '教學' : '學習' }}工作…</p>
    <template v-if="data">
      <div v-if="data.errors.length" class="error-box" role="alert"><strong>部分資料未能載入，以下只顯示成功取得的內容。</strong><ul><li v-for="message in data.errors" :key="message">{{ message }}</li></ul></div>
      <div class="dashboard-summary" :class="{'teaching-summary':teaching}">
        <component :is="caseReviewUrl?'RouterLink':'div'" v-if="teaching" :to="caseReviewUrl||undefined" class="surface summary-link case-review-summary" data-case-review-summary><ClipboardCheck :size="21" /><span>{{caseText(locale,'teacherTasks')}}<strong>{{caseMetric}}</strong></span><ArrowRight v-if="caseReviewUrl" :size="17" /></component>
        <a :href="teaching ? '#grading-queue' : '#learning-tasks'" class="surface summary-link" @click="workPanel?.expand()"><ClipboardCheck :size="21" /><span>{{ teaching ? '一般作業待批改' : '學習待辦' }}<strong>{{ teaching ? data.summary ? `${data.summary.ordinaryPending} 份` : '待確認' : data.unavailable.tasks ? '待確認' : `${data.taskTotal+caseTaskCount} 項${caseTasks.error?'（部分）':caseTasks.busy?'（個案載入中）':''}` }}</strong></span><ArrowRight :size="17" /></a>
        <a v-if="teaching" href="#discussion-queue" class="surface summary-link" @click="discussionPanel?.expand()"><MessageCircle :size="21" /><span>課程問答待回覆<strong>{{ data.summary ? `${data.summary.unansweredQuestions} 串` : '待確認' }}</strong></span><ArrowRight :size="17" /></a>
        <RouterLink v-else to="/learning-history" class="surface summary-link"><CheckCheck :size="21" /><span>學習歷程<strong>查看繳交紀錄與成績</strong></span><ArrowRight :size="17" /></RouterLink>
        <RouterLink :to="teaching ? '/courses' : '/student/courses'" class="surface summary-link"><BookOpen :size="21" /><span>{{ teaching ? '我的授課' : '我的修課' }}<strong>{{ data.unavailable.courses ? '待確認' : `${courseRows.length} 門` }}</strong></span><ArrowRight :size="17" /></RouterLink>
      </div>
      <PortalPanel v-if="teaching" panel-key="case-review" :scope="panelScope" :title="caseText(locale,'teacherTasks')" :icon="ClipboardCheck" :count="caseMetric" :locale="locale">
        <CaseActionItems :teaching="teaching" :term="selectedTerm" :year="selectedTerm?'':year" :semester="selectedTerm?'':semester" :locale="locale" @state="caseTasks=$event"/>
      </PortalPanel>
      <PortalActivity :locale="locale" :teaching="teaching" :courses="courseRows" :term="selectedTerm" :year="selectedTerm?'':year" :semester="selectedTerm?'':semester" />
      <div class="dashboard-columns">
        <PortalPanel v-if="teaching" id="grading-queue" ref="workPanel" panel-key="grading" :scope="panelScope" title="一般作業待批改" :icon="ClipboardCheck" :count="`${pendingCount} 份${data.unavailable.grading||data.unavailable.courses?'（部分）':''}`" :items="data.pending" description="進行中課程的未評分繳交；已有評分草稿不重複列入。">
          <template #default="{ items }">
          <p v-if="data.restricted.length" class="field-hint">{{ data.restricted.join('、') }}：助教批改權限受限，未讀取或計入繳交資料。</p>
          <ul v-if="data.pending.length" class="dashboard-list"><li v-for="item in items" :key="item.id"><RouterLink :to="item.url"><span><strong>{{ item.title }}</strong><small>{{ item.courseTitle }}</small></span><span class="queue-count">{{ item.count }} 份待批改 <ArrowRight :size="15" /></span></RouterLink></li></ul>
          <p v-else class="dashboard-empty">{{ data.unavailable.grading || data.unavailable.courses ? '未能確認完整待批改清單，請重新整理。' : '目前可檢視的評量沒有待批改繳交。' }}</p>
          <p class="field-hint">涵蓋一般線上評量與檔案作業；個案分析另列待審閱，不重複計入。</p>
          </template>
        </PortalPanel>
        <PortalPanel v-else id="learning-tasks" ref="workPanel" panel-key="tasks" :scope="panelScope" title="學習待辦" :icon="ClipboardCheck" :count="data.unavailable.tasks?'待確認':`${data.taskTotal+caseTaskCount} 項${caseTasks.error?'（部分）':caseTasks.busy?'（個案載入中）':''}`" :items="data.tasks" remote :remote-page="taskPage" :remote-size="taskSize" :has-more="taskPage*taskSize<data.taskTotal" :busy="taskBusy" @page-change="changeTasks" description="依最近截止排序，可選擇每頁筆數。">
          <template #actions><RouterLink to="/learning-history">全部待辦 <ArrowRight :size="14" /></RouterLink></template>
          <template #default="{ items }">
          <p v-if="taskBusy" role="status">正在載入待辦…</p><p v-if="taskError" class="error-box" role="alert">{{taskError}}</p>
          <ul v-if="data.tasks.length" class="dashboard-list"><li v-for="item in items" :key="item.id"><RouterLink :to="item.url"><span><strong>{{ item.title }}</strong><small>{{ progress.get(item.courseId)?.title }} · 截止 {{ formatDate(item.dueAt) }}</small></span><span class="status-badge" :class="{ 'overdue-label': item.state === 'overdue' }">{{ labels[item.state] }}</span></RouterLink></li></ul>
          <p v-else-if="!caseTaskCount&&!caseTasks.busy&&!caseTasks.error" class="dashboard-empty">{{ data.unavailable.tasks ? '待辦暫時無法載入，請重新整理。' : '目前沒有待交評量。' }}</p>
          <p class="field-hint">包含線上測驗與 檔案作業，不含封存課程；尚未開放與逾期項目會標示狀態。</p>
          <CaseActionItems :teaching="teaching" :term="selectedTerm" :year="selectedTerm?'':year" :semester="selectedTerm?'':semester" :locale="locale" @state="caseTasks=$event"/>
          </template>
        </PortalPanel>
        <PortalPanel v-if="teaching" id="discussion-queue" ref="discussionPanel" panel-key="discussions" :scope="panelScope" title="尚無回覆的討論" :icon="MessageCircle" :count="`${data.discussions.length} 串${data.unavailable.discussions||data.unavailable.courses?'（部分）':''}`" :items="data.discussions" description="仍開放且尚無任何回覆的討論，依最近建立排序。">
          <template #default="{ items }">
          <ul v-if="data.discussions.length" class="dashboard-list"><li v-for="item in items" :key="item.id"><RouterLink :to="item.url"><span><strong>{{ item.title }}</strong><small>{{ item.courseTitle }} · {{ item.author }}</small></span><ArrowRight :size="16" /></RouterLink></li></ul>
          <p v-else class="dashboard-empty">{{ data.unavailable.discussions || data.unavailable.courses ? '未能確認完整討論清單，請重新整理。' : '目前沒有尚無回覆的開放討論。' }}</p>
          </template>
        </PortalPanel>
        <PortalPanel v-else panel-key="grades" :scope="panelScope" title="近期已公布成績" :icon="CheckCheck" :count="data.unavailable.grades?'待確認':`${data.grades.length} 筆`" :items="data.grades" description="從最近 12 筆學習活動中彙整已公布成績。">
          <template #actions><RouterLink to="/learning-history">完整歷程 <ArrowRight :size="14" /></RouterLink></template>
          <template #default="{ items }">
          <ul v-if="data.grades.length" class="dashboard-list"><li v-for="item in items" :key="`${item.kind}:${item.id}`"><RouterLink :to="item.url"><span><strong>{{ item.title }}</strong><small>{{ progress.get(item.courseId)?.title }} · {{ formatDate(item.occurredAt) }}</small></span><span class="grade-result">{{ item.score }}<small> / {{ item.maxScore }}</small></span></RouterLink></li></ul>
          <p v-else class="dashboard-empty">{{ data.unavailable.grades ? '近期成績暫時無法載入。' : '最近活動中尚無已公布成績；可從完整歷程查看較早紀錄。' }}</p>
          </template>
        </PortalPanel>
      </div>
      <PortalPanel panel-key="courses" :scope="panelScope" :title="teaching?'我的授課':'我的修課'" :icon="BookOpen" :count="data.unavailable.courses?'待確認':`${courseRows.length} 門`" :items="courseRows" :description="teaching?'選擇課程，查看單元與教學活動。':'選擇課程，查看教材、單元與學習活動。'">
        <template #actions><RouterLink :to="teaching ? '/courses' : '/student/courses'">所有課程 <ArrowRight :size="14" /></RouterLink></template>
          <template #default="{ items }">
        <div v-if="courseRows.length" class="dashboard-course-grid"><RouterLink v-for="course in items" :key="course.id" :to="`/courses/${course.id}`" class="dashboard-course"><span class="eyebrow">{{ course.code }} · {{ course.termCode }}</span><h3>{{ course.title }}</h3><span v-if="teaching" class="muted">{{ statuses[course.status] }}{{ course.courseRole === 'ta' ? ' · 課程助教' : '' }}</span><span v-if="courseNotifications(course.id).total" class="status-badge">{{courseNotifications(course.id).total}} 則未讀課程通知</span><span class="course-enter">進入課程 <ArrowRight :size="15" /></span></RouterLink></div>
        <p v-else class="dashboard-empty">{{ data.unavailable.courses ? '課程清單暫時無法載入。' : teaching ? '目前沒有授課課程，可從所有課程建立課程或請課程負責人加入教學團隊。' : '目前沒有正式修課；加入課程且開放後即可在此查看。' }}</p>
          </template>
      </PortalPanel>
      <PortalPanel v-if="teaching" panel-key="recent" :scope="panelScope" title="最近繳交" :icon="Clock3" :count="`${data.recent.length} 份${data.unavailable.grading||data.unavailable.courses?'（部分）':''}`" :items="data.recent" description="依最近繳交排序，點選進入批改頁面。">
          <template #default="{ items }">
        <ul v-if="data.recent.length" class="dashboard-list"><li v-for="item in items" :key="item.id"><RouterLink :to="item.url"><span><strong>{{ item.studentName }} · {{ item.title }}</strong><small>{{ item.courseTitle }} · {{ formatDate(item.submittedAt) }}</small></span><ArrowRight :size="16" /></RouterLink></li></ul>
        <p v-else-if="!caseTaskCount&&!caseTasks.busy&&!caseTasks.error" class="dashboard-empty">{{ data.unavailable.grading || data.unavailable.courses ? '最近繳交資料未完整載入。' : '目前可檢視的評量沒有繳交紀錄。' }}</p>
          </template>
      </PortalPanel>
      <p v-if="experience.student" class="field-hint dashboard-scope">學生體驗只呈現本人正式修課紀錄，練習不計入；授課課程的學生預覽不會產生個人訊息。</p>
    </template>
  </div>
</template>

<style scoped>
.dashboard-summary.teaching-summary{grid-template-columns:repeat(4,minmax(0,1fr))}.case-review-summary{border-color:var(--accent)}
.dashboard-language{display:grid;gap:5px;font-size:.8rem}.dashboard-language select{min-width:130px}

.term-filters{display:flex;gap:16px;align-items:end;flex-wrap:wrap;padding:18px}.term-filters label{min-width:150px}.term-filters p{flex:1 1 250px;margin:0}
.personal-home{display:grid;gap:22px}.dashboard-heading{margin-bottom:0}.dashboard-heading .muted{margin-top:8px}.dashboard-summary{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:16px}.summary-link{display:flex;align-items:center;gap:13px;padding:20px;color:var(--text);text-decoration:none}.summary-link>svg:first-child{color:var(--accent);flex-shrink:0}.summary-link>svg:last-child{margin-left:auto;flex-shrink:0}.summary-link span{font-size:12px;color:var(--muted)}.summary-link strong{display:block;color:var(--text);font-size:20px;margin-top:7px}.dashboard-columns{align-items:start;display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:22px}.dashboard-list{list-style:none;margin:0;padding:0}.dashboard-list li+li{border-top:1px solid var(--line)}.dashboard-list a{display:flex;align-items:center;justify-content:space-between;gap:14px;padding:15px 0;color:var(--text);text-decoration:none}.dashboard-list a:hover strong{color:var(--accent)}.dashboard-list a>span:first-child{min-width:0}.dashboard-list strong{display:block;font-size:14px;font-weight:600;overflow-wrap:anywhere}.dashboard-list small{display:block;font-size:11px;line-height:1.7;color:var(--muted);margin-top:5px}.dashboard-list svg{flex-shrink:0}.queue-count{display:flex;align-items:center;gap:5px;font-size:12px;white-space:nowrap;color:var(--accent)}.grade-result{white-space:nowrap;font-size:20px;font-weight:650;color:var(--accent)}.grade-result small{display:inline;font-size:12px;font-weight:400}.overdue-label{color:var(--danger)}.dashboard-empty,.dashboard-loading{padding:24px 0;color:var(--muted);font-size:13px;line-height:1.8}.dashboard-loading{padding:26px}.dashboard-course-grid{display:grid;grid-template-columns:repeat(3,minmax(0,1fr));gap:14px}.dashboard-course{display:flex;flex-direction:column;align-items:flex-start;gap:9px;min-width:0;padding:19px;border:1px solid var(--line);border-radius:10px;color:var(--text);text-decoration:none}.dashboard-course:hover,.summary-link:hover{border-color:var(--accent)}.dashboard-course h3{font-size:16px;line-height:1.6;overflow-wrap:anywhere}.dashboard-course .muted,.dashboard-course p{font-size:12px}.dashboard-course progress{width:100%;height:7px;accent-color:var(--accent)}.course-enter{display:flex;align-items:center;gap:6px;color:var(--accent);font-size:12px;padding-top:10px;margin-top:auto}.dashboard-scope{line-height:1.7}.error-box ul{padding-left:20px;margin:10px 0 0}.error-box li{overflow-wrap:anywhere}
@media(max-width:1050px){.dashboard-summary.teaching-summary{grid-template-columns:repeat(2,minmax(0,1fr))}.dashboard-course-grid{grid-template-columns:repeat(2,minmax(0,1fr))}.dashboard-columns{grid-template-columns:1fr}}
@media(max-width:650px){.dashboard-summary,.dashboard-summary.teaching-summary{grid-template-columns:1fr;gap:10px}.summary-link{padding:16px}.summary-link strong{font-size:18px}.dashboard-course-grid{grid-template-columns:1fr}.dashboard-list a{flex-wrap:wrap}.dashboard-heading{gap:16px}.personal-home{gap:16px}.queue-count{white-space:normal}}
</style>
