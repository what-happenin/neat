/**
 * 字符串 / HTML / 日期 通用格式化工具
 */

// 静态正则提到模块作用域，避免每次调用重复编译
const FORMAT_STRING_RE = /\{(\d+)\}/g
const NEWLINE_RE = /\n/g
const TAB_RE = /\t/g
const CARRIAGE_RETURN_RE = /\r/g
const WHITESPACE_RE = /\s+/g
const HTML_TAG_RE = /<[^>]*>/g
const NBSP_ENTITY_RE = /&nbsp;/g
const AMP_ENTITY_RE = /&amp;/g
const LT_ENTITY_RE = /&lt;/g
const GT_ENTITY_RE = /&gt;/g
const QUOT_ENTITY_RE = /&quot;/g
const APOS_ENTITY_RE = /&#39;/g

/**
 * 格式化字符串
 * @example formatString("Hello {0}", "World") => "Hello World"
 */
export function formatString(template: string, ...args: unknown[]): string {
  return template.replace(FORMAT_STRING_RE, (match, index: string) => {
    const i = Number(index)
    return typeof args[i] !== 'undefined' ? String(args[i]) : match
  })
}

/**
 * 删除HTML并返回指定长度 (纯文本化)
 * @param str HTML字符串
 * @param length 可选截取长度
 */
export function stripHtml(str: string, length?: number): string {
  if (!str)
    return ''

  // 移除空白符
  let s = str.replace(NEWLINE_RE, '')
    .replace(TAB_RE, '')
    .replace(CARRIAGE_RETURN_RE, '')
    .replace(WHITESPACE_RE, ' ') // 压缩多个空格

  // 移除HTML标签
  s = s.replace(HTML_TAG_RE, '')

  // 解码常见实体 (参考 Admin 的 toPlain)
  s = s.replace(NBSP_ENTITY_RE, ' ')
    .replace(AMP_ENTITY_RE, '&')
    .replace(LT_ENTITY_RE, '<')
    .replace(GT_ENTITY_RE, '>')
    .replace(QUOT_ENTITY_RE, '"')
    .replace(APOS_ENTITY_RE, '\'')

  s = s.trim()

  // 如果超出指定长度，则截取并使用省略号
  if (length && length > 0 && s.length > length)
    return `${s.substr(0, length)}...`
  else
    return s
}

/**
 * 简单的日期时间戳转换
 */
export function convertDateTime(dateString: string | Date): number {
  return new Date(dateString).getTime()
}

/**
 * 格式化日期时间为可读字符串（YYYY-MM-DD HH:mm[:ss]），供列表时间列等场景统一使用
 * @param value 日期（ISO 字符串 / Date 实例 / 可解析串），空值返回空串
 * @param withSeconds 是否精确到秒（默认仅到分，如 2026-10-24 09:30）
 * @returns 格式化后的字符串；无法解析时原样返回，避免列表静默显示残缺/NaN
 */
export function formatDateTime(value?: string | Date | null, withSeconds = false): string {
  if (!value)
    return ''
  const d = typeof value === 'string' ? new Date(value) : value
  if (Number.isNaN(d.getTime()))
    return String(value)
  const pad = (n: number) => String(n).padStart(2, '0')
  const base = `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}`
  return withSeconds ? `${base}:${pad(d.getSeconds())}` : base
}
