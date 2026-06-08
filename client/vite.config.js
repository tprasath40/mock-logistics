// vite.config.js
import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

export default defineConfig({
  plugins: [vue()],
  server: {
    port: 6173,
    proxy: {
      '/api': {
        target: 'http://localhost:5085',
        changeOrigin: true,
        secure: false,
      }
    }
  }
})
