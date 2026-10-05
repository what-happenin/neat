import type { Component } from 'vue'
import type { RouteRecordRaw } from 'vue-router'
import { defineStore } from 'pinia'
import { createApi } from '@/api/client-factory'
import { MenuApi } from '@/api/generated/system'
import router from '../router'

// 导入 pages 目录下所有的 vue 文件（懒加载，返回 () => Promise<模块>）
const modules = import.meta.glob<{ default: Component }>('../pages/**/*.vue')

/** 后端菜单节点（本模块实际消费的字段） */
export interface MenuNode {
  id?: number | null
  code?: string | null
  name?: string | null
  icon?: string | null
  href?: string | null
  routerPath?: string | null
  component?: string | null
  permission?: string | null
  isKeepAlive?: boolean
  children?: MenuNode[] | null
}

/** 转换后、供 UI / 路由消费的菜单节点 */
export interface MenuTreeItem extends MenuNode {
  /** 显示标题（来自 name） */
  text: string | null | undefined
  /** 归一化后的路由路径 */
  routePath: string
  /** 子节点（始终存在，便于 UI 遍历） */
  children: MenuTreeItem[]
}

/** 动态生成的路由（name 必填，便于 hasRoute 判定） */
export type DynamicRoute = RouteRecordRaw & { name: string }

interface PermissionState {
  menuList: MenuTreeItem[]
  routesLoaded: boolean
}

// 惰性实例化：permission 在初始模块图中，直接 createApi 会触发循环依赖
let menuApi: MenuApi | null = null
const getMenuApi = (): MenuApi => menuApi || (menuApi = createApi(MenuApi))

export const usePermissionStore = defineStore('permissionStore', {
  state: (): PermissionState => ({
    menuList: [], // 菜单列表
    routesLoaded: false, // 路由是否已加载
  }),
  actions: {
    /**
     * 加载动态路由
     */
    async loadRoutes(): Promise<boolean> {
      // 如果路由已加载，直接返回
      if (this.routesLoaded)
        return true

      try {
        const res = await getMenuApi().apiAdminIdentityAccountMenuGet()
        // 修复: http.ts 直接返回 response.data，所以 res 是数组。
        // 如果它被包装了，res.data 将是数组。
        // 为了稳健性，我们处理这两种情况。
        // 生成客户端把该接口返回体标注为 void，这里按运行期的两种形状收窄（判定顺序与旧代码一致）。
        const payload = res as unknown as MenuNode[] | { data?: MenuNode[] }
        const rawMenus: MenuNode[] = Array.isArray(payload) ? payload : (payload.data || [])

        // 1. 转换菜单数据 (适配 UI 和 路由生成)
        this.menuList = this.transformMenus(rawMenus)

        // 2. 生成并添加动态路由
        const dynamicRoutes = this.generateRoutes(this.menuList)

        // 3. 将路由添加到 'Home' (布局组件) 下
        dynamicRoutes.forEach((route) => {
          // 避免重复添加
          if (!router.hasRoute(route.name)) {
            router.addRoute('Home', route)
          }
        })

        // 4. 添加通配符路由 (放在最后，防止动态路由加载前匹配到 404)
        router.addRoute({
          path: '/:pathMatch(.*)*',
          name: 'NotFound',
          redirect: '/404',
        })

        // 5. 标记为已加载
        this.routesLoaded = true
        return true
      }
      catch (error) {
        console.error('加载动态路由失败:', error)
        return false
      }
    },

    /**
     * 转换菜单数据结构
     * @param {Array} menus 原始菜单数据
     */
    transformMenus(menus: MenuNode[]): MenuTreeItem[] {
      return menus.map((menu) => {
        // 确保 routerPath 以 / 开头
        const routePath = menu.routerPath ? (menu.routerPath.startsWith('/') ? menu.routerPath : `/${menu.routerPath}`) : ''

        const newItem: MenuTreeItem = {
          ...menu,
          text: menu.name, // Name 是显示标题
          icon: menu.icon,
          // 如果可用，使用 DB 中的 href (LinkUrl) 进行具体导航，否则回退到 routePath
          href: menu.href || routePath,
          // 存储 routePath 用于路由生成
          routePath,
          component: menu.component,
          children: [],
        }

        if (menu.children && menu.children.length > 0) {
          newItem.children = this.transformMenus(menu.children)
        }

        return newItem
      })
    },

    /**
     * 递归生成路由配置
     * @param {Array} menus 菜单列表
     */
    generateRoutes(menus: MenuTreeItem[]): DynamicRoute[] {
      let routes: DynamicRoute[] = []
      menus.forEach((menu) => {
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
            const route: DynamicRoute = {
              // 优先使用 routePath (动态) 进行路由定义，回退到 href
              path: menu.routePath || menu.href || '',
              name: menu.code || `route_${menu.id}`, // 使用标识(Code)作为路由名称
              component: componentLoader,
              meta: {
                title: menu.text,
                requiresAuth: true,
                icon: menu.icon,
                permission: menu.permission,
                keepAlive: menu.isKeepAlive !== false, // 默认为 true
              },
              props: true,
            }
            routes.push(route)
          }
          else {
            console.warn(`未找到组件文件: ${fullComponentPath}`)
          }
        }

        // 递归处理子菜单
        if (menu.children && menu.children.length > 0) {
          routes = routes.concat(this.generateRoutes(menu.children))
        }
      })
      return routes
    },
  },
})
