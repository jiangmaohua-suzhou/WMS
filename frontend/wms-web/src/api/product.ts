import request from './request'
import type { ApiResult, PagedResult, ProductDto } from '../types'

export const productApi = {
  getPaged: (pageIndex = 1, pageSize = 10, keyword = '') =>
    request.get<any, ApiResult<PagedResult<ProductDto>>>('/products', {
      params: { pageIndex, pageSize, keyword: keyword || undefined },
    }),
  create: (data: Partial<ProductDto>) => request.post<any, ApiResult<ProductDto>>('/products', data),
  update: (id: number, data: Partial<ProductDto>) => request.put<any, ApiResult<ProductDto>>(`/products/${id}`, data),
  remove: (id: number) => request.delete<any, ApiResult<null>>(`/products/${id}`),
}
