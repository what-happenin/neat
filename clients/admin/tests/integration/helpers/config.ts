/**
 * 前端集成测试环境配置
 *
 * 运行环境：Node（Vitest），无浏览器/DOM。
 * TEST_BASE_API：被测后端地址。默认 http://localhost:5200（与 .env.development 的 VITE_BASE_API 对齐）。
 */
export const TEST_BASE_API: string = process.env.TEST_BASE_API ?? 'http://localhost:5200'

/** 健康检查端点（与后端 HealthCheckExtensions 一致） */
export const HEALTH_PATH = '/health/live'

/** 登录接口（与后端 AuthorizeController 一致） */
export const LOGIN_PATH = '/api/auth/v1/auth/login'

/** 会话接口前缀（登出 / 会话列表） */
export const AUTH_PATH = '/api/auth/v1/auth'

/** 当前账号会话列表（Admin 域 IdentityUserController） */
export const SESSIONS_PATH = '/api/admin/identity/account/sessions'

/** 用户管理接口前缀（与 IdentityUserController 一致） */
export const IDENTITY_USERS_PATH = '/api/admin/identity/IdentityUsers'
