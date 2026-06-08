<script setup>
import { useProducts } from "../composables/product";
const { products, isLoading, error,handleOrder } = useProducts();
</script>

<template>
  <div class="p-6">
    <h1 class="text-2xl font-bold mb-4">🛍️ Product List</h1>

    <div v-if="isLoading" class="text-blue-500">Loading products...</div>
    <div v-if="error" class="text-red-500">{{ error }}</div>

    <div
      v-if="products.length"
      class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6"
    >
      <div
        v-for="product in products"
        :key="product.id"
        class="border p-4 rounded-xl shadow-md hover:shadow-lg transition"
      >
        <h2 class="text-xl font-semibold">{{ product.name }}</h2>
        <p class="text-gray-700">💰 ₹{{ product.price }}</p>
        <p class="text-gray-500">🧮 Stock: {{ product.stock }}</p>
        <p class="text-sm italic text-blue-400">{{ product.category }}</p>
<button
  class="bg-blue-600 text-white rounded px-4 py-2 mt-2"
  @click="handleOrder(product)"
>
  Order Now
</button>
      </div>
    </div>
  </div>
</template>
