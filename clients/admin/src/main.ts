import * as ElIcon from '@element-plus/icons-vue'
import ElementPlus, { ElDialog } from 'element-plus'
import { createApp } from 'vue'
import JsonViewer from 'vue3-json-viewer'
import App from './App.vue'
import { getLocalizationStatus, getPlatformConfig, loadLocalizationStatus } from './config'
import { setupDirectives } from './directives'
import i18n from './locales/index'
import http from './request/index'
import router from './router/index'
import store from './stores/index'
import { useThemeStore } from './stores/theme'
import { initClientLogging, logger } from './utils/logger'
import routerNav from './utils/router'
import { removeItem, STORAGE_KEYS } from './utils/storage'
import 'element-plus/dist/index.css'
import 'nprogress/nprogress.css'
import './assets/scss/style.scss'
import 'vue3-json-viewer/dist/vue3-json-viewer.css'

// 全局弹框约定：点击遮罩不关闭（表单防误触，需点 X / 取消 / 业务按钮才关闭）。
// 个别弹窗需要点击遮罩即关时，可显式传 :close-on-click-modal="true" 覆盖默认。
// Element Plus 类型未开放 props 默认值修改，此处为全局统一约定
ElDialog.props.closeOnClickModal.default = false

// 全局属性类型声明：$api（兼容层）与 $nav（导航工具）
declare module 'vue' {
  interface ComponentCustomProperties {
    $api: typeof http
    $nav: typeof routerNav
  }
}

const app = createApp(App)
// P1 前端日志：初始化全局异常上报（window.onerror / unhandledrejection / 页面卸载 flush）
initClientLogging()
// Vue 渲染错误兜底 → 上报统一 logger（info 为 Vue 内部错误信息）
app.config.errorHandler = (err, _instance, info) => {
  logger.error(`vue render error: ${info}`, err)
}
app.use(store)
// 应用已保存的颜色主题（须在挂载前，避免首屏闪烁；默认主题不会写入任何属性）
useThemeStore().init()
app.use(JsonViewer)
// 全局引入El图标
Object.keys(ElIcon).forEach((key) => {
  app.component(key, ElIcon[key as keyof typeof ElIcon])
})
app.use(ElementPlus)
app.use(i18n)
// 注册自定义指令（v-copy / v-permission 等，统一走 setupDirectives 循环注册）
setupDirectives(app)
app.config.globalProperties.$api = http
app.config.globalProperties.$nav = routerNav

// 全局配置中心：挂载前拉取运行时下发的 platform-config.json 合并进 configState
// （用 .then 而非顶层 await，兼容 Vite 5 默认 target 的 ES 构建）
getPlatformConfig().then(async () => {
  // 多语言开关：登录页/布局页渲染前读取（关闭态：强制默认中文并清本地偏好，隐藏 LangSwitch 在其自身判断）
  await loadLocalizationStatus()
  const localization = getLocalizationStatus()
  if (!localization.i18nEnabled) {
    // 关闭多语言：锁定默认语言（zh-CN）、清除本地英文偏好，避免首屏英文闪现后再回退。
    // defaultLanguage 走白名单校验：仅支持 i18n messages 已注册的语言，非法值回退 zh-CN，防止 App.vue elLocale 取空白屏
    const forcedLocale: 'zh-CN' | 'en-US' = localization.defaultLanguage === 'en-US' ? 'en-US' : 'zh-CN'
    i18n.global.locale.value = forcedLocale
    removeItem(STORAGE_KEYS.lang)
  }
  // 多语言开关状态已就绪后再装路由：路由初始导航会触发 loadRoutes → transformMenus，
  // 需保证 getLocalizationStatus().i18nEnabled 已从后端加载，否则菜单按 i18nEnabled=false 缓存中文快照
  app.use(router)
  app.mount('#app')
})
