import defaultConfig from '/public/config.js'

/**
 * 全局配置中心（借鉴 vue-pure-admin 的 config/index.ts，已按低摩擦收敛）
 *
 * 目标：把「编译期写死的单点 baseApi/标题」升级为「启动时拉取 + 内存统一读取」，
 * 实现**改 platform-config.json 免重新构建**即可调整品牌标题、接口地址等。
 *
 * 合并优先级（由低到高）：
 *   1. `public/config.js`（env 驱动，如 baseApi 的 dev=`http://localhost:5200` / prod=`/api`）
 *   2. `public/platform-config.json`（运行时下发，覆盖任意键，如 Title）
 * 即：默认值走 env（保联调），平台 json 可覆盖（保多品牌）。
 */

interface RuntimeConfig extends Record<string, unknown> {
  /** axios 实例的 baseURL。留空=同源，合法值（见 config.js 前缀契约）。 */
  baseApi: string
}

// 初始值：以 config.js（env 驱动）的 baseApi 为底
const configState: RuntimeConfig = {
  baseApi: defaultConfig.baseApi,
}

/** 合并配置（浅合并，platform-config.json 运行时调用） */
export function setConfig(cfg: Record<string, unknown>): void {
  Object.assign(configState, cfg)
}

/**
 * 读取配置。
 * 不带 key 返回整个配置对象；带 key 返回对应值（支持 a.b.c 语法）。
 */
export function getConfig(key?: string): RuntimeConfig | unknown {
  if (!key)
    return configState
  return key.split('.').reduce<unknown>((acc: unknown, k: string) => {
    const obj = acc as Record<string, unknown> | null
    return obj && obj[k] !== undefined ? obj[k] : null
  }, configState as unknown)
}

/** 获取 baseApi（带 string 收窄，供调用方直接拼接） */
export function getBaseApi(): string {
  return configState.baseApi
}

/**
 * 启动时从 `public/platform-config.json` 拉取可覆盖配置并合并进内存。
 * JSON 缺失/不可达时静默用默认（不阻塞挂载，打印一条警告便于排查）。
 */
export async function getPlatformConfig(): Promise<RuntimeConfig> {
  try {
    const res = await fetch('/platform-config.json', { cache: 'no-store' })
    if (!res.ok)
      throw new Error(`HTTP ${res.status}`)
    const remote = await res.json() as Record<string, unknown>
    setConfig(remote)
    return configState
  }
  catch (err) {
    console.warn('[config] platform-config.json 加载失败，使用默认配置：', err)
    return configState
  }
}

/** 多语言开关状态（后端公开接口下发；缺省视为关闭，遵循「先隐藏、读到开启再显示」防闪烁） */
export interface LocalizationStatus {
  /** 是否启用多语言能力 */
  i18nEnabled: boolean
  /** 默认语言（关闭态/未指定偏好时使用的语言，如 zh-CN） */
  defaultLanguage: string
}

/** 读取多语言开关（未加载时按关闭处理：隐藏切换、锁定中文，避免先显示后隐藏） */
export function getLocalizationStatus(): LocalizationStatus {
  const status = getConfig('localization') as LocalizationStatus | null
  return status ?? { i18nEnabled: false, defaultLanguage: 'zh-CN' }
}

/**
 * 启动时从后端公开接口拉取多语言开关（i18nEnabled / defaultLanguage）并合并进内存。
 * 接口免鉴权（登录页也需在渲染前读取）；不可达时静默降级为「关闭」，不阻塞挂载。
 */
export async function loadLocalizationStatus(): Promise<LocalizationStatus> {
  try {
    const res = await fetch(`${getBaseApi()}/api/admin/system/localization`, { cache: 'no-store' })
    if (!res.ok)
      throw new Error(`HTTP ${res.status}`)
    const status = await res.json() as LocalizationStatus
    setConfig({ localization: status })
    return status
  }
  catch (err) {
    console.warn('[config] 多语言开关加载失败，默认关闭（隐藏切换、锁定中文）：', err)
    return { i18nEnabled: false, defaultLanguage: 'zh-CN' }
  }
}
