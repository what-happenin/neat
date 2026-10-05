import type { AxiosRequestConfig, Method } from 'axios'
import { ElLoading } from 'element-plus'
import { reactive } from 'vue'
import service from '@/request/http'

/** 查询参数可接受的基础类型 */
export type QueryPrimitive = string | number | boolean

/** 查询参数值：基础类型、空值，或基础类型数组 */
export type QueryValue = QueryPrimitive | null | undefined | Array<QueryPrimitive | null | undefined>

/** 分页状态（响应式对象 p 的形状） */
export interface PaginationState {
  pageIndex: number
  pageSize: number
  totalCount: number
}

/** x-pagination 响应头解析后的分页元信息 */
export interface PaginationMeta {
  totalCount?: number
  pageSize?: number
  pageIndex?: number
}

/** fetchApiList 回调收到的列表数据 */
export interface ListData<T> {
  items: T[]
  headers: Record<string, unknown>
  raw: unknown
}

/** fetchApiList 配置项 */
export interface FetchListOptions<T> {
  /** 封装好的 API 方法，例如 TestingApi.getBanks */
  apiMethod: (params: Record<string, unknown>) => Promise<unknown>
  /** 查询参数对象 */
  params?: Record<string, unknown>
  /** 追加基础参数，例如 () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize }) */
  makeBaseParams?: () => Record<string, unknown> | void
  onBefore?: () => void
  onSuccess?: (data: ListData<T>) => void
  onError?: (error: unknown) => void
  onFinally?: () => void
}

/** 局部更新（JSON Patch）单条操作 */
export interface PatchOperation {
  op: string
  path: string
  value: unknown
}

/** 局部更新时的 loading 设置回调 */
export type PatchLoadingSetter = (loading: boolean) => void

/** 局部更新 API 方法签名 */
export type PatchApiMethod = (id: number | string, patch: PatchOperation[]) => Promise<unknown>

/** Element Plus sort-change 事件载荷 */
export interface SortChange {
  prop?: string | null
  order?: string | null
}

/** buildOrderByFromSort 配置项 */
export interface BuildOrderByOptions {
  defaultOrderBy?: string
  mapField?: Record<string, string> | ((prop: string | null | undefined) => string | null | undefined)
}

/** confirmDelete 依赖的全局属性（$confirm / $message） */
export interface ConfirmDeleteProxy {
  $confirm: (message: string, title?: string, options?: Record<string, unknown>) => Promise<unknown>
  $message: { success: (message: string) => void }
}

/** confirmDelete 配置项 */
export interface ConfirmDeleteOptions {
  url?: string
  method?: Method
  apiMethod?: () => Promise<unknown>
  payload?: unknown
  title?: string
  message?: string
  successMsg?: string
  onSuccess?: () => void
}

// 通用分页 composable：统一状态、拼参、事件与响应头解析
export function usePagination(initialSize = 10) {
  const p = reactive<PaginationState>({
    pageIndex: 1,
    pageSize: initialSize,
    totalCount: 0,
  })

  // 把分页参数追加到查询参数数组中
  const attachParams = (params: string[] = []): string[] => {
    params.push(`pageSize=${encodeURIComponent(p.pageSize)}`)
    params.push(`pageIndex=${encodeURIComponent(p.pageIndex)}`)
    return params
  }

  // 从 x-pagination 头同步分页信息（支持传字符串或对象访问）
  const setFromHeaders = (paginationHeader?: string | PaginationMeta | null): void => {
    if (!paginationHeader)
      return
    let meta: PaginationMeta | null = null
    if (typeof paginationHeader === 'string') {
      try { meta = JSON.parse(paginationHeader) }
      catch (e) { meta = null }
    }
    else if (typeof paginationHeader === 'object') {
      meta = paginationHeader
    }
    if (meta) {
      p.totalCount = meta.totalCount ?? p.totalCount
      p.pageSize = meta.pageSize ?? p.pageSize
      p.pageIndex = meta.pageIndex ?? p.pageIndex
    }
  }

  // 分页事件封装：传入fetch回调（如 initData）
  const onSizeChange = (val: number, fetch?: () => void): void => {
    if (p.pageSize !== val) {
      p.pageSize = val
      p.pageIndex = 1
      fetch && fetch()
    }
  }

  const onCurrentChange = (val: number, fetch?: () => void): void => {
    if (p.pageIndex !== val) {
      p.pageIndex = val
      fetch && fetch()
    }
  }

  return { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange }
}

/**
 * 通用列表辅助：查询串构建 + 统一 API 请求
 * @param api 兼容旧调用传入的 `proxy.$api`，当前实现未直接使用
 */
export function useListHelpers<T = unknown>(api: unknown) {
  // 将对象形式的查询条件转为 ['k=v', ...] 数组（过滤空值，保留 0/false）
  const buildQueryParams = (query: Record<string, QueryValue> = {}): string[] => {
    const params: string[] = []
    Object.keys(query || {}).forEach((k) => {
      const v = query[k]
      if (v === undefined || v === '' || v === null)
        return
      if (Array.isArray(v)) {
        v.forEach((item) => {
          if (item === undefined || item === null || item === '')
            return
          params.push(`${encodeURIComponent(k)}=${encodeURIComponent(item)}`)
        })
      }
      else {
        params.push(`${encodeURIComponent(k)}=${encodeURIComponent(v)}`)
      }
    })
    return params
  }

  // 统一发起 API 函数请求 (支持封装好的 API 方法)
  // [推荐] 新版写法，传入 API 方法 (如 ManagerApi.getLogs)，参数为对象。
  // 优点：强类型(配合TS)、API 集中管理、易于重构。
  const fetchApiList = async ({
    apiMethod, // 封装好的 API 方法，例如 TestingApi.getBanks
    params = {}, // 查询参数对象
    makeBaseParams, // () => Object 例如 () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize })
    onBefore,
    onSuccess,
    onError,
    onFinally,
  }: FetchListOptions<T>): Promise<void> => {
    try {
      onBefore && onBefore()

      // 合并基础参数
      let finalParams: Record<string, unknown> = { ...params }
      if (typeof makeBaseParams === 'function') {
        const base = makeBaseParams() || {}
        finalParams = { ...base, ...finalParams }
      }

      const res = await apiMethod(finalParams)
      // 智能提取列表数据
      // 兼容处理：检查 res 是否为 Axios 完整响应对象 (returnRaw: true) 还是直接的数据对象
      // apiMethod 返回 unknown，这里按运行期形状收窄（判定顺序与旧代码一致）。
      const resObj = res as { data?: unknown, headers?: Record<string, unknown>, status?: unknown, config?: unknown } | null
      const isRaw = !!(resObj && resObj.status && resObj.headers && resObj.config)
      const body: unknown = isRaw ? resObj?.data : res
      const headers: Record<string, unknown> = resObj?.headers || {}

      let items: T[] = []
      const bodyObj = body as { items?: unknown } | null
      if (Array.isArray(body)) {
        items = body
      }
      else if (bodyObj && Array.isArray(bodyObj.items)) {
        items = bodyObj.items
      }

      onSuccess && onSuccess({ items, headers, raw: res })
    }
    catch (err) {
      onError && onError(err)
    }
    finally {
      onFinally && onFinally()
    }
  }

  return { buildQueryParams, fetchApiList }
}

export function usePatchField(apiMethod: PatchApiMethod, setLoading?: PatchLoadingSetter) {
  const patchField = async (id: number | string, path: string, value: unknown, onSuccess?: () => void): Promise<void> => {
    try {
      if (setLoading)
        setLoading(true)
      await apiMethod(id, [{ op: 'replace', path, value }])
      if (onSuccess && typeof onSuccess === 'function')
        onSuccess()
    }
    catch (err) {
    }
    finally {
      if (setLoading)
        setLoading(false)
    }
  }
  return { patchField }
}

// 通用：从 Element Plus sort-change 事件生成后端 OrderBy 字符串
// 用法：
// const orderBy = buildOrderByFromSort({ prop, order }, {
//   defaultOrderBy: 'SortOrder,-Id',
//   mapField: { sortOrder: 'SortOrder', createdTime: 'CreatedTime' } // 或 (p) => '...'
// })
export function buildOrderByFromSort({ prop, order }: SortChange, { defaultOrderBy = '', mapField }: BuildOrderByOptions = {}): string {
  const mapProp = (p: string | null | undefined): string | null | undefined => {
    if (!mapField)
      return null
    if (typeof mapField === 'function')
      return mapField(p)
    if (typeof mapField === 'object' && mapField !== null)
      return mapField[p as string] || null
    return null
  }
  const field = mapProp(prop)
  if (!field || !order)
    return defaultOrderBy || ''
  return order === 'descending' ? `-${field}` : field
}

// 通用删除确认工具（依赖全局 $api 与 $confirm）
// 用法：
// const { confirmDelete } = useConfirmDelete(proxy)
// confirmDelete({ url: '/admin/learning/course/1', method: 'delete', successMsg: '已删除成功', onSuccess: initData })
export function useConfirmDelete(proxy: ConfirmDeleteProxy) {
  const confirmDelete = ({
    url,
    method = 'delete',
    apiMethod,
    payload = null,
    title = '提示',
    message = '确认要删除该记录吗？',
    successMsg = '已删除成功',
    onSuccess,
  }: ConfirmDeleteOptions = {}) => {
    return proxy.$confirm(message, title, {
      confirmButtonText: '确定',
      cancelButtonText: '取消',
      type: 'warning',
    }).then(() => {
      if (apiMethod) {
        // If apiMethod is provided, execute it directly (assuming it returns a Promise)
        return apiMethod().then(() => {
          proxy.$message.success(successMsg)
          onSuccess && onSuccess()
        })
      }

      const loadingInstance = ElLoading.service({ body: true, lock: true })
      const reqConfig: AxiosRequestConfig = { method, url }
      // 保持旧版兼容层语义：get/delete 走查询串，其余走请求体
      if (method === 'get' || method === 'delete')
        reqConfig.params = payload
      else
        reqConfig.data = payload

      return service(reqConfig)
        .then(() => {
          proxy.$message.success(successMsg)
          onSuccess && onSuccess()
        })
        .finally(() => loadingInstance.close())
    }).catch(() => {})
  }

  return { confirmDelete }
}
