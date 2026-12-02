import { afterEach, describe, expect, it, vi } from 'vitest'
import { bindExperience, experience, setStudentExperience } from './experience'
import { api, resetCsrf } from '../api'
afterEach(() => { localStorage.clear(); bindExperience(null); resetCsrf(); vi.unstubAllGlobals() })
describe('retired student preview preserves identity and normal requests', () => {
  it('disables preview for teaching accounts and clears saved preview preferences', () => {
    for (const role of ['Administrator', 'Member']) {
      const user = { id: role, role,canTeach:true }; sessionStorage.setItem('preview-course:'+role,'old-course'); bindExperience(user); setStudentExperience(true); expect(experience.student).toBe(false); expect(experience.canSwitch).toBe(false); expect(sessionStorage.getItem('preview-course:'+role)).toBeNull(); expect(user.role).toBe(role)
      bindExperience(null); bindExperience(user); expect(experience.student).toBe(false)
      bindExperience({ id: 'another', role,canTeach:true }); expect(experience.student).toBe(false)
    }
  })
  it('does not enable practice for actual students or leak the previous user preference', () => {
    bindExperience({ id: 'teacher', role: 'Member',canTeach:true }); setStudentExperience(true)
    bindExperience({ id: 'student', role: 'Member',canTeach:false }); setStudentExperience(true); expect(experience.canSwitch).toBe(false); expect(experience.student).toBe(false)
  })
  it('never adds the retired preview header, even after an old enable request', async () => {
    bindExperience({ id: 'teacher', role: 'Member',canTeach:true }); setStudentExperience(true)
    const fetch = vi.fn().mockResolvedValue({ ok: true, status: 200, json: async () => ({}) }); vi.stubGlobal('fetch', fetch)
    await api('/courses'); expect(fetch.mock.calls[0][1].headers['X-Portal-View']).toBeUndefined()
    await api('/auth/session'); expect(fetch.mock.calls[1][1].headers['X-Portal-View']).toBeUndefined()
    await api('/studio/profile'); expect(fetch.mock.calls[2][1].headers['X-Portal-View']).toBeUndefined()
  })
})
