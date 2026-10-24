import type { App, Directive } from 'vue'
import { copy } from './copy'
import { permission } from './permission'

/**
 * 自定义指令统一注册入口。
 *
 * 新增指令时：在下方 directives 对象加一项，main.ts 无需再改（自动循环注册）。
 * 命名统一 kebab-case（v-copy / v-permission），与 Vue 模板写法一致。
 */
const directives: Record<string, Directive> = {
  copy,
  permission,
}

/** 批量注册全部指令到 app */
export function setupDirectives(app: App): void {
  for (const [name, directive] of Object.entries(directives)) {
    app.directive(name, directive)
  }
}
