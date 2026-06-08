// composables/useRegisterUser.js
import { reactive } from 'vue'
import axios from 'axios'

export function useRegisterUser() {
  const form = reactive({
    name: '',
    email: '',
    password: '',
    confirmPassword: '',
    role: '',
  })

  console.log("loaded ts file")
  const submitForm = () => {
    if (form.password !== form.confirmPassword) {
      alert("Passwords don't match")
      return
    }

    const payload = {
      name: form.name,
      email: form.email,
      password: form.password,
      role: form.role,
    }

    console.log("Register Payload:", payload)

    // TODO: API call here

    axios.post('/api/auth/register', payload , {  withCredentials: true}) // 👈 auto-proxy to .NET
  .then(res => console.log('Success', res.data))
  .catch(err => console.error('Error', err))


  }

  return { form, submitForm }
}
