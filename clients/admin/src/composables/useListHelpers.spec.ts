/**
 * composables/useListHelpers.ts 单测：列表页的通用逻辑
 *
 * 被测对象（全部是"与 DOM 无关的逻辑"，所以能在 node 环境里直接跑）：
 *   usePagination          分页状态 + 解析 x-pagination 响应头 + 分页事件
 *   useListHelpers         buildQueryParams（查询串构建）与 fetchApiList（列表请求包装）
 *   usePatchField          行内局部更新（JSON Patch）
 *   buildOrderByFromSort   Element Plus 排序事件 → 后端 OrderBy 字符串
 *   useConfirmDelete       删除确认 + 成功提示
 *
 * 为什么值得测：这些函数被**几乎所有列表页**复用。一旦回归，表现是"某个页面的筛选/分页悄悄失灵"，
 * 既不报错也不好复现，人工点页面很难发现，出问题后也难判断是通用层还是页面层。
 *
 * 本文件锁定的边界（每条在下面都有对应用例）：
 *   1. 0 与 false 是有效查询条件，不能被当成"没填"丢掉；
 *   2. 数组值要展开成多个同名参数，并跳过其中的空项；
 *   3. apiMethod 的三种返回形态（裸数组 / { items } / Axios 完整响应）都要能取到列表；
 *   4. 失败时必须走 onError，且 onFinally 一定要执行（否则页面会永远卡在 loading）；
 *   5. 分页事件在"值没变化"时不应触发重新请求。
 */
import { describe, expect, it, vi } from 'vitest'
import {
  buildOrderByFromSort,
  useConfirmDelete,
  useListHelpers,
  usePagination,
  usePatchField,
} from './useListHelpers'

/*
 * ── 测试替身（Mock）────────────────────────────────────────────────────────
 * 被测模块在文件顶部 import 了 element-plus 和 axios 实例（@/request/http）。
 * 本文件只验证纯逻辑，不该真的把它们加载起来：
 *   - element-plus 依赖 DOM，在 node 环境下加载会引入不必要的依赖与副作用；
 *   - axios 实例带了拦截器、baseURL、错误处理，真加载会把"单元测试"变成"半集成测试"。
 *
 * vi.mock 会被提升（hoist）到所有 import 之前执行，所以下面 import 进来的 useListHelpers
 * 拿到的是**已被替换**的依赖——这也是本文件唯一的"非直观"之处。
 * 注意：被替换的这两个模块在本文件中**从未被真正调用**（用例不触发删确认弹窗与真实请求），
 * 提供最小实现只是为了让 import 能通过。
 */
vi.mock('element-plus', () => ({
  ElLoading: { service: () => ({ close: () => {} }) },
}))
vi.mock('@/request/http', () => ({ default: vi.fn() }))

/*
 * 分页状态 p 是 reactive 对象，页面会把它双向绑定到 el-pagination 组件上，
 * 因此这里断言的是"页面能观察到的状态变化"，而不是内部实现。
 */
describe('usePagination', () => {
  // attachParams 生成的参数会被拼进请求 URL。这里用 toEqual 精确断言（而不是 contains）：
  // 既锁住参数名与编码，也能在"以后误加了第三个参数"时立刻报警。
  it('attachParams 把分页参数追加到查询数组', () => {
    const { p, attachParams } = usePagination(20)
    expect(p.pageSize).toBe(20)
    expect(attachParams()).toEqual(['pageSize=20', 'pageIndex=1'])
  })

  // setFromHeaders 兼容两种传参：响应头原文（需要 JSON.parse）与已解析好的对象。
  // 后端通过 x-pagination 头回传总条数，前端据此显示"共 N 条"。
  it('setFromHeaders 解析 x-pagination 的 JSON 头', () => {
    const { p, setFromHeaders } = usePagination()
    setFromHeaders(JSON.stringify({ totalCount: 42, pageSize: 50, pageIndex: 3 }))
    expect(p).toMatchObject({ totalCount: 42, pageSize: 50, pageIndex: 3 })
  })

  // 响应头是外部数据，可能为空、也可能不是合法 JSON。
  // 这类场景必须"静默忽略"：抛异常会让整个页面白屏，而它只影响分页显示数字而已。
  it('setFromHeaders 对空值与坏 JSON 静默忽略（不抛异常、不改状态）', () => {
    const { p, setFromHeaders } = usePagination()
    setFromHeaders(null)
    setFromHeaders('not-json')
    expect(p).toMatchObject({ totalCount: 0, pageSize: 10, pageIndex: 1 })
  })

  /*
   * 两条容易踩的规则：
   *   a) 改每页条数后必须回到第 1 页——否则会停在一个已不存在的页码上，列表显示为空；
   *   b) 值没有变化时不能重新请求——Element Plus 初始化时也会触发一次事件，不判重就会白跑一次接口。
   */
  it('换页长会回落页码并触发回调；值未变化则不触发', () => {
    const { p, onSizeChange, onCurrentChange } = usePagination()
    p.pageIndex = 5
    const fetch = vi.fn()

    onSizeChange(10, fetch) // 与当前 pageSize 相同 → 不应触发
    expect(fetch).not.toHaveBeenCalled()

    onSizeChange(50, fetch)
    expect(p.pageSize).toBe(50)
    expect(p.pageIndex).toBe(1) // 已回落
    expect(fetch).toHaveBeenCalledTimes(1)

    onCurrentChange(2, fetch)
    expect(p.pageIndex).toBe(2)
    expect(fetch).toHaveBeenCalledTimes(2)
  })
})

describe('buildQueryParams', () => {
  const { buildQueryParams } = useListHelpers(null)

  /*
   * 本组最重要的一条：只有 undefined / null / '' 才算"用户没填"。
   * 0 与 false 是有效条件（例如"状态=禁用(0)"、"是否启用=false"），把它们当空值丢掉是这类
   * 工具函数最经典的 bug——页面看起来正常，但筛选条件被悄悄忽略了。
   */
  it('过滤空值，但保留 0 与 false（它们是有效查询条件）', () => {
    expect(buildQueryParams({ a: 1, b: undefined, c: null, d: '', e: 0, f: false }))
      .toEqual(['a=1', 'e=0', 'f=false'])
  })

  // 数组值展开为多个同名参数（后端按集合解析，如 ids=1&ids=2）。
  // 多选控件在"未选中"时常带一个空字符串占位，必须跳过，否则会发出 `ids=` 造成脏条件。
  it('数组值展开为多个同名参数，并跳过空项', () => {
    expect(buildQueryParams({ ids: [1, '', 2, null, 3] })).toEqual(['ids=1', 'ids=2', 'ids=3'])
  })

  // 键与值都要编码：搜索词里出现 & 或 = 时（如"研发&测试"），不编码会被后端解析出多余参数
  it('对键与值都做 URL 编码', () => {
    expect(buildQueryParams({ 'a b': 'x/y' })).toEqual(['a%20b=x%2Fy'])
  })
})

/*
 * fetchApiList 是一层"包装"，它要对 API 方法的返回值做**运行期形状判定**，因此必须锁定兼容性：
 *   形态 1：裸数组                  —— 直接就是列表
 *   形态 2：{ items: [...] }        —— 封装过的响应体
 *   形态 3：Axios 完整响应对象      —— returnRaw 场景，需要从 headers 里读 x-pagination
 * 判定口径是"status + headers + config 三者同时存在即为完整响应"，与既有实现保持一致，
 * 改动它等于改动所有列表页的行为，因此由用例守住。
 */
describe('fetchApiList', () => {
  it('apiMethod 直接返回数组时按数组取列表', async () => {
    const { fetchApiList } = useListHelpers(null)
    const onSuccess = vi.fn()

    await fetchApiList({ apiMethod: async () => [{ id: 1 }], onSuccess })

    // raw 是原始返回值：调用方可能需要它来做自己的判断，故原样透传
    expect(onSuccess).toHaveBeenCalledWith({ items: [{ id: 1 }], headers: {}, raw: [{ id: 1 }] })
  })

  it('兼容 { items } 包裹与完整 Axios 响应两种形态', async () => {
    const { fetchApiList } = useListHelpers(null)

    // 形态 2：body.items 才是列表
    const wrapped = vi.fn()
    await fetchApiList({ apiMethod: async () => ({ items: [1, 2] }), onSuccess: wrapped })
    expect(wrapped.mock.calls[0][0].items).toEqual([1, 2])

    // 形态 3：列表在 data 上，同时要把 headers 带出去（分页信息就在这里）
    const rawResponse = vi.fn()
    await fetchApiList({
      apiMethod: async () => ({ status: 200, headers: { 'x-pagination': '{}' }, config: {}, data: [{ id: 9 }] }),
      onSuccess: rawResponse,
    })
    expect(rawResponse.mock.calls[0][0].items).toEqual([{ id: 9 }])
    expect(rawResponse.mock.calls[0][0].headers).toEqual({ 'x-pagination': '{}' })
  })

  // makeBaseParams 负责补"基础参数"（通常是分页），但调用方显式传入的 params 优先级更高：
  // 明确指定的筛选条件不应该被默认值覆盖掉。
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

  // 失败路径与成功路径同等重要：onError 用于提示用户，onFinally 用于关闭 loading。
  // 若 onFinally 没执行，页面会永远停在 loading 状态，用户只能刷新。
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

/*
 * 行内局部更新：列表里直接勾选/切换某个字段时调用（如启用状态开关）。
 * 协议是 JSON Patch，`{ op: 'replace', path, value }` 的形状由后端约定，锁住它可以防止误改字段名。
 */
describe('usePatchField', () => {
  it('拼装 JSON Patch 操作、切换 loading，并在成功后回调', async () => {
    const apiMethod = vi.fn(async () => ({}))
    const setLoading = vi.fn()
    const onSuccess = vi.fn()

    const { patchField } = usePatchField(apiMethod, setLoading)
    await patchField(7, '/status', 'active', onSuccess)

    expect(apiMethod).toHaveBeenCalledWith(7, [{ op: 'replace', path: '/status', value: 'active' }])
    // loading 必须是"开着 → 关掉"两步，而不是只开不关
    expect(setLoading.mock.calls).toEqual([[true], [false]])
    expect(onSuccess).toHaveBeenCalledOnce()
  })

  // 失败时不把异常抛给调用方（catch 分支为空，属既有行为，此处如实锁定），
  // 但 loading 一定要复位——这正是最容易漏掉的那一步。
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

/*
 * 后端排序约定：**降序在字段名前加 `-`**（如 `-SortOrder`），升序直接给字段名。
 * mapField 负责把前端的 `prop`（多为 camelCase）映射成后端字段名；
 * 映射不到就回落到 defaultOrderBy——绝不能把前端字段名直接发给后端（后端会因未知字段报错）。
 */
describe('buildOrderByFromSort', () => {
  const mapField = { sortOrder: 'SortOrder', createdTime: 'CreatedTime' }

  it('降序加 - 前缀，升序原样返回', () => {
    expect(buildOrderByFromSort({ prop: 'sortOrder', order: 'descending' }, { mapField })).toBe('-SortOrder')
    expect(buildOrderByFromSort({ prop: 'sortOrder', order: 'ascending' }, { mapField })).toBe('SortOrder')
  })

  it('字段未映射或缺排序方向时回落到默认排序', () => {
    // 未映射：宁可用默认排序，也不要把 'unknown' 发给后端
    expect(buildOrderByFromSort({ prop: 'unknown', order: 'ascending' }, { mapField, defaultOrderBy: 'Id' })).toBe('Id')
    // 有字段但没方向（用户点了取消排序）：同样回落
    expect(buildOrderByFromSort({ prop: 'sortOrder', order: null }, { mapField, defaultOrderBy: 'Id' })).toBe('Id')
    // 既没映射也没默认值：返回空串，由后端自行决定默认顺序
    expect(buildOrderByFromSort({}, {})).toBe('')
  })

  it('mapField 支持函数形式', () => {
    // 函数形式用于"有条件映射"的场景（例如某个字段名需要按前缀区分）
    expect(buildOrderByFromSort({ prop: 'p', order: 'descending' }, { mapField: p => `Mapped${p}` })).toBe('-Mappedp')
  })
})

/*
 * 删除确认依赖调用方传入的 proxy（`$confirm` / `$message`），于是这里可以用一个普通对象替代它：
 * "弹窗长什么样"是 Element Plus 的行为，不属于本文件的职责；
 * 本文件要测的是**确认之后做了什么**（执行哪个请求、提示什么文案、成功后回调）。
 */
describe('useConfirmDelete', () => {
  it('确认后执行 apiMethod、提示成功并回调', async () => {
    const proxy = { $confirm: vi.fn(async () => {}), $message: { success: vi.fn() } }
    const apiMethod = vi.fn(async () => ({}))
    const onSuccess = vi.fn()

    const { confirmDelete } = useConfirmDelete(proxy)
    await confirmDelete({ apiMethod, successMsg: '已删除', onSuccess })

    // 三段都要发生：真正删掉 → 告诉用户 → 通知页面刷新列表（onSuccess 通常是 initData）
    expect(apiMethod).toHaveBeenCalledOnce()
    expect(proxy.$message.success).toHaveBeenCalledWith('已删除')
    expect(onSuccess).toHaveBeenCalledOnce()
  })
})
