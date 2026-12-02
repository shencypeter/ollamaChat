<script setup>
import {computed,onBeforeUnmount,onMounted,ref,watch} from 'vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
import CaseAnalysisChat from '../components/CaseAnalysisChat.vue'

const allowed=computed(()=>!!auth.user?.id&&auth.user.role==='Administrator'&&!experience.student)
const courses=ref([]),selectedCourse=ref(''),course=ref(null),loading=ref(false),loadingCourse=ref(false),error=ref('')
let generation=0,selectionGeneration=0,listController,courseController,destroyed=false,hidden=false
const eligible=value=>!!value?.caseAnalysisEnabled&&['teacher','ta'].includes(value.courseRole)
function clearCourse(){selectionGeneration++;courseController?.abort();courseController=null;course.value=null;loadingCourse.value=false}
function reset(){generation++;listController?.abort();listController=null;clearCourse();selectedCourse.value='';courses.value=[];loading.value=false;error.value=''}
async function loadCourses(){
 reset()
 if(!allowed.value||destroyed||hidden)return
 const current=generation,controller=new AbortController();listController=controller;loading.value=true
 try{
  const result=await api('/courses',{signal:controller.signal})
  if(current!==generation||controller.signal.aborted||!allowed.value)return
  courses.value=result.filter(eligible)
 }catch(e){if(current===generation&&!controller.signal.aborted)error.value=e.message}
 finally{if(current===generation)loading.value=false}
}
async function loadCourse(){
 clearCourse();error.value=''
 const id=selectedCourse.value
 if(!allowed.value||destroyed||hidden||!id||!courses.value.some(item=>item.id===id))return
 const current=selectionGeneration,controller=new AbortController();courseController=controller;loadingCourse.value=true
 try{
  const result=await api(`/courses/${id}`,{signal:controller.signal})
  if(current!==selectionGeneration||controller.signal.aborted||!allowed.value)return
  if(result?.id!==id||!eligible(result))throw new Error('此課程已停用個案分析，或你已不具本課教師／助教資格。請重新載入課程。')
  course.value=result
 }catch(e){if(current===selectionGeneration&&!controller.signal.aborted)error.value=e.message}
 finally{if(current===selectionGeneration)loadingCourse.value=false}
}
watch(()=>[auth.user?.id,auth.user?.role,experience.student],()=>{void loadCourses()},{immediate:true,flush:'sync'})
watch(selectedCourse,()=>{void loadCourse()},{flush:'sync'})
function pageHide(){hidden=true;reset()}
function pageShow(){hidden=false;void loadCourses()}
onMounted(()=>{window.addEventListener('pagehide',pageHide);window.addEventListener('pageshow',pageShow)})
onBeforeUnmount(()=>{destroyed=true;reset();window.removeEventListener('pagehide',pageHide);window.removeEventListener('pageshow',pageShow)})
</script>

<template>
 <section class="page-heading"><div><p class="eyebrow">平台管理</p><h1>AI 工程測試</h1><p class="muted">選擇本人任教或擔任助教的課程，進行模型對話測試與請求診斷。</p></div></section>
 <RouterLink to="/admin" class="back-link">← 返回管理後台</RouterLink>
 <p v-if="!allowed" class="error-box" role="alert">此功能僅限管理員使用。</p>
 <template v-else>
  <section class="surface form-surface engineering-course-picker" aria-label="工程測試課程">
   <div class="section-title"><h2>測試課程</h2><button type="button" class="button secondary" :disabled="loading" @click="loadCourses">重新載入課程</button></div>
   <label>課程<select v-model="selectedCourse" aria-label="工程測試課程" :disabled="loading"><option value="">請選擇課程</option><option v-for="item in courses" :key="item.id" :value="item.id">{{item.code}} · {{item.title}} · {{item.termCode}}</option></select></label>
   <p class="field-hint">僅列出已啟用個案分析的本人授課／助教課程；管理員資格不會開放其他課程。</p>
   <p v-if="loading" class="empty-inline" role="status">載入課程中…</p>
   <p v-else-if="!error&&!courses.length" class="empty-inline">目前沒有已啟用個案分析的授課或助教課程。</p>
  </section>
  <p v-if="error" class="error-box" role="alert">{{error}}</p>
  <p v-if="loadingCourse" class="empty-inline" role="status">確認課程權限中…</p>
  <CaseAnalysisChat v-if="course" :key="`${auth.user.id}:${course.id}`" :course="course" :engineering="true" @reload="loadCourse"/>
 </template>
</template>

<style scoped>
.engineering-course-picker{margin-bottom:20px}.engineering-course-picker select{max-width:100%}
</style>
