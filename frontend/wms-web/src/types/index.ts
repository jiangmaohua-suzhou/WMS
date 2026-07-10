export interface ApiResult<T> {
  code: number
  message: string
  data: T
}

export interface PagedResult<T> {
  items: T[]
  total: number
  pageIndex: number
  pageSize: number
}

export interface LoginResponse {
  token: string
  username: string
  displayName: string
  role: string
}

export interface UserDto {
  id: number
  username: string
  displayName: string
  role: string
  isActive: boolean
}

export interface WarehouseDto {
  id: number
  code: string
  name: string
  address?: string
  description?: string
  isActive: boolean
}

export interface ProductDto {
  id: number
  sku: string
  name: string
  unit?: string
  description?: string
  price: number
  isActive: boolean
}

export interface InventoryDto {
  id: number
  warehouseId: number
  warehouseName: string
  productId: number
  productSku: string
  productName: string
  quantity: number
  minStock: number
  maxStock: number
  isLowStock: boolean
}

export interface InventoryTransactionDto {
  id: number
  warehouseId: number
  warehouseName: string
  productId: number
  productSku: string
  productName: string
  type: number
  typeName: string
  quantity: number
  beforeQuantity: number
  afterQuantity: number
  remark?: string
  operator?: string
  createdAt: string
}

export interface InventoryNotification {
  eventType: string
  message: string
  warehouseId: number
  productId: number
  quantity: number
  timestamp: string
}
