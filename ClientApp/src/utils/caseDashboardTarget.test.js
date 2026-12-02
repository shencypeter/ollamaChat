import {expect,it} from 'vitest'
import {caseDashboardTarget} from './caseDashboardTarget'
import {caseText,caseStageText} from './caseDashboardLocale'
const query={caseView:'formal',stage:'premorbid',student:'11111111-1111-1111-1111-111111111111',submission:'22222222-2222-2222-2222-222222222222'}
it('accepts only bounded known targets and never treats missing or malformed context as a valid deep link',()=>{expect(caseDashboardTarget({})).toBeNull();expect(caseDashboardTarget(query)).toMatchObject({mode:'formal',stage:'premorbid'});for(const extra of [{stage:'other'},{student:'../peer'},{submission:['one','two']},{caseView:'admin'}])expect(caseDashboardTarget({...query,...extra})).toEqual({invalid:true})})
it('provides bilingual stage, event, status, version and navigation vocabulary',()=>{for(const locale of ['zh-TW','en'])for(const key of ['submitted','resubmitted','accepted','returned','revise','review','edit','history','all','close','emptyTasks','emptyHistory','loadError','statusSubmitted','statusAccepted','statusReturned'])expect(caseText(locale,key)).not.toBe(key);expect(caseText('en','version',{n:2})).toBe('Version 2');expect(caseStageText('en','illnessCourse')).toBe('B Course of illness');expect(caseStageText('zh-TW','psychosocial')).toBe('D 心理社會條件')})
it('preserves an exact whole-package target and rejects incomplete or ambiguous package context',()=>{
 const target={caseView:'package',student:query.student,package:query.submission.toUpperCase()}
 expect(caseDashboardTarget(target)).toEqual({mode:'package',studentId:query.student,packageId:query.submission})
 for(const invalid of [{package:undefined},{student:undefined},{package:['one','two']},{package:'latest'},{stage:'premorbid'},{submission:query.submission}])expect(caseDashboardTarget({...target,...invalid})).toEqual({invalid:true})
 expect(caseDashboardTarget(query)).toMatchObject({readOnly:true,submissionId:query.submission})
})
it('labels a whole ABCD response without changing historical phase names',()=>{
 expect(caseStageText('zh-TW','all')).toBe('ABCD 完整作答');expect(caseStageText('en','all')).toBe('Complete ABCD response')
 expect(caseText('zh-TW','legacyHistory')).toContain('唯讀');expect(caseText('en','legacyHistory')).toContain('read-only')
})
