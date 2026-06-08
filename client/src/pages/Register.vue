<script setup>
import { useRegisterUser } from '../composables/userRegistration'
const { form, submitForm } = useRegisterUser()
</script>

<template>
  <div class="min-h-screen flex items-center justify-center bg-gray-50 px-4">
    <div class="bg-white shadow-xl rounded-xl w-full max-w-md p-8 space-y-6">
      <h2 class="text-2xl font-bold text-center text-gray-800">Create Logistics User</h2>

      <form @submit.prevent="submitForm" class="space-y-4">
        <div>
          <label class="block mb-1 font-medium text-sm">Full Name</label>
          <input type="text" v-model="form.name" class="w-full border rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300" required />
        </div>

        <div>
          <label class="block mb-1 font-medium text-sm">Email</label>
          <input type="email" v-model="form.email" class="w-full border rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300" required />
        </div>

        <div>
          <label class="block mb-1 font-medium text-sm">Password</label>
          <input type="password" v-model="form.password" class="w-full border rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300" required />
        </div>

        <div>
          <label class="block mb-1 font-medium text-sm">Confirm Password</label>
          <input type="password" v-model="form.confirmPassword" class="w-full border rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300" required />
        </div>

        <div>
          <label class="block mb-1 font-medium text-sm">Role</label>
          <select v-model="form.role" class="w-full border rounded-lg px-3 py-2 focus:outline-none focus:ring focus:ring-blue-300">
            <option value="" disabled>Select role</option>
            <option value="Admin">Admin</option>
            <option value="Manager">Manager</option>
            <option value="User">User</option>
          </select>
        </div>

        <button type="submit" class="w-full bg-blue-600 text-white py-2 px-4 rounded-lg hover:bg-blue-700 transition">
          Register
        </button>
      </form>

    </div>
  </div>
</template>



