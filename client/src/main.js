import { createApp } from 'vue'
import './style.css'
import App from './App.vue'
import './assets/tailwind.css'
import router from './router'
import Toast from 'vue-toastification'
import 'vue-toastification/dist/index.css'


const toastOptions = {
  position: 'top-right',
  timeout: 3000,
  closeOnClick: true,
  pauseOnFocusLoss: true,
  pauseOnHover: true
}


const app = createApp(App)

app.use(router)
app.use(Toast, toastOptions)

app.mount('#app')
