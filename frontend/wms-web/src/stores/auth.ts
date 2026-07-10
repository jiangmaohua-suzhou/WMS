import { defineStore } from 'pinia'
import { ref } from 'vue'
import { authApi } from '../api/auth'
import type { UserDto } from '../types'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('wms_token') || '')
  const user = ref<UserDto | null>(
    localStorage.getItem('wms_user') ? JSON.parse(localStorage.getItem('wms_user')!) : null,
  )

  async function login(username: string, password: string) {
    const res = await authApi.login(username, password)
    token.value = res.data.token
    user.value = {
      id: 0,
      username: res.data.username,
      displayName: res.data.displayName,
      role: res.data.role,
      isActive: true,
    }
    localStorage.setItem('wms_token', token.value)
    localStorage.setItem('wms_user', JSON.stringify(user.value))
  }

  async function fetchMe() {
    const res = await authApi.me()
    user.value = res.data
    localStorage.setItem('wms_user', JSON.stringify(user.value))
  }

  function logout() {
    token.value = ''
    user.value = null
    localStorage.removeItem('wms_token')
    localStorage.removeItem('wms_user')
  }

  return { token, user, login, fetchMe, logout }
})
