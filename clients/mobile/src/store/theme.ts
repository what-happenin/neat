// 主题 Store（T2 深色模式：跟随系统 + 手动三态）
import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { ThemeMode } from '@/theme/tokens'

/** 系统深色是否生效（H5 matchMedia / 小程序 uni.getSystemInfoSync） */
function systemPrefersDark(): boolean {
  // #ifdef H5
  if (typeof window !== 'undefined' && window.matchMedia) {
    return window.matchMedia('(prefers-color-scheme: dark)').matches
  }
  // #endif
  // #ifndef H5
  try {
    const info = uni.getSystemInfoSync()
    return info.theme === 'dark'
  }
  catch {
    return false
  }
  // #endif
}

export const useThemeStore = defineStore(
  'theme',
  () => {
    /** 模式：system 跟随系统 / light 浅色 / dark 深色 */
    const mode = ref<ThemeMode>('system')
    /** 当前实际是否深色（mode + 系统结果合成） */
    const isDark = ref(systemPrefersDark())

    /** 按 mode + 系统偏好计算实际深色态，写入 class 与 isDark */
    function apply() {
      const dark = mode.value === 'dark' || (mode.value === 'system' && systemPrefersDark())
      isDark.value = dark
      // uni-app 平台：H5 用 documentElement，小程序用 page 无需 class（由 config 内联变量控制）
      // #ifdef H5
      if (typeof document !== 'undefined') {
        const root = document.documentElement
        root.classList.toggle('wot-theme-dark', dark)
        root.classList.toggle('wot-theme-light', !dark)
        // 允许业务页用 [data-theme] 选择器
        root.setAttribute('data-theme', dark ? 'dark' : 'light')
      }
      // #endif
      // 顶部导航条（H5 原生 uni-page-head / 小程序原生导航）同步背景与文字色
      uni.setNavigationBarColor({
        frontColor: dark ? '#f2f3f5' : '#1c1c1c',
        backgroundColor: dark ? '#1e1e1e' : '#ffffff',
      })
    }

    /** 切换模式（'+change' 由设置页调用） */
    function setMode(val: ThemeMode) {
      mode.value = val
      apply()
    }

    /** 监听系统主题变化（App onLaunch 调用一次；H5 监听，小程序无事件回退手动） */
    function watchSystem() {
      // #ifdef H5
      if (typeof window !== 'undefined' && window.matchMedia) {
        const mq = window.matchMedia('(prefers-color-scheme: dark)')
        const handler = () => {
          if (mode.value === 'system')
            apply()
        }
        if (typeof mq.addEventListener === 'function')
          mq.addEventListener('change', handler)
      }
      // #endif
    }

    /** 初始化：应用已持久化的模式 + 监听系统 */
    function init() {
      apply()
      watchSystem()
    }

    return { mode, isDark, apply, setMode, init }
  },
  {
    persist: true,
  },
)
