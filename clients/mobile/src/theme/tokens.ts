// 视觉 Token TS 常量（T1）：与 tokens.scss 的 CSS 变量一一对应，供 JS / 组件动态取值
// 注意：CSS 变量用于样式层，本文件用于脚本层（如图表颜色、主题计算），两者同步维护

/** 亮色 Token（默认） */
export const lightTokens = {
  brand: '#1c1c1c',
  brand2: '#3d3d3d',
  success: '#67c23a',
  warning: '#e6a23c',
  danger: '#f56c6c',
  info: '#909399',
  textMain: '#1c1c1c',
  textSub: '#666',
  textAux: '#999',
  textLight: '#c0c4cc',
  textInvert: '#fff',
  bgPage: '#f7f8fa',
  bgCard: '#ffffff',
  bgFill: '#f7f8fa',
} as const

/** 深色 Token（T2：跟随 .wot-theme-dark 的 CSS 变量） */
export const darkTokens = {
  brand: '#f2f3f5',
  brand2: '#2a2a2a',
  success: '#85ce61',
  warning: '#ebb563',
  danger: '#f78989',
  info: '#a8abb2',
  textMain: '#f2f3f5',
  textSub: '#b0b3b8',
  textAux: '#8f9399',
  textLight: '#666a70',
  textInvert: '#f2f3f5',
  bgPage: '#121212',
  bgCard: '#1e1e1e',
  bgFill: '#2a2a2a',
} as const

/** 主题模式（T2） */
export type ThemeMode = 'system' | 'light' | 'dark'

/** 主题模式文案 */
export const themeModeLabel: Record<ThemeMode, string> = {
  system: '跟随系统',
  light: '浅色',
  dark: '深色',
} as const
