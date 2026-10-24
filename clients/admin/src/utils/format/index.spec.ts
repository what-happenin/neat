/**
 * utils/format/index.ts 单测：格式化与文本处理工具
 *
 * 被测对象（都是纯函数，无副作用，所以不需要任何环境准备）：
 *   formatString     文案占位符替换（{0} {1} 风格）
 *   stripHtml        富文本转纯文本（列表摘要、日志展示会用到）
 *   convertDateTime  时间字符串转毫秒时间戳
 *
 * 为什么值得测：这几个函数被大量页面复用。一旦回归，表现往往是"某个列表的摘要少了一段"
 * 或"某个链接被拼出两个 ?"这类肉眼很难发现的错——人工点页面基本发现不了。
 * 因此这里锁的是**语义**（哪些输入算空、截断怎么补省略号），而不是实现细节。
 */
import { describe, expect, it } from 'vitest'
import { convertDateTime, formatDateTime, formatString, stripHtml } from './index'

// 占位符按 {0} {1} 的序号取值。注意它允许同一序号重复出现（`{0}` 写几次就替换几次），
// 这一点容易被"只能替换一次"的实现改坏，故专门用例锁定。
describe('formatString', () => {
  it('按序号替换占位符，且允许同一占位符重复出现', () => {
    expect(formatString('Hello {0}', 'World')).toBe('Hello World')
    expect(formatString('{0}-{1}-{0}', 'a', 'b')).toBe('a-b-a')
  })

  // 参数给少了：既不能抛错，也不能把 {1} 变成空串。
  // 若变成空串，前端会静默显示残缺文案（例如"共 条"），问题要等到线上被用户看到才发现。
  it('缺参时保留占位符原样，避免静默产出残缺文案', () => {
    expect(formatString('{0} {1}', 'a')).toBe('a {1}')
  })
})

/*
 * 处理顺序（不是随意的，改动前先读这段）：
 *   1) 压缩空白 → 2) 去 HTML 标签 → 3) 解码实体 → 4) trim
 * 因为空白压缩在实体解码**之前**，所以 `&nbsp;` 解出来的空格不会再被压缩（只会被首尾 trim）。
 * 这个顺序是有意为之：先解码会把本来就写在源码里的多个实体空格压成一个，语义上不该这么做。
 */
describe('stripHtml', () => {
  it('去标签、压缩空白并 trim', () => {
    expect(stripHtml('  <b>a</b>  ')).toBe('a')
    expect(stripHtml('<p>a\n\t b</p>')).toBe('a b')
  })

  // 只解码常见实体（含 &#39; 这类数字实体），不做完整的 HTML 解码——
  // 这里的目标是"给列表页显示摘要够用"，不是做成 HTML 解析器。
  it('解码常见 HTML 实体', () => {
    expect(stripHtml('&nbsp;&amp;&lt;&gt;&quot;&#39;')).toBe('&<>"\'')
  })

  // 截断规则：先转纯文本再按"纯文本长度"截断（不是在 HTML 上截），否则会把标签从中间切开。
  // 超长时补三个点，不超长时原样返回、不加省略号。
  it('超出长度时截断并追加省略号，未超出则原样', () => {
    expect(stripHtml('<p>Hello</p>', 3)).toBe('Hel...')
    expect(stripHtml('<p>Hello</p>', 99)).toBe('Hello')
  })

  it('空值返回空串', () => {
    expect(stripHtml('')).toBe('')
  })
})

/*
 * 直接用 `new Date(...)` 转换，因此传入的字符串必须是 JS 能解析的格式（ISO 8601 最稳）。
 * 用例用带 Z（UTC）的字符串，并断言"与 Date.parse 结果一致"而不是写死数字：
 * 这样时区变化不会让用例变红，同时仍能守住"走的是同一条解析路径"。
 */
describe('convertDateTime', () => {
  it('与 Date.parse 结果一致', () => {
    expect(convertDateTime('2026-10-06T00:00:00Z')).toBe(Date.parse('2026-10-06T00:00:00Z'))
  })
})

/*
 * 列表时间列的通用格式化。用例刻意用「本地时区的构造方式」（new Date(y,m,d)）而非 ISO 字符串，
 * 这样跑在哪个时区都能得到一致的断言结果。空值/非法值两条用例防止列表出现''显示或 NaN。
 */
describe('formatDateTime', () => {
  it('空值返回空串', () => {
    expect(formatDateTime('')).toBe('')
    expect(formatDateTime(undefined)).toBe('')
    expect(formatDateTime(null)).toBe('')
  })

  it('默认格式化为 YYYY-MM-DD HH:mm（补零）', () => {
    expect(formatDateTime(new Date(2026, 9, 24, 9, 5))).toBe('2026-10-24 09:05')
  })

  it('withSeconds 时精确到秒', () => {
    expect(formatDateTime(new Date(2026, 9, 24, 9, 5, 6), true)).toBe('2026-10-24 09:05:06')
  })

  it('无法解析的字符串原样返回（避免列表显示 NaN）', () => {
    expect(formatDateTime('not-a-date')).toBe('not-a-date')
  })
})
