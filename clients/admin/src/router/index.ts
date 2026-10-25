import type { RouteLocationRaw, Router } from 'vue-router'
import { createRouter, createWebHashHistory } from 'vue-router'
import i18n from '../locales'
import { usePermissionStore } from '../stores/permission'
import { useUserStore } from '../stores/user'
import config from './config'

// 重复跳转会抛出未捕获的 NavigationDuplicated，这里统一吞掉
const rawPush = createRouter.prototype.push
createRouter.prototype.push = function push(this: Router, location: RouteLocationRaw) {
  return rawPush.call(this, location).catch((err: unknown) => err)
}

const router = createRouter({
  history: createWebHashHistory(),
  routes: config.routes,
})

// 全局路由守卫：用返回值表达跳转意图
router.beforeEach(async (to) => {
  const userStore = useUserStore()
  const permissionStore = usePermissionStore()

  // document.title：优先走 i18n key（titleKey），确保切语言后浏览器标签标题跟随；无 key 时回退静态 title
  if (to.meta.titleKey) {
    document.title = i18n.global.t(to.meta.titleKey)
  }
  else if (to.meta.title) {
    document.title = to.meta.title
  }

  // 已登录但动态路由尚未装载：先装载，再按 path 重新导航
  // （刷新时 to 可能已经匹配到 404，所以不能用 to.name）
  if (userStore.isLoggedIn && !permissionStore.routesLoaded) {
    const ok = await permissionStore.loadRoutes()

    if (!ok) {
      if (permissionStore.loadRoutesUnauthorized) {
        // 会话已失效：清理本地登录态并回登录页。
        // 关键：这里**不能**再对同一个 path 重定向，否则守卫会无限空转并卡死页面。
        userStore.clearSession()
        return '/login'
      }
      // 非鉴权类失败（网络抖动 / 5xx）：loadRoutes 已置 routesLoaded=true，
      // 直接放行（应用降级为无动态菜单）。既不死循环，也不把"服务器抖动"误判成"未登录"。
      return true
    }

    return { path: to.path, query: to.query, hash: to.hash, replace: true }
  }

  // 没有命中任何路由：未登录一律回登录页，避免直接暴露 404
  if (to.matched.length === 0) {
    return '/login'
  }

  const needsAuth = to.matched.some(record => record.meta.requiresAuth)
  if (!needsAuth) {
    // 清空 Storage 后刷新动态路由页面会掉进 404，这里同样回登录页
    return to.name === '404' && !userStore.isLoggedIn ? '/login' : true
  }

  if (!userStore.isLoggedIn) {
    return '/login'
  }

  // 被要求强制改密时，除改密页外一律先跳改密页
  if (userStore.token.forceChangePassword && to.path !== '/account/force-password') {
    return '/account/force-password'
  }

  return true
})

export default router
