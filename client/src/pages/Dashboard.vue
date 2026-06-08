<script setup>
import { useOrders } from '../composables/useOrders'

const { orders, createOrder } = useOrders()
</script>

<template>
  <div class="p-8">
    <h2 class="text-2xl font-bold mb-4">Dashboard – Logistics</h2>

    <!-- Create Order Button -->
    <button @click="createOrder"
            class="bg-green-600 text-white px-4 py-2 rounded hover:bg-green-700 mb-6">
      Create Random Order
    </button>

    <!-- Order History Table -->
    <div class="overflow-x-auto">
      <table class="min-w-full border text-sm">
        <thead class="bg-gray-100">
          <tr>
            <th class="border px-4 py-2 text-left">Order ID</th>
            <th class="border px-4 py-2 text-left">Customer</th>
            <th class="border px-4 py-2 text-left">Amount</th>
            <th class="border px-4 py-2 text-left">Status</th>
            <th class="border px-4 py-2 text-left">Created At</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="order in orders" :key="order.id">
            <td class="border px-4 py-2">{{ order.id }}</td>
            <td class="border px-4 py-2">{{ order.customer }}</td>
            <td class="border px-4 py-2">₹{{ order.amount }}</td>
            <td class="border px-4 py-2">{{ order.status }}</td>
            <td class="border px-4 py-2">{{ order.createdAt }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>
