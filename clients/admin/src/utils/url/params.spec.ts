/**
 * utils/url/params.ts 单测：URL 查询串拼接
 *
 * 只做"拼接"，不做编码：调用方传入的 param 应已是 `a=1&b=2` 这样的成品片段。
 * 这里唯一要守的语义是 **? 与 & 的选择**——选错会让后端把第二个参数当成第一个参数的一部分。
 */
import { describe, expect, it } from 'vitest'
import { appendParams } from './params'

describe('appendParams', () => {
  it('无查询串用 ? 拼接，已有查询串用 & 拼接', () => {
    expect(appendParams('http://api.com', 'id=1')).toBe('http://api.com?id=1')
    expect(appendParams('http://api.com?a=1', 'b=2')).toBe('http://api.com?a=1&b=2')
  })

  // 防御性分支：没有 baseUrl 或没有参数时原样返回，避免拼出 "?id=1" 这种只有查询串的畸形地址。
  it('空 baseUrl 或空参数原样返回', () => {
    expect(appendParams('', 'id=1')).toBe('')
    expect(appendParams('http://api.com', '')).toBe('http://api.com')
    expect(appendParams('http://api.com', '   ')).toBe('http://api.com')
  })
})
