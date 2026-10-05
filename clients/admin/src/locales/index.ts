import { createI18n } from 'vue-i18n'
import { getItem, STORAGE_KEYS } from '../utils/storage'
import enUS from './en-US'
import zhCN from './zh-CN'

// 获取浏览器语言
function getBrowserLang(): string {
  // userLanguage 是旧版 IE 的字段，lib.dom 未声明，这里按运行期形状收窄断言
  const nav = navigator as Navigator & { userLanguage?: string }
  const lang = nav.language || nav.userLanguage
  // language 在现代浏览器始终存在；userLanguage 兜底在类型上可空，这里收窄断言（运行期值不变）
  return lang!.substr(0, 2) === 'zh' ? 'zh-CN' : 'en-US'
}

// 获取当前语言
function getLocale(): string {
  const savedLang = getItem(STORAGE_KEYS.lang)
  if (savedLang) {
    return savedLang
  }
  return getBrowserLang()
}

const i18n = createI18n({
  legacy: false, // 使用 Composition API 模式
  globalInjection: true, // 全局注入 $t 函数
  locale: getLocale(),
  fallbackLocale: 'zh-CN',
  messages: {
    'zh-CN': zhCN,
    'en-US': enUS,
  },
})

export default i18n
