<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { warehouseApi } from '../api/warehouse'
import type { WarehouseDto } from '../types'

const list = ref<WarehouseDto[]>([])
const dialogVisible = ref(false)
const form = reactive({ code: '', name: '', address: '', description: '' })

async function load() {
  const res = await warehouseApi.getAll()
  list.value = res.data
}

async function create() {
  await warehouseApi.create(form)
  ElMessage.success('创建成功')
  dialogVisible.value = false
  await load()
}

async function remove(id: number) {
  await ElMessageBox.confirm('确认删除该仓库？', '提示')
  await warehouseApi.remove(id)
  ElMessage.success('删除成功')
  await load()
}

onMounted(load)
</script>

<template>
  <div>
    <div class="toolbar">
      <h2>仓库管理</h2>
      <el-button type="primary" @click="dialogVisible = true">新增仓库</el-button>
    </div>
    <el-table :data="list" stripe>
      <el-table-column prop="code" label="编码" />
      <el-table-column prop="name" label="名称" />
      <el-table-column prop="address" label="地址" />
      <el-table-column prop="description" label="描述" />
      <el-table-column label="状态">
        <template #default="{ row }">
          <el-tag :type="row.isActive ? 'success' : 'info'">{{ row.isActive ? '启用' : '禁用' }}</el-tag>
        </template>
      </el-table-column>
      <el-table-column label="操作" width="120">
        <template #default="{ row }">
          <el-button type="danger" link @click="remove(row.id)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>

    <el-dialog v-model="dialogVisible" title="新增仓库" width="480px">
      <el-form label-width="80px">
        <el-form-item label="编码"><el-input v-model="form.code" /></el-form-item>
        <el-form-item label="名称"><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="地址"><el-input v-model="form.address" /></el-form-item>
        <el-form-item label="描述"><el-input v-model="form.description" type="textarea" /></el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="create">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.toolbar { display: flex; justify-content: space-between; align-items: center; margin-bottom: 16px; }
</style>
