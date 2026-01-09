import { createI18n } from 'vue-i18n'
import zhCN from './zh-CN'
import enUS from './en-US'

// 获取浏览器语言
const getBrowserLang = () => {
  const lang = navigator.language || navigator.userLanguage
  return lang.substr(0, 2) === 'zh' ? 'zh-CN' : 'en-US'
}

// 获取当前语言
const getLocale = () => {
  const savedLang = localStorage.getItem('app_lang')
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
    'en-US': enUS
  }
})

export default i18n
