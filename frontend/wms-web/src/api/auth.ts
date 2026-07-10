import request from './request'
import type { ApiResult, LoginResponse, UserDto } from '../types'

export const authApi = {
  login: (username: string, password: string) =>
    request.post<any, ApiResult<LoginResponse>>('/auth/login', { username, password }),

  register: (username: string, password: string, displayName?: string) =>
    request.post<any, ApiResult<UserDto>>('/auth/register', { username, password, displayName }),

  me: () => request.get<any, ApiResult<UserDto>>('/auth/me'),
}
