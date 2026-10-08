/**
 * utils/url/file-url.ts 单测：本地/OSS 文件地址的拼接与编辑器内容地址转换。
 *
 * 关键语义（接后端 baseApi 前缀）：
 * - 本来就绝对（http/https/blob/data）直通，不再拼 baseApi；
 * - 以 / 开头的相对地址拼上 getBaseApi()（后端静态资源与 API 同源时常用）；
 * - 其余相对地址保持不变（相对当前页面）。
 */
import { beforeEach, describe, expect, it, vi } from 'vitest'

import { loadEditor, loadFile, replaceEditor } from './file-url'

const MOCK_BASE_API = 'http://localhost:5200'

// mock @/config：让 loadFile/loadEditor/replaceEditor 拼接我们可控的 baseApi
vi.mock('@/config', () => ({
  getBaseApi: () => MOCK_BASE_API,
}))

describe('loadFile（相对/绝对地址 → 绝对地址）', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('空值返回空串', () => {
    expect(loadFile()).toBe('')
    expect(loadFile(null)).toBe('')
  })

  it('http(s)/协议相对/blob/data 等绝对地址直通，不再拼 baseApi', () => {
    expect(loadFile('https://cdn.com/a.png')).toBe('https://cdn.com/a.png')
    expect(loadFile('http://cdn.com/a.png')).toBe('http://cdn.com/a.png')
    expect(loadFile('//cdn.com/a.png')).toBe('//cdn.com/a.png')
    expect(loadFile('blob:http://x/a')).toBe('blob:http://x/a')
    expect(loadFile('data:image/png;base64,xxx')).toBe('data:image/png;base64,xxx')
  })

  it('以 / 开头的相对地址拼接 baseApi', () => {
    expect(loadFile('/uploads/a.png')).toBe(`${MOCK_BASE_API}/uploads/a.png`)
    expect(loadFile('  /uploads/a.png ')).toBe(`${MOCK_BASE_API}/uploads/a.png`)
  })

  it('其余相对地址保持不变', () => {
    expect(loadFile('uploads/a.png')).toBe('uploads/a.png')
  })
})

describe('loadEditor（编辑器 HTML 内容 → 绝对地址）', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('空值返回空串', () => {
    expect(loadEditor()).toBe('')
    expect(loadEditor(null)).toBe('')
  })

  it('相对 src 的 <img> 拼上 baseApi', () => {
    const html = '<img src="/uploads/a.jpg">'
    expect(loadEditor(html)).toBe(`<img src="${MOCK_BASE_API}/uploads/a.jpg">`)
  })

  it('已 http 开头的 <img> 保持不变', () => {
    const html = '<img src="https://cdn.com/a.jpg">'
    expect(loadEditor(html)).toBe(html)
  })

  it('同时处理 <source> 的相对/绝对地址', () => {
    const html = '<video><source src="/v/a.mp4"><source src="https://cdn.com/v/b.mp4"></video>'
    const expected = `<video><source src="${MOCK_BASE_API}/v/a.mp4"><source src="https://cdn.com/v/b.mp4"></video>`
    expect(loadEditor(html)).toBe(expected)
  })
})

describe('replaceEditor（编辑器 HTML 内容 → 相对地址）', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('空值返回空串', () => {
    expect(replaceEditor()).toBe('')
    expect(replaceEditor(null)).toBe('')
  })

  it('含 baseApi 前缀的 <img> src 去掉前缀', () => {
    const html = `<img src="${MOCK_BASE_API}/uploads/a.jpg">`
    expect(replaceEditor(html)).toBe('<img src="/uploads/a.jpg">')
  })

  it('不含 baseApi 的绝对地址保持不变（外链）', () => {
    const html = '<img src="https://cdn.com/a.jpg">'
    expect(replaceEditor(html)).toBe(html)
  })
})
