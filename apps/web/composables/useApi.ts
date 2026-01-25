import type { UseFetchOptions } from '#app'
import type { FetchContext } from 'ofetch'
import { ElMessage } from 'element-plus'

// 并发刷新 Token 锁
let isRefreshing = false
let refreshSubscribers: ((token: string) => void)[] = []

// Token 类型定义
interface TokenInfo {
  accessToken: string
  refreshToken: string
}

// 添加订阅者
function subscribeTokenRefresh(cb: (token: string) => void) {
  refreshSubscribers.push(cb)
}

// 通知订阅者
function onRefreshed(token: string) {
  refreshSubscribers.map(cb => cb(token))
  refreshSubscribers = []
}

// 获取Fetch配置
function getFetchOptions(options: any = {}) {
  const config = useRuntimeConfig()
  const tokenStore = useToken()
  const router = useRouter()

  const defaults: any = {
    baseURL: process.server ? (config.apiBase as string) : (config.public.baseURL as string),
    onRequest({ options }: FetchContext) {
      const token = tokenStore.token as unknown as TokenInfo | null
      const { accessToken } = token || {}
      if (accessToken) {
        options.headers = {
          ...(options.headers as any),
          Authorization: `Bearer ${accessToken}`,
        }
      }
    },
    async onResponseError({ response, options }: FetchContext) {
      // 1. 处理 401 未认证 (Token 过期刷新)
      if (response?.status === 401) {
        const token = tokenStore.token as unknown as TokenInfo | null
        // 如果没有 Refresh Token，直接退出
        if (!token?.refreshToken) {
          if (process.client) {
            ElMessage.error('认证已失效，请重新登录')
            tokenStore.remove()
            router.push('/account/login')
          }
          return
        }

        // 处理 Token 刷新
        if (!isRefreshing) {
          isRefreshing = true
          try {
            // 使用原生 $fetch 刷新，避免循环调用拦截器
            const res = await $fetch<{ data: { accessToken: string, refreshToken: string } }>('/auth/retoken', {
              baseURL: config.public.baseURL as string,
              method: 'POST',
              body: { refreshToken: token.refreshToken },
            })

            const { accessToken, refreshToken } = res.data || res
            tokenStore.set(accessToken, refreshToken)
            onRefreshed(accessToken)
          }
          catch (err) {
            if (process.client) {
              ElMessage.error('认证失败，请重新登录')
              tokenStore.remove()
              router.push('/account/login')
            }
            refreshSubscribers = []
            throw err
          }
          finally {
            isRefreshing = false
          }
        }

        // 等待刷新完成并重试
        return new Promise((resolve) => {
          subscribeTokenRefresh((newToken) => {
            // 更新 Token 并重试请求
            options.headers = {
              ...(options.headers as any),
              Authorization: `Bearer ${newToken}`,
            }
            resolve($fetch(response.url, options as any))
          })
        })
      }

      // 2. 全局异常消息处理 (仅客户端)
      if (process.client) {
        const status = response?.status
        const data = response?._data
        let message = '请求失败'

        // 提取错误消息 (兼容 ASP.NET Core Problem Details 和 自定义 ResponseMessage)
        if (data) {
          // 优先处理 Validation Errors (ProblemDetails)
          if (data.errors && typeof data.errors === 'object' && !Array.isArray(data.errors)) {
            const errorMsgList: string[] = []
            Object.values(data.errors).forEach((val: any) => {
              if (Array.isArray(val)) 
                errorMsgList.push(val.join('; '))
              else errorMsgList.push(String(val))
            })
            if (errorMsgList.length > 0) 
              message = errorMsgList.join('; ')
          }
          // 其次处理 Title/Message 字段
          else if (data.title) {
            message = data.title
          }
          else if (data.message) {
            message = data.message
          }
          // 最后尝试直接读取字符串
          else if (typeof data === 'string') {
            message = data
          }
        }

        // 根据状态码微调消息
        switch (status) {
          case 403:
            // 如果后端未返回具体消息，则使用默认提示
            if (message === '请求失败') 
            message = '您没有权限执行此操作'
            break
          case 404:
            message = '请求的资源未找到'
            break
          case 500:
            message = '服务器内部错误，请联系管理员'
            break
          // 400, 423 等直接使用提取到的 message
        }

        // 避免重复弹窗 (可选：增加防抖逻辑，此处简化直接弹出)
        ElMessage.error(message)
      }
    },
  }

  return {
    ...defaults,
    ...options,
    headers: {
      ...defaults.headers,
      ...options.headers,
    },
  }
}

/**
 * 封装 useFetch 用于常规数据获取 (支持 SSR/CSR)
 * 场景：页面初始化数据、详情页数据、非分页列表
 * 特点：
 * 1. 自动处理 Token
 * 2. 自动生成 Key (避免 Hydration Mismatch)
 * 3. 支持服务端渲染 (SSR)
 * 4. 返回响应式数据 (Ref)
 * 
 * @example
 * const { data, pending } = await useApi('/api/user/profile')
 */
export function useApi<T>(url: string | (() => string), options: UseFetchOptions<T> = {}) {
  const params = getFetchOptions(options)
  // 自动处理 key
  params.key = typeof url === 'function' ? url() : url
  return useFetch(url, params)
}

/**
 * 封装 useFetch 用于分页列表数据获取 (支持 SSR/CSR)
 * 场景：新闻列表、商品列表、评论列表 (带分页)
 * 特点：
 * 1. 自动提取 Response Header 中的 x-pagination 信息
 * 2. 返回结构重组为 { data: T, pagination: PaginationConfig }
 * 
 * @example
 * const { data } = await useApiList('/api/news?page=1')
 * const list = data.value.data
 * const total = data.value.pagination.totalCount
 */
export function useApiList<T>(url: string | (() => string), options: UseFetchOptions<T> = {}) {
  const params = getFetchOptions(options)
  params.key = typeof url === 'function' ? url() : url
  
  return useFetch(url, {
    ...params,
    onResponse({ response }) {
      // 提取分页头并重组数据结构
      const pagination = response.headers.get('x-pagination')
      response._data = {
        data: response._data,
        pagination: pagination ? JSON.parse(pagination) : null
      }
    }
  }) as any // 简单处理类型，返回结构为 { data: T, pagination: any }
}

/**
 * 封装 $fetch 用于客户端交互请求 (非 SSR)
 * 场景：登录、提交表单、点赞、删除操作
 * 特点：
 * 1. 返回 Promise，不返回 Ref
 * 2. 适合在事件处理函数中使用 (onClick)
 * 3. 自动处理 Token
 * 4. 异常需要自行 try-catch 处理
 * 
 * @example
 * try {
 *   await fetchApi('/api/login', { method: 'POST', body: form })
 * } catch (err) {
 *   ElMessage.error('登录失败')
 * }
 */
export function fetchApi<T>(url: string, options: any = {}) {
  const params = getFetchOptions(options)
  return $fetch<T>(url, params)
}
