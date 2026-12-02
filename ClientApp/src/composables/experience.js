import { reactive } from 'vue'
export const experience = reactive({ student: false, canSwitch: false, userId: null, contextCanPractice:null })
export function bindExperience(user) {
  if(experience.userId)sessionStorage.removeItem('preview-course:'+experience.userId)
  if(user?.id)sessionStorage.removeItem('preview-course:'+user.id)
  experience.userId = user?.id || null
  experience.canSwitch = false
  experience.student = false
}
export function setStudentExperience(_value) {
  experience.student = false
}

export function setCourseExperience(value){experience.contextCanPractice=value}
