/**
 * 常用正则表达式
 */

// 密码复杂度正则: 至少8位，包含大小写字母、数字和特殊字符
export const PASSWORD_COMPLEXITY_REGEX = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$/

// 手机号正则
export const PHONE_REGEX = /^1\d{10}$/

// 邮箱正则
export const EMAIL_REGEX = /^(\w)+(\.\w+)*@(\w)+((\.\w+)+)$/

/**
 * 通用验证器工厂
 * 返回 Element Plus / Async Validator 兼容的验证规则对象
 */
export const Validators = {
  // 密码校验规则 (Element Plus)
  passwordComplexity: {
    pattern: PASSWORD_COMPLEXITY_REGEX,
    message: '8位以上，包含大小写字母、数字及特殊符号',
    trigger: 'blur',
  },

  // 手机号校验
  phone: {
    pattern: PHONE_REGEX,
    message: '手机号码格式不正确',
    trigger: 'blur',
  },

  // 邮箱校验
  email: {
    pattern: EMAIL_REGEX,
    message: '邮箱格式有误',
    trigger: 'blur',
  },
}
