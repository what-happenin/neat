// 原型数据：登录 / 注册 / 忘记密码（写死，不对接后端）
// 将来的真实接入：把 mockLogin / mockResetPassword 替换为 api/login.ts 的真实 client 即可
import type { IAuthLoginRes, IUserInfoRes } from '@/api/types/login'

/** 登录表单（字段命名尽量贴近后端 ILoginForm） */
export interface ILoginFormMock {
  username: string
  password: string
}

/** 注册表单 */
export interface IRegisterFormMock {
  username: string
  nickname: string
  password: string
  confirmPassword: string
}

/** 忘记密码表单 */
export interface IForgetFormMock {
  username: string
  code: string
  password: string
  confirmPassword: string
}

/** 演示账号（原型只做"非空即可进入"校验，不校验账号存在性；这里供界面提示用） */
export const demoAccounts = [
  { username: 'admin', password: '123456', nickname: '管理员' },
  { username: 'user', password: '123456', nickname: '体验用户' },
] as const

/** 表单校验规则（原型：非空即可 + 密码一致性） */
export const authRules = {
  username: { required: true, message: '请输入账号' },
  nickname: { required: true, message: '请输入昵称' },
  password: { required: true, message: '请输入密码' },
  confirmPassword: { required: true, message: '请再次输入密码' },
  code: { required: true, message: '请输入验证码' },
}

/** 记住账号的 storage key（原型为本地演示态） */
export const REMEMBER_KEY = 'neat_prototype_remember_username'

/**
 * 校验登录表单
 * @returns 错误文案，空串表示通过
 */
export function validateLogin(form: ILoginFormMock): string {
  if (!form.username?.trim())
    return authRules.username.message
  if (!form.password?.trim())
    return authRules.password.message
  return ''
}

/**
 * 校验注册表单
 */
export function validateRegister(form: IRegisterFormMock): string {
  if (!form.username?.trim())
    return authRules.username.message
  if (!form.nickname?.trim())
    return authRules.nickname.message
  if (!form.password?.trim())
    return authRules.password.message
  if (!form.confirmPassword?.trim())
    return authRules.confirmPassword.message
  if (form.password !== form.confirmPassword)
    return '两次输入的密码不一致'
  return ''
}

/**
 * 校验忘记密码表单
 */
export function validateForget(form: IForgetFormMock): string {
  if (!form.username?.trim())
    return authRules.username.message
  if (!form.code?.trim())
    return authRules.code.message
  if (!form.password?.trim())
    return authRules.password.message
  if (!form.confirmPassword?.trim())
    return authRules.confirmPassword.message
  if (form.password !== form.confirmPassword)
    return '两次输入的密码不一致'
  return ''
}

/** 手机号验证码登录表单 */
export interface ISmsLoginFormMock {
  phone: string
  code: string
}

/**
 * 校验短信登录表单
 */
export function validateSmsLogin(form: ISmsLoginFormMock): string {
  if (!form.phone?.trim())
    return '请输入手机号'
  if (!/^1\d{10}$/.test(form.phone.trim()))
    return '手机号格式不正确'
  if (!form.code?.trim())
    return '请输入验证码'
  return ''
}

/**
 * 模拟登录：任意手机号 + 任意验证码即可进入，返回写死的 token
 */
export function mockSmsLogin(_form: ISmsLoginFormMock): IAuthLoginRes {
  return { token: 'mock-prototype-token', expiresIn: 604800 }
}

/** 模拟短信登录后的用户信息（昵称取手机尾号） */
export function mockSmsUserInfo(form: ISmsLoginFormMock): IUserInfoRes {
  const phone = form.phone.trim()
  return {
    userId: 1,
    username: phone,
    nickname: `用户${phone.slice(-4)}`,
    avatar: '',
    phone,
  }
}

/**
 * 模拟登录：任意非空账号即可进入，返回写死的 token。
 * expiresIn 给 7 天，保证刷新页面后仍是"已登录"演示态（不接后端）。
 */
export function mockLogin(_form: ILoginFormMock): IAuthLoginRes {
  // 模拟网络延迟，形成 loading 演示
  return { token: 'mock-prototype-token', expiresIn: 604800 }
}

/** 模拟登录后的用户信息（取演示账号昵称，找不到就用输入值） */
export function mockUserInfo(form: ILoginFormMock): IUserInfoRes {
  const demo = demoAccounts.find(item => item.username === form.username.trim())
  return {
    userId: 1,
    username: form.username.trim(),
    nickname: demo?.nickname ?? form.username.trim(),
    avatar: '',
  }
}

/** 模拟发送验证码（原型：任意 6 位数字即可） */
export function mockSendCode(username: string): void {
  // 只为演示“发送验证码”的交互，无真实下发
  void username
}
