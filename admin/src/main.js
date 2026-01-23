import * as ElIcon from '@element-plus/icons-vue'
import ElementPlus from 'element-plus'
import { createApp } from 'vue'
import JsonViewer from 'vue3-json-viewer'
import App from './App.vue'
import LocationBar from './components/layout/LocationBar.vue'
import i18n from './locales/index.js'
import http from './request/index.js'
import router from './router/index.js'
import store from './stores/index.js'
import common from './utils/common.js'
import 'element-plus/dist/index.css'
import 'element-plus/theme-chalk/dark/css-vars.css'
import './assets/iconfont/iconfont.css'
import './assets/scss/style.scss'
import 'vue3-json-viewer/dist/vue3-json-viewer.css'

const app = createApp(App)
app.use(store)
app.use(router)
app.use(JsonViewer)
// 全局引入El图标
Object.keys(ElIcon).forEach((key) => {
  app.component(key, ElIcon[key])
})
app.use(ElementPlus)
app.use(i18n)
app.config.globalProperties.$api = http
app.config.globalProperties.$common = common
// 全局注册自定义组件
app.component('LocationBar', LocationBar)
app.mount('#app')

// 打印VITE_BASE_API
console.log('当前环境 VITE_BASE_API', import.meta.env.VITE_BASE_API)
