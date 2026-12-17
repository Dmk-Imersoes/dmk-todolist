import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    // Mesmo domínio para front-end e API, como em produção. Dispensa CORS.
    proxy: { '/api': 'http://localhost:5080' },
  },
})
