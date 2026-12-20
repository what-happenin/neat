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
 * 与后端鉴权链路同源；但本指令只负责「非只读角色」的按钮显隐，
 * 只读演示用户（权限码全为 :view）下的按钮保持原样显示可点——
 * 权限校验完全交给后端：点击操作后由后端 403 返回正确提示（见 request/http.ts 的 403 分支）。
 *
 * 原因：演示账号（demo）下若也删除/禁用操作按钮，访客会误以为平台没有该功能；
 * 改为「按钮可见可点 + 后端 403 拦截提示」，演示价值最大化且安全由后端兜底。
 */
export const permission: Directive<HTMLElement, string | string[]> = {
  async mounted(el: HTMLElement, binding: DirectiveBinding<string | string[]>) {
    const permissionStore = usePermissionStore()

    // 确保权限码已加载（幂等：首次请求后即缓存于 store）
    await permissionStore.loadPermissions()

    const hasAccess = permissionStore.hasAnyPermission(binding.value)
    if (hasAccess) {
      return
    }

    // 只读演示用户：不删除、不禁用、不加提示，按钮保持原样可点击，
    // 操作后由后端 403 返回「您没有权限执行此操作」（避免演示站功能入口消失）。
    if (permissionStore.isReadOnly) {
      return
    }

    // 非只读角色保持原语义（无权限即移除），避免范围外按钮误显。
    el.parentNode?.removeChild(el)
  },
}
