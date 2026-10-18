import type { AxiosError } from 'axios'
/**
 * 主链路 —— 认证（登录 → 凭证可用 → 登出 → 令牌失效）
 *
 * 真实调用后端：登录取 token、带 token 访问受保护接口、登出后原 token 应 401。
 * 依赖：本地后端已启动（:5200）。
 */
import { describe, expect, it } from 'vitest'
import { expectOk } from '../helpers/asserts'
import { createAnonClient } from '../helpers/client'
import { AUTH_PATH, IDENTITY_USERS_PATH, LOGIN_PATH, SESSIONS_PATH, TEST_BASE_API } from '../helpers/config'
import { login } from '../helpers/login'

/** 满足后端强密码正则（大写+小写+数字+符号，长度≥8）的测试密码。 */
const TEST_PASSWORD = 'ItSmoke!2026'

/** 自建专用账号唯一名（登出用例专用，避免踢出共享 superadmin 会话影响并行测试）。 */
function uniqueName(prefix: string): string {
  return `it_${prefix}_${Date.now().toString(36)}_${Math.random().toString(36).slice(2, 6)}`
}

describe('主链路 - 认证', () => {
  it('错误密码登录应返回 401/4xx（Problem Details）', async () => {
    const anon = createAnonClient()
    let status = 0
    try {
      await anon.post(LOGIN_PATH, {
        userName: 'superadmin',
        password: 'WrongPass!123',
        codeKey: 'it-test-key',
        codeValue: '1234',
      })
    }
    catch (err) {
      status = (err as AxiosError).response?.status ?? 0
    }
    expect([400, 401, 422]).toContain(status)
  })

  it('登录成功后带 token 可访问受保护接口', async () => {
    const authed = await login()
    const resp = await authed.get(SESSIONS_PATH)
    expectOk<unknown[]>(resp)
  })

  it('登出后原 access token 失效（后续请求 401）', async () => {
    // 用专用账号验证登出踢号：不污染共享的 superadmin 会话（登出会触发按 userId 的全站踢出）
    const admin = await login()
    const userName = uniqueName('logout')
    const created = await admin.post(IDENTITY_USERS_PATH, {
      userName,
      realName: '登出测试账号',
      password: TEST_PASSWORD,
      roleId: 5, // 普通用户（无后台权限，仅验证踢出语义）
      status: 0,
    })
    const createdBody = expectOk<{ id: number }>(created)

    try {
      const target = await login(userName, TEST_PASSWORD)
      // 登出（Auth 域下独立端点）
      const logoutResp = await target.post(`${AUTH_PATH}/logout`)
      expect([200, 204]).toContain(logoutResp.status)

      // 原 token 再次访问应失效
      let status = 0
      try {
        await target.get(SESSIONS_PATH)
      }
      catch (err) {
        status = (err as AxiosError).response?.status ?? 0
      }
      expect(status).toBe(401)
    }
    finally {
      // 清理专用账号（已登出踢号，需用 superadmin 删除）
      try {
        await admin.delete(`${IDENTITY_USERS_PATH}/${createdBody.id}`)
      }
      catch {
        // 删除失败不阻塞断言（可能已被删）
      }
    }
  })
})

// 环境提示（被测后端地址，便于失败定位）
describe.skip('环境提示', () => {
  it(`被测后端：${TEST_BASE_API}`, () => {})
})
