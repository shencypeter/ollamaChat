import defaults from '../../../Configuration/CaseAnalysis/category-definitions.json'

// Shared initial wording; saved course/history descriptions always take precedence.
// Renamed and newly created categories must not inherit a definition by code alone.
const definitions=new Map(defaults.definitions.map(item=>[item.code,item]))
export function categoryDescription(category){
 const own=typeof category?.description==='string'?category.description.trim():''
 if(own)return own
 const original=definitions.get(category?.code)
 return original?.label===category?.label?original.description:''
}
export function categoryDefinition(category){
 return categoryDescription(category)||'此分類尚未提供詳細定義。'
}
