<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { useAuthStore } from '../stores/auth'
import { startSignalR, stopSignalR } from '../utils/signalr'
import type { InventoryNotification } from '../types'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const notifications = ref<InventoryNotification[]>([])

onMounted(() => {
  startSignalR((data) => {
    notifications.value.unshift(data)
    if (notifications.value.length > 20) notifications.value.pop()
    ElMessage.info(data.message)
  })
})

onUnmounted(() => stopSignalR())

function logout() {
  auth.logout()
  router.push('/login')
}
</script>

<template>
  <el-container class="layout">
    <el-aside width="220px" class="aside">
      <div class="logo">WMS 仓储系统</div>
      <el-menu :default-active="route.path" router>
        <el-menu-item index="/">仪表盘</el-menu-item>
        <el-menu-item index="/warehouses">仓库管理</el-menu-item>
        <el-menu-item index="/products">产品管理</el-menu-item>
        <el-menu-item index="/inventory">库存管理</el-menu-item>
        <el-menu-item index="/orders">业务单据</el-menu-item>
      </el-menu>
    </el-aside>
    <el-container>
      <el-header class="header">
        <div class="header-left">
          <span>欢迎，{{ auth.user?.displayName || auth.user?.username }}</span>
          <el-tag size="small" type="info">{{ auth.user?.role }}</el-tag>
        </div>
        <el-button type="danger" link @click="logout">退出登录</el-button>
      </el-header>
      <el-main>
        <router-view />
        <el-card v-if="notifications.length" class="notify-card" shadow="never">
          <template #header>实时通知 (SignalR)</template>
          <div v-for="(item, index) in notifications.slice(0, 5)" :key="index" class="notify-item">
            {{ item.message }}
          </div>
        </el-card>
      </el-main>
    </el-container>
  </el-container>
</template>

<style scoped>
.layout { min-height: 100vh; }
.aside { background: #1f2d3d; color: #fff; }
.logo { padding: 20px; font-size: 18px; font-weight: 700; color: #fff; }
.aside :deep(.el-menu) { border-right: none; background: transparent; }
.aside :deep(.el-menu-item) { color: #bfcbd9; }
.aside :deep(.el-menu-item.is-active) { color: #409eff; background: #263445; }
.header { display: flex; align-items: center; justify-content: space-between; border-bottom: 1px solid #eee; }
.header-left { display: flex; align-items: center; gap: 12px; }
.notify-card { margin-top: 16px; }
.notify-item { font-size: 13px; color: #666; padding: 4px 0; }
</style>
