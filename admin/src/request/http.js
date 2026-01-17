import axios from 'axios'
import { useUserStore } from '../stores/userStore.js'
import { ElMessage, ElMessageBox } from 'element-plus'
import config from '/public/config.js'
import { getToken, setToken, removeToken } from '../utils/auth.js'

/**
 * 核心 HTTP 请求模块 (Refactored)
 * 功能：
 * 1. 统一拦截器：Token 注入、多语言头
 * 2. 智能响应处理：自动解包 Data、Blob 文件流透传
 * 3. 异常处理：Token 过期自动刷新、401/403/423 状态码处理、错误消息提取
 * 4. 调试日志：开发环境输出请求详情
 */

// 状态标记
let isRelogging = false
let isRefreshing = false
let requests = []

// 创建 Axios 实例
const service = axios.create({
    baseURL: config.baseApi,
    timeout: 60000, // 60s 超时
    headers: { 
        'Content-Type': 'application/json;charset=utf-8'
    }
})

// ========================================================================================
// 请求拦截器
// ========================================================================================
service.interceptors.request.use(
    config => {
        // 1. 注入 Token
        const tokenObj = getToken()
        if (tokenObj && tokenObj.accessToken) {
            config.headers.Authorization = `Bearer ${tokenObj.accessToken}`
        }

        // 2. 多语言设置
        config.headers['Accept-Language'] = localStorage.getItem('app_lang') || 'zh-CN'

        // 3. 开发环境日志 (可选)
        if (process.env.NODE_ENV === 'development') {
            // console.debug(`[API Request] ${config.method.toUpperCase()} ${config.url}`, config.params || config.data)
        }

        return config
    },
    error => {
        console.error('[API Request Error]', error)
        return Promise.reject(error)
    }
)

// ========================================================================================
// 响应拦截器
// ========================================================================================
service.interceptors.response.use(
    response => {
        // 0. 特殊处理：如果配置了 returnRaw: true，则直接返回原始响应对象
        if (response.config.returnRaw) {
            return response
        }

        // 1. 特殊处理：二进制文件流 (Blob/ArrayBuffer) 直接返回
        if (response.config.responseType === 'blob' || response.config.responseType === 'arraybuffer') {
            return response
        }

        // 2. 默认直接返回 response.data (适配标准 RESTful，依靠 HTTP 状态码判断成功)
        // 修复：不再判断 res.code，避免将业务实体中的 code 字段误判为状态码
        return response.data
    },
    error => {
        const resp = error.response
        
        // --- 场景 1: 请求被取消 ---
        if (axios.isCancel(error)) {
            return Promise.reject(error)
        }

        // --- 场景 2: 网络层面的特定 URL 忽略 (Logout/Retoken 失败不重试) ---
        if (error.config && (error.config.url.includes('/auth/logout') || error.config.url.includes('/auth/retoken'))) {
            return Promise.reject(error)
        }

        // --- 场景 3: Token 过期 (401) ---
        // 逻辑梳理：
        // 1. HTTP 401 通常意味着未授权（Token 无效/过期）。
        // 2. 业务状态码 407 (ErrorCode.NoPermission) 有时也会返回 HTTP 401，但这表示"已登录但无权访问"，不应刷新 Token。
        // 3. 因此，只要是 HTTP 401 且非 407，我们都尝试刷新 Token。
        const status = resp ? resp.status : 0
        const serverCode = resp && resp.data ? resp.data.code : null
        
        if (status === 401) {
            if (serverCode !== 407) {
                console.debug('[HTTP] 401 detected, attempting refresh. URL:', error.config.url)
                return handleTokenRefresh(error)
            } else {
                console.debug('[HTTP] 401 detected but code is 407 (NoPermission). URL:', error.config.url)
            }
        }

        // --- 场景 4: 通用错误消息提取 ---
        let message = error.message || '请求失败'
        if (resp && resp.data) {
            // 优先解析 ASP.NET Core Problem Details
            if (resp.data.errors && typeof resp.data.errors === 'object') {
                const errorArr = []
                for (const key in resp.data.errors) {
                    if (Array.isArray(resp.data.errors[key])) {
                        errorArr.push(resp.data.errors[key].join('; '))
                    }
                }
                if (errorArr.length > 0) message = errorArr.join('; ')
            } else if (resp.data.title) {
                message = resp.data.title
            } else if (resp.data.message) {
                message = resp.data.message
            } else if (typeof resp.data === 'string') {
                message = resp.data
            }
        }

        // --- 场景 5: HTTP 状态码处理 ---
        if (resp) {
            switch (status) {
                case 401:
                    // 既然上面的逻辑已经拦截了"非 407 的 401"去刷新 Token
                    // 能走到这里的 401，理论上只应该是 serverCode === 407
                    // 如果出现其他情况，说明漏网了，为了安全起见打印日志
                    if (serverCode !== 407) {
                        console.warn('[HTTP] Unhandled 401 reached switch block. Code:', serverCode)
                        handleUnauthorized()
                    }
                    break
                case 403:
                    message = '您没有权限执行此操作'
                    break
                case 404:
                    message = '请求的资源未找到'
                    break
                case 423:
                    // 账户锁定：保留原始消息（通常包含“请于 X 分钟后重试”）
                    break
                case 500:
                    message = '服务器内部错误，请联系管理员'
                    break
            }
        }

        // 显示错误提示 (使用防抖或限制频率更好，这里简化)
        ElMessage({ message: message, type: 'error', duration: 5 * 1000 })
        
        return Promise.reject(error)
    }
)

// ========================================================================================
// 辅助函数
// ========================================================================================

/**
 * 处理 Token 刷新 (并发锁机制)
 */
function handleTokenRefresh(error) {
    const store = useUserStore()
    const config = error.config
    const tokenObj = getToken()
    
    // 如果没有 RefreshToken，直接登出
    if (!tokenObj || !tokenObj.refreshToken) {
        handleUnauthorized()
        return Promise.reject(error)
    }

    if (!isRefreshing) {
        isRefreshing = true
        
        // 使用独立实例请求，避免拦截器干扰
        const refreshClient = axios.create({ baseURL: service.defaults.baseURL })
        
        return new Promise((resolve, reject) => {
            refreshClient.post('/auth/retoken', { refreshToken: tokenObj.refreshToken })
                .then(res => {
                    // 兼容处理：获取 data
                    const data = res.data.data || res.data 
                    const { accessToken, refreshToken } = data
                    
                    if (!accessToken) {
                        throw new Error('Refresh failed: No access token received')
                    }

                    // 更新 Token
                    setToken(accessToken, refreshToken)

                    // 同步更新 Pinia Store 状态 (修复：避免 Store 中的 Token 仍是旧值)
                    store.updateToken({ accessToken, refreshToken })

                    // 重试队列中的请求
                    requests.forEach(cb => cb(accessToken))
                    requests = []
                    
                    // 重试当前请求
                    // 修复：不要清空 baseURL，否则相对路径请求会失败
                    // config.baseURL = '' 
                    // 更新 Header
                    config.headers.Authorization = `Bearer ${accessToken}`
                    resolve(service(config))
                })
                .catch(err => {
                    // 刷新失败，强制登出
                    requests.forEach(cb => cb(null))
                    requests = []
                    handleUnauthorized()
                    reject(err)
                })
                .finally(() => {
                    isRefreshing = false
                })
        })
    } else {
        // 正在刷新中，将请求加入队列
        return new Promise(resolve => {
            requests.push(token => {
                if (token) {
                    // config.baseURL = '' // 同样不要清空 baseURL
                    config.headers.Authorization = `Bearer ${token}`
                    resolve(service(config))
                } else {
                    resolve(Promise.reject(new Error('Token refresh failed')))
                }
            })
        })
    }
}

/**
 * 处理未授权/强制登出
 */
function handleUnauthorized() {
    // 避免重复弹窗或跳转
    if (isRelogging) return
    isRelogging = true

    const store = useUserStore()
    ElMessageBox.confirm('登录状态已失效，您可以继续留在该页面，或者重新登录', '系统提示', {
        confirmButtonText: '重新登录',
        cancelButtonText: '取消',
        type: 'warning'
    }).then(() => {
        isRelogging = false
        store.logout()
    }).catch(() => {
        isRelogging = false
        // 用户选择留在页面，不做操作，或者也可以强制登出
        store.logout() // 安全起见，通常还是强制登出
    })
}

/**
 * 封装通用请求方法 (可选，方便统一调用风格)
 */
// export const http = {
//     get: (url, params, config = {}) => service.get(url, { params, ...config }),
//     post: (url, data, config = {}) => service.post(url, data, config),
//     put: (url, data, config = {}) => service.put(url, data, config),
//     patch: (url, data, config = {}) => service.patch(url, data, config),
//     delete: (url, config = {}) => service.delete(url, config),
//     request: (config) => service(config) // 原始调用
// }

export default service
