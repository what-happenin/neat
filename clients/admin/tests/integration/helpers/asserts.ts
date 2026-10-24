import type { AxiosResponse } from 'axios'
/**
 * 集成测试断言助手
 *
 * 统一处理后端两种返回：
 * 1. 标准信封：{ data: ... } 或 { code, message, data }（本项目实际为「直接返回 data」，
 *    但登录接口等会有嵌套信封，故统一按「有 data 字段则取 data，否则取整体」收窄）。
 * 2. 非 2xx：ASP.NET Core Problem Details（{ type/title/status/errors }）。
 */
import { expect } from 'vitest'

/** 从 axios response（已解包 data）中收窄出业务数据（兼容 { data: X } 信封）。 */
export function unwrap<T>(resp: AxiosResponse): T {
  const data = resp.data
  if (data && typeof data === 'object' && 'data' in data)
    return (data as { data: T }).data
  return data as T
}

/** 断言 axios 请求成功（2xx）并返回解包后的业务数据。 */
export function expectOk<T>(resp: AxiosResponse): T {
  expect(resp.status).toBeGreaterThanOrEqual(200)
  expect(resp.status).toBeLessThan(300)
  return unwrap<T>(resp)
}

/** 断言响应为 JSON Problem Details 且状态码匹配（用于 4xx 权限/校验失败）。 */
export function expectProblem(resp: AxiosResponse, status: number): { title?: string, errors?: Record<string, string[]> } {
  expect(resp.status).toBe(status)
  const body = resp.data as { title?: string, errors?: Record<string, string[]> }
  return body
}

/** 便捷断言：未认证请求返回 401。 */
export function expect401(resp: AxiosResponse): void {
  expectProblem(resp, 401)
}

/** 便捷断言：已认证但无权限返回 403。 */
export function expect403(resp: AxiosResponse): void {
  expectProblem(resp, 403)
}
