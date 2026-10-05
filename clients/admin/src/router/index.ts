import type { RouteLocationRaw, Router } from 'vue-router'
import { createRouter, createWebHashHistory } from 'vue-router'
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

  if (to.meta.title) {
    document.title = to.meta.title
  }

  // 已登录但动态路由尚未装载：先装载，再按 path 重新导航
  // （刷新时 to 可能已经匹配到 404，所以不能用 to.name）
  if (userStore.isLoggedIn && !permissionStore.routesLoaded) {
    await permissionStore.loadRoutes()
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
