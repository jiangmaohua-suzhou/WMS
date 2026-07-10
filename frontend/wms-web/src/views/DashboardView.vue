<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { warehouseApi } from '../api/warehouse'
import { productApi } from '../api/product'
import { inventoryApi } from '../api/inventory'
import type { WarehouseDto } from '../types'

const stats = ref({ warehouses: 0, products: 0, inventory: 0, lowStock: 0 })
const warehouses = ref<WarehouseDto[]>([])

onMounted(async () => {
  const [wh, prod, inv] = await Promise.all([
    warehouseApi.getAll(),
    productApi.getPaged(1, 1),
    inventoryApi.getPaged(1, 100),
  ])
  warehouses.value = wh.data
  stats.value.warehouses = wh.data.length
  stats.value.products = prod.data.total
  stats.value.inventory = inv.data.total
  stats.value.lowStock = inv.data.items.filter((x) => x.isLowStock).length
})
</script>

<template>
  <div>
    <h2>仪表盘</h2>
    <el-row :gutter="16" class="stats">
      <el-col :span="6"><el-card><div class="num">{{ stats.warehouses }}</div><div>仓库数</div></el-card></el-col>
      <el-col :span="6"><el-card><div class="num">{{ stats.products }}</div><div>产品数</div></el-card></el-col>
      <el-col :span="6"><el-card><div class="num">{{ stats.inventory }}</div><div>库存记录</div></el-card></el-col>
      <el-col :span="6"><el-card><div class="num warn">{{ stats.lowStock }}</div><div>低库存预警</div></el-card></el-col>
    </el-row>

    <el-card style="margin-top: 16px">
      <template #header>技术栈</template>
      <el-descriptions :column="2" border>
        <el-descriptions-item label="前端">Vue 3 + TypeScript + Element Plus</el-descriptions-item>
        <el-descriptions-item label="后端">.NET 8 Web API (DDD)</el-descriptions-item>
        <el-descriptions-item label="数据库">SqlSugar + SQLite</el-descriptions-item>
        <el-descriptions-item label="鉴权">JWT Bearer</el-descriptions-item>
        <el-descriptions-item label="消息队列">RabbitMQ</el-descriptions-item>
        <el-descriptions-item label="物联网">MQTT</el-descriptions-item>
        <el-descriptions-item label="实时推送">SignalR</el-descriptions-item>
        <el-descriptions-item label="仓库列表">{{ warehouses.map(w => w.name).join('、') }}</el-descriptions-item>
      </el-descriptions>
    </el-card>
  </div>
</template>

<style scoped>
.stats .num { font-size: 28px; font-weight: 700; color: #409eff; }
.stats .warn { color: #e6a23c; }
</style>
