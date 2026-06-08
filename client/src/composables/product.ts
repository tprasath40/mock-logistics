import { ref, onMounted } from 'vue'
import axios from '../utils/axios'
import { useToast } from 'vue-toastification'


interface Product {
  id: number
  name: string
  price: number
  stock: number
  category: string
}
export function useProducts() {
const toast = useToast()
toast.success("Product loaded successfully")

const products = ref<Product[]>([])
const isLoading = ref(true)
const error = ref('')

const fetchProducts = async () => {
  try {
    const response = await axios.get('api/product/all') 
    products.value = response.data
  } catch (err: any) {
    error.value = 'Failed to load products'
    console.error(err)
  } finally {
    isLoading.value = false
  }
}

onMounted(fetchProducts)

const handleOrder = async (product: Product) => {
  const units = prompt(`How many units of "${product.name}"?`, "1")
  const quantity = parseInt(units || "0")

  if (isNaN(quantity) || quantity <= 0) {
    alert("❌ Invalid quantity")
    return
  }

  try {
    const payload = {
      customer: "Customer", // or pull from user context
      amount: product.price * quantity,
      status: "pending",
      productID: product.id,
      units: quantity
    }

    const res = await axios.post('/api/order/create-order', payload)
    toast.success("✅ Order placed successfully!") // Optional

    // Optimistically update stock on UI
    product.stock -= quantity

  } catch (err: any) {
    toast.error("❌ Failed to place order")
    console.error("Order Error:", err)
  }
}

return {
    products,
    isLoading,
    error,
    fetchProducts,
    handleOrder
  }
}