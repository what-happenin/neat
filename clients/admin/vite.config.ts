import { resolve } from 'node:path'
import vue from '@vitejs/plugin-vue'
import { defineConfig } from 'vite'

const proxyTarget = process.env.VITE_PROXY_TARGET || 'http://localhost:5200'

// https://vitejs.dev/config/
export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': resolve(__dirname, 'src'), // @ 指向 src 目录
    },
  },
  server: {
    // 开发期同源代理：前端请求 /api/* 转发到后端，避免浏览器跨域拦截
    // （.env.development 的 VITE_BASE_API 留空即同源，见 public/config.js 的前缀契约）
    proxy: {
      '/api': {
        target: proxyTarget,
        changeOrigin: true,
      },
      // devtool（接口文档 / 任务调度）的后端页面地址也走同源代理：
      // VITE_BASE_API 为空串时 getBaseApi() 返回空，页面用 window.open 直接拼 /swagger、/admin/hangfire，
      // 不加这两条会被前端 SPA 路由吞掉跳到登录页（后端 Swagger/Hangfire 本身只在开发环境使用，生产不涉及）。
      '/swagger': {
        target: proxyTarget,
        changeOrigin: true,
      },
      '/admin/hangfire': {
        target: proxyTarget,
        changeOrigin: true,
      },
    },
  },
  build: {
    // 当前已把重型依赖拆成稳定 chunk；剩余大包主要是有意保留的 vendor / element-plus / echarts，
    // 因此把阈值调到更贴近本项目体量，避免构建期长期输出“已知且不可操作”的噪音 warning。
    chunkSizeWarningLimit: 1800,
    rollupOptions: {
      output: {
        // 手动分包：把大体积三方库拆成独立 chunk，降低首屏瀑布与变更缓存失效面。
        // geo JSON 单独拆包，避免在线监控页把地图数据裹进业务 chunk，持续触发超大块告警。
        manualChunks(id) {
          if (id.includes('/src/assets/geo/')) {
            return 'geo-maps'
          }

          if (id.includes('/node_modules/echarts/')) {
            return 'echarts'
          }

          if (id.includes('/node_modules/element-plus/') || id.includes('@element-plus/icons-vue')) {
            return 'element-plus'
          }

          if (
            id.includes('/node_modules/vue/')
            || id.includes('/node_modules/vue-router/')
            || id.includes('/node_modules/pinia/')
            || id.includes('/node_modules/axios/')
            || id.includes('/node_modules/vue-i18n/')
          ) {
            return 'vendor'
          }

          if (id.includes('/node_modules/@wangeditor/')) {
            return 'editor'
          }
        },
      },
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
