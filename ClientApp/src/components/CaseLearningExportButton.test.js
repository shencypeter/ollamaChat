import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import CaseLearningExportButton from './CaseLearningExportButton.vue'
import {api} from '../api'
import {auth} from '../composables/auth'
import {experience} from '../composables/experience'
vi.mock('../api',()=>({api:vi.fn()}))
const mime='application/vnd.openxmlformats-officedocument.spreadsheetml.sheet'
const result=()=>({blob:new Blob(['synthetic-workbook'],{type:mime}),fileName:'個案分析_學習歷程_001.xlsx'})
let wrapper,click
beforeEach(()=>{auth.user={id:'teacher'};experience.student=false;api.mockReset();URL.createObjectURL=vi.fn(()=> 'blob:export');URL.revokeObjectURL=vi.fn();click=vi.spyOn(HTMLAnchorElement.prototype,'click').mockImplementation(()=>{})})
afterEach(()=>{wrapper?.unmount();wrapper=null;vi.restoreAllMocks()})
function view(props={}){wrapper=mount(CaseLearningExportButton,{props:{endpoint:'/courses/c/case-analysis/learning-export?status=missing',description:'全部分頁',...props}});return wrapper}
it('downloads once with the server filename and revokes the URL on disposal',async()=>{
 let resolve;api.mockImplementation(()=>new Promise(r=>resolve=r));const v=view(),button=v.get('button')
 await button.trigger('click');await button.trigger('click');expect(api).toHaveBeenCalledTimes(1);expect(button.element.disabled).toBe(true);expect(v.get('[role=status]').text()).toContain('正在產生')
 resolve(result());await flushPromises();expect(api.mock.calls[0][1]).toMatchObject({download:true,downloadMetadata:true});expect(click).toHaveBeenCalledTimes(1);expect(click.mock.instances[0].download).toBe('個案分析_學習歷程_001.xlsx');expect(button.element.disabled).toBe(false)
 v.unmount();wrapper=null;expect(URL.revokeObjectURL).toHaveBeenCalledWith('blob:export')
})
it('shows a server error and allows retry',async()=>{
 api.mockRejectedValueOnce(new Error('報表超出上限，請縮小範圍。')).mockResolvedValue(result());const v=view();await v.get('button').trigger('click');await flushPromises();expect(v.get('[role=alert]').text()).toContain('請縮小範圍');expect(click).not.toHaveBeenCalled()
 await v.get('button').trigger('click');await flushPromises();expect(v.find('[role=alert]').exists()).toBe(false);expect(click).toHaveBeenCalledTimes(1)
})
it.each(['scope','disabled','account','practice','pagehide'])('discards a late workbook after %s changes',async change=>{
 let resolve;api.mockImplementation(()=>new Promise(r=>resolve=r));const v=view();await v.get('button').trigger('click');const signal=api.mock.calls[0][1].signal
 if(change==='scope')await v.setProps({endpoint:'/courses/other/case-analysis/learning-export'})
 if(change==='disabled')await v.setProps({disabled:true})
 if(change==='account')auth.user={id:'different-teacher'}
 if(change==='practice')experience.student=true
 if(change==='pagehide')window.dispatchEvent(new Event('pagehide'))
 await flushPromises();expect(signal.aborted).toBe(true);resolve(result());await flushPromises();expect(click).not.toHaveBeenCalled();expect(URL.createObjectURL).not.toHaveBeenCalled()
})
it('rejects an invalid successful response without downloading it',async()=>{
 api.mockResolvedValue({blob:new Blob(['{}'],{type:'application/json'}),fileName:'fake.xlsx'});const v=view();await v.get('button').trigger('click');await flushPromises();expect(v.get('[role=alert]').text()).toContain('未取得有效');expect(click).not.toHaveBeenCalled()
})
