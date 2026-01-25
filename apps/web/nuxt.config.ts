// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  runtimeConfig: {
    // 服务端请求 API 的地址 (Docker 内部网络或 localhost)
    // 使用 127.0.0.1 避免 Node.js 解析 localhost 为 IPv6 (::1) 导致连接超时
    apiBase: 'http://127.0.0.1:5200',
    isServer: true,
    // 客户端配置的API地址
    // 生产环境通过 Nginx 代理 /api 转发到后端
    // 开发环境通过 routeRules 代理到 localhost:5200
    public: {
      baseURL: '/api',
      timeout: 20000,
    },
  },
  vite: {
    build: { chunkSizeWarningLimit: 1600 },
    css: {
      preprocessorOptions: {
        scss: {
          additionalData: '@use "~/assets/scss/abstracts/_variables.scss" as *; @use "~/assets/scss/abstracts/_mixins.scss" as *;'
        }
      }
    }
  },
  devtools: { enabled: true },
  app: {
    head: {
      title: '简序 · Neat',
      viewport: 'width=device-width, initial-scale=1, maximum-scale=1, minimum-scale=1, user-scalable=no',
      meta: [
        { name: 'format-detection', content: 'telephone=no' },
      ],
      link: [
        { rel: 'apple-touch-icon', sizes: '180x180', href: '/favicon/apple-touch-icon.png' },
      ],
    },
  },
  modules: [
    '@element-plus/nuxt',
  ],
  routeRules: {
    // 默认首页重定向到数据精炼页面
    '/': { redirect: '/data-org/import' },
    // 开发环境代理：将 /api/** 转发到后端接口，模拟 Nginx 行为
    '/api/**': { proxy: 'http://localhost:5200/**' },
    '/account/**': { ssr: false },
  },
  nitro: {
    prerender: {
      // 禁止预渲染所有路由
      crawlLinks: false,
      failOnError: false,
    },
  },
  css: [
    'element-plus/dist/index.css',
    'element-plus/theme-chalk/display.css',
    'animate.css/animate.min.css',
    '@wangeditor/editor/dist/css/style.css',
    '~/assets/fonts/iconfont.css',
    '~/assets/scss/main.scss',
  ],
})
// Trigger restart for file structure changes
