<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { inventoryApi } from '../api/inventory'
import { warehouseApi } from '../api/warehouse'
import { productApi } from '../api/product'
import type { InventoryDto, InventoryTransactionDto, ProductDto, WarehouseDto } from '../types'

const inventories = ref<InventoryDto[]>([])
const transactions = ref<InventoryTransactionDto[]>([])
const warehouses = ref<WarehouseDto[]>([])
const products = ref<ProductDto[]>([])
const warehouseId = ref<number>()
const dialogVisible = ref(false)
const opType = ref<'inbound' | 'outbound' | 'adjust'>('inbound')
const form = reactive({ warehouseId: 0, productId: 0, quantity: 1, remark: '' })

async function load() {
  const [inv, trans, wh, prod] = await Promise.all([
    inventoryApi.getPaged(1, 20, warehouseId.value),
    inventoryApi.getTransactions(1, 20, warehouseId.value),
    warehouseApi.getAll(),
    productApi.getPaged(1, 100),
  ])
  inventories.value = inv.data.items
  transactions.value = trans.data.items
  warehouses.value = wh.data
  products.value = prod.data.items
}

function openDialog(type: 'inbound' | 'outbound' | 'adjust') {
  opType.value = type
  form.warehouseId = warehouses.value[0]?.id || 0
  form.productId = products.value[0]?.id || 0
  form.quantity = 1
  form.remark = ''
  dialogVisible.value = true
}

async function submit() {
  const payload = { ...form }
  if (opType.value === 'inbound') await inventoryApi.inbound(payload)
  else if (opType.value === 'outbound') await inventoryApi.outbound(payload)
  else await inventoryApi.adjust(payload)

  ElMessage.success('操作成功')
  dialogVisible.value = false
  await load()
}

onMounted(load)
</script>

<template>
  <div>
    <div class="toolbar">
      <h2>库存管理</h2>
      <div>
        <el-select v-model="warehouseId" clearable placeholder="筛选仓库" style="width: 160px; margin-right: 8px" @change="load">
          <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
        </el-select>
        <el-button type="success" @click="openDialog('inbound')">入库</el-button>
        <el-button type="warning" @click="openDialog('outbound')">出库</el-button>
        <el-button @click="openDialog('adjust')">盘点调整</el-button>
      </div>
    </div>

    <el-tabs>
      <el-tab-pane label="当前库存">
        <el-table :data="inventories" stripe>
          <el-table-column prop="warehouseName" label="仓库" />
          <el-table-column prop="productSku" label="SKU" />
          <el-table-column prop="productName" label="产品" />
          <el-table-column prop="quantity" label="数量" />
          <el-table-column label="状态">
            <template #default="{ row }">
              <el-tag :type="row.isLowStock ? 'danger' : 'success'">{{ row.isLowStock ? '低库存' : '正常' }}</el-tag>
            </template>
          </el-table-column>
        </el-table>
      </el-tab-pane>
      <el-tab-pane label="库存流水">
        <el-table :data="transactions" stripe>
          <el-table-column prop="createdAt" label="时间" width="180" />
          <el-table-column prop="typeName" label="类型" />
          <el-table-column prop="warehouseName" label="仓库" />
          <el-table-column prop="productName" label="产品" />
          <el-table-column prop="quantity" label="变动数量" />
          <el-table-column prop="beforeQuantity" label="变动前" />
          <el-table-column prop="afterQuantity" label="变动后" />
          <el-table-column prop="operator" label="操作人" />
        </el-table>
      </el-tab-pane>
    </el-tabs>

    <el-dialog v-model="dialogVisible" :title="opType === 'inbound' ? '入库' : opType === 'outbound' ? '出库' : '盘点调整'" width="480px">
      <el-form label-width="80px">
        <el-form-item label="仓库">
          <el-select v-model="form.warehouseId" style="width: 100%">
            <el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="产品">
          <el-select v-model="form.productId" style="width: 100%">
            <el-option v-for="p in products" :key="p.id" :label="`${p.sku} - ${p.name}`" :value="p.id" />
          </el-select>
        </el-form-item>
        <el-form-item :label="opType === 'adjust' ? '调整后数量' : '数量'">
          <el-input-number v-model="form.quantity" :min="0" />
        </el-form-item>
        <el-form-item label="备注"><el-input v-model="form.remark" type="textarea" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="submit">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.toolbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
</style>
