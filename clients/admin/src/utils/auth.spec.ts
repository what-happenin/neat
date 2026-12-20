import { describe, expect, it } from 'vitest'
import { shouldRequireCaptcha } from './auth'

describe('shouldRequireCaptcha（登录验证码是否需要展示/校验）', () => {
  it('验证码关闭时始终不要求（无论是否 dev）', () => {
    expect(shouldRequireCaptcha(false, false)).toBe(false)
    expect(shouldRequireCaptcha(false, true)).toBe(false)
  })

  it('验证码开启且非 dev 模式时要求', () => {
    expect(shouldRequireCaptcha(true, false)).toBe(true)
  })

  it('验证码开启但处于 dev 模式时跳过（本地开发绕过）', () => {
    expect(shouldRequireCaptcha(true, true)).toBe(false)
  })
})
