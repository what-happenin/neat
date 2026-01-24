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

export function useApi<T>(url: string | (() => string), options: UseFetchOptions<T> = {}) {
  const params = getFetchOptions(options)
  // 自动处理 key
  params.key = typeof url === 'function' ? url() : url
  return useFetch(url, params)
}

export function fetchApi<T>(url: string, options: any = {}) {
  const params = getFetchOptions(options)
  return $fetch<T>(url, params)
}
