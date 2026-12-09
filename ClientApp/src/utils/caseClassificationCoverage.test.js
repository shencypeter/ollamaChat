import {describe,it,expect} from 'vitest'
import {classificationCoverage} from './caseClassificationCoverage'

const rule=(code,enabled)=>({code,label:`分類 ${code}`,phase:code[0],...(enabled===undefined?{}:{enabled})})
const annotation=(codes,extra={})=>({annotationId:'evidence',start:0,end:2,text:'合成',codes,...extra})
const content='合成😀，合成'

describe('classification coverage of the exact answer version',()=>{
 it('counts distinct actual codes across repeated evidence without inferring parent codes or changing input',()=>{
  const classifications=Object.freeze([rule('A1'),rule('A1a'),rule('A1b')].map(Object.freeze))
  const annotations=Object.freeze([annotation(Object.freeze(['A1a','A1a'])),annotation(Object.freeze(['A1a']),{annotationId:'repeat',start:5,end:7})].map(Object.freeze))
  expect(classificationCoverage(content,annotations,classifications,'premorbid')).toEqual({identified:1,total:3})
  expect(annotations[0].codes).toEqual(['A1a','A1a']);expect(annotations[1].start).toBe(5)
 })

 it.each([
  ['premorbid',1,3],['illnessCourse',0,1],['functionalAssessment',1,1],['psychosocial',0,1]
 ])('counts only %s while validating mixed-phase annotations against the complete catalog', (stage,identified,total)=>{
  const classifications=['A1','A1a','A1b','B1','C5','D3'].map(code=>rule(code))
  expect(classificationCoverage(content,[annotation(['A1a','C5'])],classifications,stage)).toEqual({identified,total})
 })

 it.each([
  ['enabled parent and child',[rule('A1',true),rule('A1a',true)],1,2],
  ['legacy enabled flags',[rule('A1'),rule('A1a')],1,2],
  ['disabled parent',[rule('A1',false),rule('A1a',true)],0,0],
  ['disabled child',[rule('A1',true),rule('A1a',false)],0,1],
  ['both disabled',[rule('A1',false),rule('A1a',false)],0,0],
  ['missing parent',[rule('A1a',true)],0,0]
 ])('respects %s in both the numerator and denominator',(_label,classifications,identified,total)=>{
  expect(classificationCoverage(content,[annotation(['A1a'])],classifications,'premorbid')).toEqual({identified,total})
 })

 it('excludes reserved codes without discarding other known codes in the same annotation',()=>{
  const classifications=['A2','A2a','A2c','B2','B2a','B2c'].map(code=>rule(code,true))
  const annotations=[annotation(['A2a','A2c','B2a','B2c'])]
  expect(classificationCoverage(content,annotations,classifications,'premorbid')).toEqual({identified:1,total:2})
  expect(classificationCoverage(content,annotations,classifications,'illnessCourse')).toEqual({identified:1,total:2})
 })

 it('keeps enabled codes from an annotation that also contains a disabled family',()=>{
  const classifications=[rule('A1',false),rule('A1a'),rule('A3')]
  expect(classificationCoverage(content,[annotation(['A1a','A3'])],classifications,'premorbid')).toEqual({identified:1,total:1})
 })

 it.each([
  ['unknown code',annotation(['A1','A999'])],
  ['wrong text',annotation(['A1'],{text:'舊版'})],
  ['wrong repeated-text location',annotation(['A1'],{start:4,end:6})],
  ['out-of-bounds offset',annotation(['A1'],{end:99})],
  ['noninteger offset',annotation(['A1'],{start:.5})],
  ['split surrogate',annotation(['A1'],{start:2,end:3,text:'\ud83d'})],
  ['empty evidence id',annotation(['A1'],{annotationId:''})]
 ])('does not count an annotation with %s',(_label,invalid)=>{
  expect(classificationCoverage(content,[invalid],[rule('A1')],'premorbid')).toEqual({identified:0,total:1})
 })

 it('counts recognition independently of clinical status and accepts the original UTF-16 emoji range',()=>{
  const annotations=[annotation(['A1'],{status:'unsupported'}),annotation(['A3'],{start:2,end:4,text:'😀',status:'misplaced'})]
  expect(classificationCoverage(content,annotations,[rule('A1'),rule('A3')],'premorbid')).toEqual({identified:2,total:2})
 })

 it('returns explicit zero totals for empty or malformed catalogs and unsupported stages',()=>{
  for(const classifications of [[],null,undefined,{},[null], [{code:'A1',phase:'A'}]]){
   expect(classificationCoverage(content,[annotation(['A1'])],classifications,'premorbid')).toEqual({identified:0,total:0})
  }
  for(const stage of ['raw','A',undefined])expect(classificationCoverage(content,[annotation(['A1'])],[rule('A1')],stage)).toEqual({identified:0,total:0})
  expect(classificationCoverage(content,null,[rule('A1')],'premorbid')).toEqual({identified:0,total:1})
 })
})
