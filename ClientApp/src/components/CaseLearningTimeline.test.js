import {mount,flushPromises} from '@vue/test-utils'
import {afterEach,beforeEach,expect,it,vi} from 'vitest'
import {h} from 'vue'
import CaseLearningTimeline from './CaseLearningTimeline.vue'
const first='2026-11-25T00:00:00Z',middle='2026-11-30T00:00:00Z',last='2026-12-01T00:00:00Z'
const bucket=(stage,times)=>({stage,firstAttemptAt:times[0],lastAttemptAt:times.at(-1),count:times.length,attemptTimes:times})
const timeline=()=>({firstAttemptAt:first,lastAttemptAt:last,buckets:[bucket('premorbid',[first,middle,last]),bucket('psychosocial',[last,last])]})
const events=()=>['submitted','returned','resubmitted','returned'].map((kind,i)=>({id:`event-${i}`,kind,at:`2026-12-01T0${i}:00:00Z`,formalVersion:i<2?1:2,packageId:i<2?'one':'two',reviewerName:kind==='returned'?'合成教師':null,comment:kind==='returned'?`合成評語 ${i}`:null}))
let wrappers=[],observer,disconnect,observed
beforeEach(()=>{observed=null;disconnect=vi.fn();vi.stubGlobal('ResizeObserver',class{constructor(callback){observer=callback}observe(element){observed=element;observer([{contentRect:{width:900}}])}disconnect(){disconnect()}})})
afterEach(()=>{wrappers.forEach(v=>v.unmount());wrappers=[];vi.restoreAllMocks();vi.unstubAllGlobals()})
async function view(props={},slots={}){const v=mount(CaseLearningTimeline,{props:{timeline:timeline(),activeStage:'premorbid',...props},slots});wrappers.push(v);await flushPromises();return v}
const markers=(v,stage='premorbid')=>v.findAll(`[data-timeline-row="${stage}"] [data-timeline-marker]`)
const groups=(v,stage='premorbid')=>v.findAll(`[data-timeline-row="${stage}"] [data-timeline-day-group]`)
const attempt=(number,identified,extra={})=>({messageId:`attempt-${number}`,stage:'premorbid',number,createdAt:last,status:'completed',coverage:identified===null?null:{identified,total:14,percentage:identified/14*100},...extra})
function withAttempts(attempts){return {firstAttemptAt:last,lastAttemptAt:last,buckets:['premorbid','illnessCourse','functionalAssessment','psychosocial'].flatMap(stage=>{const rows=attempts.filter(row=>row.stage===stage);return rows.length?[bucket(stage,rows.map(row=>row.createdAt))]:[]}),attempts}}
it('shows exact-version identified counts and same-stage previous-version arrows even at identical timestamps',async()=>{
 const rows=[attempt(1,3),attempt(2,6),attempt(3,4),attempt(4,4),attempt(5,0),attempt(1,9,{stage:'illnessCourse',messageId:'b-1'})],v=await view({timeline:withAttempts([...rows].reverse())})
 expect(markers(v).map(el=>el.attributes('data-message-id'))).toEqual(rows.slice(0,5).map(row=>row.messageId))
 expect(markers(v).map(el=>el.get('[data-timeline-identified]').text())).toEqual(['3','6','4','4','0'])
 expect(markers(v).map(el=>el.find('[data-timeline-change]').exists()?el.get('[data-timeline-change]').text():'')).toEqual(['','↑','↓','→','↓'])
 expect(markers(v,'illnessCourse')[0].find('[data-timeline-change]').exists()).toBe(false)
 expect(markers(v)[1].attributes('title')).toContain('前一版 #1');expect(markers(v)[1].attributes('aria-label')).toContain('增加 3')
 await markers(v)[1].trigger('click');expect(v.get('[data-timeline-detail]').text()).toContain('作答 #2');expect(v.get('[data-timeline-detail]').text()).toContain('分類辨識數：6')
 await v.setProps({timeline:withAttempts(structuredClone(rows)),activeStage:'illnessCourse'});expect(v.get('[data-message-id="attempt-2"]').attributes('aria-pressed')).toBe('true');expect(v.text()).toContain('不代表成績')
})
it('keeps unfinished values unknown and never skips a failed, missing or pending previous version',async()=>{
 const rows=[attempt(1,0),attempt(2,null,{status:'failed'}),attempt(3,6),attempt(4,null,{status:'pending'}),attempt(5,6),attempt(7,7),attempt(8,2,{status:'failed'}),attempt(9,1)],v=await view({timeline:withAttempts(rows)})
 expect(markers(v).map(el=>el.get('[data-timeline-identified]').text())).toEqual(['0','—','6','—','6','7','—','1'])
 expect(v.findAll('[data-timeline-change]')).toHaveLength(0)
 expect(v.get('[data-message-id="attempt-2"]').attributes('title')).toContain('分析未完成');expect(v.get('[data-message-id="attempt-4"]').attributes('title')).toContain('等待分析')
 await v.get('[data-message-id="attempt-3"]').trigger('click');expect(v.get('[data-timeline-detail]').text()).toContain('前一版無可比較的分析結果')
 await v.setProps({timeline:withAttempts([attempt(1,null,{status:'pending'})])});expect(markers(v)[0].attributes('title')).toContain('等待分析');expect(markers(v)[0].find('[data-timeline-change]').exists()).toBe(false)
})
it('compares raw identified counts from each saved definition and retains deleted attempts',async()=>{
 const rows=[attempt(1,3,{coverage:{identified:3,total:4,percentage:75},trashedAt:last}),attempt(2,6,{coverage:{identified:6,total:14,percentage:42.9}})],v=await view({timeline:withAttempts(rows)})
 expect(markers(v)[1].get('[data-timeline-change]').text()).toBe('↑');expect(markers(v)[1].attributes('title')).toContain('分類設定或模型不同');expect(markers(v)[0].attributes('title')).toContain('已刪除')
})
it('does not guess coverage when exact metadata is incomplete, duplicated or invalid',async()=>{
 const original=withAttempts([attempt(1,3),attempt(2,6)]),v=await view({timeline:{...original,attempts:[attempt(1,3)]}})
 expect(markers(v)).toHaveLength(2);expect(v.find('[data-timeline-identified]').exists()).toBe(false)
 await v.setProps({timeline:{...original,attempts:[attempt(1,3),attempt(2,6,{messageId:'attempt-1'})]}});expect(v.find('[data-timeline-identified]').exists()).toBe(false)
 await v.setProps({timeline:withAttempts([attempt(1,3,{coverage:{identified:15,total:14}}),attempt(2,6)])});expect(markers(v)[0].get('[data-timeline-identified]').text()).toBe('—');expect(v.find('[data-timeline-change]').exists()).toBe(false)
})

it('renders every exact attempt in its own Bot control with its actual time',async()=>{
 const times=['2026-12-01T00:00:00Z','2026-12-01T01:00:00Z','2026-12-01T02:00:00Z'],v=await view({timeline:{firstAttemptAt:times[0],lastAttemptAt:times.at(-1),buckets:[bucket('premorbid',times)]}}),items=markers(v)
 expect(items).toHaveLength(3);expect(items.map(el=>el.attributes('data-count'))).toEqual(['1','1','1']);expect(items.map(el=>el.attributes('data-at'))).toEqual(times)
 for(const item of items){expect(item.findAll('[data-timeline-tutor-icon]')).toHaveLength(1);expect(item.get('[data-timeline-tutor-icon]').classes()).toContain('lucide-bot');expect(item.attributes('aria-label')).toContain('1 次作答')}
 expect(v.find('[data-timeline-tutor-count]').exists()).toBe(false);expect(groups(v)).toHaveLength(1);expect(groups(v)[0].get('[data-timeline-marker-date]').text()).toBe('12/01');await items[1].trigger('click');expect(v.get('[data-timeline-detail]').attributes('data-first-at')).toBe(times[1])
})
it('preserves repeated timestamps and selected identity across rebucketing and resize',async()=>{
 const make=buckets=>({firstAttemptAt:first,lastAttemptAt:last,buckets}),v=await view({timeline:make([bucket('premorbid',[first,first]),bucket('premorbid',[first,last])])})
 expect(markers(v)).toHaveLength(4);await markers(v)[2].trigger('click');await v.setProps({timeline:make([bucket('premorbid',[first,first,first,last])]),activeStage:'illnessCourse'});expect(markers(v).map(el=>el.attributes('aria-pressed'))).toEqual(['false','false','true','false'])
 observer([{contentRect:{width:250}}]);await flushPromises();expect(markers(v)[2].attributes('aria-pressed')).toBe('true')
})
it('shares date columns and moves the previous date left to reserve room for a busy day',async()=>{
 const v=await view({events:[events()[0]]}),before=Number(groups(v)[1].attributes('data-day-center'));await v.setProps({events:events()});const columns=groups(v),centers=columns.map(el=>Number(el.attributes('data-day-center')))
 expect(centers[0]).toBeGreaterThan(0);expect(centers[1]).toBeLessThan(before);expect(centers[0]).toBeLessThan(centers[1]);expect(centers[1]).toBeLessThan(centers[2]);expect(centers[1]-centers[0]).toBeGreaterThan(centers[2]-centers[1]);expect(columns[2].attributes('data-day-width')).toBe('200')
 expect(groups(v,'psychosocial')[0].attributes('data-day-center')).toBe(columns[2].attributes('data-day-center'));expect(v.get('[data-timeline-formal-row] [data-timeline-day-group]').attributes('data-day-center')).toBe(columns[2].attributes('data-day-center'));expect(v.text()).toContain('日期順序');expect(v.text()).toContain('間距依筆數調整');expect(v.text()).not.toContain('位置依實際時間比例')
})
it('uses one measured scroll viewport for all rows and never merges 60 exact attempts',async()=>{
 const times=Array.from({length:60},(_,i)=>new Date(Date.parse(last)+i*60000).toISOString()),v=await view({timeline:{firstAttemptAt:times[0],lastAttemptAt:times.at(-1),buckets:[bucket('premorbid',times)]},events:events()})
 expect(observed.hasAttribute('data-timeline-scroll')).toBe(true);observer([{contentRect:{width:250}}]);await flushPromises();expect(v.findAll('[data-timeline-scroll]')).toHaveLength(1);expect(markers(v)).toHaveLength(60);expect(groups(v)[0].attributes('data-day-width')).toBe('3112');expect(Number(v.get('[data-timeline-scroll]').attributes('data-content-width'))).toBeGreaterThan(250);expect(v.get('[data-timeline-scroll]').findAll('[data-timeline-row]')).toHaveLength(4);expect(v.get('[data-timeline-scroll]').findAll('[data-timeline-formal-row]')).toHaveLength(1);expect(v.get('[data-timeline-stage-total="premorbid"]').attributes('data-count')).toBe('60')
})
it('keeps same-day formal blocks in one row with independent detail links and renames the row',async()=>{
 const list=events(),v=await view({events:[...list].reverse()},{'event-link':({event})=>h('a',{href:`/packages/${event.packageId}`},'檢視版本')}),items=v.findAll('[data-timeline-event-marker]')
 expect(items.map(el=>el.attributes('data-event-id'))).toEqual(list.map(event=>event.id));expect(items.every(el=>el.attributes('data-event-row')==='0')).toBe(true);expect(v.get('[data-timeline-formal-row] .timeline-formal-label').text()).toBe('繳交次數');expect(v.findAll('[data-timeline-formal-row] [data-timeline-marker-date]')).toHaveLength(1)
 for(const [index,event] of list.entries()){await items[index].trigger('click');expect(v.findAll('[data-learning-event]')).toHaveLength(1);expect(v.get('[data-learning-event] time').attributes('datetime')).toBe(event.at);expect(v.get('[data-learning-event] a').attributes('href')).toBe(`/packages/${event.packageId}`)}
 expect(v.get('[data-learning-event]').text()).toContain('合成教師');expect(v.get('[data-learning-event]').text()).toContain('合成評語 3');expect(v.get('[data-timeline-submission-total]').attributes('data-count')).toBe('2')
})
it('retains API order for 60 simultaneous formal events without stacking or merging',async()=>{
 const list=Array.from({length:60},(_,i)=>({...events()[i%4],id:`dense-${i}`,at:last})),v=await view({events:list});observer([{contentRect:{width:250}}]);await flushPromises();const items=v.findAll('[data-timeline-event-marker]')
 expect(items.map(el=>el.attributes('data-event-id'))).toEqual(list.map(event=>event.id));expect(items.every(el=>el.attributes('data-event-row')==='0'&&el.attributes('data-count')==='1')).toBe(true);await items.at(-1).trigger('click');expect(v.findAll('[data-learning-event]')).toHaveLength(1)
})
it('groups by the local calendar date including year and zero-pads MM/DD',async()=>{
 const times=[new Date(2026,0,2,0,15).toISOString(),new Date(2026,0,2,23,45).toISOString(),new Date(2027,0,2,0,15).toISOString()],v=await view({timeline:{firstAttemptAt:times[0],lastAttemptAt:times.at(-1),buckets:[bucket('premorbid',times)]}})
 expect(groups(v).map(el=>el.attributes('data-day'))).toEqual(['2026-01-02','2027-01-02']);expect(groups(v).map(el=>el.get('[data-timeline-marker-date]').text())).toEqual(['01/02','01/02']);expect(groups(v)[0].findAll('[data-timeline-marker]')).toHaveLength(2)
})
it.each([undefined,[first,last],[first,last,'2099-01-01T00:00:00Z']])('keeps incomplete aggregate timestamps as an honest range instead of inventing attempts',async attemptTimes=>{
 const v=await view({timeline:{firstAttemptAt:first,lastAttemptAt:last,buckets:[{stage:'premorbid',firstAttemptAt:first,lastAttemptAt:last,count:3,attemptTimes}]}}),items=markers(v)
 expect(items).toHaveLength(1);expect(items[0].attributes('data-at')).toBeUndefined();expect(items[0].attributes('data-count')).toBe('3');expect(items[0].attributes('aria-label')).toContain('個別時間未記錄');expect(groups(v)[0].findAll('[data-timeline-marker-date] time').map(el=>el.attributes('datetime'))).toEqual([first,last]);expect(groups(v)[0].text()).toContain('範圍')
 await items[0].trigger('click');expect(v.get('[data-timeline-detail]').text()).toContain('個別時間未記錄');expect(v.get('[data-timeline-detail]').attributes('data-first-at')).toBe(first);expect(v.get('[data-timeline-detail]').attributes('data-last-at')).toBe(last)
})
it('uses known singleton and two-attempt endpoints when exact arrays are unavailable',async()=>{
 const v=await view({timeline:{firstAttemptAt:first,lastAttemptAt:last,buckets:[{stage:'premorbid',firstAttemptAt:first,lastAttemptAt:first,count:1},{stage:'premorbid',firstAttemptAt:middle,lastAttemptAt:last,count:2}]}});expect(markers(v).map(el=>el.attributes('data-at'))).toEqual([first,middle,last]);expect(v.text()).not.toContain('個別時間未記錄')
})
it('keeps zero stage totals and excludes returns from the formal submission total',async()=>{
 const v=await view({events:events()});expect(['premorbid','illnessCourse','functionalAssessment','psychosocial'].map(stage=>v.get(`[data-timeline-stage-total="${stage}"]`).attributes('data-count'))).toEqual(['3','0','0','2']);expect(v.text()).toContain('共 5 次作答');expect(v.get('[data-timeline-submission-total]').attributes('data-count')).toBe('2');await v.setProps({events:events().filter(event=>event.kind==='returned')});expect(v.get('[data-timeline-submission-total]').attributes('data-count')).toBe('0')
})
it('preserves selected formal details and date columns across cloned stage responses',async()=>{
 const list=events(),v=await view({events:list});await v.get('[data-event-id="event-1"]').trigger('click');const before=groups(v).map(el=>el.attributes('data-day-center'));await v.setProps({timeline:structuredClone(timeline()),events:structuredClone(list),activeStage:'psychosocial'});expect(groups(v).map(el=>el.attributes('data-day-center'))).toEqual(before);expect(v.get('[data-event-id="event-1"]').attributes('aria-pressed')).toBe('true');observer([{contentRect:{width:250}}]);await flushPromises();expect(v.get('[data-event-id="event-1"]').attributes('aria-pressed')).toBe('true')
})
it('supports formal-only data, rejects invalid events and measures the shared viewport',async()=>{
 const event=events()[0],v=await view({timeline:null,events:[event,{...event,id:'bad-kind',kind:'draft'},{...event,id:'bad-date',at:'invalid'}]});expect(observed.hasAttribute('data-timeline-scroll')).toBe(true);expect(markers(v)).toHaveLength(0);expect(v.findAll('[data-timeline-event-marker]')).toHaveLength(1);expect(v.text()).toContain('僅一筆正式事件');expect(v.get('[data-timeline-start]').attributes('datetime')).toBe(event.at)
})
it.each([null,{firstAttemptAt:null,lastAttemptAt:null,buckets:[]}])('shows empty data without invented date groups',async timeline=>{const v=await view({timeline});expect(v.text()).toContain('尚無作答時間紀錄');expect(v.find('[data-timeline-day-group]').exists()).toBe(false);expect(v.find('[data-timeline-start]').exists()).toBe(false)})
it('includes formal dates outside the attempt range in the overall bounds',async()=>{const early={...events()[0],at:'2026-11-24T00:00:00Z'},late={...events()[1],at:'2026-12-02T00:00:00Z'},v=await view({events:[late,early]});expect(v.get('[data-timeline-start]').attributes('datetime')).toBe(early.at);expect(v.get('[data-timeline-end]').attributes('datetime')).toBe(late.at);expect(v.get('[data-timeline-attempt-range]').text()).toContain('首次作答');expect(v.text()).toContain('不代表成績或學習成效')})
it('retains actual send-icon version subscripts and escapes comments',async()=>{
 const list=[2,3,5,null].map((formalVersion,i)=>({...events()[2],id:`version-${i}`,formalVersion,comment:'<img src=x onerror=alert(1)>合成評語'})),v=await view({events:list}),items=v.findAll('[data-timeline-event-marker]');expect(items.slice(0,3).map(el=>el.get('[data-timeline-formal-version]').text())).toEqual(['2','3','5']);expect(items[3].find('[data-timeline-formal-version]').exists()).toBe(false);expect(items.every(el=>el.find('svg.lucide-send').exists())).toBe(true);await items[0].trigger('click');expect(v.get('[data-learning-event]').text()).toContain(list[0].comment);expect(v.find('[data-timeline-detail] img').exists()).toBe(false);await v.setProps({events:[]});expect(v.find('[data-learning-event]').exists()).toBe(false)
})
it('clears removed selection and disconnects the observer',async()=>{const v=await view();await markers(v)[0].trigger('click');await v.setProps({timeline:null});expect(v.find('[data-timeline-detail]').exists()).toBe(false);v.unmount();wrappers=[];expect(disconnect).toHaveBeenCalled()})
