import request from './request'
import type { ApiResult, PagedResult } from '../types'

export type OrderStatus = 0 | 1 | 2 | 3 | 4 | 5 | 6

export interface OrderLineDto {
  id: number
  productId: number
  productSku: string
  productName: string
  plannedQuantity: number
  actualQuantity: number
  systemQuantity?: number
  diffQuantity?: number
}

export interface BaseOrderDto {
  id: number
  orderNo: string
  status: OrderStatus
  statusName: string
  remark?: string
  createdBy?: string
  approvedBy?: string
  approvedAt?: string
  createdAt: string
  lines: OrderLineDto[]
}

export interface InboundOrderDto extends BaseOrderDto {
  warehouseId: number
  warehouseName: string
}

export interface OutboundOrderDto extends BaseOrderDto {
  warehouseId: number
  warehouseName: string
}

export interface StockTransferDto extends BaseOrderDto {
  fromWarehouseId: number
  fromWarehouseName: string
  toWarehouseId: number
  toWarehouseName: string
}

export interface StockCheckDto extends BaseOrderDto {
  warehouseId: number
  warehouseName: string
}

const orderApi = (base: string) => ({
  getPaged: (pageIndex = 1, pageSize = 10, status?: OrderStatus) =>
    request.get<any, ApiResult<PagedResult<any>>>(base, { params: { pageIndex, pageSize, status } }),
  getById: (id: number) => request.get<any, ApiResult<any>>(`${base}/${id}`),
  create: (data: any) => request.post<any, ApiResult<any>>(base, data),
  submit: (id: number) => request.post<any, ApiResult<any>>(`${base}/${id}/submit`),
  approve: (id: number) => request.post<any, ApiResult<any>>(`${base}/${id}/approve`),
  reject: (id: number, reason?: string) => request.post<any, ApiResult<any>>(`${base}/${id}/reject`, { reason }),
  cancel: (id: number) => request.post<any, ApiResult<any>>(`${base}/${id}/cancel`),
})

export const inboundOrderApi = orderApi('/inbound-orders')
export const outboundOrderApi = orderApi('/outbound-orders')
export const stockTransferApi = orderApi('/stock-transfers')
export const stockCheckApi = orderApi('/stock-checks')
