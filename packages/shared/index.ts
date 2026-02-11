/**
 * 格式化字符串
 * @example formatString("Hello {0}", "World") => "Hello World"
 */
export function formatString(template: string, ...args: any[]): string {
  return template.replace(/{(\d+)}/g, (match, index) => {
    return typeof args[index] !== 'undefined' ? String(args[index]) : match
  })
}

/**
 * 检查拼接GET参数
 * @example appendParams("http://api.com", "id=1") => "http://api.com?id=1"
 */
export function appendParams(baseUrl: string, param: string): string {
  if (!baseUrl) return baseUrl
  if (typeof param !== 'string' || param.trim() === '') return baseUrl
  if (baseUrl.indexOf('?') === -1) {
    return baseUrl + '?' + param
  } else {
    return baseUrl + '&' + param
  }
}

/**
 * 删除HTML并返回指定长度 (纯文本化)
 * @param str HTML字符串
 * @param length 可选截取长度
 */
export function stripHtml(str: string, length?: number): string {
  if (!str) return ''
  
  // 移除空白符
  let s = str.replace(/(\n)/g, "")
    .replace(/(\t)/g, "")
    .replace(/(\r)/g, "")
    .replace(/\s+/g, " ") // 压缩多个空格
  
  // 移除HTML标签
  s = s.replace(/<\/?[^>]*>/g, "")
  
  // 解码常见实体 (参考 Admin 的 toPlain)
  s = s.replace(/&nbsp;/g, ' ')
       .replace(/&amp;/g, '&')
       .replace(/&lt;/g, '<')
       .replace(/&gt;/g, '>')
       .replace(/&quot;/g, '"')
       .replace(/&#39;/g, '\'')

  s = s.trim()

  // 如果超出指定长度，则截取并使用省略号
  if (length && length > 0 && s.length > length) {
    return s.substr(0, length) + '...'
  } else {
    return s
  }
}

/**
 * 简单的日期时间戳转换
 */
export function convertDateTime(dateString: string | Date): number {
  return new Date(dateString).getTime()
}

export * from './tree'
export * from './validator'
