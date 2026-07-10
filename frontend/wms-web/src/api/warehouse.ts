import request from './request'
import type { ApiResult, WarehouseDto } from '../types'

export const warehouseApi = {
  getAll: () => request.get<any, ApiResult<WarehouseDto[]>>('/warehouses'),
  create: (data: Partial<WarehouseDto>) => request.post<any, ApiResult<WarehouseDto>>('/warehouses', data),
  update: (id: number, data: Partial<WarehouseDto>) => request.put<any, ApiResult<WarehouseDto>>(`/warehouses/${id}`, data),
  remove: (id: number) => request.delete<any, ApiResult<null>>(`/warehouses/${id}`),
}
