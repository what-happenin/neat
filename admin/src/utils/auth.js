import config from '/public/config.js'

// Token 存储的 Key，必须与 request/index.js 中的 httpConfig.tokenKey 保持一致
const TokenKey = 'dtcms_admin_token'

/**
 * 获取 Token 对象
 * @returns {Object} { accessToken: string, refreshToken: string, ... }
 */
export function getToken() {
    let tokenObj = {}
    try {
        const jsonStr = window.localStorage.getItem(TokenKey)
        if (jsonStr) {
            tokenObj = JSON.parse(jsonStr)
        }
    } catch (e) {
        console.error('Get token failed', e)
    }
    return tokenObj ? tokenObj : {}
}

/**
 * 设置 Token
 * @param {string} accessToken 访问令牌
 * @param {string} refreshToken 刷新令牌
 * @param {Object} extra 其他额外信息
 */
export function setToken(accessToken, refreshToken, extra = {}) {
    let token = { 'accessToken' : accessToken, 'refreshToken' : refreshToken, ...extra }
    window.localStorage.setItem(TokenKey, JSON.stringify(token))
}

/**
 * 移除 Token (登出时调用)
 */
export function removeToken() {
    window.localStorage.removeItem(TokenKey)
}

// 仅用于需要直接获取 key 的场景
export const tokenKey = TokenKey
