/**
 * axios 模块增强：本项目在请求配置上追加了自定义字段 `returnRaw`。
 *
 * 背景：`src/request/http.ts` 的响应拦截器默认解包 `response.data`，
 * 而 `api/client-factory.ts` 与生成客户端需要拿到完整 `AxiosResponse`，
 * 因此通过 `returnRaw: true` 显式声明"不解包"。
 */
import 'axios'

declare module 'axios' {
  interface AxiosRequestConfig<_D = any> { // eslint-disable-line no-unused-vars
    /** 为 true 时响应拦截器不解包 response.data，返回完整 AxiosResponse */
    returnRaw?: boolean
  }
}
