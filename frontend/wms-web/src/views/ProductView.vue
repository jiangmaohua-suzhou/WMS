<script setup lang="ts">
import { onMounted, reactive, ref } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { productApi } from '../api/product'
import type { ProductDto } from '../types'

const list = ref<ProductDto[]>([])
const total = ref(0)
const pageIndex = ref(1)
const keyword = ref('')
const dialogVisible = ref(false)
const form = reactive({ sku: '', name: '', unit: '个', price: 0, description: '' })

async function load() {
  const res = await productApi.getPaged(pageIndex.value, 10, keyword.value)
  list.value = res.data.items
  total.value = res.data.total
}

async function create() {
  await productApi.create(form)
  ElMessage.success('创建成功')
  dialogVisible.value = false
  await load()
}

async function remove(id: number) {
  await ElMessageBox.confirm('确认删除该产品？', '提示')
  await productApi.remove(id)
  ElMessage.success('删除成功')
  await load()
}

onMounted(load)
</script>

<template>
  <div>
    <div class="toolbar">
      <h2>产品管理</h2>
      <div>
        <el-input v-model="keyword" placeholder="搜索 SKU/名称" style="width: 200px; margin-right: 8px" @keyup.enter="load" />
        <el-button @click="load">搜索</el-button>
        <el-button type="primary" @click="dialogVisible = true">新增产品</el-button>
      </div>
    </div>
    <el-table :data="list" stripe>
      <el-table-column prop="sku" label="SKU" />
      <el-table-column prop="name" label="名称" />
      <el-table-column prop="unit" label="单位" />
      <el-table-column prop="price" label="单价" />
      <el-table-column prop="description" label="描述" />
      <el-table-column label="操作" width="120">
        <template #default="{ row }">
          <el-button type="danger" link @click="remove(row.id)">删除</el-button>
        </template>
      </el-table-column>
    </el-table>
    <el-pagination
      v-model:current-page="pageIndex"
      :total="total"
      layout="total, prev, pager, next"
      style="margin-top: 16px"
      @current-change="load"
    />

    <el-dialog v-model="dialogVisible" title="新增产品" width="480px">
      <el-form label-width="80px">
        <el-form-item label="SKU"><el-input v-model="form.sku" /></el-form-item>
        <el-form-item label="名称"><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="单位"><el-input v-model="form.unit" /></el-form-item>
        <el-form-item label="单价"><el-input-number v-model="form.price" :min="0" :precision="2" /></el-form-item>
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
