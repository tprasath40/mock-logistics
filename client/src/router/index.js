import { createRouter, createWebHistory } from 'vue-router'
import Register from '../pages/Register.vue'
import Login from '../pages/Login.vue'
import Dashboard from '../pages/Dashboard.vue'
import Product from '../pages/Product.vue'
import MyOrders from '../pages/MyOrder.vue'    




const routes = [
  {
    path: '/register',
    name: 'Register',
    component: Register,
  },
  {
    path: '/',
    name: 'login',
    component: Login,
  },
  {
    path: '/dashboard',
    name: 'dashboard',
    component: Dashboard,
  },
  {
    path: '/product',
    name: 'product',
    component: Product,
  },
  {
    path: '/my-orders',
    name: 'my-orders',
    component: MyOrders,
  },
  // Later add more pages like login, dashboard etc.
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
