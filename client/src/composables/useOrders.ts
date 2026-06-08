import { ref,onMounted } from 'vue'
import axios from '../utils/axios'

interface Order {
  customer: string
  amount: number
  status: string
  //createdAt: string
}

export function useOrders() {
  const orders = ref<Order[]>([])
  const loading = ref(false)
  const error = ref(null)

  const fetchOrders = async () => {
    loading.value = true
    try {
      const res = await axios.get('/api/order/all-orders')
      orders.value = res.data
    } catch (err:any) {
      error.value = err
      console.error("❌ Error fetching orders", err)
    } finally {
      loading.value = false
    }
  }
  onMounted(fetchOrders)


  const createOrder = async () => {
    const newOrder: Order = {
      customer: 'Customer ' + Math.floor(Math.random() * 100),
      amount: Math.floor(Math.random() * 5000) + 100,
      status: 'Pending',
      //createdAt: new Date().toLocaleString(),
    }

    const res = await axios.post('/api/order/create-order', newOrder)
    //orders.value.unshift(newOrder)
    fetchOrders()
  }

  return { orders, createOrder }
}
