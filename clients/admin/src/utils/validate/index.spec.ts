/**
 * utils/validate/index.ts 单测：手机号 / 邮箱 / 密码复杂度正则
 *
 * 被测对象：4 个正则常量，以及由它们组装出的 `Validators`（可直接交给 Element Plus 表单的规则对象）。
 *
 * 为什么值得测：这是**前端第一道校验**，必须与后端下发的规则保持一致：
 *   - 写松了 → 非法输入被放过，等到提交才由后端报错，用户体验差；
 *   - 写紧了 → 合法输入被拦下，用户压根无法注册/改密（比放过更严重）。
 * 最容易写错的就是边界值（10 位手机号、缺顶级域的邮箱、少一个字符的密码），所以用例集中在边界上，
 * 而不是重复列举一堆正常样本。
 */
import { describe, expect, it } from 'vitest'
import {
  EMAIL_REGEX,
  PASSWORD_COMPLEXITY_REGEX,
  PASSWORD_MEDIUM_REGEX,
  PHONE_REGEX,
  Validators,
} from './index'

// 规则：`^1\d{10}$` —— 必须 1 开头 + 共 11 位纯数字。
describe('手机号正则 PHONE_REGEX', () => {
  it('只接受 11 位且以 1 开头的数字', () => {
    expect(PHONE_REGEX.test('13800138000')).toBe(true)
    expect(PHONE_REGEX.test('1380013800')).toBe(false) // 10 位
    expect(PHONE_REGEX.test('23800138000')).toBe(false) // 非 1 开头
    expect(PHONE_REGEX.test('1380013800a')).toBe(false) // 混入非数字
  })
})

// 规则：本地部分允许 `a.b` 形式，@ 之后必须带点分域名——即**必须有顶级域**。
describe('邮箱正则 EMAIL_REGEX', () => {
  it('接受常见邮箱，拒绝缺域名或含空格的输入', () => {
    expect(EMAIL_REGEX.test('a@b.com')).toBe(true)
    expect(EMAIL_REGEX.test('first.last@sub.example.com')).toBe(true)
    expect(EMAIL_REGEX.test('a@b')).toBe(false) // 缺顶级域
    expect(EMAIL_REGEX.test('a b@c.com')).toBe(false) // 含空格
  })
})

/*
 * 两档密码强度对应后端的两个枚举值，前端只做"提前拦一道"，最终判定仍在后端：
 *   STRONG（PASSWORD_COMPLEXITY_REGEX）：≥8 位 + 大写 + 小写 + 数字 + 特殊字符
 *   MEDIUM（PASSWORD_MEDIUM_REGEX）    ：≥8 位 + 字母 + 数字，带 /i 故大小写不敏感
 */
describe('密码复杂度正则', () => {
  it('强档 STRONG：8 位以上且同时含大小写、数字、特殊字符', () => {
    expect(PASSWORD_COMPLEXITY_REGEX.test('Abcd1234!')).toBe(true)
    expect(PASSWORD_COMPLEXITY_REGEX.test('abcd1234!')).toBe(false) // 缺大写
    expect(PASSWORD_COMPLEXITY_REGEX.test('Abcd1234')).toBe(false) // 缺特殊字符
    expect(PASSWORD_COMPLEXITY_REGEX.test('Abc123!')).toBe(false) // 不足 8 位
  })

  it('中档 MEDIUM：8 位以上且含字母与数字（大小写不敏感）', () => {
    expect(PASSWORD_MEDIUM_REGEX.test('abcd1234')).toBe(true) // /i 让全小写也通过
    expect(PASSWORD_MEDIUM_REGEX.test('abcdefgh')).toBe(false) // 缺数字
    expect(PASSWORD_MEDIUM_REGEX.test('abc123')).toBe(false) // 不足 8 位
  })
})

/*
 * 这里测的是"规则对象的形状"，不是再测一遍正则：Element Plus 要求规则含 pattern/message/trigger，
 * 形状不对时表现为**表单静默不校验**（不报错、也不提示），属于最难排查的一类问题。
 */
describe('验证器规则集 Validators', () => {
  it('每条规则都带 pattern/message/trigger，可直接交给 Element Plus', () => {
    // 用遍历而不是逐个断言：以后新增规则会自动纳入检查，不会出现"加了规则但漏了用例"
    for (const rule of Object.values(Validators)) {
      expect(rule.pattern).toBeInstanceOf(RegExp)
      // P1-5 起 message 改为函数（惰性读 i18n 词条），保证切换语言后校验提示跟随语言
      expect(typeof rule.message).toBe('function')
      expect(rule.trigger).toBe('blur')
    }
  })

  // 规则对象必须复用同一份正则常量：若某处改成内联副本，两边的规则就会各自漂移
  it('手机号规则复用同一份正则，避免两处维护', () => {
    expect(Validators.phone.pattern).toBe(PHONE_REGEX)
  })
})
