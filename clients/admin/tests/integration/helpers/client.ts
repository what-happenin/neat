import type { AxiosInstance } from 'axios'
/**
 * 前端集成测试专用 HTTP 客户端
 *
 * 不直接复用生产 src/request/http.ts：它强耦合 import.meta.env / ElMessage / Pinia store /
 * localStorage，在 Node(Vitest) 环境下无法正常 lint 与实例化。
 * 这里建轻量 axios 实例：仅保留 token 注入，不做 UI 弹窗与刷新重试，
 * 保证「真实调后端接口」的集成语义（契约 + 状态），同时保持测试可独立运行。
 */
import axios from 'axios'
import { TEST_BASE_API } from './config'

/** 创建一个不带认证的请求 client（用于登录、健康检查等匿名接口）。 */
export function createAnonClient(baseURL: string = TEST_BASE_API): AxiosInstance {
  return axios.create({
    baseURL,
    timeout: 30_000,
    headers: { 'Content-Type': 'application/json;charset=utf-8' },
  })
}

/** 在匿名 client 基础上注入 Bearer token，返回带认证的 client。 */
export function withToken(accessToken: string, baseURL: string = TEST_BASE_API): AxiosInstance {
  const client = createAnonClient(baseURL)
  client.interceptors.request.use((config) => {
    config.headers.Authorization = `Bearer ${accessToken}`
    return config
  })
  return client
}
