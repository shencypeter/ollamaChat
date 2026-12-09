import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,expect,it,vi} from 'vitest'
import LearningModelDetails from './LearningModelDetails.vue'

const saved={modelName:'saved-model',modelProfile:'saved-profile',promptVersion:'prompt-version',ruleVersion:0,modelChanged:true}
let wrappers=[]
function view(props={}){const v=mount(LearningModelDetails,{attachTo:document.body,props:{analysis:saved,...props}});wrappers.push(v);return v}
const tip=()=>document.querySelector('[role="tooltip"]')
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks();vi.useRealTimers();vi.unstubAllGlobals();document.querySelectorAll('[data-tooltip-outside]').forEach(el=>el.remove())})

it('keeps metadata out of the list until hovered and associates the tooltip with its trigger',async()=>{
 const v=view({label:'作答 #2 分析資訊'});expect(v.text()).not.toContain('saved-model');expect(tip()).toBeNull()
 const button=v.get('button');expect(button.attributes('aria-label')).toBe('作答 #2 分析資訊');await button.trigger('mouseenter');await flushPromises()
 expect(tip().textContent).toContain('saved-model');expect(tip().textContent).toContain('saved-profile');expect(tip().textContent).toContain('prompt-version');expect(tip().textContent).toContain('分類規則版本0');expect(tip().textContent).toContain('模型紀錄不同')
 expect(button.attributes('aria-describedby')).toBe(tip().id)
})
it('supports focus and tap, escapes without reopening, and closes when focus moves away',async()=>{
 const v=view();const button=v.get('button');button.element.focus();await flushPromises();expect(tip()).not.toBeNull()
 await button.trigger('click');await flushPromises();expect(document.activeElement).toBe(tip())
 document.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape',bubbles:true}));await flushPromises();expect(tip()).toBeNull();expect(document.activeElement).toBe(button.element)
 await button.trigger('click');await flushPromises();expect(tip()).not.toBeNull()
 const outside=document.createElement('button');outside.dataset.tooltipOutside='';document.body.appendChild(outside);outside.focus();await flushPromises();expect(tip()).toBeNull()
})
it('allows hovering the tooltip itself and dismisses on pointer exit or an outside tap',async()=>{
 vi.useFakeTimers();const v=view();await v.get('button').trigger('mouseenter');await flushPromises();await v.get('button').trigger('mouseleave')
 tip().dispatchEvent(new MouseEvent('mouseenter'));await vi.advanceTimersByTimeAsync(200);expect(tip()).not.toBeNull()
 tip().dispatchEvent(new MouseEvent('mouseleave'));await vi.advanceTimersByTimeAsync(200);expect(tip()).toBeNull()
 await v.get('button').trigger('click');await flushPromises();document.body.dispatchEvent(new Event('pointerdown',{bubbles:true}));await flushPromises();expect(tip()).toBeNull()
})
it('shows missing values without guessing and removes stale metadata after an analysis change',async()=>{
 const v=view({analysis:{modelName:null,ruleVersion:null,modelChanged:null}});await v.get('button').trigger('mouseenter');await flushPromises()
 expect(tip().textContent).toContain('未記錄');expect(tip().textContent).not.toContain('模型紀錄相同');expect(tip().textContent).not.toContain('模型紀錄不同')
 await v.setProps({analysis:{modelName:'another-model',ruleVersion:4}});expect(tip()).toBeNull();await v.get('button').trigger('mouseenter');await flushPromises();expect(tip().textContent).toContain('another-model');expect(tip().textContent).not.toContain('saved-model')
 v.unmount();wrappers=[];expect(tip()).toBeNull()
})
it('keeps long metadata in a viewport-bounded tooltip and recomputes its position on scroll',async()=>{
 vi.stubGlobal('innerWidth',390);vi.stubGlobal('innerHeight',500)
 const v=view({analysis:{modelName:'long-model-'.repeat(70),promptVersion:'long-prompt-'.repeat(60)}})
 const rect=vi.spyOn(v.get('button').element,'getBoundingClientRect').mockReturnValue({left:370,right:390,top:450,bottom:490,width:20,height:40})
 await v.get('button').trigger('mouseenter');await flushPromises();expect(parseFloat(tip().style.left)).toBeGreaterThanOrEqual(16);expect(parseFloat(tip().style.left)+parseFloat(tip().style.width)).toBeLessThanOrEqual(374);expect(tip().style.maxHeight).toBe('468px')
 rect.mockReturnValue({left:20,right:40,top:50,bottom:90,width:20,height:40});window.dispatchEvent(new Event('scroll'));await flushPromises();expect(tip().style.top).toBe('98px')
 vi.unstubAllGlobals()
})
