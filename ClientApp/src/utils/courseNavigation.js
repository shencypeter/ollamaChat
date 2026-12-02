import {Home,Bell,ClipboardList,MessagesSquare,BrainCircuit,Users,ChartColumn,GraduationCap,Settings} from '@lucide/vue'
export function courseSections(course) {
  const staff=['teacher','ta'].includes(course.courseRole)
  return [
    ...(course.caseAnalysisEnabled?[{key:'case-analysis',label:'個案分析 AI 助教',icon:BrainCircuit,primary:true}]:[]),
    {key:'home',label:'課程內容',icon:Home,badge:'materials'},
    {key:'announcements',label:'課程公告',icon:Bell},
    {key:'assessments',label:'課程考試',icon:ClipboardList,badge:'assignments'},
    ...(staff?[{key:'students',label:'課程成員',icon:Users}]:[]),
    {key:'groups',label:staff?'課程分組':'我的小組',icon:Users},
    {key:'questions',label:'課程討論',icon:MessagesSquare,badge:'questions'},
    {key:'grades',label:staff?'課程成績':'我的成績',icon:ChartColumn},
    ...(!staff||!course.taRestrictions?.includes('statistics')?[{key:'history',label:staff?'學習統計':'本課學習歷程',icon:GraduationCap}]:[]),
    ...(staff?[{key:'settings',label:'課程設定',icon:Settings}]:[])
  ]
}

// Only an unspecified course entry uses its enabled teaching focus. Explicit
// content/deep links retain their destination, including the legacy units alias.
export function resolveCourseSection(course,requested){
 if(requested==='units')return 'home'
 if(course&&courseSections(course).some(section=>section.key===requested))return requested
 if(requested==null&&course?.caseAnalysisEnabled)return 'case-analysis'
 return 'home'
}
