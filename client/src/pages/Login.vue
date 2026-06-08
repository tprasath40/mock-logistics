<script setup>
import { loginUser } from '../composables/login'
const { loginForm, loginbtn , navigateToRegister } = loginUser()
</script>

<template>
  <div class="min-h-screen flex items-center justify-center bg-gray-50 px-4">
    <div class="bg-white shadow-xl rounded-xl w-full max-w-md p-8 space-y-6">
      <h2 class="text-2xl font-bold text-center text-gray-800">Login Logistics User</h2>

      <form @submit.prevent="loginbtn" class="space-y-4">

        <div>
          <label class="block mb-1 font-medium text-sm">Email</label>
          <input type="email" v-model="loginForm.email" class="w-full border rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300" required />
        </div>

        <div>
          <label class="block mb-1 font-medium text-sm">Password</label>
          <input type="password" v-model="loginForm.password" class="w-full border rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300" required />
        </div>


        <button type="submit" class="w-full bg-blue-600 text-white py-2 px-4 rounded-lg hover:bg-blue-700 transition">
          Login
        </button>

      </form>
        <button type="submit" @click="navigateToRegister()" class="w-full bg-blue-600 text-white py-2 px-4 rounded-lg hover:bg-blue-700 transition">
          For Register
        </button>
    </div>
  </div>
</template>



