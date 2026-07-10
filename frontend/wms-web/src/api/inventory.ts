import request from './request'
import type { ApiResult, InventoryDto, InventoryTransactionDto, PagedResult } from '../types'

export const inventoryApi = {
  getPaged: (pageIndex = 1, pageSize = 10, warehouseId?: number, keyword = '') =>
    request.get<any, ApiResult<PagedResult<InventoryDto>>>('/inventory', {
      params: { pageIndex, pageSize, warehouseId, keyword: keyword || undefined },
    }),
  getTransactions: (pageIndex = 1, pageSize = 10, warehouseId?: number) =>
    request.get<any, ApiResult<PagedResult<InventoryTransactionDto>>>('/inventory/transactions', {
      params: { pageIndex, pageSize, warehouseId },
    }),
  inbound: (data: { warehouseId: number; productId: number; quantity: number; remark?: string }) =>
    request.post<any, ApiResult<InventoryDto>>('/inventory/inbound', data),
  outbound: (data: { warehouseId: number; productId: number; quantity: number; remark?: string }) =>
    request.post<any, ApiResult<InventoryDto>>('/inventory/outbound', data),
  adjust: (data: { warehouseId: number; productId: number; quantity: number; remark?: string }) =>
    request.post<any, ApiResult<InventoryDto>>('/inventory/adjust', data),
}
