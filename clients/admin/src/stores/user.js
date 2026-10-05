import { defineStore } from 'pinia'
import { createAuthApi } from '../api/client-factory'
import { AuthorizeApi } from '../api/generated/auth'
import http from '../request'
import router from '../router'
import { usePermissionStore } from './permission.js'

// 惰性实例化：user store 处于初始模块图中，直接 createAuthApi 会触发循环依赖
let authApi = null
const getAuthApi = () => authApi || (authApi = createAuthApi(AuthorizeApi))

export const useUserStore = defineStore('userStore', {
  state: () => {
    return {
      token: http.getToken(),
    }
  },
  getters: {
    // 判断是否登录
    isLoggedIn: (state) => {
      return !!state.token.accessToken
    },
  },
  actions: {
    // this指向state属性，推荐只读，修改使用$patch
    login(token) {
      this.token = token
      const extra = {}
      if (token.forceChangePassword) {
        extra.forceChangePassword = token.forceChangePassword
      }
      http.setToken(token.accessToken, token.refreshToken, extra)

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
    updateToken(token) {
      this.token = token
      // localStorage 已在 http.js 中更新，此处主要同步 Store 状态

      // 触发菜单重新加载 (解决 Token 过期后刷新导致菜单空白的问题)
      const permissionStore = usePermissionStore()
      permissionStore.routesLoaded = false // 重置加载状态
      permissionStore.menuList = [] // 清空现有菜单 (触发 Home 页面的 Watcher)
      permissionStore.loadRoutes().then(() => {
        // 可选：如果 Home 页面没有 Watcher，可以尝试手动触发，但推荐使用 Watcher
        // 这里不做额外操作，依赖 permissionStore 状态变化
      })
    },
    async logout() {
      // 调用后端注销接口（生成客户端，禁止手写 URL）
      try {
        await getAuthApi().apiAuthV1AuthLogoutPost()
      }
      catch (e) {
        console.error('Logout failed:', e)
      }
      this.token = {}
      http.removeToken()
      router.replace({ path: '/login' })
    },
  },
})
