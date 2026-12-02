import { flushPromises, mount } from '@vue/test-utils'
import { afterEach, beforeEach, expect, it, vi } from 'vitest'
import CaseModelPrompts from './CaseModelPrompts.vue'
import { api } from '../api'
import { auth } from '../composables/auth'
import { experience } from '../composables/experience'

vi.mock('../api', () => ({ api: vi.fn() }))

const base = '/courses/course-one/case-analysis/rules/prompts'
const profiles = [
  { key: 'llama3', label: 'Llama 3', modelName: 'llama3.1:8b' },
  { key: 'qwen', label: 'Qwen 3', modelName: 'qwen3:8b' },
]
const opener = '[data-action="edit-model-prompts"]'
const closer = '[data-action="close-model-prompts"]'
const reload = '[data-action="reload-model-prompts"]'
const save = '[data-action="save-model-prompts"]'
const reset = '[data-action="reset-model-prompts"]'
const model = '[data-model-prompt-profile]'
const teaching = '[data-model-teaching-prompt]'
const classification = '[data-model-classification-prompt]'

function response(overrides = {}) {
  return {
    version: 4, stage: 'premorbid', modelProfile: 'qwen', usingDefault: true,
    teachingPrompt: '已設定的完整教學提示詞\n第二行', classificationPrompt: '已設定的完整分類提示詞',
    ...overrides,
  }
}

let wrapper
function view(extra = {}) {
  wrapper = mount(CaseModelPrompts, {
    attachTo: document.body,
    props: {
      course: { id: 'course-one', courseRole: 'teacher' }, stage: 'premorbid',
      canMaintainRules: true, modelProfiles: profiles, defaultModelProfile: 'qwen', ...extra,
    },
  })
  return wrapper
}

async function open(v) {
  await v.get(opener).trigger('click')
  await flushPromises()
}

beforeEach(() => {
  auth.user = { id: 'teacher' }
  experience.student = false
  api.mockReset().mockResolvedValue(response())
})

afterEach(() => {
  wrapper?.unmount()
  wrapper = undefined
  vi.restoreAllMocks()
})

it('loads both effective full prompts for the trial model and applies edits with the loaded version', async () => {
  const original = response({ modelProfile: 'llama3' })
  api.mockResolvedValueOnce(original)
  const v = view({ selectedModelProfile: 'llama3' })
  expect(api).not.toHaveBeenCalled()
  await open(v)
  const path = `${base}/premorbid/llama3`
  expect(api).toHaveBeenNthCalledWith(1, path, expect.objectContaining({ signal: expect.any(AbortSignal) }))
  expect(v.get(model).element.value).toBe('llama3')
  expect(v.get(teaching).element.value).toBe(original.teachingPrompt)
  expect(v.get(classification).element.value).toBe(original.classificationPrompt)
  expect(v.get(save).element.disabled).toBe(true)
  await v.get(teaching).setValue('新教學要求\n\t第二行')
  const saved = { ...original, teachingPrompt: '新教學要求\n\t第二行', version: 5, usingDefault: false }
  api.mockResolvedValueOnce(saved)
  await v.get(save).trigger('click')
  await flushPromises()
  expect(api).toHaveBeenNthCalledWith(2, path, expect.objectContaining({
    method: 'PUT', body: {
      expectedVersion: 4, teachingPrompt: saved.teachingPrompt,
      classificationPrompt: original.classificationPrompt, useDefault: false,
    },
  }))
  expect(v.emitted('saved')).toEqual([[saved]])
  expect(v.get('[role="status"]').text()).toContain('下一次')
  expect(v.get(save).element.disabled).toBe(true)
  expect(v.get(reset).element.disabled).toBe(false)
})

it('resets just the chosen model and phase and displays the returned defaults', async () => {
  api.mockResolvedValueOnce(response({ stage: 'illnessCourse', teachingPrompt: '已儲存的自訂提示詞', usingDefault: false }))
  const v = view({ stage: 'illnessCourse' })
  await open(v)
  const confirm = vi.spyOn(window, 'confirm').mockReturnValueOnce(false).mockReturnValueOnce(true)
  await v.get(reset).trigger('click')
  expect(api).toHaveBeenCalledTimes(1)
  const defaults = response({ stage: 'illnessCourse', version: 5 })
  api.mockResolvedValueOnce(defaults)
  await v.get(reset).trigger('click')
  await flushPromises()
  expect(confirm).toHaveBeenCalledTimes(2)
  expect(api).toHaveBeenNthCalledWith(2, `${base}/illnessCourse/qwen`, expect.objectContaining({
    method: 'PUT', body: { expectedVersion: 4, useDefault: true },
  }))
  expect(v.emitted('saved')).toEqual([[defaults]])
  expect(v.get(teaching).element.value).toBe(defaults.teachingPrompt)
  expect(v.get(reset).element.disabled).toBe(true)
})

it('preserves edits after a conflict and warns before model changes, closing or reloading', async () => {
  const v = view()
  await open(v)
  const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false)
  await v.get(teaching).setValue('保留手上的課程提示詞')
  api.mockRejectedValueOnce(Object.assign(new Error('版本衝突'), { status: 409 }))
  await v.get(save).trigger('click')
  await flushPromises()
  expect(v.get('[role="alert"]').text()).toContain('重新載入')
  expect(v.get(save).element.disabled).toBe(true)
  await v.get(model).setValue('llama3')
  await v.get(closer).trigger('click')
  await v.get(reload).trigger('click')
  expect(v.get('dialog').element.open).toBe(true)
  expect(v.get(model).element.value).toBe('qwen')
  expect(v.get(teaching).element.value).toBe('保留手上的課程提示詞')
  expect(confirm).toHaveBeenCalledTimes(3)
  expect(api).toHaveBeenCalledTimes(2)
  confirm.mockReturnValue(true)
  api.mockRejectedValueOnce(new Error('連線中斷'))
  await v.get(reload).trigger('click')
  await flushPromises()
  expect(v.get(teaching).element.value).toBe('保留手上的課程提示詞')
  api.mockResolvedValueOnce(response({ version: 6 }))
  await v.get(reload).trigger('click')
  await flushPromises()
  expect(v.get(teaching).element.value).toBe(response().teachingPrompt)
})

it('cancels and ignores an older model load while a different model loads', async () => {
  let resolveOlder
  api.mockImplementationOnce(() => new Promise(resolve => { resolveOlder = resolve }))
  const v = view()
  await open(v)
  const olderSignal = api.mock.calls[0][1].signal
  expect(v.find(teaching).exists()).toBe(false)
  api.mockResolvedValueOnce(response({ modelProfile: 'llama3', teachingPrompt: '另一模型的完整提示詞' }))
  await v.get(model).setValue('llama3')
  await flushPromises()
  expect(olderSignal.aborted).toBe(true)
  resolveOlder(response())
  await flushPromises()
  expect(v.get(teaching).element.value).toBe('另一模型的完整提示詞')
  expect(api).toHaveBeenNthCalledWith(2, `${base}/premorbid/llama3`, expect.any(Object))
})

it.each([
  ['account', () => { auth.user = { id: 'other' } }],
  ['student view', () => { experience.student = true }],
  ['course', v => v.setProps({ course: { id: 'course-two', courseRole: 'teacher' } })],
  ['phase', v => v.setProps({ stage: 'illnessCourse' })],
  ['teacher role', v => v.setProps({ course: { id: 'course-one', courseRole: 'ta' } })],
  ['page lifecycle', () => window.dispatchEvent(new Event('pagehide'))],
])('clears pending prompts and ignores a late save after %s changes', async (_, changeScope) => {
  const v = view()
  await open(v)
  await v.get(teaching).setValue('新設定')
  let resolveSave
  api.mockImplementationOnce(() => new Promise(resolve => { resolveSave = resolve }))
  await v.get(save).trigger('click')
  expect(v.get(model).element.disabled).toBe(true)
  expect(v.get(closer).element.disabled).toBe(true)
  await changeScope(v)
  await flushPromises()
  expect(api.mock.calls.at(-1)[1].signal.aborted).toBe(true)
  expect(v.find('dialog[open]').exists()).toBe(false)
  resolveSave(response({ version: 5, teachingPrompt: '新設定', usingDefault: false }))
  await flushPromises()
  expect(v.emitted('saved')).toBeUndefined()
  expect(v.find(teaching).exists()).toBe(false)
})

it.each([
  ['a teaching assistant', { course: { id: 'course-one', courseRole: 'ta' } }],
  ['a student', { course: { id: 'course-one', courseRole: 'student' } }],
  ['a disabled editor', { canMaintainRules: false }],
  ['Raw', { stage: 'raw' }],
  ['an unconfigured model', { modelProfiles: [{ key: 'arbitrary', label: 'Other', modelName: 'other' }] }],
])('does not expose the editor to %s', (_, props) => {
  const v = view(props)
  expect(v.find(opener).exists()).toBe(false)
  expect(api).not.toHaveBeenCalled()
})

it('bounds each prompt and rejects whitespace, control characters and unmatched surrogates', async () => {
  const v = view()
  await open(v)
  for (const text of [' ', 'x'.repeat(12001), '分類\u0085', '分類\uD800']) {
    await v.get(classification).setValue(text)
    expect(v.get(save).element.disabled).toBe(true)
    expect(v.get(classification).attributes('aria-invalid')).toBe('true')
  }
  await v.get(classification).setValue('𠀀'.repeat(5999) + '\n\t')
  expect(v.get(save).element.disabled).toBe(false)
  await v.get(teaching).setValue('')
  expect(v.get(save).element.disabled).toBe(true)
  expect(api).toHaveBeenCalledTimes(1)
})

it('keeps keyboard focus in the modal, warns on departure and restores opener focus', async () => {
  const v = view()
  await open(v)
  const close = v.get(`header ${closer}`)
  expect(v.find(`footer ${closer}`).exists()).toBe(false)
  expect(close.attributes('aria-label')).toBe('關閉')
  expect(close.attributes('title')).toBe('關閉')
  expect(close.text()).toBe('')
  expect(close.get('svg').attributes('aria-hidden')).toBe('true')
  expect(document.activeElement).toBe(close.element)
  await v.get(teaching).setValue('未儲存內容')
  await close.trigger('keydown', { key: 'Tab', shiftKey: true })
  expect(document.activeElement).toBe(v.get(save).element)
  await v.get(save).trigger('keydown', { key: 'Tab' })
  expect(document.activeElement).toBe(close.element)
  const confirm = vi.spyOn(window, 'confirm').mockReturnValueOnce(false).mockReturnValueOnce(true)
  const unload = new Event('beforeunload', { cancelable: true })
  window.dispatchEvent(unload)
  expect(unload.defaultPrevented).toBe(true)
  await v.get('dialog').trigger('cancel')
  expect(v.get('dialog').element.open).toBe(true)
  await v.get('dialog').trigger('cancel')
  expect(v.get('dialog').element.open).toBe(false)
  expect(confirm).toHaveBeenCalledTimes(2)
  expect(document.activeElement).toBe(v.get(opener).element)
})
