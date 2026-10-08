import type { Directive, DirectiveBinding } from 'vue'
import { ElMessage } from 'element-plus'

/** 扩展元素的复制值（updated 时跟随指令值更新） */
export interface CopyEl extends HTMLElement {
  copyValue: string
}

/** 文本写入剪贴板（异步）：优先 Clipboard API，旧浏览器回退 document.execCommand('copy') */
async function copyToClipboard(text: string): Promise<boolean> {
  // 优先现代 Clipboard API（需 https 或 localhost）
  if (typeof navigator !== 'undefined' && navigator.clipboard?.writeText) {
    try {
      await navigator.clipboard.writeText(text)
      return true
    }
    catch {
      // 权限被拒等异常，降级到 execCommand
    }
  }
  // 降级：临时 textarea + 选择复制（同步）
  try {
    const textarea = document.createElement('textarea')
    textarea.value = text
    textarea.style.position = 'fixed'
    textarea.style.opacity = '0'
    document.body.appendChild(textarea)
    textarea.select()
    const ok = document.execCommand('copy')
    document.body.removeChild(textarea)
    return ok
  }
  catch {
    return false
  }
}

/**
 * 一键复制指令：v-copy
 *
 * 用法（默认双击复制，可传 arg 指定事件）：
 *   <el-button v-copy="'要复制的文本'">复制</el-button>
 *   <span v-copy:click="orderNo">点击复制单号</span>
 *
 * 说明：复制成功/失败给 ElMessage 提示；无值时在指令挂载时报错，避免静默失效。
 */
export const copy: Directive<CopyEl, string> = {
  mounted(el: CopyEl, binding: DirectiveBinding<string>) {
    const { value, arg } = binding
    if (!value) {
      throw new Error('[Directive: copy]: need value! Like v-copy="\'text\'"')
    }
    el.copyValue = value

    // 用 addEventListener 绑定，卸载时 Vue 自动解绑对应的原生事件监听
    const eventName = arg ?? 'dblclick'
    el.addEventListener(eventName, async () => {
      const ok = await copyToClipboard(el.copyValue)
      ok
        ? ElMessage({ message: '复制成功', type: 'success', duration: 2000 })
        : ElMessage({ message: '复制失败', type: 'error', duration: 2000 })
    })
  },
  updated(el: CopyEl, binding: DirectiveBinding<string>) {
    // 指令值变化时同步，避免复制到旧值
    el.copyValue = binding.value
  },
}
