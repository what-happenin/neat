/**
 * 常用正则表达式与验证器
 */

// 密码复杂度正则: 至少8位，包含大小写字母、数字和特殊字符
export const PASSWORD_COMPLEXITY_REGEX = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$/

export const Validators = {
  // 密码校验规则 (Element Plus)
  passwordComplexity: { 
    pattern: PASSWORD_COMPLEXITY_REGEX, 
    message: '密码至少8位，包含大小写字母、数字和特殊字符', 
    trigger: 'blur' 
  },
  
  // 手机号校验
  phone: {
    pattern: /^1[0-9]{10}$/,
    message: '手机号码格式不正确',
    trigger: 'blur'
  },
  
  // 邮箱校验
  email: {
    pattern: /^(\w)+(\.\w+)*@(\w)+((\.\w+)+)$/,
    message: '邮箱格式有误',
    trigger: 'blur'
  }
}
