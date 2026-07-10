<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue'
import { ElMessage } from 'element-plus'
import { inboundOrderApi, outboundOrderApi, stockTransferApi, stockCheckApi, type BaseOrderDto, type OrderStatus } from '../api/orders'
import { warehouseApi } from '../api/warehouse'
import { productApi } from '../api/product'
import { useAuthStore } from '../stores/auth'
import type { ProductDto, WarehouseDto } from '../types'

const auth = useAuthStore()
const activeTab = ref('inbound')
const list = ref<BaseOrderDto[]>([])
const total = ref(0)
const pageIndex = ref(1)
const statusFilter = ref<OrderStatus | undefined>()
const dialogVisible = ref(false)
const warehouses = ref<WarehouseDto[]>([])
const products = ref<ProductDto[]>([])

const form = reactive({
  warehouseId: 0,
  fromWarehouseId: 0,
  toWarehouseId: 0,
  remark: '',
  lines: [{ productId: 0, quantity: 1, actualQuantity: 0 }] as { productId: number; quantity: number; actualQuantity: number }[],
})

const apiMap = {
  inbound: inboundOrderApi,
  outbound: outboundOrderApi,
  transfer: stockTransferApi,
  check: stockCheckApi,
}

const isAdmin = computed(() => auth.user?.role === 'Admin')

const statusTag = (status: number) => {
  const map: Record<number, string> = { 0: 'info', 1: 'warning', 2: 'primary', 3: 'danger', 4: '', 5: 'success', 6: 'info' }
  return map[status] || 'info'
}

async function load() {
  const api = apiMap[activeTab.value as keyof typeof apiMap]
  const res = await api.getPaged(pageIndex.value, 10, statusFilter.value)
  list.value = res.data.items
  total.value = res.data.total
}

async function loadBase() {
  const [wh, prod] = await Promise.all([warehouseApi.getAll(), productApi.getPaged(1, 100)])
  warehouses.value = wh.data
  products.value = prod.data.items
  form.warehouseId = warehouses.value[0]?.id || 0
  form.fromWarehouseId = warehouses.value[0]?.id || 0
  form.toWarehouseId = warehouses.value[1]?.id || 0
  form.lines = [{ productId: products.value[0]?.id || 0, quantity: 1, actualQuantity: 0 }]
}

function openCreate() {
  form.remark = ''
  dialogVisible.value = true
}

async function create() {
  const api = apiMap[activeTab.value as keyof typeof apiMap]
  if (activeTab.value === 'transfer') {
    await api.create({
      fromWarehouseId: form.fromWarehouseId,
      toWarehouseId: form.toWarehouseId,
      remark: form.remark,
      lines: form.lines.map((l) => ({ productId: l.productId, quantity: l.quantity })),
    })
  } else if (activeTab.value === 'check') {
    await api.create({
      warehouseId: form.warehouseId,
      remark: form.remark,
      lines: form.lines.map((l) => ({ productId: l.productId, actualQuantity: l.actualQuantity })),
    })
  } else {
    await api.create({
      warehouseId: form.warehouseId,
      remark: form.remark,
      lines: form.lines.map((l) => ({ productId: l.productId, quantity: l.quantity })),
    })
  }
  ElMessage.success('创建成功')
  dialogVisible.value = false
  await load()
}

async function action(id: number, type: 'submit' | 'approve' | 'reject' | 'cancel') {
  const api = apiMap[activeTab.value as keyof typeof apiMap]
  if (type === 'submit') await api.submit(id)
  else if (type === 'approve') await api.approve(id)
  else if (type === 'reject') await api.reject(id, '驳回')
  else await api.cancel(id)
  ElMessage.success('操作成功')
  await load()
}

onMounted(async () => {
  await loadBase()
  await load()
})
</script>

<template>
  <div>
    <div class="toolbar">
      <h2>业务单据</h2>
      <div>
        <el-select v-model="statusFilter" clearable placeholder="状态筛选" style="width:140px;margin-right:8px" @change="load">
          <el-option label="草稿" :value="0" /><el-option label="已提交" :value="1" />
          <el-option label="已审核" :value="2" /><el-option label="已完成" :value="5" />
        </el-select>
        <el-button type="primary" @click="openCreate">新建单据</el-button>
      </div>
    </div>

    <el-tabs v-model="activeTab" @tab-change="load">
      <el-tab-pane label="入库单" name="inbound" />
      <el-tab-pane label="出库单" name="outbound" />
      <el-tab-pane label="调拨单" name="transfer" />
      <el-tab-pane label="盘点单" name="check" />
    </el-tabs>

    <el-table :data="list" stripe>
      <el-table-column prop="orderNo" label="单号" width="200" />
      <el-table-column v-if="activeTab !== 'transfer'" label="仓库">
        <template #default="{ row }">{{ row.warehouseName }}</template>
      </el-table-column>
      <el-table-column v-if="activeTab === 'transfer'" label="调出/调入">
        <template #default="{ row }">{{ row.fromWarehouseName }} → {{ row.toWarehouseName }}</template>
      </el-table-column>
      <el-table-column label="状态" width="100">
        <template #default="{ row }"><el-tag :type="statusTag(row.status)">{{ row.statusName }}</el-tag></template>
      </el-table-column>
      <el-table-column prop="createdBy" label="创建人" width="100" />
      <el-table-column prop="createdAt" label="创建时间" width="180" />
      <el-table-column label="操作" width="280">
        <template #default="{ row }">
          <el-button v-if="row.status === 0" link type="primary" @click="action(row.id, 'submit')">提交</el-button>
          <el-button v-if="row.status === 1 && isAdmin" link type="success" @click="action(row.id, 'approve')">审核</el-button>
          <el-button v-if="row.status === 1 && isAdmin" link type="danger" @click="action(row.id, 'reject')">驳回</el-button>
          <el-button v-if="row.status <= 1" link @click="action(row.id, 'cancel')">取消</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-pagination v-model:current-page="pageIndex" :total="total" layout="total,prev,pager,next" style="margin-top:16px" @current-change="load" />

    <el-dialog v-model="dialogVisible" title="新建单据" width="560px">
      <el-form label-width="90px">
        <template v-if="activeTab === 'transfer'">
          <el-form-item label="调出仓"><el-select v-model="form.fromWarehouseId" style="width:100%"><el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" /></el-select></el-form-item>
          <el-form-item label="调入仓"><el-select v-model="form.toWarehouseId" style="width:100%"><el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" /></el-select></el-form-item>
        </template>
        <el-form-item v-else label="仓库"><el-select v-model="form.warehouseId" style="width:100%"><el-option v-for="w in warehouses" :key="w.id" :label="w.name" :value="w.id" /></el-select></el-form-item>
        <el-form-item v-for="(line, idx) in form.lines" :key="idx" :label="`明细${idx+1}`">
          <el-select v-model="line.productId" style="width:55%"><el-option v-for="p in products" :key="p.id" :label="`${p.sku}-${p.name}`" :value="p.id" /></el-select>
          <el-input-number v-if="activeTab !== 'check'" v-model="line.quantity" :min="1" style="width:40%;margin-left:5%" />
          <el-input-number v-else v-model="line.actualQuantity" :min="0" style="width:40%;margin-left:5%" />
        </el-form-item>
        <el-form-item label="备注"><el-input v-model="form.remark" type="textarea" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible=false">取消</el-button>
        <el-button type="primary" @click="create">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.toolbar { display:flex; justify-content:space-between; align-items:center; margin-bottom:16px; }
</style>
