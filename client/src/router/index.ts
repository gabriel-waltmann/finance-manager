import { createRouter, createWebHistory } from 'vue-router'
import DashboardView from '../views/dashboard/index.vue'
import TransactionsView from '../views/transactions/index.vue'
import PersonView from '../views/person/index.vue'
import ImportsView from '../views/imports/index.vue'
import CategoryView from '../views/category/index.vue'
import AutoAssignView from '../views/auto-assign/index.vue'
import WalletView from '../views/wallet/index.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/',
      name: 'dashboard',
      component: DashboardView,
    },
    {
      path: '/wallet',
      name: 'wallet',
      component: WalletView,
    },
    {
      path: '/transactions',
      name: 'transactions',
      component: TransactionsView,
    },
    {
      path: '/person',
      name: 'person',
      component: PersonView,
    },
    {
      path: '/category',
      name: 'category',
      component: CategoryView,
    },
    {
      path: '/imports',
      name: 'imports',
      component: ImportsView,
    },
    {
      path: '/auto-assign',
      name: 'auto-assign',
      component: AutoAssignView,
    },
  ],
})

export default router
