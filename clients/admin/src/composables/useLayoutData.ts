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

/**
 * 站点基础配置（生成类型扩展）：补充生成代码里暂无的公安备案号字段。
 * generated 目录禁止手改（红线），生成产物的新字段在此用扩展类型承接。
 */
export interface SiteBaseConfigExt extends SiteBaseConfig {
  /** 公安备案号（格式：浙公网安备XXXXXXXXXXXX号） */
  webGonganRecord?: string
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
    toggleCollapse,
    loadMenu,
  }
}
