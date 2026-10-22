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
  build: {
    rollupOptions: {
      output: {
        // 手动分包：把大体积三方库拆成独立 chunk，降低首屏瀑布与变更缓存失效面
        manualChunks: {
          // echarts 按需引入的入口归一堆（zrender 为其内部依赖，随 echarts 自动归属，勿单列入口）
          'echarts': ['echarts', 'echarts/core', 'echarts/charts', 'echarts/components', 'echarts/renderers'],
          // element-plus 组件库 + 图标归一堆
          'element-plus': ['element-plus', '@element-plus/icons-vue'],
          // 框架运行时归一堆（视图层/路由/状态/HTTP/i18n）
          'vendor': ['vue', 'vue-router', 'pinia', 'axios', 'vue-i18n'],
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
