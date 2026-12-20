/**
 * localStorage / sessionStorage 统一封装
 *
 * 目的：把散落各处的裸 localStorage/sessionStorage 调用与键名集中到一处
 * （见《需求-前端底座架构技术债治理》第 5 节）。
 *
 * 约束：本模块不依赖任何其它模块，可被 request/http.js、stores、locales 安全引用；
 *       全站仅此文件允许直接出现 `localStorage.` / `sessionStorage.`。
 */

/** 键名集中定义（值变更需同步 index.html 的首屏防闪烁脚本） */
export const STORAGE_KEYS = {
  /** 登录令牌 */
  token: 'admin_token',
  /** 主题色（index.html 首屏脚本也读取此键） */
  theme: 'admin_theme_color',
  /** 组件尺寸（small/default/large，方案 08） */
  themeSize: 'admin_theme_size',
  /** 界面语言 */
  lang: 'app_lang',
  /** 上次访问的菜单地址 */
  menuUrl: 'admin_menu_url',
  /** 已展开的菜单节点 ID 列表 */
  menuExpandedIds: 'admin_menu_expanded_ids',
  /** 当前展开的顶级菜单 ID */
  activeRootMenuId: 'admin_active_root_menu_id',
  /** 顶部多标签页 */
  layoutTabs: 'admin_layout_tabs',
  /** 登录区布局对齐（left/center/right，方案见 AuthSplitLayout） */
  loginPanelAlign: 'admin_login_panel_align',
  /** 锁屏状态（会话级：刷新页面保持锁屏，关闭标签页失效；1=锁定 0=未锁定） */
  lock: 'admin_lock_locked',
}

/** 读取字符串 */
export function getItem(key: string): string | null {
  try {
    return localStorage.getItem(key)
  }
  catch {
    return null
  }
}

/** 写入字符串 */
export function setItem(key: string, value: string): void {
  localStorage.setItem(key, value)
}

/** 删除 */
export function removeItem(key: string): void {
  localStorage.removeItem(key)
}

/** 读取并 JSON 反序列化，失败返回 fallback */
export function getJson<T = unknown>(key: string, fallback: T | null = null): T | null {
  const raw = getItem(key)
  if (!raw)
    return fallback
  try {
    return JSON.parse(raw) as T
  }
  catch {
    return fallback
  }
}

/** JSON 序列化后写入 */
export function setJson(key: string, value: unknown): void {
  setItem(key, JSON.stringify(value))
}

/** 读取字符串（会话级：刷新页面保持、关闭标签页失效） */
export function getSessionItem(key: string): string | null {
  try {
    return sessionStorage.getItem(key)
  }
  catch {
    return null
  }
}

/** 写入字符串（会话级） */
export function setSessionItem(key: string, value: string): void {
  sessionStorage.setItem(key, value)
}

/** 读取并 JSON 反序列化（会话级），失败返回 fallback */
export function getSessionJson<T = unknown>(key: string, fallback: T | null = null): T | null {
  const raw = getSessionItem(key)
  if (!raw)
    return fallback
  try {
    return JSON.parse(raw) as T
  }
  catch {
    return fallback
  }
}

/** JSON 序列化后写入（会话级） */
export function setSessionJson(key: string, value: unknown): void {
  setSessionItem(key, JSON.stringify(value))
}
