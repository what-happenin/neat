import config from '/public/config.js'

// URL / 文件地址拼接工具
// 处理图片/附件的相对路径 → 绝对地址（对接本地/OSS 单活）

// 静态正则提到模块作用域，避免每次调用重复编译
const PROTOCOL_URL_RE = /^(https?:)?\/\//i
const BLOB_OR_DATA_URL_RE = /^blob:|^data:/i
const IMG_SRC_RE = /<img [^>]*src=['"]([^'"]+)[^>]*>/gi
const SOURCE_SRC_RE = /<source [^>]*src=['"]([^'"]+)[^>]*>/gi

/**
 * 转换成绝对地址（支持本地/OSS 单活）
 * @param {string} url 相对路径或绝对路径
 * @returns {string} 完整的 URL
 */
export function loadFile(url?: string | null): string {
  if (!url)
    return ''
  const u = String(url).trim()
  // 1) 绝对地址/浏览器源直通
  if (PROTOCOL_URL_RE.test(u) || BLOB_OR_DATA_URL_RE.test(u))
    return u
  // 2) 根路径相对地址：拼接后端 baseApi（静态与API同源时可直接返回 u）
  if (u.startsWith('/'))
    return config.baseApi + u
  // 3) 其他相对地址：保持不变
  return u
}

/**
 * 将编辑器内容中的图片/视频路径转换为绝对地址（用于展示）
 * @param {string} val HTML 内容
 * @returns {string} 处理后的 HTML
 */
export function loadEditor(val?: string | null): string {
  if (!val)
    return ''
  let newVal = val.replace(IMG_SRC_RE, (match: string, capture: string) => {
    if (!capture.toLowerCase().startsWith('http'))
      return match.replace(capture, config.baseApi + capture)
    return match
  })
  newVal = newVal.replace(SOURCE_SRC_RE, (match: string, capture: string) => {
    if (!capture.toLowerCase().startsWith('http'))
      return match.replace(capture, config.baseApi + capture)
    return match
  })
  return newVal
}

/**
 * 将编辑器内容中的图片/视频路径转换为相对地址（用于保存）
 * @param {string} val HTML 内容
 * @returns {string} 处理后的 HTML
 */
export function replaceEditor(val?: string | null): string {
  if (!val)
    return ''
  let newVal = val.replace(IMG_SRC_RE, (match: string, capture: string) => {
    if (capture.includes(config.baseApi))
      return match.replace(config.baseApi, '')
    return match
  })
  newVal = newVal.replace(SOURCE_SRC_RE, (match: string, capture: string) => {
    if (capture.includes(config.baseApi))
      return match.replace(config.baseApi, '')
    return match
  })
  return newVal
}
