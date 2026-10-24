/**
 * element-plus 语言包的模块声明。
 *
 * 原因：`element-plus/dist/locale/*.mjs` 只有构建产物、没有随附 `.d.ts`，
 * 且该目录不在 `element-plus/es/locale` 的类型覆盖范围内，
 * 在 `strict: true`（noImplicitAny）下会抛 TS7016。
 *
 * 这里用 element-plus 自己的 `Language` 类型声明该路径，比 `any` 更准确；
 * 同时不改变运行期的模块身份（仍然加载 dist 产物，不切换 import 路径）。
 */
declare module 'element-plus/dist/locale/*.mjs' {
  import type { Language } from 'element-plus/es/locale'

  const lang: Language
  export default lang
}
