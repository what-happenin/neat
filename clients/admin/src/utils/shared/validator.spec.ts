import { describe, expect, it } from 'vitest'
import {
  EMAIL_REGEX,
  PASSWORD_COMPLEXITY_REGEX,
  PASSWORD_MEDIUM_REGEX,
  PHONE_REGEX,
  Validators,
} from './validator'

describe('手机号正则 PHONE_REGEX', () => {
  it('只接受 11 位且以 1 开头的数字', () => {
    expect(PHONE_REGEX.test('13800138000')).toBe(true)
    expect(PHONE_REGEX.test('1380013800')).toBe(false) // 10 位
    expect(PHONE_REGEX.test('23800138000')).toBe(false) // 非 1 开头
    expect(PHONE_REGEX.test('1380013800a')).toBe(false)
  })
})

describe('邮箱正则 EMAIL_REGEX', () => {
  it('接受常见邮箱，拒绝缺域名或含空格的输入', () => {
    expect(EMAIL_REGEX.test('a@b.com')).toBe(true)
    expect(EMAIL_REGEX.test('first.last@sub.example.com')).toBe(true)
    expect(EMAIL_REGEX.test('a@b')).toBe(false) // 缺顶级域
    expect(EMAIL_REGEX.test('a b@c.com')).toBe(false)
  })
})

describe('密码复杂度正则', () => {
  it('强档 STRONG：8 位以上且同时含大小写、数字、特殊字符', () => {
    expect(PASSWORD_COMPLEXITY_REGEX.test('Abcd1234!')).toBe(true)
    expect(PASSWORD_COMPLEXITY_REGEX.test('abcd1234!')).toBe(false) // 缺大写
    expect(PASSWORD_COMPLEXITY_REGEX.test('Abcd1234')).toBe(false) // 缺特殊字符
    expect(PASSWORD_COMPLEXITY_REGEX.test('Abc123!')).toBe(false) // 不足 8 位
  })

  it('中档 MEDIUM：8 位以上且含字母与数字（大小写不敏感）', () => {
    expect(PASSWORD_MEDIUM_REGEX.test('abcd1234')).toBe(true)
    expect(PASSWORD_MEDIUM_REGEX.test('abcdefgh')).toBe(false) // 缺数字
    expect(PASSWORD_MEDIUM_REGEX.test('abc123')).toBe(false) // 不足 8 位
  })
})

describe('验证器规则集 Validators', () => {
  it('每条规则都带 pattern/message/trigger，可直接交给 Element Plus', () => {
    for (const rule of Object.values(Validators)) {
      expect(rule.pattern).toBeInstanceOf(RegExp)
      expect(typeof rule.message).toBe('string')
      expect(rule.trigger).toBe('blur')
    }
  })

  it('手机号规则复用同一份正则，避免两处维护', () => {
    expect(Validators.phone.pattern).toBe(PHONE_REGEX)
  })
})
