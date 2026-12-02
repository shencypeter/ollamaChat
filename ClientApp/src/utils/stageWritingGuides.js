import guidance from '../../../Configuration/CaseAnalysis/stage-guidance.json'
export function stageWritingGuide(stage,overrides={}){
 const initial=guidance.stages.find(item=>item.key===stage)
 if(!initial)return null
 const saved=overrides?.[stage]
 return {...initial,...(saved?{coreQuestion:saved.coreQuestion,description:saved.description,topics:saved.topics,writingFocus:saved.writingFocus}:{})}
}
export function writingGuideFields(stage,overrides={}){
 const guide=stageWritingGuide(stage,overrides)
 return {coreQuestion:guide.coreQuestion,description:guide.description,topics:[...guide.topics],writingFocus:guide.writingFocus}
}
