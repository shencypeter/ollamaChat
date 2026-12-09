import {flushPromises,mount} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import GradebookPanel from './GradebookPanel.vue'
import {api} from '../api'
import {experience} from '../composables/experience'
import {auth} from '../composables/auth'
vi.mock('../api',()=>({api:vi.fn()}))
vi.mock('vue-router',()=>({onBeforeRouteLeave:vi.fn(),onBeforeRouteUpdate:vi.fn()}))
const items=[{id:'a',title:'檔案作業',category:'assignment',sourceReportId:'r',maxScore:50,weight:1},{id:'q',title:'觀念測驗',category:'quiz',sourceAssignmentId:'q1',maxScore:100,weight:3}]
const curriculum={units:[{id:'u1',name:'基礎單元'},{id:'u2',name:'進階單元'}],activities:[{id:'r',kind:'report',unitId:'u1'},{id:'q1',kind:'quiz',unitId:'u2'}]}
function data(staff=true){return {staff,items,students:[{id:'s',displayName:'同學甲',studentNumber:'001'}],scores:[{studentId:'s',itemId:'a',score:0,publishedScore:0}],averages:[{studentId:'s',average:0}],itemAverages:[],classAverage:0,gradedStudentCount:1,finals:[],classAdjustment:0,canPublishFinal:staff}}
function render(staff=true,course={}){api.mockImplementation(async path=>path.endsWith('/curriculum')?curriculum:data(staff));return mount(GradebookPanel,{props:{course:{id:'c',status:'active',...course}},global:{stubs:{RouterLink:{props:['to'],template:'<a :href="to"><slot /></a>'}}}})}
beforeEach(()=>{api.mockReset();experience.student=false;auth.user={id:'teacher'}})
const exportViews=[]
afterEach(()=>{exportViews.splice(0).forEach(view=>view.unmount());vi.restoreAllMocks()})
it('routes paper exam publication to the whole-class workspace while preserving single-student draft saves',async()=>{
 const payload={...data(),items:[{id:'mid',title:'期中筆試',category:'midterm',maxScore:100,version:1}],scores:[]}
 api.mockImplementation(async path=>path.endsWith('/curriculum')?curriculum:payload)
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:{props:['to'],template:'<a :href="to"><slot /></a>'}}}});await flushPromises()
 expect(view.findAll('button').some(button=>button.text()==='公布得分')).toBe(false)
 expect(view.get('a[href="/courses/c?section=assessments"]').text()).toContain('全班')
 expect(view.findAll('button').some(button=>button.text()==='儲存得分草稿')).toBe(true)
 view.unmount()
})
it('preserves a paper exam schedule when its title is edited in the general gradebook',async()=>{
 const scheduledAt='2026-11-15T02:00:00Z',payload={...data(),items:[{id:'mid',title:'期中筆試',category:'midterm',maxScore:100,version:2,scheduledAt}],scores:[]}
 api.mockImplementation(async path=>path.endsWith('/curriculum')?curriculum:payload)
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:true}}});await flushPromises()
 await view.findAll('button').find(button=>button.text()==='編輯項目').trigger('click')
 await view.get('form.question-editor input').setValue('期中紙本筆試');await view.get('form.question-editor').trigger('submit');await flushPromises()
 expect(api).toHaveBeenCalledWith('/courses/c/gradebook/items/mid',{method:'PUT',body:{id:'mid',title:'期中紙本筆試',category:'midterm',maxScore:100,expectedVersion:2,scheduledAt}})
 view.unmount()
})
it('removes course weights and linked-item editors while keeping manual maximum scores editable',async()=>{
 const payload=data();payload.items=[...items,{id:'manual',title:'觀察紀錄',category:'other',maxScore:50,weight:7,version:3}]
 api.mockImplementation(async path=>path.endsWith('/curriculum')?curriculum:payload)
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:{props:['to'],template:'<a :href="to"><slot /></a>'}}}});await flushPromises()
 expect(view.text()).not.toMatch(/權重|加權/)
 expect(view.text()).toContain('等比平均')
 const editors=view.findAll('button').filter(button=>button.text()==='編輯項目')
 expect(editors).toHaveLength(1)
 expect(editors[0].element.closest('tr').textContent).toContain('觀察紀錄')
 expect(view.get('a[href="/courses/c/reports/r"]').exists()).toBe(true)
 await editors[0].trigger('click')
 const form=view.get('form.question-editor')
 expect(form.findAll('input[type="number"]')).toHaveLength(1)
 await form.get('input[type="number"]').setValue('80')
 await form.trigger('submit');await flushPromises()
 expect(api).toHaveBeenCalledWith('/courses/c/gradebook/items/manual',{method:'PUT',body:{id:'manual',title:'觀察紀錄',category:'other',maxScore:80,expectedVersion:3}})
 view.unmount()
})
it('links ordinary online assignments to an assignment route rather than the quiz-only route',async()=>{
 const book=data(false);book.items=[{id:'online',title:'一般線上作業',category:'assignment',sourceAssignmentId:'online-source',maxScore:100,weight:1}]
 api.mockImplementation(async path=>path.endsWith('/curriculum')?{units:[],activities:[{id:'online-source',kind:'assignment',unitId:null}]}:book)
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:{props:['to'],template:'<a :href="to"><slot /></a>'}}}});await flushPromises()
 expect(view.get('a[href="/courses/c/assignments/online-source"]').text()).toBe('一般線上作業');expect(view.find('a[href="/courses/c/quizzes/online-source"]').exists()).toBe(false);view.unmount()
})
it('defaults staff to assessment rows and student columns, with all original management progressively disclosed',async()=>{
 const view=render();await flushPromises()
 const table=view.get('[data-testid="grade-overview"]')
 expect(table.get('thead th').text()).toBe('評量項目／滿分')
 expect(table.findAll('thead th')).toHaveLength(2)
 expect(table.findAll('thead th')[1].text()).toContain('同學甲')
 expect(table.findAll('tbody tr').map(row=>row.get('th').text()).join(' ')).toContain('檔案作業')
 expect(view.get('[data-testid="grade-overview"]').text()).toContain('0.00')
 expect(view.find('[data-testid="grade-details"]').exists()).toBe(false)
 expect(view.find('details.grade-management').exists()).toBe(true)
 expect(view.get('details.grade-management').attributes('open')).toBeUndefined()
 await view.get('button[data-view="details"]').trigger('click')
 expect(view.find('[data-testid="grade-details"]').exists()).toBe(true)
 expect(view.get('[data-testid="grade-details"] thead').findAll('th').map(x=>x.text())).toEqual(['學號／姓名','單元','活動','類型','繳交狀態','滿分','得分','評分狀態'])
 expect(view.get('[data-testid="grade-details"]').text()).toContain('前往原評量查看')
 await view.get('select[aria-label="成績單元"]').setValue('u1')
 expect(view.get('[data-testid="grade-details"]').text()).toContain('檔案作業')
 expect(view.get('[data-testid="grade-details"]').text()).not.toContain('觀念測驗')
 view.unmount()
})
it('maps each assessment score to the correct student column with zero, missing grades and publication status',async()=>{
 const payload={...data(),students:[...data().students,{id:'s2',displayName:'同學乙',studentNumber:'002'}],scores:[...data().scores,{studentId:'s2',itemId:'a',score:25,publishedScore:20},{studentId:'s2',itemId:'q',score:80,publishedScore:null}],finals:[{studentId:'s',publishedTotal:0}]}
 api.mockImplementation(async path=>path.endsWith('/curriculum')?curriculum:payload)
 const v=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:true}}});await flushPromises()
 const table=v.get('[data-testid="grade-overview"]');expect(table.findAll('thead th')).toHaveLength(3)
 const assignment=table.get('tr[data-item-id="a"]'),quiz=table.get('tr[data-item-id="q"]')
 expect(assignment.get('th').text()).toContain('滿分 50');expect(assignment.get('td[data-student-id="s"]').text()).toContain('0.00 分')
 expect(assignment.get('td[data-student-id="s2"]').text()).toContain('25.00 分');expect(assignment.get('td[data-student-id="s2"]').text()).toContain('另有草稿')
 expect(quiz.get('td[data-student-id="s"]').text()).toContain('未登錄');expect(quiz.get('td[data-student-id="s2"]').text()).toContain('草稿（未公布）')
 expect(table.get('tfoot').text()).toContain('已公布課程總成績');expect(table.get('tr[data-summary="published"] td[data-student-id="s"]').text()).toBe('0.00 分')
 await v.get('select[aria-label="成績單元"]').setValue('u1');expect(table.findAll('tbody tr')).toHaveLength(1);expect(table.findAll('thead th')).toHaveLength(3);v.unmount()
})
it('paginates vertical detail rows and resets the page when filters change',async()=>{
 const payload={...data(),students:Array.from({length:30},(_,i)=>({id:`s${i}`,studentNumber:String(i+1),displayName:`測試同學 ${i+1}`}))}
 api.mockImplementation(async path=>path.endsWith('/curriculum')?curriculum:payload)
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:true}}});await flushPromises()
 await view.get('button[data-view="details"]').trigger('click')
 expect(view.findAll('[data-testid="grade-details"] tbody tr')).toHaveLength(25)
 await view.get('button[aria-label="下一頁成績"]').trigger('click')
 expect(view.get('[data-testid="grade-details"] tbody').text()).toContain('測試同學 13')
 await view.get('select[aria-label="每頁成績筆數"]').setValue('50')
 expect(view.findAll('[data-testid="grade-details"] tbody tr')).toHaveLength(50)
 await view.get('select[aria-label="成績單元"]').setValue('u1')
 expect(view.findAll('[data-testid="grade-details"] tbody tr')).toHaveLength(30)
 expect(view.get('button[aria-label="上一頁成績"]').attributes('disabled')).toBeDefined()
 view.unmount()
})
it('shows students one grade table with actual units, zero and unreleased status, without staff controls',async()=>{
 const view=render(false);await flushPromises()
 expect(view.findAll('table')).toHaveLength(1)
 const table=view.get('table')
 expect(table.text()).toContain('基礎單元')
 expect(table.text()).toContain('已公布')
 expect(table.text()).toContain('未公布')
 expect(table.text()).not.toContain('未繳交')
 expect(table.findAll('tbody tr')[0].text()).toContain('0')
 expect(view.find('details.grade-management').exists()).toBe(false)
 expect(view.find('[data-grade-export]').exists()).toBe(false)
 expect(view.findAll('button').some(button=>button.text()==='公布課程總成績')).toBe(false)
 await view.get('select[aria-label="成績類型"]').setValue('quiz')
 expect(view.findAll('tbody tr')).toHaveLength(1)
 expect(view.get('tbody').text()).toContain('觀念測驗')
 view.unmount()
})
it('hides writes for restricted TAs and archived courses, and avoids all grade APIs in preview',async()=>{
 for(const course of [{taRestrictions:['grading']},{status:'archived'}]){const view=render(true,course);await flushPromises();expect(view.text()).not.toContain('新增評分項目');expect(view.find('input[type="number"]').exists()).toBe(false);view.unmount()}
 api.mockClear();experience.student=true
 const view=render(false,{canPractice:true});await flushPromises()
 expect(api).not.toHaveBeenCalled();expect(view.text()).toContain('沒有個人成績');expect(view.find('[data-grade-export]').exists()).toBe(false);view.unmount()
})
it('keeps grade viewing available if curriculum fails without inventing a unit',async()=>{
 api.mockImplementation(async path=>{if(path.endsWith('/curriculum'))throw new Error('offline');return data(false)})
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:true}}});await flushPromises()
 expect(view.get('[data-testid="my-grades"]').text()).toContain('單元資料未取得')
 expect(view.text()).toContain('單元資料載入失敗')
 expect(view.get('[data-testid="my-grades"]').text()).not.toContain('未歸類')
 view.unmount()
})
it('preserves versioned zero scoring, other unsaved drafts and full-course final math while filtering',async()=>{
 const payload={...data(),items:[{id:'manual',title:'線下觀察',category:'offline_assignment',maxScore:100,weight:1}],students:[{id:'s',displayName:'同學甲',studentNumber:'001'},{id:'s2',displayName:'同學乙',studentNumber:'002'}],scores:[{itemId:'manual',studentId:'s',score:10,publishedScore:null,version:3}],averages:[{studentId:'s',average:10}],classAdjustment:5,finals:[{studentId:'s',adjustment:2,publishedTotal:0}]}
 api.mockImplementation(async path=>path.endsWith('/curriculum')?curriculum:payload)
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:true}}});await flushPromises()
 await view.get('select[aria-label="成績類型"]').setValue('quiz')
 expect(view.get('.grade-management').text()).toContain('17.00')
 await view.get('input[aria-label="同學甲 得分"]').setValue('0')
 await view.get('input[aria-label="同學乙 得分"]').setValue('50')
 await view.findAll('button').find(button=>button.text()==='儲存得分草稿').trigger('click');await flushPromises()
 expect(api).toHaveBeenCalledWith('/courses/c/gradebook/items/manual/score',{method:'PUT',body:{publish:false,studentId:'s',score:0,expectedVersion:3}})
 expect(view.get('input[aria-label="同學乙 得分"]').element.value).toBe('50')
 expect(view.get('button[data-view="overview"]').attributes('aria-pressed')).toBe('true')
 view.unmount()
})

const excelMime='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
const excelResult=()=>({blob:new Blob(['synthetic-xlsx'],{type:excelMime}),fileName:'合成課程成績.xlsx'})
function exportView(download=async()=>excelResult(),payload=data(),course={}){
 URL.createObjectURL=vi.fn(()=> 'blob:grade-export');URL.revokeObjectURL=vi.fn()
 const click=vi.spyOn(HTMLAnchorElement.prototype,'click').mockImplementation(()=>{})
 api.mockImplementation((path,options)=>path.endsWith('/export')?download(options):Promise.resolve(path.endsWith('/curriculum')?curriculum:payload))
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active',...course}},global:{stubs:{RouterLink:true}}});exportViews.push(view)
 return {view,click}
}
const exportCalls=()=>api.mock.calls.filter(([path])=>path.endsWith('/export'))
it('exports ordered filtered IDs from all detail pages without saving score drafts and uses the server filename',async()=>{
 const payload={...data(),items:[{id:'manual',title:'線下觀察',category:'offline_assignment',maxScore:100},...items],students:Array.from({length:30},(_,i)=>({id:`s${i}`,studentNumber:`00${i}`,displayName:`同學 ${i}`}))}
 let resolve;const {view,click}=exportView(()=>new Promise(done=>resolve=done),payload);await flushPromises()
 await view.get('input[aria-label="同學 0 得分"]').setValue('33')
 await view.get('button[data-view="details"]').trigger('click');await view.get('button[aria-label="下一頁成績"]').trigger('click')
 const button=view.get('[data-grade-export]');expect(button.text()).toBe('匯出篩選成績 Excel')
 await button.trigger('click');await button.trigger('click')
 expect(exportCalls()).toHaveLength(1);expect(button.element.disabled).toBe(true);expect(view.get('[data-grade-export-status]').text()).toContain('正在產生')
 expect(exportCalls()[0]).toEqual(['/courses/c/gradebook/export',{method:'POST',body:{itemIds:['manual','a','q']},download:true,downloadMetadata:true,signal:expect.any(AbortSignal)}])
 resolve(excelResult());await flushPromises();expect(click).toHaveBeenCalledTimes(1);expect(click.mock.instances[0].download).toBe('合成課程成績.xlsx');expect(button.element.disabled).toBe(false)
 expect(view.get('input[aria-label="同學 0 得分"]').element.value).toBe('33');expect(api.mock.calls.some(([,options])=>options?.method==='PUT')).toBe(false)
 await view.get('select[aria-label="成績單元"]').setValue('u1');await button.trigger('click');expect(exportCalls().at(-1)[1].body).toEqual({itemIds:['a']})
 view.unmount();exportViews.splice(exportViews.indexOf(view),1);expect(URL.revokeObjectURL).toHaveBeenCalledWith('blob:grade-export')
})
it('sends an explicit empty selection and retains read-only TA/archive export access',async()=>{
 const {view,click}=exportView(async()=>({...excelResult(),fileName:null}),data(),{status:'archived',taRestrictions:['grading']});await flushPromises()
 await view.get('select[aria-label="成績類型"]').setValue('other');await view.get('[data-grade-export]').trigger('click');await flushPromises()
 expect(exportCalls()[0][1].body).toEqual({itemIds:[]});expect(click.mock.instances[0].download).toBe('course-grades.xlsx')
 expect(view.find('input[type="number"]').exists()).toBe(false)
})
it('reports failed or non-XLSX downloads and permits a valid retry',async()=>{
 let calls=0;const {view,click}=exportView(async()=>{calls++;if(calls===1)throw new Error('超過匯出上限');return calls===2?{blob:new Blob(['{}'],{type:'application/json'}),fileName:'bad.xlsx'}:excelResult()});await flushPromises()
 const button=view.get('[data-grade-export]');await button.trigger('click');await flushPromises();expect(view.get('[data-grade-export-error]').text()).toContain('上限');expect(button.element.disabled).toBe(false)
 await button.trigger('click');await flushPromises();expect(view.get('[data-grade-export-error]').text()).toContain('有效的 Excel');expect(click).not.toHaveBeenCalled()
 await button.trigger('click');await flushPromises();expect(click).toHaveBeenCalledTimes(1);expect(view.find('[data-grade-export-error]').exists()).toBe(false)
})
it.each(['filter','course','account','practice','unmount','pagehide'])('discards a pending grade workbook after %s changes',async change=>{
 let resolve;const {view,click}=exportView(()=>new Promise(done=>resolve=done),data(),{canPractice:true});await flushPromises()
 await view.get('[data-grade-export]').trigger('click');const signal=exportCalls()[0][1].signal
 if(change==='filter')await view.get('select[aria-label="成績活動"]').setValue('q')
 if(change==='course')await view.setProps({course:{id:'other',status:'active',canPractice:true}})
 if(change==='account')auth.user={id:'another-teacher'}
 if(change==='practice')experience.student=true
 if(change==='unmount'){view.unmount();exportViews.splice(exportViews.indexOf(view),1)}
 if(change==='pagehide')window.dispatchEvent(new Event('pagehide'))
 await flushPromises();expect(signal.aborted).toBe(true);resolve(excelResult());await flushPromises();expect(click).not.toHaveBeenCalled();expect(URL.createObjectURL).not.toHaveBeenCalled()
 if(change==='course'){await view.get('[data-grade-export]').trigger('click');expect(exportCalls().at(-1)[0]).toBe('/courses/other/gradebook/export')}
})
it.each([401,403,404])('clears loaded grades when export authorization fails with %i',async status=>{
 const {view,click}=exportView(async()=>{throw Object.assign(new Error('無法讀取課程成績'),{status})});await flushPromises()
 await view.get('[data-grade-export]').trigger('click');await flushPromises();expect(view.find('[data-testid="grade-overview"]').exists()).toBe(false);expect(view.text()).not.toContain('同學甲');expect(view.text()).toContain('無法讀取課程成績');expect(click).not.toHaveBeenCalled()
})
it('ignores an old course load after changing course while the first load is pending',async()=>{
 let resolve;api.mockImplementation(path=>path==='/courses/c/gradebook'?new Promise(done=>resolve=done):Promise.resolve(path.endsWith('/curriculum')?curriculum:{...data(),students:[{id:'new',displayName:'新課程學生',studentNumber:'009'}]}))
 const view=mount(GradebookPanel,{props:{course:{id:'c',status:'active'}},global:{stubs:{RouterLink:true}}});exportViews.push(view)
 await view.setProps({course:{id:'other',status:'active'}});await flushPromises();expect(view.text()).toContain('新課程學生')
 resolve(data());await flushPromises();expect(view.text()).not.toContain('同學甲');expect(view.text()).toContain('新課程學生')
})
