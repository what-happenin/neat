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
 * @returns {object} { accessToken: string, refreshToken: string, ... }
 */
export function getToken(): TokenPair | null {
  let tokenObj: TokenPair = {}
  try {
    const jsonStr = getItem(TokenKey)
    if (jsonStr) {
      tokenObj = JSON.parse(jsonStr)
    }
  }
  catch (e) {
    console.error('Get token failed', e)
  }
  return tokenObj || {}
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
