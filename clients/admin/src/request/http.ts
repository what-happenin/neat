import type { AxiosError, AxiosResponse, InternalAxiosRequestConfig } from 'axios'
import type { Tokens } from '../api/generated/auth'
import axios from 'axios'
import { ElMessage, ElMessageBox } from 'element-plus'
import NProgress from 'nprogress'
import { getBaseApi } from '@/config'
import { Configuration as AuthConfiguration, AuthorizeApi } from '../api/generated/auth'
import { AUTH_API_PATHS } from '../constants/api'
import { useUserStore } from '../stores/user'
import { getToken, setToken } from '../utils/auth'
import { getItem, STORAGE_KEYS } from '../utils/storage'

/**
 * 核心 HTTP 请求模块 (Refactored)
 * 功能：
 * 1. 统一拦截器：Token 注入、多语言头
 * 2. 智能响应处理：自动解包 Data、Blob 文件流透传
 * 3. 异常处理：Token 过期自动刷新、401/403/423 状态码处理、错误消息提取
 * 4. 调试日志：开发环境输出请求详情
 */

// 页面统一加载进度条：顶部细进度条（跳过监控轮询接口，避免 30s 自动刷新每轮闪动，监控页有自己的加载态）
NProgress.configure({ showSpinner: false })
const MONITOR_URL_PREFIX = '/api/admin/monitor/'
function shouldShowNProgress(url?: string): boolean {
  return !url || !url.includes(MONITOR_URL_PREFIX)
}

// 状态标记
let isRelogging = false
let isRefreshing = false
/** 刷新令牌期间被挂起的请求重试队列 */
let requests: Array<(token: string | null) => void> = []

/** 后端错误响应体（ASP.NET Core Problem Details / 通用 envelope） */
interface ApiErrorBody {
  title?: string
  message?: string
  errors?: Record<string, string[]>
}

/** 超时判定正则（Axios 超时时 message 形如 "timeout of 60000ms exceeded"） */
// 提到模块作用域，避免响应拦截器每次调用都重新编译正则
const TIMEOUT_MSG_RE = /timeout/i

/**
 * 从后端错误响应体中归一化出给用户看的错误文案（纯函数，便于单测）。
 * 优先级：errors 字段拼接 → title（Problem Details）→ message → 字符串体 → 兜底文案；
 * 最后叠加 HTTP 状态码的通用映射（404/500），423 保留原始消息（通常含"请 X 分钟后再试"）。
 */
export function extractErrorMessage(data: unknown, status: number | undefined, fallback: string): string {
  let message: string = fallback
  const body = data as ApiErrorBody | undefined
  if (body && typeof body === 'object') {
    // 优先解析 ASP.NET Core Problem Details
    if (body.errors && typeof body.errors === 'object') {
      const errorArr: string[] = []
      for (const key in body.errors) {
        if (Array.isArray(body.errors[key])) {
          errorArr.push(body.errors[key].join('; '))
        }
      }
      if (errorArr.length > 0)
        message = errorArr.join('; ')
    }
    else if (body.title) {
      message = body.title
    }
    else if (body.message) {
      message = body.message
    }
  }
  else if (typeof data === 'string') {
    message = data
  }

  // 叠加 HTTP 状态码的通用映射
  if (status) {
    switch (status) {
      case 404:
        message = '请求的资源未找到'
        break
      case 500:
        message = '服务器内部错误，请联系管理员'
        break
      // 423 账户锁定：保留原始消息（通常包含"请于 X 分钟后重试"）
      default:
        break
    }
  }
  return message
}

// 创建 Axios 实例
const service = axios.create({
  baseURL: getBaseApi(),
  timeout: 60000, // 60s 超时
  headers: {
    'Content-Type': 'application/json;charset=utf-8',
  },
})

// ========================================================================================
// 请求拦截器
// ========================================================================================
service.interceptors.request.use(
  (config) => {
    // 0. 顶部进度条（监控轮询接口不开，避免每 30s 闪动）
    if (shouldShowNProgress(config.url))
      NProgress.start()

    // 1. 注入 Token
    const tokenObj = getToken()
    if (tokenObj && tokenObj.accessToken) {
      config.headers.Authorization = `Bearer ${tokenObj.accessToken}`
    }

    // 2. 多语言设置
    config.headers['Accept-Language'] = getItem(STORAGE_KEYS.lang) || 'zh-CN'

    // 3. 开发环境日志 (可选)
    if (import.meta.env.DEV) {
      // console.debug(`[API Request] ${config.method.toUpperCase()} ${config.url}`, config.params || config.data)
    }

    return config
  },
  (error) => {
    console.error('[API Request Error]', error)
    return Promise.reject(error)
  },
)

// ========================================================================================
// 响应拦截器
// ========================================================================================
service.interceptors.response.use(
  (response: AxiosResponse) => {
    // 0. 顶部进度条完成
    NProgress.done()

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
  (error: AxiosError) => {
    const resp = error.response
    // 顶部进度条完成（请求异常时也收尾，避免进度条卡在半路）
    NProgress.done()

    // 错误响应体的形状不固定（对象 / 字符串），这里按运行期形状收窄，访问方式与旧代码一致
    const data = resp?.data as ApiErrorBody | undefined

    // --- 场景 1: 请求被取消 ---
    if (axios.isCancel(error)) {
      return Promise.reject(error)
    }

    // --- 场景 2: 网络层面的特定 URL 忽略 (Logout/Retoken 失败不重试) ---
    if (error.config && (error.config.url!.includes(AUTH_API_PATHS.logout) || error.config.url!.includes(AUTH_API_PATHS.retoken))) {
      return Promise.reject(error)
    }

    // --- 场景 3: Token 过期 (401) ---
    // 逻辑梳理：
    // 1. HTTP 401 仅代表未认证/Token失效 (Token Expired/Invalid)。
    // 2. HTTP 403 代表已认证但无权限 (Forbidden)。
    // 3. 彻底分离处理，不再依赖 serverCode。
    const status = resp ? resp.status : 0

    if (status === 401) {
      // 被强制下线（登出/改密/禁用/改角色/注销写踢出时间戳）后端会回写 token-revoked: true。
      // 此时刷新令牌同样已失效，不应再走刷新重试，直接清理登录态并提示。
      const revoked = !!resp && !!resp.headers && String(resp.headers['token-revoked']).toLowerCase() === 'true'
      if (revoked) {
        handleKickedOut()
        return Promise.reject(error)
      }
      console.debug('[HTTP] 401 detected, attempting refresh. URL:', error.config!.url)
      return handleTokenRefresh(error)
    }

    if (status === 403) {
      const msg = (resp && data && data.message) ? data.message : '您没有权限执行此操作'
      ElMessage.error(msg)
      return Promise.reject(error)
    }

    // --- 场景 4: 网络层失败（无 HTTP 响应：断网 / 连接被拒 / 后端未启动 / 超时） ---
    // 此时 error.response 为空，error.message 是 Axios 的英文原文（如 "Network Error"），
    // 直接展示对使用者不友好，这里按根因映射为中文文案。
    if (!resp) {
      // 超时：Axios 会抛 code="ECONNABORTED" 且 message 形如 "timeout of 60000ms exceeded"
      const isTimeout = error.code === 'ECONNABORTED' || TIMEOUT_MSG_RE.test(error.message || '')
      const message = isTimeout ? '请求超时，请稍后重试' : '无法连接服务器，请确认后端服务已启动'
      ElMessage({ message, type: 'error', duration: 5 * 1000 })
      return Promise.reject(error)
    }

    // --- 场景 5: 通用错误消息提取 + HTTP 状态码映射（归一化逻辑收敛到纯函数，便于单测） ---
    const message = extractErrorMessage(data, resp ? status : undefined, error.message || '请求失败')

    // 显示错误提示 (使用防抖或限制频率更好，这里简化)
    ElMessage({ message, type: 'error', duration: 5 * 1000 })

    return Promise.reject(error)
  },
)

// ========================================================================================
// 辅助函数
// ========================================================================================

/**
 * 处理 Token 刷新 (并发锁机制)
 */
function handleTokenRefresh(error: AxiosError): Promise<unknown> {
  const store = useUserStore()
  const config = error.config as InternalAxiosRequestConfig
  const tokenObj = getToken()

  // 如果没有 RefreshToken，直接登出
  if (!tokenObj || !tokenObj.refreshToken) {
    handleUnauthorized()
    return Promise.reject(error)
  }

  if (!isRefreshing) {
    isRefreshing = true

    // 使用独立实例 + 生成客户端请求，避免拦截器干扰（不手写 URL）
    const refreshClient = axios.create({ baseURL: service.defaults.baseURL })
    const refreshApi = new AuthorizeApi(new AuthConfiguration({ basePath: '' }), '', refreshClient)

    return new Promise((resolve, reject) => {
      refreshApi.apiAuthV1AuthRetokenPost({ refreshToken: tokenObj.refreshToken })
        .then((res) => {
          // 兼容处理：获取 data
          // 生成客户端把 retoken 返回体标注为 void，运行期实际为 Tokens（或包在 { data } 信封中），
          // 这里按运行期的两种形状收窄，判定顺序与旧代码一致。
          const payload = res.data as unknown as { data?: Tokens } & Tokens
          const data: Tokens = payload.data || payload
          const { accessToken, refreshToken } = data

          if (!accessToken) {
            throw new Error('Refresh failed: No access token received')
          }

          // 更新 Token（refreshToken 可能为 null，旧代码原样透传，这里收窄断言但不改运行期值）
          setToken(accessToken, refreshToken as string)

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
        .catch((err) => {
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
  }
  else {
    // 正在刷新中，将请求加入队列
    return new Promise((resolve) => {
      requests.push((token) => {
        if (token) {
          // config.baseURL = '' // 同样不要清空 baseURL
          config.headers.Authorization = `Bearer ${token}`
          resolve(service(config))
        }
        else {
          resolve(Promise.reject(new Error('Token refresh failed')))
        }
      })
    })
  }
}

/**
 * 处理未授权/强制登出
 * 注意：这里**只做本地失效**（expireSession），不调用后端 logout 接口。
 * 后端 logout 是「全账号级踢出」，而"刷新失败"往往只是因为其它浏览器新登录
 * 覆盖了唯一的刷新令牌，误调用会把那个刚登录的设备一起踢下线。
 */
function handleUnauthorized(): void {
  // 避免重复弹窗或跳转
  if (isRelogging)
    return
  isRelogging = true

  const store = useUserStore()
  ElMessageBox.confirm('登录状态已失效，您可以继续留在该页面，或者重新登录', '系统提示', {
    confirmButtonText: '重新登录',
    cancelButtonText: '取消',
    type: 'warning',
  }).then(() => {
    isRelogging = false
    store.expireSession()
  }).catch(() => {
    isRelogging = false
    // 用户选择留在页面，不做操作，或者也可以强制登出
    store.expireSession() // 安全起见，通常还是强制登出
  })
}

/**
 * 处理被强制下线（token-revoked）
 * 场景：主动登出、改密、管理员重置密码/禁用账号/调整角色、账号注销
 * 与 handleUnauthorized 的区别：无需询问用户，直接提示并清理登录态
 * 同样**不调用后端 logout**：会话在服务端已被吊销，再调一次反而会扩大踢出范围。
 */
function handleKickedOut(): void {
  if (isRelogging)
    return
  isRelogging = true

  const store = useUserStore()
  ElMessage({ message: '登录状态已失效（已在其它设备登出或被管理员踢出），请重新登录', type: 'warning', duration: 4000 })
  store.expireSession()
  isRelogging = false
}

/**
 * 类型说明（刻意保留的现状，勿改运行期）：
 * `service` 是 AxiosInstance，其调用返回类型被声明为 `AxiosResponse<T>`；
 * 但运行期响应拦截器默认已解包为 `response.data`，仅在传 `returnRaw: true` 时返回完整 `AxiosResponse`。
 * 因此「声明类型」与「运行期值」并不完全一致，这是历史约定，调用方按需自行区分处理。
 */
export default service
