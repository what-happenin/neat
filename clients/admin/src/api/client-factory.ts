import service from '@/request/http' // 引入现有的 axios 实例
import { Configuration as AuthConfiguration } from './generated/auth'
import { Configuration as SystemConfiguration } from './generated/system'

/**
 * 创建 API 实例的工厂函数
 *
 * 背景与约定：
 * 1. 生成客户端默认用 configuration.basePath 拼 URL，而本项目前缀统一由 http.js 的 axios baseURL 提供，
 *    故 basePath 刻意留空（''）。注意 common.ts 的 createRequestFunction 必须用 ??（而非 ||）判断该字段，
 *    否则空串会被当作假值跳过、回退到 axios baseURL 再叠加一次，导致 URL 多一层 /api 而 404。
 * 2. http.js 的响应拦截器默认解包 response.data，而生成代码期望拿到完整 AxiosResponse，
 *    故这里用 Proxy 强制注入 returnRaw: true。
 *
 * 分组：system（后台管理接口）、auth（通用认证接口，前后台共用）。
 */

type ApiCtor<T> = new (configuration: any, basePath?: string, axios?: any) => T

function createInstance<T>(ApiClass: ApiCtor<T>, ConfigurationClass: any): T {
  // basePath 刻意留空：前缀统一由 http.js 的 axios baseURL 提供（详见上方说明）
  const config = new ConfigurationClass({ basePath: '' })

  // 惰性创建代理：client-factory 处于模块初始化的循环依赖链上，
  // 在模块顶层直接 new Proxy(service) 可能取到尚未完成初始化的 service，故放到调用时创建。
  const axiosProxy = new Proxy(service, {
    get(target, prop) {
      if (prop === 'request') {
        return (reqConfig: any) => {
          reqConfig.returnRaw = true
          return target.request(reqConfig)
        }
      }
      return (target as any)[prop]
    },
  })

  return new ApiClass(config, '', axiosProxy)
}

/**
 * 创建 system 分组的 API 实例
 * @param ApiClass 生成的 API 类 (如 SysAppApi)
 */
export function createApi<T>(ApiClass: ApiCtor<T>): T {
  return createInstance(ApiClass, SystemConfiguration)
}

/**
 * 创建 auth 分组的 API 实例（登录/登出/刷新/注册等通用认证接口）
 * @param ApiClass 生成的 API 类 (如 AuthorizeApi)
 */
export function createAuthApi<T>(ApiClass: ApiCtor<T>): T {
  return createInstance(ApiClass, AuthConfiguration)
}
