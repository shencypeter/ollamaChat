import {expect,it} from 'vitest'
import {assignmentScope,withAssignment} from './caseAssignmentScope'
import {caseDashboardTarget} from './caseDashboardTarget'
const id='11111111-1111-1111-1111-111111111111',message='22222222-2222-2222-2222-222222222222'
it('keeps legacy scope separate and rejects invalid assignment context',()=>{
 expect(assignmentScope({})).toEqual({id:null,invalid:false})
 for(const assignment of ['',[],['a','b'],'../other'])expect(assignmentScope({assignment}).invalid).toBe(true)
 expect(withAssignment('/history?paged=true',id)).toBe(`/history?paged=true&assignmentId=${id}`)
 expect(withAssignment('/history',null)).toBe('/history')
 expect(caseDashboardTarget({assignment:'invalid'})).toEqual({invalid:true})
})
it('preserves exact scoped statistics, history and deleted-version targets',()=>{
 expect(caseDashboardTarget({caseView:'statistics',assignment:id})).toMatchObject({mode:'statistics',assignmentId:id})
 expect(caseDashboardTarget({caseView:'history',assignment:id,student:id,message,trashed:'true'})).toMatchObject({mode:'history',assignmentId:id,studentId:id,stage:'premorbid',messageId:message,trashed:true})
 for(const change of [{student:undefined},{stage:'wrong'},{message:'latest'},{trashed:'false'},{package:message}])expect(caseDashboardTarget({caseView:'history',student:id,...change})).toEqual({invalid:true})
})
