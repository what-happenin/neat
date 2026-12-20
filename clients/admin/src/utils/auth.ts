import { getItem, removeItem, setItem, STORAGE_KEYS } from './storage'

/**
 * 令牌对（accessToken / refreshToken 允许缺省，以兼容空对象与登出态）
 */
export interface TokenPair {
  accessToken?: string
  refreshToken?: string
  /** 其他额外信息（如 forceChangePassword） */
  [key: string]: unknown
}

// Token 存储的 Key（集中在 utils/storage.js 定义）
const TokenKey = STORAGE_KEYS.token

/**
 * 获取 Token 对象
 * @returns 令牌对；无令牌（未登录 / 已登出 / 解析失败）时返回 null
 */
export function getToken(): TokenPair | null {
  try {
    const jsonStr = getItem(TokenKey)
    if (!jsonStr) {
      return null
    }
    const tokenObj: TokenPair = JSON.parse(jsonStr)
    // 约定：空对象视为"无令牌"，返回 null。
    // （原实现返回 {}，导致调用方的判空形同虚设，契约不清）
    return Object.keys(tokenObj).length > 0 ? tokenObj : null
  }
  catch (e) {
    console.error('Get token failed', e)
    return null
  }
}

/**
 * 设置 Token
 * @param {string} accessToken 访问令牌
 * @param {string} refreshToken 刷新令牌
 * @param {object} extra 其他额外信息
 */
export function setToken(accessToken: string, refreshToken: string, extra: Record<string, unknown> = {}): void {
  const token = { accessToken, refreshToken, ...extra }
  setItem(TokenKey, JSON.stringify(token))
}

/**
 * 移除 Token (登出时调用)
 */
export function removeToken(): void {
  removeItem(TokenKey)
}

// 仅用于需要直接获取 key 的场景
export const tokenKey = TokenKey

/**
 * 登录验证码是否必须展示/校验。
 * 本地 dev 开发模式返回 false（后端 CaptchaValidatorService 在同一环境同样豁免），
 * 避免被滑块/图形码拖拽卡住；非 dev 环境按配置开关正常要求。
 */
export function shouldRequireCaptcha(captchaEnabled: boolean, isDevMode: boolean): boolean {
  return captchaEnabled && !isDevMode
}
