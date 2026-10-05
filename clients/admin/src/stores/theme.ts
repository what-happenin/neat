import { defineStore } from 'pinia'
import { getItem, setItem, STORAGE_KEYS } from '../utils/storage'

/** 持久化键名（index.html 的首屏防闪烁脚本也用这个键，改名需同步） */
export const THEME_STORAGE_KEY = STORAGE_KEYS.theme

/** 默认主题：不写 data-theme 属性，直接复用 _variables.scss 的 :root 定义 */
export const DEFAULT_THEME = 'classic-black'

/** 可选主题色条目 */
export interface ThemePreset {
  key: string
  i18nKey: string
  color: string
}

/**
 * 可选主题色。
 * 这里只放界面色板需要的信息；完整色阶（primary + light-3/5/7/8/9 + dark-2）
 * 定义在 src/assets/scss/utils/_variables.scss 的 html[data-theme='xxx'] 中。
 */
export const THEME_PRESETS: ThemePreset[] = [
  { key: 'classic-black', i18nKey: 'theme.classicBlack', color: '#1c1c1c' },
  // 以下色值取自 Element Plus 的标准色，但界面上不出现品牌名，统一用中文色名
  { key: 'element-blue', i18nKey: 'theme.blue', color: '#409EFF' },
  { key: 'element-green', i18nKey: 'theme.green', color: '#67C23A' },
  { key: 'element-orange', i18nKey: 'theme.orange', color: '#E6A23C' },
  { key: 'element-red', i18nKey: 'theme.red', color: '#F56C6C' },
  { key: 'element-gray', i18nKey: 'theme.gray', color: '#909399' },
]

const VALID_KEYS: string[] = THEME_PRESETS.map(item => item.key)

/** 读取本地保存的主题，非法值回退默认 */
function readSavedTheme(): string {
  const saved = getItem(THEME_STORAGE_KEY)
  return saved !== null && VALID_KEYS.includes(saved) ? saved : DEFAULT_THEME
}

/** 把主题写到根元素，返回实际生效的主题 key */
function applyToDocument(key: string): string {
  const themeKey = VALID_KEYS.includes(key) ? key : DEFAULT_THEME
  if (themeKey === DEFAULT_THEME) {
    document.documentElement.removeAttribute('data-theme')
  }
  else {
    document.documentElement.setAttribute('data-theme', themeKey)
  }
  return themeKey
}

interface ThemeState {
  current: string
}

export const useThemeStore = defineStore('theme', {
  state: (): ThemeState => ({
    current: DEFAULT_THEME,
  }),
  getters: {
    activeColor: (state): string => {
      const hit = THEME_PRESETS.find(item => item.key === state.current)
      return (hit || THEME_PRESETS[0]).color
    },
  },
  actions: {
    /** 应用本地偏好，须在 app.mount 之前调用，避免首屏跳动 */
    init() {
      this.current = applyToDocument(readSavedTheme())
    },

    /** 切换主题并持久化 */
    setTheme(key: string) {
      this.current = applyToDocument(key)
      setItem(THEME_STORAGE_KEY, this.current)
    },
  },
})
