export const caseUuid=/^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i
export function assignmentScope(query={}){
 if(query.assignment===undefined)return {id:null,invalid:false}
 return typeof query.assignment==='string'&&caseUuid.test(query.assignment)?{id:query.assignment.toLowerCase(),invalid:false}:{id:null,invalid:true}
}
export function withAssignment(path,assignmentId){
 if(!assignmentId)return path
 return `${path}${path.includes('?')?'&':'?'}assignmentId=${encodeURIComponent(assignmentId)}`
}
export function caseLearningQuery(assignmentId,extra={}){
 return {section:'case-analysis',...extra,...(assignmentId?{assignment:assignmentId}:{})}
}
