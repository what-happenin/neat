import { resolve } from 'node:path'
import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': resolve(__dirname, 'src'), // @ 指向 src 目录
    },
  },
  css: {
    preprocessorOptions: {
      scss: {
        // 使用 Sass 现代编译 API，消除 legacy-js-api 弃用警告（将在 Sass 2.0 移除）
        api: 'modern-compiler',
      },
    },
  },
})
