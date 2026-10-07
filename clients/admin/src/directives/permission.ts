import type { Directive, DirectiveBinding } from 'vue'
import { usePermissionStore } from '@/stores/permission'

/**
 * 按钮级权限指令：v-permission
 *
 * 用法（无权限时移除元素）：
 *   <el-button v-permission="'identity:user:add'">新增</el-button>
 *   <el-button v-permission="['identity:user:add', 'identity:user:edit']">增或改</el-button>
 *
 * 判定依赖 permission store 的 permissions（由 loadRoutes 一并加载），
 * 与后端鉴权链路同源：按钮显示与否与接口 403 不会错位。
 */
export const permission: Directive<HTMLElement, string | string[]> = {
  async mounted(el: HTMLElement, binding: DirectiveBinding<string | string[]>) {
    const permissionStore = usePermissionStore()

    // 确保权限码已加载（幂等：首次请求后即缓存于 store）
    await permissionStore.loadPermissions()

    const hasAccess = permissionStore.hasAnyPermission(binding.value)
    if (!hasAccess) {
      el.parentNode?.removeChild(el)
    }
  },
}
