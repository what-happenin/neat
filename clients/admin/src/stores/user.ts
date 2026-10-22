import type { MenuTreeItem } from './permission'
import { defineStore } from 'pinia'
import { createAuthApi } from '../api/client-factory'
import { AuthorizeApi } from '../api/generated/auth'
import http from '../request'
import router from '../router'
import { usePermissionStore } from './permission'

/** 用户令牌（后端返回体，字段可缺失；额外字段透传） */
export interface UserToken {
  accessToken?: string | null
  refreshToken?: string | null
  forceChangePassword?: boolean
  [key: string]: unknown
}

interface UserState {
  token: UserToken
}

// 惰性实例化：user store 处于初始模块图中，直接 createAuthApi 会触发循环依赖
let authApi: AuthorizeApi | null = null
const getAuthApi = (): AuthorizeApi => authApi || (authApi = createAuthApi(AuthorizeApi))

export const useUserStore = defineStore('userStore', {
  state: (): UserState => {
    return {
      // 无令牌时 getToken() 返回 null，这里兜底为空对象（isLoggedIn 依据 accessToken 判断）
      token: http.getToken() ?? {},
    }
  },
  getters: {
    // 判断是否登录
    isLoggedIn: (state): boolean => {
      return !!state.token.accessToken
    },
  },
  actions: {
    // this指向state属性，推荐只读，修改使用$patch
    login(token: UserToken) {
      this.token = token
      const extra: Record<string, unknown> = {}
      if (token.forceChangePassword) {
        extra.forceChangePassword = token.forceChangePassword
      }
      // accessToken/refreshToken 允许缺失，旧代码原样透传，这里收窄断言但不改运行期值
      http.setToken(token.accessToken!, token.refreshToken!, extra)

      if (token.forceChangePassword) {
        router.push({ path: '/identity/password' })
      }
      else {
        router.push({ path: '/' })
      }
    },
    /**
     * 更新 Token (仅更新状态，不跳转)
     * 用于 Token 自动刷新场景
     */
    updateToken(token: UserToken) {
      this.token = token
      // localStorage 已在 http.ts 中更新，此处主要同步 Store 状态

      // 触发菜单重新加载 (解决 Token 过期后刷新导致菜单空白的问题)
      const permissionStore = usePermissionStore()
      permissionStore.routesLoaded = false // 重置加载状态
      permissionStore.menuList = [] // 清空现有菜单 (触发 Home 页面的 Watcher)
      permissionStore.loadRoutes().then(() => {
        // 可选：如果 Home 页面没有 Watcher，可以尝试手动触发，但推荐使用 Watcher
        // 这里不做额外操作，依赖 permissionStore 状态变化
      })
    },
    /**
     * 仅清理本地登录态：不发请求、不跳转。
     * 场景：会话已失效时由路由守卫调用（守卫里不应做异步请求与跳转）
     */
    clearSession() {
      this.token = {}
      http.removeToken()
      // 清空权限缓存与动态路由，避免「登出后切换账号」残留上一用户的菜单/按钮权限（真实缺陷修复）
      // 注意：resetPermissionCache 是模块级函数（options API 不支持 private action），
      // 不能用 this.resetPermissionCache() 调用——this 指向 store 实例，会抛 TypeError 中断 clearSession，
      // 导致登出不跳转登录页、切换账号残留旧菜单。
      resetPermissionCache()
    },
    /**
     * 本地失效登录态并跳登录页：**不调用后端登出接口**。
     * 场景：令牌已过期 / 刷新失败 / 已被踢出——此时服务端无需额外动作，
     * 而后端 logout 是「全账号级踢出」（吊销该账号全部会话），误调用会把该账号
     * 在其它浏览器上的登录一起踢下线。
     */
    expireSession() {
      this.clearSession()
      router.replace({ path: '/login' })
    },
    async logout() {
      // 调用后端注销接口（生成客户端，禁止手写 URL）
      try {
        await getAuthApi().apiAuthV1AuthLogoutPost()
      }
      catch (e) {
        console.error('Logout failed:', e)
      }
      this.clearSession()
      router.replace({ path: '/login' })
    },
  },
})

/**
 * 重置权限缓存：清空菜单/权限码状态，并移除 loadRoutes 按上次用户菜单动态注册的路由。
 * 必须随 clearSession 执行，否则「登出 → 登录另一账号」时：
 *   1. permissionStore.routesLoaded 仍为 true → loadRoutes 直接返回旧菜单；
 *   2. 上一用户的动态路由仍在路由表中，新用户能看到不该看的菜单。
 * @remarks 动态路由 name 取自菜单 code（generateRoutes），展平 menuList 即可完整移除；
 *          静态路由（Home/Login/404）不受影响。
 */
function resetPermissionCache() {
  const permissionStore = usePermissionStore()
  const collectCodes = (menus: MenuTreeItem[]): string[] => {
    const codes: string[] = []
    const walk = (list: MenuTreeItem[]) => {
      list.forEach((menu) => {
        if (menu.code)
          codes.push(menu.code)
        if (menu.children?.length)
          walk(menu.children)
      })
    }
    walk(menus)
    return codes
  }
  collectCodes(permissionStore.menuList).forEach((code) => {
    if (router.hasRoute(code))
      router.removeRoute(code)
  })
  permissionStore.$reset()
}
