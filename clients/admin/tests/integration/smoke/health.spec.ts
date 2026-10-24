/**
 * 冒烟（Smoke）集成测试 —— 真实打后端
 *
 * 目标：30 秒内确认「后端在线 → 能登录 → 带 token 能查列表」。任何一个失败说明
 * 环境问题（后端未启动 / 账号不可用 / 契约断裂），后续用例全无意义。
 * 依赖：本地后端已启动于 http://localhost:5200（可用 TEST_BASE_API 覆盖）。
 */
import { describe, expect, it } from 'vitest'
import { expectOk } from '../helpers/asserts'
import { createAnonClient } from '../helpers/client'
import { HEALTH_PATH, IDENTITY_USERS_PATH, TEST_BASE_API } from '../helpers/config'
import { login } from '../helpers/login'

describe('冒烟（Smoke）', () => {
  it('后端健康检查可达', async () => {
    const anon = createAnonClient()
    const resp = await anon.get(HEALTH_PATH)
    expectOk<{ status: string }>(resp)
    expect(resp.data).toMatchObject({ status: 'Healthy' })
  })

  it('基线账号可真实登录并拿到 token', async () => {
    const authed = await login()
    // login() 成功即已携带 Bearer；此处验证 client 可用（任意只读接口）
    const resp = await authed.get(`${IDENTITY_USERS_PATH}?pageSize=1&pageIndex=1`)
    expect(resp.status).toBe(200)
  })

  it('带 token 分页查询用户返回真实数据', async () => {
    const authed = await login()
    const resp = await authed.get(`${IDENTITY_USERS_PATH}?pageSize=5&pageIndex=1&fields=id,userName,realName`)
    const items = expectOk<unknown[]>(resp)
    expect(Array.isArray(items)).toBe(true)
  })
})

// 为便于失败时定位环境问题，打印被测后端地址
describe.skip('环境提示', () => {
  it(`被测后端：${TEST_BASE_API}`, () => {})
})
