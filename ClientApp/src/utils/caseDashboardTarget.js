const stages=new Set(['premorbid','illnessCourse','functionalAssessment','psychosocial'])
const uuid=/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i
export function caseDashboardTarget(query={}){
 if(query.caseView===undefined)return null
 if(query.caseView==='package'){
  if(typeof query.package!=='string'||!uuid.test(query.package)||typeof query.student!=='string'||!uuid.test(query.student)||query.stage!==undefined||query.submission!==undefined)return {invalid:true}
  return {mode:'package',packageId:query.package.toLowerCase(),studentId:query.student.toLowerCase()}
 }
 if(!['review','formal','write'].includes(query.caseView)||!stages.has(query.stage)||typeof query.submission!=='string'||!uuid.test(query.submission)||typeof query.student!=='string'||!uuid.test(query.student))return {invalid:true}
 return {mode:query.caseView,stage:query.stage,submissionId:query.submission.toLowerCase(),studentId:query.student.toLowerCase(),readOnly:true}
}
