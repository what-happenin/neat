/**
 * request/http.ts 单测：后端错误消息归一化 `extractErrorMessage`。
 *
 * 只测纯函数语义，不 mock 真实 HTTP：覆盖 errors 拼接 / title / message / 字符串体 / 兜底，
 * 以及 404/500 的状态码映射、423 保留原始消息等边界。
 *
 * 说明（为何不测整条 axios 链路）：http.ts 的拦截器与 token 刷新队列强耦合
 * pinia store、axios 实例与 element-plus 弹窗，属"插桩型"代码；抽取出的消息归一化
 * 是其中最独立、价值最高的纯逻辑，这里就近测试它即可满足治理目标。
 */
import { beforeEach, describe, expect, it, vi } from 'vitest'

import { extractErrorMessage } from './http'

// 隔离 http.ts 顶层的重依赖（axios 实例 / 配置 / 弹窗 / store），只验证纯函数
vi.mock('axios', () => {
  const handler = { use: vi.fn() }
  // axios 实例需在顶层被 http.ts 调用（create / interceptors.*.use / defaults.baseURL），
  // 这里用 unknown 收窄，绕开 vi.fn() 的 Mock<Procedure> 类型限制
  const service = vi.fn() as unknown as {
    create: () => unknown
    interceptors: { request: typeof handler, response: typeof handler }
    defaults: { baseURL: string }
    isCancel: (x: unknown) => boolean
  }
  service.create = vi.fn(() => service)
  service.interceptors = { request: handler, response: handler }
  service.defaults = { baseURL: '' }
  service.isCancel = vi.fn(() => false)
  return { default: service }
})
vi.mock('@/config', () => ({ getBaseApi: () => 'http://localhost:5200' }))
vi.mock('element-plus', () => ({ ElMessage: { error: vi.fn(), success: vi.fn() }, ElMessageBox: { confirm: vi.fn() } }))
vi.mock('../utils/auth', () => ({ getToken: vi.fn(), setToken: vi.fn() }))
vi.mock('../utils/storage', () => ({ getItem: vi.fn(() => 'zh-CN'), STORAGE_KEYS: { lang: 'lang', token: 'token' } }))
vi.mock('../stores/user', () => ({ useUserStore: () => ({ updateToken: vi.fn(), logout: vi.fn() }) }))

describe('extractErrorMessage（错误消息归一化）', () => {
  beforeEach(() => {
    vi.clearAllMocks()
  })

  describe('兜底', () => {
    it('无数据与状态码时返回兜底文案', () => {
      expect(extractErrorMessage(undefined, undefined, '请求失败')).toBe('请求失败')
      expect(extractErrorMessage(null, undefined, '请求失败')).toBe('请求失败')
    })
  })

  describe('数据形状优先级：errors > title > message > 字符串', () => {
    it('errors 字段拼接优先', () => {
      const data = { errors: { Name: ['不能为空', '长度超限'], Code: ['已存在'] } }
      expect(extractErrorMessage(data, undefined, '请求失败')).toBe('不能为空; 长度超限; 已存在')
    })

    it('无 errors 时取 title（Problem Details）', () => {
      expect(extractErrorMessage({ title: '参数校验失败' }, undefined, '请求失败')).toBe('参数校验失败')
    })

    it('无 title 时取 message', () => {
      expect(extractErrorMessage({ message: '库存不足' }, undefined, '请求失败')).toBe('库存不足')
    })

    it('字符串体直接透出', () => {
      expect(extractErrorMessage('some server text', undefined, '请求失败')).toBe('some server text')
    })
  })

  describe('hTTP 状态码映射', () => {
    it('404 → 通用文案（覆盖原始 title）', () => {
      expect(extractErrorMessage({ title: '自定义404' }, 404, '请求失败')).toBe('请求的资源未找到')
    })

    it('500 → 通用文案', () => {
      expect(extractErrorMessage({ title: '自定义500' }, 500, '请求失败')).toBe('服务器内部错误，请联系管理员')
    })

    it('423 保留原始消息（账户锁定，后端通常带"请 X 分钟后重试"）', () => {
      expect(extractErrorMessage({ message: '账号已锁定，请于 5 分钟后重试' }, 423, '请求失败')).toBe('账号已锁定，请于 5 分钟后重试')
    })

    it('其他状态码不覆盖、透出原始描述', () => {
      expect(extractErrorMessage({ message: '自定义业务错误' }, 409, '请求失败')).toBe('自定义业务错误')
    })
  })
})
