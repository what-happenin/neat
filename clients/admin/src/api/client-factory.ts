import service from '@/request/http' // 引入现有的 axios 实例
import { Configuration } from './generated/system'

// 默认配置
const config = new Configuration({
  // 刻意留空：表示生成客户端不额外加前缀，前缀统一由 http.js 的 axios baseURL 提供。
  // 注意：common.ts 的 createRequestFunction 必须用 ??（而非 ||）判断本字段，
  // 否则空串会被当作假值跳过、回退到 axios baseURL 再叠加一次，导致 URL 多一层 /api 而 404。
  basePath: '',
})

/**
 * 创建 API 实例的工厂函数
 * @param ApiClass 生成的 API 类 (如 SysAppApi)
 */
export function createApi<T>(ApiClass: new (configuration: Configuration, basePath?: string, axios?: any) => T): T {
  // 关键点：http.js 的拦截器会解包响应 (return response.data)，但这会导致生成的代码报错 (它期望 response.data)。
  // 解决方案：我们必须传入 returnRaw: true，让 http.js 返回原始响应，这样生成的代码才能正常工作。
  // 注意：这需要 http.js 支持 returnRaw 配置 (Neat 项目已支持)。

  // 创建一个代理，拦截 request 方法，强制注入 returnRaw: true
  const axiosProxy = new Proxy(service, {
    get(target, prop) {
      if (prop === 'request') {
        return (config: any) => {
          // 强制注入 returnRaw: true
          config.returnRaw = true
          return target.request(config)
        }
      }
      return (target as any)[prop]
    },
  })

  return new ApiClass(config, '', axiosProxy)
}
