import { describe, expect, it, vi } from 'vitest'
import {
  buildOrderByFromSort,
  useConfirmDelete,
  useListHelpers,
  usePagination,
  usePatchField,
} from './useListHelpers'

// 顶层依赖在单测里被替换掉：本文件只验证纯逻辑，不应真的加载 element-plus 与 axios 实例。
// vi.mock 会被提升到 import 之前执行，因此这两个模块不会被真正求值。
vi.mock('element-plus', () => ({
  ElLoading: { service: () => ({ close: () => {} }) },
}))
vi.mock('@/request/http', () => ({ default: vi.fn() }))

describe('usePagination', () => {
  it('attachParams 把分页参数追加到查询数组', () => {
    const { p, attachParams } = usePagination(20)
    expect(p.pageSize).toBe(20)
    expect(attachParams()).toEqual(['pageSize=20', 'pageIndex=1'])
  })

  it('setFromHeaders 解析 x-pagination 的 JSON 头', () => {
    const { p, setFromHeaders } = usePagination()
    setFromHeaders(JSON.stringify({ totalCount: 42, pageSize: 50, pageIndex: 3 }))
    expect(p).toMatchObject({ totalCount: 42, pageSize: 50, pageIndex: 3 })
  })

  it('setFromHeaders 对空值与坏 JSON 静默忽略（不抛异常、不改状态）', () => {
    const { p, setFromHeaders } = usePagination()
    setFromHeaders(null)
    setFromHeaders('not-json')
    expect(p).toMatchObject({ totalCount: 0, pageSize: 10, pageIndex: 1 })
  })

  it('换页长会回落页码并触发回调；值未变化则不触发', () => {
    const { p, onSizeChange, onCurrentChange } = usePagination()
    p.pageIndex = 5
    const fetch = vi.fn()

    onSizeChange(10, fetch) // 与当前 pageSize 相同
    expect(fetch).not.toHaveBeenCalled()

    onSizeChange(50, fetch)
    expect(p.pageSize).toBe(50)
    expect(p.pageIndex).toBe(1)
    expect(fetch).toHaveBeenCalledTimes(1)

    onCurrentChange(2, fetch)
    expect(p.pageIndex).toBe(2)
    expect(fetch).toHaveBeenCalledTimes(2)
  })
})

describe('buildQueryParams', () => {
  const { buildQueryParams } = useListHelpers(null)

  it('过滤空值，但保留 0 与 false（它们是有效查询条件）', () => {
    expect(buildQueryParams({ a: 1, b: undefined, c: null, d: '', e: 0, f: false }))
      .toEqual(['a=1', 'e=0', 'f=false'])
  })

  it('数组值展开为多个同名参数，并跳过空项', () => {
    expect(buildQueryParams({ ids: [1, '', 2, null, 3] })).toEqual(['ids=1', 'ids=2', 'ids=3'])
  })

  it('对键与值都做 URL 编码', () => {
    expect(buildQueryParams({ 'a b': 'x/y' })).toEqual(['a%20b=x%2Fy'])
  })
})

describe('fetchApiList', () => {
  it('apiMethod 直接返回数组时按数组取列表', async () => {
    const { fetchApiList } = useListHelpers(null)
    const onSuccess = vi.fn()

    await fetchApiList({ apiMethod: async () => [{ id: 1 }], onSuccess })

    expect(onSuccess).toHaveBeenCalledWith({ items: [{ id: 1 }], headers: {}, raw: [{ id: 1 }] })
  })

  it('兼容 { items } 包裹与完整 Axios 响应两种形态', async () => {
    const { fetchApiList } = useListHelpers(null)

    const wrapped = vi.fn()
    await fetchApiList({ apiMethod: async () => ({ items: [1, 2] }), onSuccess: wrapped })
    expect(wrapped.mock.calls[0][0].items).toEqual([1, 2])

    const rawResponse = vi.fn()
    await fetchApiList({
      apiMethod: async () => ({ status: 200, headers: { 'x-pagination': '{}' }, config: {}, data: [{ id: 9 }] }),
      onSuccess: rawResponse,
    })
    expect(rawResponse.mock.calls[0][0].items).toEqual([{ id: 9 }])
    expect(rawResponse.mock.calls[0][0].headers).toEqual({ 'x-pagination': '{}' })
  })

  it('显式 params 覆盖 makeBaseParams 提供的基础参数', async () => {
    const { fetchApiList } = useListHelpers(null)
    let received: Record<string, unknown> = {}

    await fetchApiList({
      apiMethod: async (params) => {
        received = params
        return []
      },
      params: { pageIndex: 9 },
      makeBaseParams: () => ({ pageIndex: 1, pageSize: 10 }),
    })

    expect(received).toEqual({ pageIndex: 9, pageSize: 10 })
  })

  it('失败时走 onError，且 onFinally 一定执行', async () => {
    const { fetchApiList } = useListHelpers(null)
    const onError = vi.fn()
    const onFinally = vi.fn()

    await fetchApiList({
      apiMethod: async () => {
        throw new Error('boom')
      },
      onError,
      onFinally,
    })

    expect(onError).toHaveBeenCalledOnce()
    expect(onFinally).toHaveBeenCalledOnce()
  })
})

describe('usePatchField', () => {
  it('拼装 JSON Patch 操作、切换 loading，并在成功后回调', async () => {
    const apiMethod = vi.fn(async () => ({}))
    const setLoading = vi.fn()
    const onSuccess = vi.fn()

    const { patchField } = usePatchField(apiMethod, setLoading)
    await patchField(7, '/status', 'active', onSuccess)

    expect(apiMethod).toHaveBeenCalledWith(7, [{ op: 'replace', path: '/status', value: 'active' }])
    expect(setLoading.mock.calls).toEqual([[true], [false]])
    expect(onSuccess).toHaveBeenCalledOnce()
  })

  it('失败时吞掉异常但仍复位 loading（不把错误冒泡给调用方）', async () => {
    const apiMethod = vi.fn(async () => {
      throw new Error('boom')
    })
    const setLoading = vi.fn()

    const { patchField } = usePatchField(apiMethod, setLoading)

    await expect(patchField(1, '/p', 1)).resolves.toBeUndefined()
    expect(setLoading.mock.calls).toEqual([[true], [false]])
  })
})

describe('buildOrderByFromSort', () => {
  const mapField = { sortOrder: 'SortOrder', createdTime: 'CreatedTime' }

  it('降序加 - 前缀，升序原样返回', () => {
    expect(buildOrderByFromSort({ prop: 'sortOrder', order: 'descending' }, { mapField })).toBe('-SortOrder')
    expect(buildOrderByFromSort({ prop: 'sortOrder', order: 'ascending' }, { mapField })).toBe('SortOrder')
  })

  it('字段未映射或缺排序方向时回落到默认排序', () => {
    expect(buildOrderByFromSort({ prop: 'unknown', order: 'ascending' }, { mapField, defaultOrderBy: 'Id' })).toBe('Id')
    expect(buildOrderByFromSort({ prop: 'sortOrder', order: null }, { mapField, defaultOrderBy: 'Id' })).toBe('Id')
    expect(buildOrderByFromSort({}, {})).toBe('')
  })

  it('mapField 支持函数形式', () => {
    expect(buildOrderByFromSort({ prop: 'p', order: 'descending' }, { mapField: p => `Mapped${p}` })).toBe('-Mappedp')
  })
})

describe('useConfirmDelete', () => {
  it('确认后执行 apiMethod、提示成功并回调', async () => {
    const proxy = { $confirm: vi.fn(async () => {}), $message: { success: vi.fn() } }
    const apiMethod = vi.fn(async () => ({}))
    const onSuccess = vi.fn()

    const { confirmDelete } = useConfirmDelete(proxy)
    await confirmDelete({ apiMethod, successMsg: '已删除', onSuccess })

    expect(apiMethod).toHaveBeenCalledOnce()
    expect(proxy.$message.success).toHaveBeenCalledWith('已删除')
    expect(onSuccess).toHaveBeenCalledOnce()
  })
})
