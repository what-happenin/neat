import { defineStore } from 'pinia'
import router from '../router'
import { ManagerMenuApi } from '@/api/manager/menu.js'

// 导入 pages 目录下所有的 vue 文件
const modules = import.meta.glob('../pages/**/*.vue')

export const usePermissionStore = defineStore('permissionStore', {
    state: () => ({
        menuList: [], // 菜单列表
        routesLoaded: false // 路由是否已加载
    }),
    actions: {
        /**
         * 加载动态路由
         */
        async loadRoutes() {
            // 如果路由已加载，直接返回
            if (this.routesLoaded) return true

            try {
                const res = await ManagerMenuApi.getNavTree()
                // Fix: http.js returns response.data directly, so res is the array.
                // If it was wrapped, res.data would be the array. 
                // We handle both cases for robustness.
                const rawMenus = Array.isArray(res) ? res : (res.data || [])
                
                // 1. 转换菜单数据 (适配 UI 和 路由生成)
                this.menuList = this.transformMenus(rawMenus)
                
                // 2. 生成并添加动态路由
                const dynamicRoutes = this.generateRoutes(this.menuList)
                
                // 3. 将路由添加到 'Home' (布局组件) 下
                dynamicRoutes.forEach(route => {
                    // 避免重复添加
                    if (!router.hasRoute(route.name)) {
                        router.addRoute('Home', route)
                    }
                })
                
                // 4. 标记为已加载
                this.routesLoaded = true
                return true
            } catch (error) {
                console.error('加载动态路由失败:', error)
                return false
            }
        },

        /**
         * 转换菜单数据结构
         * @param {Array} menus 原始菜单数据
         */
        transformMenus(menus) {
            return menus.map(menu => {
                // Ensure routerPath starts with /
                const routePath = menu.routerPath ? (menu.routerPath.startsWith('/') ? menu.routerPath : '/' + menu.routerPath) : ''
                
                const newItem = {
                    ...menu,
                    text: menu.name, // Name is the display title
                    icon: menu.icon,
                    // Use href from DB (LinkUrl) if available for concrete navigation, otherwise fallback to routePath
                    href: menu.href || routePath,
                    // Store routePath for router generation
                    routePath: routePath,
                    component: menu.component,
                }
                
                if (menu.children && menu.children.length > 0) {
                    newItem.children = this.transformMenus(menu.children)
                } else {
                    newItem.children = []
                }
                
                return newItem
            })
        },

        /**
         * 递归生成路由配置
         * @param {Array} menus 菜单列表
         */
        generateRoutes(menus) {
            let routes = []
            menus.forEach(menu => {
                // 只有配置了组件路径的菜单才生成路由
                if (menu.component) {
                    // 处理组件路径 (自动处理 .vue 后缀)
                    let componentPath = menu.component
                    if (!componentPath.endsWith('.vue')) {
                        componentPath += '.vue'
                    }
                    const fullComponentPath = `../pages/${componentPath}`
                    const componentLoader = modules[fullComponentPath]
                    
                    if (componentLoader) {
                        const route = {
                            // Prefer routePath (dynamic) for route definition, fallback to href
                            path: menu.routePath || menu.href || '', 
                            name: menu.code || `route_${menu.id}`, // 使用标识(Code)作为路由名称
                            component: componentLoader,
                            meta: {
                                title: menu.text,
                                requiresAuth: true,
                                icon: menu.icon,
                                permission: menu.permission,
                                keepAlive: menu.isKeepAlive !== false // 默认为 true
                            },
                            props: true
                        }
                        routes.push(route)
                    } else {
                        console.warn(`未找到组件文件: ${fullComponentPath}`)
                    }
                }
                
                // 递归处理子菜单
                if (menu.children && menu.children.length > 0) {
                    routes = routes.concat(this.generateRoutes(menu.children))
                }
            })
            return routes
        }
    }
})
