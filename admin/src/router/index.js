import {createRouter,createWebHashHistory} from "vue-router"
import {useUserStore} from "../stores/userStore.js"
import {usePermissionStore} from "../stores/permissionStore.js"
import config from './config.js'

//检查是否重复跳转
const originalPush = createRouter.prototype.push
createRouter.prototype.push = function push(location) {
	return originalPush.call(this, location).catch(err => err)
}

//创建路由实例
const router = createRouter({
  history: createWebHashHistory(),
  routes: config.routes
})

//全局路由守卫
router.beforeEach(async (to, from, next) => {
	const store = useUserStore()
    const permissionStore = usePermissionStore()
	//设置页面标题
	if (to.meta.title) {
		document.title = to.meta.title
	}

    // 尝试加载动态路由
    if (store.isLoggedIn && !permissionStore.routesLoaded) {
        await permissionStore.loadRoutes()
        // 使用 path 重新导航，避免使用 to.name (因为刷新时 to 可能匹配到了 404 路由)
        next({ path: to.path, query: to.query, hash: to.hash, replace: true })
        return
    }

	// 检测路由配置中是否有requiresAuth这个meta属性
	if (to.matched.some(record => record.meta.requiresAuth)) {
		// 判断是否已登录
		if (store.isLoggedIn) {
            // 强制修改密码
            if (store.token.forceChangePassword && to.path !== '/account/force-password') {
                next('/account/force-password')
                return
            }
			next()
			return
		}
		// 未登录则跳转到登录界面
		next('/login')
	} else {
		next()
	}
});

export default router