import {afterEach,expect,it,vi} from 'vitest'
import {api,attachmentFilename} from './api'
import {experience} from './composables/experience'
afterEach(()=>vi.unstubAllGlobals())
it('reads UTF-8 attachment names safely without changing ordinary blob downloads',async()=>{
 const name='個案分析_001.xlsx',header=`attachment; filename="fallback.xlsx"; filename*=UTF-8''${encodeURIComponent(name)}`
 expect(attachmentFilename(header)).toBe(name);expect(attachmentFilename('attachment; filename="../report.xlsx"')).toBe('report.xlsx');expect(attachmentFilename("attachment; filename=report.xlsx; filename*=UTF-8''%broken")).toBe('report.xlsx')
 experience.student=false;vi.stubGlobal('fetch',vi.fn(async()=>new Response('xlsx',{headers:{'Content-Type':'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet','Content-Disposition':header}})))
 const withName=await api('/export',{download:true,downloadMetadata:true});expect(withName.fileName).toBe(name);expect(withName.blob.size).toBe(4)
 const plain=await api('/export',{download:true});expect(plain.size).toBe(4);expect(plain.fileName).toBeUndefined()
})
it('keeps JSON authorization errors for failed downloads',async()=>{
 vi.stubGlobal('fetch',vi.fn(async()=>new Response(JSON.stringify({error:'只有本課教師可匯出。'}),{status:403,headers:{'Content-Type':'application/json'}})))
 await expect(api('/export',{download:true,downloadMetadata:true})).rejects.toMatchObject({status:403,message:'只有本課教師可匯出。'})
})
