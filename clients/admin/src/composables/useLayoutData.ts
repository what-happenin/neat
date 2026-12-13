import type { Component } from 'vue'
import type { RouteLocationNormalizedLoaded } from 'vue-router'
import type { MenuTreeItem } from '../stores/permission'
import type { SiteBaseConfig } from '@/api/generated/system'
import type { MenuNode } from '@/components/control/TreeMenu.vue'
import { useWindowSize } from '@vueuse/core'
import { computed, defineComponent, h, markRaw, nextTick, reactive, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRoute } from 'vue-router'
import { createApi } from '@/api/client-factory'
import { ConfigApi, IdentityUserApi } from '@/api/generated/system'
import { useLayoutBreadcrumbs } from '@/composables/useBreadcrumbs'
import router from '../router'
import { usePermissionStore } from '../stores/permission'
import { HOME_TAB_KEY, HOME_TAB_NAME, useTabsStore } from '../stores/tabs'
import { THEME_PRESETS, useThemeStore } from '../stores/theme'
import { useUserStore } from '../stores/user'

/** 生成客户端把响应体标注为 void，运行时 http 拦截器返回完整 AxiosResponse；此处按实际形状收窄 */
interface ApiResponse<T> { data: T }

/**
 * 站点基础配置（生成类型扩展）：补充生成代码里暂无的公安备案号字段。
 * generated 目录禁止手改（红线），生成产物的新字段在此用扩展类型承接。
 */
export interface SiteBaseConfigExt extends SiteBaseConfig {
  /** 公安备案号（格式：浙公网安备XXXXXXXXXXXX号） */
  webGonganRecord?: string | null
  /** 后台公告跑马灯总开关 */
  webAnnouncementEnabled?: boolean | null
}

/** 当前管理员信息（接口返回字段，允许缺失） */
export interface AdminInfo {
  lastLoginTime?: string
  lastLoginIp?: string
  createdTime?: string
  avatar?: string
  userName?: string
}

interface LayoutDatas {
  isCollapse: boolean
  menuLoading: boolean
  screenWidth: number
  enableAnimation: boolean
  listData: MenuNode[]
  config: SiteBaseConfigExt
  adminInfo: AdminInfo
}

/** 折叠状态持久化 key（本地存储；窄屏自动折叠视为临时态，不覆盖此偏好） */
const COLLAPSE_STORAGE_KEY = 'sidebarCollapsed'

/** 读取手动折叠偏好（无记录取默认展开） */
function readCollapsePreference(): boolean {
  const v = localStorage.getItem(COLLAPSE_STORAGE_KEY)
  return v === '1'
}

/** 写入手动折叠偏好 */
function writeCollapsePreference(collapsed: boolean) {
  localStorage.setItem(COLLAPSE_STORAGE_KEY, collapsed ? '1' : '0')
}

const routeViewWrappers = new Map<string, Component>()

function createRouteViewWrapper(routeName: string): Component {
  const existing = routeViewWrappers.get(routeName)
  if (existing)
    return existing

  const wrapper = markRaw(defineComponent({
    name: routeName,
    inheritAttrs: false,
    props: {
      component: {
        type: [Object, Function],
        required: true,
      },
    },
    setup(props, { attrs, slots }) {
      return () => h(props.component as Component, attrs, slots)
    },
  }))

  routeViewWrappers.set(routeName, wrapper)
  return wrapper
}

function flattenMenus(menus: MenuTreeItem[]): MenuTreeItem[] {
  return menus.flatMap(menu => [menu, ...flattenMenus(menu.children || [])])
}

/**
 * 基础布局（BasicLayout）的数据与业务逻辑。
 * 从原 `pages/home/index.vue` 提取，职责：加载动态菜单、站点配置、管理员信息，
 * 并监听窗口宽度折叠侧栏、Token 刷新后重载菜单。纯布局骨架见 `layouts/BasicLayout.vue`。
 */
export function useLayoutData() {
  const userStore = useUserStore()
  const permissionStore = usePermissionStore()
  const themeStore = useThemeStore()
  const tabsStore = useTabsStore()
  const themePresets = THEME_PRESETS
  const route = useRoute()
  const { t, te, locale } = useI18n()
  const { width } = useWindowSize()

  const configApi = createApi(ConfigApi)
  const identityUserApi = createApi(IdentityUserApi)

  const datas = reactive<LayoutDatas>({
    // 初始折叠状态：优先恢复用户手动偏好；正常桌面（宽屏）默认展开
    isCollapse: readCollapsePreference(),
    menuLoading: false,
    screenWidth: width.value,
    enableAnimation: true,
    listData: [],
    config: {
      webName: '',
      webUrl: '',
      webCompany: '',
      webVersion: '',
      webTel: '',
      webLogo: '',
      webIcpRecord: '',
      webGonganRecord: '',
      webAnnouncementEnabled: true,
    },
    adminInfo: {
      lastLoginTime: '',
      lastLoginIp: '',
      createdTime: '',
    },
  })

  /*
   * 菜单 store 的条目与 TreeMenu 组件的 MenuNode 结构一致，仅可选性标注不同，
   * 这里统一收窄（仅编译期断言，运行期值不变）。
   */
  function toMenuNodes(list: MenuTreeItem[]): MenuNode[] {
    return list as unknown as MenuNode[]
  }

  const breadcrumbs = useLayoutBreadcrumbs()
  const flatMenus = computed(() => flattenMenus(permissionStore.menuList))
  const refreshingRouteNames = reactive<Record<string, boolean>>({})
  const cacheNames = computed(() => tabsStore.cacheNames.filter(name => !refreshingRouteNames[name]))
  const activeTabKey = computed(() => tabsStore.activeKey)

  function resolveMenuTitle(menu: MenuTreeItem) {
    if (menu.nameKey && te(menu.nameKey))
      return t(menu.nameKey)

    return menu.text || menu.name || ''
  }

  function resolveRouteTitle(routeName: string) {
    const menu = flatMenus.value.find(item => item.code === routeName)
    if (menu)
      return resolveMenuTitle(menu)

    const matched = router.getRoutes().find(item => String(item.name || '') === routeName)
    if (matched?.meta.titleKey && te(String(matched.meta.titleKey)))
      return t(String(matched.meta.titleKey))

    return String(matched?.meta.title || routeName)
  }

  const layoutTabs = computed(() => tabsStore.items.map(tab => ({
    key: tab.key,
    routeName: tab.routeName,
    path: tab.path,
    title: resolveRouteTitle(tab.routeName),
    icon: flatMenus.value.find(item => item.code === tab.routeName)?.icon
      || router.getRoutes().find(item => String(item.name || '') === tab.routeName)?.meta.icon
      || null,
    closable: !tab.affix,
  })))

  // 监听窗口大小自动折叠菜单（窄屏自动折叠视为临时态，不覆盖用户手动偏好）
  watch(width, (val) => {
    datas.screenWidth = val
    // 窄屏(<800)自动折叠：只临时折叠，不改手动偏好
    if (val < 800) {
      datas.isCollapse = true
    }
    else {
      // 拉宽后恢复用户手动偏好（折叠 or 展开）
      datas.isCollapse = readCollapsePreference()
    }
  }, { immediate: true })

  // 手动切换折叠：写入手动偏好（顶栏折叠按钮调用；窄屏自动折叠不触发此方法）
  function toggleCollapse() {
    datas.isCollapse = !datas.isCollapse
    writeCollapsePreference(datas.isCollapse)
  }

  // 监听菜单数据变化 (解决 Token 刷新后菜单空白的问题)
  watch(() => permissionStore.menuList, (val) => {
    if (val && val.length > 0) {
      datas.listData = toMenuNodes(val)
    }
  })

  // 切换主题色（写入根元素属性并持久化）
  function handleThemeChange(key: string) {
    themeStore.setTheme(key)
  }

  function shouldTrackRoute(currentRoute: RouteLocationNormalizedLoaded) {
    return currentRoute.meta.requiresAuth !== false && !!currentRoute.name
  }

  function shouldKeepAlive(currentRoute: RouteLocationNormalizedLoaded) {
    const routeName = String(currentRoute.name || '')
    return !!routeName && currentRoute.meta.keepAlive !== false && tabsStore.isCached(routeName)
  }

  function resolveRouteView(routeName: string) {
    return createRouteViewWrapper(routeName)
  }

  function getViewKey(currentRoute: RouteLocationNormalizedLoaded) {
    return `${currentRoute.fullPath}:${tabsStore.getRefreshKey(currentRoute.fullPath)}`
  }

  function getPlainViewKey(currentRoute: RouteLocationNormalizedLoaded) {
    return currentRoute.fullPath
  }

  async function navigateToTab(key: string) {
    const target = tabsStore.getTab(key)
    if (!target)
      return

    tabsStore.setActive(key)
    await router.push(target.fullPath)
  }

  function findTabIndex(key: string) {
    return tabsStore.items.findIndex(item => item.key === key)
  }

  async function closeTab(key: string) {
    const target = tabsStore.getTab(key)
    if (!target || target.affix)
      return

    const isCurrent = tabsStore.activeKey === key
    const currentIndex = findTabIndex(key)
    const fallback = tabsStore.items[currentIndex + 1]
      || tabsStore.items[currentIndex - 1]
      || tabsStore.getTab(HOME_TAB_NAME)

    tabsStore.removeTab(key)

    if (isCurrent && fallback)
      await navigateToTab(fallback.key)
  }

  async function closeOtherTabs(key: string) {
    tabsStore.closeOthers(key)
    await navigateToTab(key)
  }

  async function closeAllTabs() {
    tabsStore.closeAll()
    await navigateToTab(HOME_TAB_KEY)
  }

  async function refreshTab(key: string) {
    const target = tabsStore.getTab(key)
    if (!target)
      return

    refreshingRouteNames[target.routeName] = true
    await nextTick()
    tabsStore.bumpRefreshKey(key)
    delete refreshingRouteNames[target.routeName]
  }

  // 加载目录
  async function loadMenu() {
    datas.menuLoading = true
    try {
      if (permissionStore.menuList && permissionStore.menuList.length > 0) {
        datas.listData = toMenuNodes(permissionStore.menuList)
      }
      else {
        await permissionStore.loadRoutes()
        datas.listData = toMenuNodes(permissionStore.menuList)
      }
    }
    catch (e) {
      console.error(e)
      datas.listData = []
    }
    finally {
      datas.menuLoading = false
    }
  }

  // 初始化数据：加载菜单 + 站点配置 + 管理员信息（任一项失败不阻断布局渲染，提示由 http 层统一处理）
  async function initData() {
    await loadMenu()
    try {
      const res = await configApi.apiAdminSystemConfigSiteBaseGet()
      datas.config = (res as unknown as ApiResponse<SiteBaseConfig>).data
    }
    catch {
      // 无权限或接口异常时不阻断布局渲染（提示由 http.js 统一处理）
    }
    try {
      const res = await identityUserApi.apiAdminIdentityAccountInfoGet()
      datas.adminInfo = (res as unknown as ApiResponse<AdminInfo>).data
    }
    catch {
      // 同上
    }
  }

  // 退出登录
  function handleLogout() {
    tabsStore.reset()
    userStore.logout()
  }

  // 监听 Token 变化，如果 Token 更新了（例如自动刷新后），重新加载菜单和用户信息
  watch(() => userStore.token, (newToken, oldToken) => {
    // 只有当新 Token 存在且与旧 Token 不同时才刷新（自动刷新会改变 accessToken）
    if (newToken?.accessToken && newToken.accessToken !== oldToken?.accessToken) {
      loadMenu()
    }
    else if (!newToken?.accessToken && oldToken?.accessToken) {
      tabsStore.reset()
    }
  }, { deep: true })

  // 初始加载
  tabsStore.init()
  initData()

  watch(
    () => route.fullPath,
    () => {
      if (shouldTrackRoute(route))
        tabsStore.syncRoute(route)
    },
    { immediate: true },
  )

  watch(locale, () => {
    if (shouldTrackRoute(route))
      tabsStore.syncRoute(route)
  })

  return {
    datas,
    breadcrumbs,
    cacheNames,
    layoutTabs,
    activeTabKey,
    themeStore,
    tabsStore,
    themePresets,
    handleThemeChange,
    handleLogout,
    toggleCollapse,
    loadMenu,
    shouldKeepAlive,
    resolveRouteView,
    getViewKey,
    getPlainViewKey,
    navigateToTab,
    closeTab,
    closeOtherTabs,
    closeAllTabs,
    refreshTab,
  }
}
