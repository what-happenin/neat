// 通用字符串处理工具函数集合
// 说明：本文件用于放置与字符串清洗、格式化等相关的通用方法，
// 便于在各业务页面复用，避免重复实现。

/**
 * 将富文本/HTML 内容转为纯文本（用于列表概览单行省略显示）
 * - 去除所有 HTML 标签
 * - 解常见 HTML 实体
 * - 压缩多余空白
 */
export function toPlain(val) {
  if (val == null)
    return ''
  let s = String(val)
  // 去标签
  s = s.replace(/<[^>]*>/g, ' ')
  // 解常见实体
  s = s
    .replace(/&nbsp;/g, ' ')
    .replace(/&amp;/g, '&')
    .replace(/&lt;/g, '<')
    .replace(/&gt;/g, '>')
    .replace(/&quot;/g, '"')
    .replace(/&#39;/g, '\'')
  // 压缩空白
  s = s.replace(/\s+/g, ' ').trim()
  return s
}

// 后续可在此新增：
// - 格式化工具（如千分位、金额/分值格式化）
// - 文本截断/高亮/脱敏等
