import {mount} from '@vue/test-utils'
import {it,expect,afterEach} from 'vitest'
import CaseClassificationCoverageBadge from './CaseClassificationCoverageBadge.vue'

const classifications=[{code:'A1',label:'人口資料',phase:'A'},{code:'A1a',label:'年齡',phase:'A'},{code:'C5',label:'日常活動',phase:'C'}]
const annotations=[{annotationId:'synthetic',start:0,end:2,text:'合成',codes:['A1a','C5']}]
let wrapper
const view=(props={})=>wrapper=mount(CaseClassificationCoverageBadge,{props:{stage:'premorbid',...props}})
afterEach(()=>wrapper?.unmount())

it('distinguishes no feedback from analyzed zero even when legacy annotations are present',async()=>{
 const v=view({content:'合成',annotations,classifications})
 expect(v.element.tagName).toBe('SPAN');expect(v.attributes('data-classification-coverage')).toBe('A')
 expect(v.text()).toBe('尚未分析');expect(v.attributes('data-analysis-state')).toBe('unanalyzed')
 expect(v.attributes('aria-label')).toContain('A 病前功能');expect(v.attributes('aria-label')).toContain('尚未分析')
 expect(v.attributes('title')).not.toContain('%')
 await v.setProps({hasFeedback:true,annotations:[]})
 expect(v.text()).toBe('0/2');expect(v.attributes('data-analysis-state')).toBe('analyzed')
 expect(v.attributes('aria-label')).toContain('0/2');expect(v.attributes('aria-label')).toContain('分類辨識涵蓋率')
 expect(v.attributes('title')).toContain('0%')
 expect(v.attributes('aria-label')).toContain('不代表正確率或作業成績');expect(v.attributes('title')).toBe(v.attributes('aria-label'))
})

it('renders analyzed zero over zero for the default empty catalog',async()=>{
 const v=view()
 expect(v.text()).toBe('尚未分析')
 await v.setProps({hasFeedback:true})
 expect(v.text()).toBe('0/0');expect(v.attributes('aria-label')).toContain('0/0')
 expect(v.attributes('title')).toContain('百分比不適用');expect(v.attributes('title')).not.toMatch(/NaN|Infinity|0%/)
})

it('reacts to selected stage, answer version and supplied classification snapshot',async()=>{
 const v=view({content:'合成',annotations,classifications,hasFeedback:true})
 expect(v.text()).toBe('1/2')
 expect(v.attributes('title')).toContain('50%')
 await v.setProps({classifications:[...classifications,{code:'A2',label:'合成分類',phase:'A'}]})
 expect(v.text()).toBe('1/3');expect(v.attributes('title')).toContain('33.3%')
 await v.setProps({stage:'functionalAssessment'})
 expect(v.text()).toBe('1/1');expect(v.attributes('data-classification-coverage')).toBe('C');expect(v.attributes('aria-label')).toContain('C 功能評估結果')
 expect(v.attributes('title')).toContain('100%')
 await v.setProps({content:'新版'})
 expect(v.text()).toBe('0/1')
 await v.setProps({content:'合成',classifications:classifications.map(rule=>rule.code==='C5'?{...rule,enabled:false}:rule)})
 expect(v.text()).toBe('0/0')
 await v.setProps({classifications:[]})
 expect(v.text()).toBe('0/0')
 await v.setProps({hasFeedback:false})
 expect(v.text()).toBe('尚未分析');expect(v.attributes('data-analysis-state')).toBe('unanalyzed')
})
