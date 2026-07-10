import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'login',
      component: () => import('../views/LoginView.vue'),
      meta: { public: true },
    },
    {
      path: '/',
      component: () => import('../layouts/MainLayout.vue'),
      children: [
        { path: '', name: 'dashboard', component: () => import('../views/DashboardView.vue') },
        { path: 'warehouses', name: 'warehouses', component: () => import('../views/WarehouseView.vue') },
        { path: 'products', name: 'products', component: () => import('../views/ProductView.vue') },
        { path: 'inventory', name: 'inventory', component: () => import('../views/InventoryView.vue') },
        { path: 'orders', name: 'orders', component: () => import('../views/OrdersView.vue') },
      ],
    },
  ],
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  if (!to.meta.public && !auth.token) {
    return '/login'
  }
  if (to.path === '/login' && auth.token) {
    return '/'
  }
})

export default router
