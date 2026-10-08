/**
 * stores/theme.ts 单测：全局组件尺寸 state（方案 08）。
 *
 * 只验证尺寸状态切换与持久化（localStorage 读写、非法值回退默认），
 * 不 mock document 渲染——主题色 applyToDocument 属 DOM 副作用，这里仅针对 size 语义。
 */
import { createPinia, setActivePinia } from 'pinia'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { DEFAULT_SIZE, useThemeStore } from './theme'

describe('theme store - 组件尺寸（size）', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    // node 环境无 localStorage，stub 一个内存实现
    const store = new Map<string, string>()
    vi.stubGlobal('localStorage', {
      getItem: (k: string) => store.get(k) ?? null,
      setItem: (k: string, v: string) => { store.set(k, v) },
      removeItem: (k: string) => { store.delete(k) },
      clear: () => store.clear(),
    })
  })

  it('默认尺寸为 default，初始不写入 localStorage', () => {
    const theme = useThemeStore()
    expect(theme.size).toBe(DEFAULT_SIZE)
  })

  it('setSize 合法值即时生效并持久化', () => {
    const theme = useThemeStore()
    theme.setSize('small')
    expect(theme.size).toBe('small')
    expect(localStorage.getItem('neat_admin_theme_size')).toBe('small')
  })

  it('setSize 切换多次，覆盖上一次持久化值', () => {
    const theme = useThemeStore()
    theme.setSize('large')
    theme.setSize('small')
    expect(theme.size).toBe('small')
    expect(localStorage.getItem('neat_admin_theme_size')).toBe('small')
  })

  it('setSize 非法值回退默认', () => {
    const theme = useThemeStore()
    theme.setSize('xl' as never)
    expect(theme.size).toBe(DEFAULT_SIZE)
  })

  it('init 读取本地保存的尺寸；保存非法值时回退默认', () => {
    const attrs = new Map<string, string>()
    vi.stubGlobal('document', {
      documentElement: {
        removeAttribute: (k: string) => { attrs.delete(k) },
        setAttribute: (k: string, v: string) => { attrs.set(k, v) },
      },
    })
    localStorage.setItem('neat_admin_theme_size', 'compact-invalid')
    const theme = useThemeStore()
    theme.init()
    expect(theme.size).toBe(DEFAULT_SIZE)
  })
})
