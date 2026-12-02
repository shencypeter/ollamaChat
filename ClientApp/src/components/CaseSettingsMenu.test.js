import {afterEach,describe,expect,it} from 'vitest'
import {flushPromises,mount} from '@vue/test-utils'
import Menu from './CaseSettingsMenu.vue'
const wrappers=[]
afterEach(()=>{wrappers.splice(0).forEach(v=>v.unmount());document.body.innerHTML=''})
function view(props={}){const v=mount(Menu,{attachTo:document.body,props:{label:'階段設定',items:[{key:'prompt',label:'模型提示詞',disabled:true},{key:'rules',label:'教學規則'},{key:'other',label:'另一設定'}],...props}});wrappers.push(v);return v}
describe('case settings menu',()=>{
 it('navigates enabled menu items and returns focus on Escape',async()=>{
  const v=view(),trigger=v.get('button');trigger.element.focus();await trigger.trigger('keydown',{key:'ArrowDown'});await flushPromises()
  expect(document.activeElement.textContent).toBe('教學規則');window.dispatchEvent(new Event('scroll'));await flushPromises();expect(document.querySelector('[role="menu"]')).not.toBeNull();document.activeElement.dispatchEvent(new KeyboardEvent('keydown',{key:'ArrowDown',bubbles:true}));expect(document.activeElement.textContent).toBe('另一設定')
  document.activeElement.dispatchEvent(new KeyboardEvent('keydown',{key:'Home',bubbles:true}));expect(document.activeElement.textContent).toBe('教學規則')
  document.activeElement.dispatchEvent(new KeyboardEvent('keydown',{key:'Escape',bubbles:true}));await flushPromises();expect(document.querySelector('[role="menu"]')).toBeNull();expect(document.activeElement).toBe(trigger.element)
 })
 it('closes outside and on hidden or disabled state, emitting only explicit enabled selections',async()=>{
  const v=view(),trigger=v.get('button');await trigger.trigger('click');await flushPromises();document.body.dispatchEvent(new Event('pointerdown',{bubbles:true}));await flushPromises();expect(document.querySelector('[role="menu"]')).toBeNull()
  await trigger.trigger('click');await flushPromises();await v.setProps({visible:false});expect(document.querySelector('[role="menu"]')).toBeNull();await v.setProps({visible:true});await trigger.trigger('click');await flushPromises();await v.setProps({disabled:true});expect(document.querySelector('[role="menu"]')).toBeNull()
  await trigger.trigger('click');expect(v.emitted('select')).toBeUndefined();await v.setProps({disabled:false});await trigger.trigger('click');await flushPromises();document.querySelectorAll('[role="menuitem"]')[1].click();await flushPromises();expect(v.emitted('select')).toEqual([[{key:'rules',trigger:trigger.element}]]);expect(document.querySelector('[role="menu"]')).toBeNull()
 })
 it('renders labels as text and keeps popup within the viewport',async()=>{
  const v=view({items:[{key:'x',label:'<img src=x onerror=alert(1)>'}]});await v.get('button').trigger('click');await flushPromises();const menu=document.querySelector('[role="menu"]');expect(menu.querySelector('img')).toBeNull();expect(menu.textContent).toContain('<img');expect(parseFloat(menu.style.left)).toBeGreaterThanOrEqual(0);expect(parseFloat(menu.style.top)).toBeGreaterThanOrEqual(0)
 })
})
