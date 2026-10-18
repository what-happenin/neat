/**
 * 真实登录取 token 助手
 *
 * 与后端集成测试的 TestAuth 语义一致：用基线账号真实登录，拿到 access token。
 * 基线账号：superadmin / Qwe!23（与后端 tests/IntegrationTests/Helpers/TestAuth.cs 相同）。
 */
import type { AxiosInstance } from 'axios'
import { createAnonClient, withToken } from './client'
import { LOGIN_PATH, TEST_BASE_API } from './config'

/** 后端登录返回体（Tokens：accessToken + refreshToken）。 */
interface LoginResult {
  accessToken?: string
  refreshToken?: string | null
}

/** 基线账号常量（仅测试用）。 */
export const BASE_ACCOUNT = {
  userName: 'superadmin',
  password: 'Qwe!23',
}

/** 登录失败时抛出（携带状态码便于断言排错）。 */
export class LoginError extends Error {
  status: number

  constructor(status: number, message: string) {
    super(`登录失败(${status}): ${message}`)
    this.status = status
  }
}

/**
 * 同进程登录 token 缓存。
 * 后端登录端点挂 StrictPolicy 限流（默认 10 次/60 秒），多个用例共享同一账号时
 * 复用 token，避免把窗口打满触发 429（并行测试文件间同样需要串行，见 vitest.config.ts）。
 */
const tokenCache = new Map<string, string>()

/** 清空登录 token 缓存（供登出场景强制重新登录用）。 */
export function clearTokenCache(): void {
  tokenCache.clear()
}

/**
 * 用指定账号真实登录，返回带 Bearer 的 client。
 * @param userName 账号（默认 superadmin）
 * @param password 密码（默认 Qwe!23）
 */
export async function login(
  userName: string = BASE_ACCOUNT.userName,
  password: string = BASE_ACCOUNT.password,
): Promise<AxiosInstance> {
  // 命中缓存：直接注入既有 token（同一进程内同一账号只打一次登录接口）
  const cacheKey = `${userName}@${password}`
  const cached = tokenCache.get(cacheKey)
  if (cached)
    return withToken(cached, TEST_BASE_API)

  const anon = createAnonClient(TEST_BASE_API)
  // LoginDto 继承 VerifyCode，CodeKey/CodeValue 带 [Required] 必填校验（模型层校验不受业务豁免影响）；
  // 本地 Development 环境业务层已豁免校验，任意非空值与合法长度（>=4）即可通过。
  const resp = await anon.post(LOGIN_PATH, {
    userName,
    password,
    codeKey: 'it-test-key',
    codeValue: '1234',
  })

  const data = resp.data as { data?: LoginResult } & LoginResult
  const body: LoginResult = data.data ?? data
  const accessToken = body.accessToken

  if (!accessToken)
    throw new LoginError(resp.status, '响应中未找到 accessToken')

  tokenCache.set(cacheKey, accessToken)
  return withToken(accessToken, TEST_BASE_API)
}
