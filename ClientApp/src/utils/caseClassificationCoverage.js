import {classificationCatalog,phaseForStage,validateAnnotations} from './caseAnnotations'

export function classificationCoverage(content,annotations,classifications,stage){
 const phase=phaseForStage(stage),catalog=classificationCatalog(classifications)
 const eligible=new Set([...catalog.values()].filter(rule=>{
  if(rule.phase!==phase||rule.enabled===false||rule.code==='A2c'||rule.code==='B2c')return false
  if(!/[a-z]$/.test(rule.code))return true
  const parent=catalog.get(rule.code.slice(0,-1))
  return Boolean(parent)&&parent.enabled!==false
 }).map(rule=>rule.code))
 // Validate against the full version catalog before intersecting enabled phase codes.
 // Filtering the catalog first would discard valid evidence with mixed-phase codes.
 const annotationsForVersion=validateAnnotations(content,annotations,classifications)
 const identified=new Set(annotationsForVersion.flatMap(annotation=>annotation.codes).filter(code=>eligible.has(code)))
 return {identified:identified.size,total:eligible.size}
}
