import {assignmentScope,caseUuid as uuid} from './caseAssignmentScope'
const stages=new Set(['premorbid','illnessCourse','functionalAssessment','psychosocial'])
export function caseDashboardTarget(query={}){
 const scope=assignmentScope(query)
 if(scope.invalid)return {invalid:true}
 const scoped=scope.id?{assignmentId:scope.id}:{}
 if(query.caseView===undefined)return null
 if(query.caseView==='statistics'){
  if(['student','stage','message','trashed','package','submission'].some(key=>query[key]!==undefined))return {invalid:true}
  return {mode:'statistics',...scoped}
 }
 if(query.caseView==='history'){
  if(typeof query.student!=='string'||!uuid.test(query.student)||query.stage!==undefined&&!stages.has(query.stage)||query.message!==undefined&&(typeof query.message!=='string'||!uuid.test(query.message))||query.trashed!==undefined&&(query.trashed!=='true'||!query.message)||query.package!==undefined||query.submission!==undefined)return {invalid:true}
  return {mode:'history',studentId:query.student.toLowerCase(),stage:query.stage||'premorbid',messageId:query.message?.toLowerCase()||'',trashed:query.trashed==='true',...scoped}
 }
 if(query.caseView==='package'){
  if(typeof query.package!=='string'||!uuid.test(query.package)||typeof query.student!=='string'||!uuid.test(query.student)||query.stage!==undefined||query.submission!==undefined||query.message!==undefined||query.trashed!==undefined)return {invalid:true}
  return {mode:'package',packageId:query.package.toLowerCase(),studentId:query.student.toLowerCase(),...scoped}
 }
 if(!['review','formal','write'].includes(query.caseView)||!stages.has(query.stage)||typeof query.submission!=='string'||!uuid.test(query.submission)||typeof query.student!=='string'||!uuid.test(query.student))return {invalid:true}
 return {mode:query.caseView,stage:query.stage,submissionId:query.submission.toLowerCase(),studentId:query.student.toLowerCase(),readOnly:true,...scoped}
}
