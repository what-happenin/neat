/**
 * @wangeditor/editor-for-vue 模块类型壳。
 *
 * 原因：该包 package.json 的 "exports" 只映射了运行时产物、未声明 "types" 条件，
 * 在 `moduleResolution: bundler` 下 TypeScript 无法定位到包内已有的
 * `dist/src/index.d.ts`，会导致 Editor.vue 报 TS7016。
 *
 * 这里按包内真实声明（`dist/src/components/Editor.vue.d.ts` / `Toolbar.vue.d.ts`）
 * 复刻 props 与事件，避免使用 `any`；运行期模块身份不变（仍加载包自身产物）。
 */
declare module '@wangeditor/editor-for-vue' {
  import type { IDomEditor, IEditorConfig, IToolbarConfig } from '@wangeditor/editor'
  import type { DefineComponent } from 'vue'

  /** Editor 组件 props（与包内真实声明一致） */
  interface WangeditorEditorProps {
    /** 编辑器模式 */
    mode?: string
    /** 编辑器默认配置 */
    defaultConfig?: Partial<IEditorConfig>
    /** 绑定值（HTML 字符串） */
    modelValue?: string
  }

  /** Toolbar 组件 props（与包内真实声明一致） */
  interface WangeditorToolbarProps {
    /** 编辑器实例 */
    editor?: IDomEditor
    /** 编辑器模式 */
    mode?: string
    /** 工具栏默认配置 */
    defaultConfig?: Partial<IToolbarConfig>
  }

  /** 组件事件（包内以宽松 Record<string, any> 声明，此处用 unknown 收窄以禁用 any） */
  type WangeditorEmits = Record<string, (...args: unknown[]) => void>

  export const Editor: DefineComponent<WangeditorEditorProps, object, object, object, object, object, object, WangeditorEmits>
  export const Toolbar: DefineComponent<WangeditorToolbarProps, object, object, object, object, object, object, WangeditorEmits>
}
