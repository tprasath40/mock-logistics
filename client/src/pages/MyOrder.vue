
<script setup>
import { useMyOrders } from '../composables/myorder'
import OrderCard from '../components/OrderCard.vue'
const { orders,
    isLoading,
    error,
    fetchOrders } = useMyOrders()
</script>

<template>
  <div>
    <h2 class="text-xl font-bold mb-4">📦 My Orders</h2>

    <div v-if="isLoading">Loading orders...</div>
    <div v-else-if="orders.length === 0">No orders found.</div>
    <div v-else>
      <div v-for="order in orders" :key="order.id" @click="goToDetails(order.id)" class="cursor-pointer">
        <div class="p-4 border rounded mb-2 hover:bg-gray-100">
          <p>🧾 Order ID: {{ order.id }}</p>
          <p>📅 Date: {{ new Date(order.createdAt).toLocaleDateString() }}</p>
          <p>📦 Status: {{ order.status }}</p>
          <p>💰 Amount: ₹{{ order.amount }}</p>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: ['order'],
  methods: {
    formatDate(date) {
      return new Date(date).toLocaleDateString()
    },
  },
}
</script>
