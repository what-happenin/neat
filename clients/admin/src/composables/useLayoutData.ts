import type { MenuTreeItem } from '../stores/permission'
import type { SiteBaseConfig } from '@/api/generated/system'
import type { MenuNode } from '@/components/control/TreeMenu.vue'
import { useWindowSize } from '@vueuse/core'
import { computed, reactive, watch } from 'vue'
import { createApi } from '@/api/client-factory'
import { ConfigApi, IdentityUserApi } from '@/api/generated/system'
import router from '../router'
import { usePermissionStore } from '../stores/permission'
import { THEME_PRESETS, useThemeStore } from '../stores/theme'
import { useUserStore } from '../stores/user'

/** 生成客户端把响应体标注为 void，运行时 http 拦截器返回完整 AxiosResponse；此处按实际形状收窄 */
interface ApiResponse<T> { data: T }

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
  config: SiteBaseConfig
  adminInfo: AdminInfo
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
  const themePresets = THEME_PRESETS
  const { width } = useWindowSize()

  const configApi = createApi(ConfigApi)
  const identityUserApi = createApi(IdentityUserApi)

  const datas = reactive<LayoutDatas>({
    isCollapse: false,
    menuLoading: false,
    screenWidth: width.value,
    enableAnimation: true,
    listData: [],
    config: {
      webName: '',
      webUrl: '',
      webCompany: '',
      webVersion: '',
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

  // 计算属性：当前路由 path，作为 router-view 的 key 强制重渲染
  const routeKey = computed(() => router.currentRoute.value.path)

  // 监听窗口大小自动折叠菜单
  watch(width, (val) => {
    datas.screenWidth = val
    datas.isCollapse = val < 800
  }, { immediate: true })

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
    catch (e) {
      // 无权限或接口异常时不阻断布局渲染（提示由 http.js 统一处理）
    }
    try {
      const res = await identityUserApi.apiAdminIdentityAccountInfoGet()
      datas.adminInfo = (res as unknown as ApiResponse<AdminInfo>).data
    }
    catch (e) {
      // 同上
    }
  }

  // 退出登录
  function handleLogout() {
    userStore.logout()
  }

  // 监听 Token 变化，如果 Token 更新了（例如自动刷新后），重新加载菜单和用户信息
  watch(() => userStore.token, (newToken, oldToken) => {
    // 只有当新 Token 存在且与旧 Token 不同时才刷新（自动刷新会改变 accessToken）
    if (newToken?.accessToken && newToken.accessToken !== oldToken?.accessToken) {
      loadMenu()
    }
  }, { deep: true })

  // 初始加载
  initData()

  return {
    datas,
    routeKey,
    themeStore,
    themePresets,
    handleThemeChange,
    handleLogout,
    loadMenu,
  }
}
