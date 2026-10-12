/**
 * vue-cropper 内部 .vue 文件的声明壳。
 *
 * 原因：vue-cropper@1.1.4 的 `typings/index.d.ts` 会链式引用包内源码 `lib/index.ts`，
 * 而后者 `import VueCropper from './vue-cropper.vue'` 缺少声明文件；该文件位于 node_modules
 * 且不是 .d.ts，`skipLibCheck` 覆盖不到，在 `strict: true`（noImplicitAny）下会抛 TS7016。
 *
 * 这里只针对该文件的路径模式补声明，不使用 `declare module '*.vue'` 全局兜底，
 * 以免吞掉本项目 SFC 的类型（项目内的 .vue 应交由 Volar / vue-tsc 原生解析）。
 */
declare module '*/vue-cropper.vue' {
  import type { DefineComponent } from 'vue'

  const component: DefineComponent<object, object, any>
  export default component
}
