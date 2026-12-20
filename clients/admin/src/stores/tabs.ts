import type { RouteLocationNormalizedLoaded } from 'vue-router'
import { defineStore } from 'pinia'
import { getJson, removeItem, setJson, STORAGE_KEYS } from '@/utils/storage'

/** 首页标签的固定路由名：作为 tabs 与 KeepAlive 的锚点，不允许被关闭。 */
export const HOME_TAB_NAME = 'DashboardHome'
/** 首页标签的固定实例 key。 */
export const HOME_TAB_KEY = '/'
/** KeepAlive 仅缓存最近使用的一段页面实例，避免长会话无限涨内存。 */
export const MAX_KEEP_ALIVE_VIEWS = 12

/** 顶部标签的持久化结构：既承载展示，也承载路由恢复与缓存控制。 */
export interface LayoutTabItem {
  key: string
  routeName: string
  path: string
  fullPath: string
  keepAlive: boolean
  affix: boolean
}

/** tabs store 状态：标签列表、当前激活项、以及“强制刷新”用的版本号。 */
interface TabsState {
  items: LayoutTabItem[]
  activeKey: string
  refreshKeys: Record<string, number>
}

/** localStorage 中的精简持久化载荷。 */
interface StoredTabsPayload {
  items?: LayoutTabItem[]
  activeKey?: string
  activeName?: string
}

/** 首页标签的固定定义：任何恢复、清空、裁剪动作都必须保留它。 */
const HOME_TAB: LayoutTabItem = {
  key: HOME_TAB_KEY,
  routeName: HOME_TAB_NAME,
  path: '/',
  fullPath: '/',
  keepAlive: true,
  affix: true,
}

/**
 * 清洗本地缓存或运行态标签：
 * 1. 缺少关键路由信息的脏数据直接丢弃；
 * 2. keepAlive 默认开启，只有显式 false 才关闭；
 * 3. 首页标签永远视为 affix，防止被外部错误数据改掉。
 */
function sanitizeTabItem(item: Partial<LayoutTabItem> | null | undefined): LayoutTabItem | null {
  const routeName = item?.routeName || (item as { name?: string } | null | undefined)?.name
  if (!routeName || !item?.path || !item.fullPath)
    return null

  return {
    key: item.key || item.fullPath,
    routeName,
    path: item.path,
    fullPath: item.fullPath,
    keepAlive: item.keepAlive !== false,
    affix: item.affix === true || routeName === HOME_TAB_NAME,
  }
}

/** 统一把首页插回第一位，并去掉重复的首页项。 */
function ensureHomeTab(items: LayoutTabItem[]): LayoutTabItem[] {
  const sanitized = items
    .map(item => sanitizeTabItem(item))
    .filter((item): item is LayoutTabItem => item !== null && item.routeName !== HOME_TAB_NAME)

  return [HOME_TAB, ...sanitized]
}

/** 从 localStorage 恢复 tabs，并在入口层做数据清洗和激活项兜底。 */
function readStoredTabs(): StoredTabsPayload {
  const stored = getJson<StoredTabsPayload>(STORAGE_KEYS.layoutTabs, null)
  if (!stored)
    return { items: [HOME_TAB], activeKey: HOME_TAB_KEY }

  const items = ensureHomeTab(stored.items || [])
  const legacyActiveKey = stored.activeKey || stored.activeName || HOME_TAB_KEY
  const activeItem = items.find(item => item.key === legacyActiveKey || item.routeName === legacyActiveKey)
  const activeKey = activeItem?.key || HOME_TAB_KEY

  return {
    items,
    activeKey,
  }
}

export const useTabsStore = defineStore('layoutTabs', {
  state: (): TabsState => ({
    items: [HOME_TAB],
    activeKey: HOME_TAB_KEY,
    refreshKeys: {},
  }),
  getters: {
    /**
     * KeepAlive 只接受路由名数组：
     * - 顶部标签可以无限增加；
     * - 但真正进入缓存的页面只保留最近使用的一段，降低长会话内存压力。
     */
    cacheNames: (state): string[] => state.items
      .filter(item => item.keepAlive)
      .slice(-MAX_KEEP_ALIVE_VIEWS)
      .map(item => item.routeName)
      .filter((name, index, list) => list.lastIndexOf(name) === index),
  },
  actions: {
    /** 把当前 tabs 状态回写到 localStorage，供刷新后恢复。 */
    persist() {
      setJson(STORAGE_KEYS.layoutTabs, {
        items: this.items,
        activeKey: this.activeKey,
      } satisfies StoredTabsPayload)
    },

    /** 初始化 tabs：只在布局启动时调用一次，恢复持久化状态并立即归一化。 */
    init() {
      const stored = readStoredTabs()
      this.items = stored.items || [HOME_TAB]
      this.activeKey = stored.activeKey || HOME_TAB_KEY
      this.persist()
    },

    /** 仅切换当前激活标签，不改动标签顺序。 */
    setActive(key: string) {
      this.activeKey = key
      this.persist()
    },

    /**
     * 跟随路由同步标签：
     * - 已存在则更新 fullPath / keepAlive 等动态信息；
     * - 不存在则追加新标签；
     * - 标签数量不做人为截断，真正交给顶部滚动区承接。
     */
    syncRoute(route: RouteLocationNormalizedLoaded) {
      const routeName = String(route.name || '')
      if (!routeName)
        return

      const nextTab: LayoutTabItem = {
        key: route.fullPath,
        routeName,
        path: route.path,
        fullPath: route.fullPath,
        keepAlive: route.meta.keepAlive !== false,
        affix: routeName === HOME_TAB_NAME || route.path === '/',
      }

      const index = this.items.findIndex(item => item.key === nextTab.key)
      if (index >= 0) {
        this.items[index] = {
          ...this.items[index],
          ...nextTab,
        }
      }
      else {
        this.items.push(nextTab)
      }

      this.activeKey = nextTab.key
      this.items = ensureHomeTab(this.items)
      this.persist()
    },

    /** 关闭单个标签：首页 affix 标签不允许被移除。 */
    removeTab(key: string) {
      const hit = this.items.find(item => item.key === key)
      if (!hit || hit.affix)
        return

      this.items = ensureHomeTab(this.items.filter(item => item.key !== key))
      delete this.refreshKeys[key]
      this.persist()
    },

    /** 关闭其它标签：保留首页和指定目标标签。 */
    closeOthers(key: string) {
      this.items = ensureHomeTab(
        this.items.filter(item => item.affix || item.key === key),
      )
      this.persist()
    },

    /** 关闭全部标签：回退到只有首页的最小工作区。 */
    closeAll() {
      this.items = [HOME_TAB]
      this.activeKey = HOME_TAB_KEY
      this.refreshKeys = {
        [HOME_TAB_KEY]: this.refreshKeys[HOME_TAB_KEY] || 0,
      }
      this.persist()
    },

    /** 会话结束时彻底清空 tabs，避免跨账号恢复上一位用户的工作区。 */
    reset() {
      this.items = [HOME_TAB]
      this.activeKey = HOME_TAB_KEY
      this.refreshKeys = {}
      removeItem(STORAGE_KEYS.layoutTabs)
    },

    /** 递增刷新版本号，让指定标签在 KeepAlive 中强制重建实例。 */
    bumpRefreshKey(key: string) {
      this.refreshKeys = {
        ...this.refreshKeys,
        [key]: (this.refreshKeys[key] || 0) + 1,
      }
    },

    /** 读取某个标签当前的刷新版本号。 */
    getRefreshKey(key: string): number {
      return this.refreshKeys[key] || 0
    },

    /** 按标签实例 key 获取实体，供跳转/关闭逻辑复用。 */
    getTab(key: string): LayoutTabItem | undefined {
      return this.items.find(item => item.key === key)
    },

    /** 判断路由名当前是否仍在缓存白名单中。 */
    isCached(routeName: string): boolean {
      return this.cacheNames.includes(routeName)
    },
  },
})
