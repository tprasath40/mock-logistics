// composables/useMyOrders.ts
import { ref, onMounted } from 'vue'
import axios from '../utils/axios'
import { useToast } from 'vue-toastification'

interface Order {
  id: number
  createdAt: string
  status: string
  amount: number
  // Add more fields if needed
}

export function useMyOrders() {
  const toast = useToast()

  const orders = ref<Order[]>([])
  const isLoading = ref(true)
  const error = ref('')

  const fetchOrders = async () => {
    try {
      const token = localStorage.getItem('token')
      const res = await axios.get('/api/order/my-orders?PageNum=1&PageSize=10', {
        headers: { Authorization: `Bearer ${token}` },
      })
      orders.value = res.data
      toast.success('📦 Orders loaded successfully')
    } catch (err: any) {
      error.value = '❌ Failed to load orders'
      toast.error(error.value)
      console.error(err)
    } finally {
      isLoading.value = false
    }
  }

  onMounted(fetchOrders)

  return {
    orders,
    isLoading,
    error,
    fetchOrders
  }
}
