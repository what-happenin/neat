import type { AxiosInstance, AxiosRequestConfig } from 'axios'
import service from '@/request/http' // 引入现有的 axios 实例
import { Configuration as AuthConfiguration } from './generated/auth'
import { Configuration as SystemConfiguration } from './generated/system'

/**
 * 创建 API 实例的工厂函数
 *
 * 背景与约定：
 * 1. 生成客户端默认用 configuration.basePath 拼 URL，而本项目前缀统一由 http.ts 的 axios baseURL 提供，
 *    故 basePath 刻意留空（''）。注意 common.ts 的 createRequestFunction 必须用 ??（而非 ||）判断该字段，
 *    否则空串会被当作假值跳过、回退到 axios baseURL 再叠加一次，导致 URL 多一层 /api 而 404。
 * 2. http.ts 的响应拦截器默认解包 response.data，而生成代码期望拿到完整 AxiosResponse，
 *    故这里用 Proxy 强制注入 returnRaw: true。
 *
 * 分组：system（后台管理接口）、auth（通用认证接口，前后台共用）。
 */

/** 生成客户端接受的配置类型（system / auth 两个分组的 Configuration 结构一致，取并集） */
type GeneratedConfiguration = AuthConfiguration | SystemConfiguration

/**
 * 生成 API 类的构造签名（对齐 generated 各分组 base.ts 中 BaseAPI 的 constructor）。
 *
 * 注意：构造签名在 `strictFunctionTypes` 下按**逆变**校验，因此这里不能用
 * `{ basePath?: string }` 这类"最小形状"（它无法赋值给完整的 Configuration，会因缺少
 * `isJsonMime` 等成员而报错），必须使用生成 Configuration 的真实类型或其并集。
 */
type ApiCtor<T> = new (configuration?: GeneratedConfiguration, basePath?: string, axios?: AxiosInstance) => T

/** 生成 Configuration 类的构造签名 */
type ConfigurationCtor = new (params: { basePath?: string }) => GeneratedConfiguration

/**
 * 生成客户端用 `URLSearchParams` 拼接查询串，会把 `null` 序列化成字面量 "null"；
 * 而后端（如 `bool? isActive`、`int? roleId`、`long? parentId`）收到 "null" 会绑定失败并返回 422。
 * 这里在发出请求前统一剔除值为 "null" 的查询参数，避免各页面逐个做空值防御。
 */
function stripNullQueryParams(url: string): string {
  const index = url.indexOf('?')
  if (index < 0)
    return url
  const path = url.slice(0, index)
  const search = new URLSearchParams(url.slice(index + 1))
  for (const key of [...search.keys()]) {
    if (search.get(key) === 'null')
      search.delete(key)
  }
  const query = search.toString()
  return query ? `${path}?${query}` : path
}

function createInstance<T>(ApiClass: ApiCtor<T>, ConfigurationClass: ConfigurationCtor): T {
  // basePath 刻意留空：前缀统一由 http.ts 的 axios baseURL 提供（详见上方说明）
  const config = new ConfigurationClass({ basePath: '' })

  // 惰性创建代理：client-factory 处于模块初始化的循环依赖链上，
  // 在模块顶层直接 new Proxy(service) 可能取到尚未完成初始化的 service，故放到调用时创建。
  const axiosProxy = new Proxy(service, {
    get(target, prop, receiver) {
      if (prop === 'request') {
        return (reqConfig: AxiosRequestConfig) => {
          reqConfig.returnRaw = true
          if (typeof reqConfig.url === 'string')
            reqConfig.url = stripNullQueryParams(reqConfig.url)
          return target.request(reqConfig)
        }
      }
      return Reflect.get(target, prop, receiver)
    },
  })

  return new ApiClass(config, '', axiosProxy)
}

/**
 * 创建 system 分组的 API 实例
 * @param ApiClass 生成的 API 类 (如 OpenApiClientApi)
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
