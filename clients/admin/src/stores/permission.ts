import type { Component } from 'vue'
import type { RouteRecordRaw } from 'vue-router'
import { defineStore } from 'pinia'
import { createApi } from '@/api/client-factory'
import { MenuApi } from '@/api/generated/system'
import { getLocalizationStatus } from '../config'
import i18n from '../locales'
import router from '../router'

// 导入 pages 目录下所有的 vue 文件（懒加载，返回 () => Promise<模块>）
const modules = import.meta.glob<{ default: Component }>('../pages/**/*.vue')

/** 后端菜单节点（本模块实际消费的字段） */
export interface MenuNode {
  id?: number | null
  code?: string | null
  name?: string | null
  /** 菜单多语言 Key（可选，来自后端菜单 NameKey） */
  nameKey?: string | null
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
  /**
   * 当前用户拥有的权限码数组（按钮级权限真值来源）。
   * 与后端鉴权链路同源：由 /api/admin/identity/account/permissions 一次性下发，
   * 供 v-permission / hasPermission 消费，避免"按钮显示但接口 403"的错位。
   */
  permissions: string[]
  /**
   * 最近一次 loadRoutes 是否因会话失效（401/403）而失败。
   * 供路由守卫决定「清理登录态并跳登录页」，而不是对同一路径反复重定向。
   */
  loadRoutesUnauthorized: boolean
}

// 惰性实例化：permission 在初始模块图中，直接 createApi 会触发循环依赖
let menuApi: MenuApi | null = null
const getMenuApi = (): MenuApi => menuApi || (menuApi = createApi(MenuApi))

/** 判断异常是否为鉴权失效（401/403）：会话已无效，需要清理本地登录态 */
function isUnauthorizedError(error: unknown): boolean {
  const status = (error as { response?: { status?: number } } | undefined)?.response?.status
  return status === 401 || status === 403
}

export const usePermissionStore = defineStore('permissionStore', {
  state: (): PermissionState => ({
    menuList: [], // 菜单列表
    routesLoaded: false, // 路由是否已加载
    permissions: [], // 权限码数组（按钮级权限）
    loadRoutesUnauthorized: false,
  }),
  getters: {
    /**
     * 是否只读演示用户：仅持 view 类权限码、无任何写/执行权限。
     * 与后端 AuditorRoleClaimSeeder.ReadOnlyPagePermissions 对齐：
     * devtool:codegen / devtool:components 动作名即页面本身，语义只读，放行进只读判定。
     * 用于 v-permission 在只读演示态下「禁用而非隐藏」操作按钮（见 directives/permission.ts），
     * 让访客看到功能入口、但非只读角色行为不变。
     */
    isReadOnly: (state): boolean => state.permissions.length > 0
      && state.permissions.every(p =>
        p.endsWith(':view')
        || p.endsWith('.view')
        || p === 'system:devtool:codegen'
        || p === 'system:devtool:components'),
  },
  actions: {
    /**
     * 加载当前用户的权限码数组（幂等：已加载则直接返回）
     */
    async loadPermissions(): Promise<string[]> {
      if (this.permissions.length > 0)
        return this.permissions

      try {
        // 与菜单同源：接口复用后端 IPermissionService，避免按钮与接口权限码不一致
        const res = await getMenuApi().apiAdminIdentityAccountPermissionsGet()
        const payload = res as unknown as string[] | { data?: string[] }
        this.permissions = Array.isArray(payload) ? payload : (payload.data || [])
      }
      catch (error) {
        // 权限码加载失败不阻塞菜单渲染：降级为"无任何按钮权限"，刷新即可重试
        console.error('加载权限码失败:', error)
        this.permissions = []
      }
      return this.permissions
    },

    /** 判断是否持有指定权限码（精确匹配；兼容后端菜单过滤的星号/同源语义） */
    hasPermission(code?: string | null): boolean {
      if (!code)
        return true

      const normalized = code.trim()
      if (!normalized)
        return true

      // 与后端 PrefixStartsWith 判定对齐：完全匹配或匹配 "{code}." 前缀（旧点号历史兼容）
      return this.permissions.some(p =>
        p === normalized
        || p.startsWith(`${normalized}.`),
      )
    },

    /** 判断是否持有任意一项权限码（多个用逗号分隔字符串或数组传入） */
    hasAnyPermission(codes?: string | string[] | null): boolean {
      if (!codes)
        return true

      const list = Array.isArray(codes) ? codes : codes.split(',')
      return list.some(code => this.hasPermission(code.trim()))
    },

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
        this.loadRoutesUnauthorized = false

        // 6. 加载按钮级权限码（独立请求，失败不阻塞菜单渲染）
        await this.loadPermissions()

        return true
      }
      catch (error) {
        console.error('加载动态路由失败:', error)

        if (isUnauthorizedError(error)) {
          // 会话已失效：不置 routesLoaded（重新登录后需要再次加载），
          // 由路由守卫清理本地登录态并跳登录页。
          this.loadRoutesUnauthorized = true
          return false
        }

        // 非鉴权类失败（网络抖动 / 5xx）：本次会话不再重试，避免路由守卫
        // 对同一路径反复重定向形成死循环；同时保留登录态，不把"服务器抖动"误判成"未登录"。
        // 应用降级为「无动态菜单」，刷新页面即可重试。
        this.loadRoutesUnauthorized = false
        this.routesLoaded = true
        return false
      }
    },

    /**
     * 转换菜单数据结构
     * @param {Array} menus 原始菜单数据
     */
    transformMenus(menus: MenuNode[]): MenuTreeItem[] {
      // 多语言开关：开启时菜单名按 NameKey 翻译（词条缺失回退中文名 Name），关闭时直接用 Name
      const i18nEnabled = getLocalizationStatus().i18nEnabled
      return menus.map((menu) => {
        // 确保 routerPath 以 / 开头
        const routePath = menu.routerPath ? (menu.routerPath.startsWith('/') ? menu.routerPath : `/${menu.routerPath}`) : ''

        // 显示标题解析：开启多语言且有翻译词条 → 用 i18n；否则回退数据库中文名（Name）
        const displayName = (i18nEnabled && menu.nameKey && i18n.global.te(menu.nameKey))
          ? i18n.global.t(menu.nameKey)
          : menu.name

        const newItem: MenuTreeItem = {
          ...menu,
          text: displayName, // 显示标题（按语言解析，无 Key/无词条回退中文）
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
