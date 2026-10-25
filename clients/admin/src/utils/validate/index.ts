import i18n from '@/locales'

/**
 * 常用正则表达式与表单校验规则
 */

// 密码复杂度正则: 至少8位，包含大小写字母、数字和特殊字符
export const PASSWORD_COMPLEXITY_REGEX = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$/

// 密码复杂度（中）正则: 至少8位，包含字母和数字（对应后端 MEDIUM 档）
export const PASSWORD_MEDIUM_REGEX = /^(?=.*[A-Z])(?=.*\d).{8,}$/i

// 手机号正则
export const PHONE_REGEX = /^1\d{10}$/

// 邮箱正则
export const EMAIL_REGEX = /^(\w)+(\.\w+)*@(\w)+((\.\w+)+)$/

/**
 * 通用验证器工厂
 * 返回 Element Plus / Async Validator 兼容的验证规则对象
 * 注：message 用函数形式读取 i18n 词条（P1-5），保证切换语言后校验提示跟随语言
 */
export const Validators = {
  // 密码校验规则 (Element Plus)
  passwordComplexity: {
    pattern: PASSWORD_COMPLEXITY_REGEX,
    message: () => i18n.global.t('common.validate.passwordComplexity'),
    trigger: 'blur',
  },

  // 密码校验规则（中：长度≥8 且含字母+数字，对应后端默认 MEDIUM；用于改密/重置）
  passwordMedium: {
    pattern: PASSWORD_MEDIUM_REGEX,
    message: () => i18n.global.t('common.validate.passwordMedium'),
    trigger: 'blur',
  },

  // 手机号校验
  phone: {
    pattern: PHONE_REGEX,
    message: () => i18n.global.t('common.validate.phone'),
    trigger: 'blur',
  },

  // 邮箱校验
  email: {
    pattern: EMAIL_REGEX,
    message: () => i18n.global.t('common.validate.email'),
    trigger: 'blur',
  },
}
