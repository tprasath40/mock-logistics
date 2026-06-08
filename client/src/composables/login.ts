// composables/useRegisterUser.js
import { reactive } from 'vue'
import axios from '../utils/axios'
import { useRouter } from 'vue-router'

export function loginUser() {
  const loginForm = reactive({
    email: '',
    password: '',
  })
const router = useRouter()

  console.log("loaded lgoin ts file")
  const loginbtn = async () => {
    const payload = {
      email: loginForm.email,
      password: loginForm.password,
    }

    console.log("login Payload:", payload)

    // TODO: API call here
const res = await axios.post('/api/auth/login', payload)
    console.log("🚀 ~ loginbtn ~ res:", res)
    localStorage.setItem('token', res.data.accessToken)
    router.push('/dashboard') // 👈 navigate here

  }

  const navigateToRegister = () => {
    router.push('/register') // 👈 navigate here
  }

  return { loginForm, loginbtn, navigateToRegister }
}
