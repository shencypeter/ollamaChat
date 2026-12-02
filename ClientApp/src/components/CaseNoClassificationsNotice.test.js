import { mount } from '@vue/test-utils'
import { expect, it } from 'vitest'
import CaseNoClassificationsNotice from './CaseNoClassificationsNotice.vue'

const completed = () => ({ role: 'assistant', status: 'completed', content: '請依教師指引補充具體內容。', annotations: [] })

it('explains completed feedback without classifications as informational success', () => {
  const v = mount(CaseNoClassificationsNotice, { props: { formal: true, feedback: completed() } })
  expect(v.get('[role="status"]').text()).toContain('AI 回饋已完成，本次沒有可辨識的分類標註')
  expect(v.text()).toContain('這不代表作答不合格')
  expect(v.find('[role="alert"],button').exists()).toBe(false)
  v.unmount()
})

it.each([
  ['Raw conversation', false, completed()],
  ['a pending response', true, { ...completed(), status: 'pending' }],
  ['a failed request', true, { ...completed(), status: 'failed' }],
  ['a student answer', true, { ...completed(), role: 'user' }],
  ['empty feedback', true, { ...completed(), content: ' \n ' }],
  ['missing annotations', true, { ...completed(), annotations: undefined }],
  ['invalid annotations', true, { ...completed(), annotations: {} }],
  ['recognized classifications', true, { ...completed(), annotations: [{ codes: ['A1'] }] }],
  ['no feedback yet', true, null],
])('does not show the success notice for %s', (_, formal, feedback) => {
  const v = mount(CaseNoClassificationsNotice, { props: { formal, feedback } })
  expect(v.find('[data-no-classifications]').exists()).toBe(false)
  v.unmount()
})
