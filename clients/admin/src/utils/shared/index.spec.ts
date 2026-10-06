import { describe, expect, it } from 'vitest'
import { appendParams, convertDateTime, formatString, stripHtml } from './index'

describe('formatString', () => {
  it('按序号替换占位符，且允许同一占位符重复出现', () => {
    expect(formatString('Hello {0}', 'World')).toBe('Hello World')
    expect(formatString('{0}-{1}-{0}', 'a', 'b')).toBe('a-b-a')
  })

  it('缺参时保留占位符原样，避免静默产出残缺文案', () => {
    expect(formatString('{0} {1}', 'a')).toBe('a {1}')
  })
})

describe('appendParams', () => {
  it('无查询串用 ? 拼接，已有查询串用 & 拼接', () => {
    expect(appendParams('http://api.com', 'id=1')).toBe('http://api.com?id=1')
    expect(appendParams('http://api.com?a=1', 'b=2')).toBe('http://api.com?a=1&b=2')
  })

  it('空 baseUrl 或空参数原样返回', () => {
    expect(appendParams('', 'id=1')).toBe('')
    expect(appendParams('http://api.com', '')).toBe('http://api.com')
    expect(appendParams('http://api.com', '   ')).toBe('http://api.com')
  })
})

describe('stripHtml', () => {
  it('去标签、压缩空白并 trim', () => {
    expect(stripHtml('  <b>a</b>  ')).toBe('a')
    expect(stripHtml('<p>a\n\t b</p>')).toBe('a b')
  })

  it('解码常见 HTML 实体', () => {
    expect(stripHtml('&nbsp;&amp;&lt;&gt;&quot;&#39;')).toBe('&<>"\'')
  })

  it('超出长度时截断并追加省略号，未超出则原样', () => {
    expect(stripHtml('<p>Hello</p>', 3)).toBe('Hel...')
    expect(stripHtml('<p>Hello</p>', 99)).toBe('Hello')
  })

  it('空值返回空串', () => {
    expect(stripHtml('')).toBe('')
  })
})

describe('convertDateTime', () => {
  it('与 Date.parse 结果一致', () => {
    expect(convertDateTime('2026-10-06T00:00:00Z')).toBe(Date.parse('2026-10-06T00:00:00Z'))
  })
})
