import { reactive } from 'vue'

// 通用分页 composable：统一状态、拼参、事件与响应头解析
export function usePagination(initialSize = 10) {
  const p = reactive({
    pageIndex: 1,
    pageSize: initialSize,
    totalCount: 0,
  })

  // 把分页参数追加到查询参数数组中
  const attachParams = (params = []) => {
    params.push(`pageSize=${encodeURIComponent(p.pageSize)}`)
    params.push(`pageIndex=${encodeURIComponent(p.pageIndex)}`)
    return params
  }

  // 从 x-pagination 头同步分页信息（支持传字符串或对象访问）
  const setFromHeaders = (paginationHeader) => {
    if (!paginationHeader)
      return
    let meta = null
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
  const onSizeChange = (val, fetch) => {
    if (p.pageSize !== val) {
      p.pageSize = val
      p.pageIndex = 1
      fetch && fetch()
    }
  }

  const onCurrentChange = (val, fetch) => {
    if (p.pageIndex !== val) {
      p.pageIndex = val
      fetch && fetch()
    }
  }

  return { p, attachParams, setFromHeaders, onSizeChange, onCurrentChange }
}

// 通用列表请求：构造查询参数、请求分页数据、透传钩子
// 使用方式：
// const { fetchPagedList } = useListHelpers(proxy.$api)
// await fetchPagedList({
//   url: '/admin/xxx',
//   query: { keyword, status, ... },
//   makeBaseParams: () => attachParams([]),
//   onBefore: () => { datas.loading = true },
//   onSuccess: ({ items, headers, raw }) => { datas.listData = items; setFromHeaders(headers['x-pagination']) },
//   onError: () => { datas.listData = [] },
//   onFinally: () => { datas.loading = false },
// })
export function useListHelpers(api) {
  // 将对象形式的查询条件转为 ['k=v', ...] 数组（过滤空值，保留 0/false）
  const buildQueryParams = (query = {}) => {
    const params = []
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

  // 统一发起列表请求（分页接口），并透传生命周期钩子
  // [不推荐] 旧版写法，直接传 URL 字符串，难以维护 API 定义。
  // 建议新代码使用 fetchApiList 配合 API 模块。
  // 后续将逐步迁移并移除此方法。
  const fetchPagedList = async ({
    url,
    query = {},
    makeBaseParams, // () => string[] 例如 attachParams([])
    onBefore,
    onSuccess, // ({ items, headers, raw }) => void
    onError,
    onFinally,
  }) => {
    try {
      const finalParams = []
      if (typeof makeBaseParams === 'function') {
        const base = makeBaseParams() || []
        if (Array.isArray(base) && base.length)
          finalParams.push(...base)
      }
      const extra = buildQueryParams(query)
      if (extra.length)
        finalParams.push(...extra)

      const sendUrl = finalParams.length ? `${url}?${finalParams.join('&')}` : url

      await api.request({
        url: sendUrl,
        beforeSend() { onBefore && onBefore() },
        success(res) {
          const items = res?.data ?? []
          const headers = res?.headers ?? {}
          onSuccess && onSuccess({ items, headers, raw: res })
        },
        error(err) { onError && onError(err) },
        complete() { onFinally && onFinally() },
      })
    }
    catch (err) {
      onError && onError(err)
      onFinally && onFinally()
    }
  }

  // 统一发起 API 函数请求 (支持封装好的 API 方法)
  // [推荐] 新版写法，传入 API 方法 (如 ManagerApi.getLogs)，参数为对象。
  // 优点：强类型(配合TS/JSDoc)、API 集中管理、易于重构。
  const fetchApiList = async ({
    apiMethod, // 封装好的 API 方法，例如 TestingApi.getBanks
    params = {}, // 查询参数对象
    makeBaseParams, // () => Object 例如 () => ({ pageIndex: p.pageIndex, pageSize: p.pageSize })
    onBefore,
    onSuccess,
    onError,
    onFinally,
  }) => {
    try {
      onBefore && onBefore()

      // 合并基础参数
      let finalParams = { ...params }
      if (typeof makeBaseParams === 'function') {
        const base = makeBaseParams() || {}
        finalParams = { ...base, ...finalParams }
      }

      const res = await apiMethod(finalParams)
      // 智能提取列表数据
      // 兼容处理：检查 res 是否为 Axios 完整响应对象 (returnRaw: true) 还是直接的数据对象
      const isRaw = res && res.status && res.headers && res.config
      const body = isRaw ? res.data : res
      const headers = isRaw ? res.headers : (res?.headers || {})

      let items = []
      if (Array.isArray(body)) {
        items = body
      }
      else if (body && Array.isArray(body.items)) {
        items = body.items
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

  return { buildQueryParams, fetchPagedList, fetchApiList }
}

export function usePatchField(apiMethod, setLoading) {
  const patchField = async (id, path, value, onSuccess) => {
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
export function buildOrderByFromSort({ prop, order }, { defaultOrderBy = '', mapField } = {}) {
  const mapProp = (p) => {
    if (!mapField)
      return null
    if (typeof mapField === 'function')
      return mapField(p)
    if (typeof mapField === 'object' && mapField !== null)
      return mapField[p] || null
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
export function useConfirmDelete(proxy) {
  const confirmDelete = ({
    url,
    method = 'delete',
    apiMethod,
    payload = null,
    title = '提示',
    message = '确认要删除该记录吗？',
    successMsg = '已删除成功',
    onSuccess,
  } = {}) => {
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

      return proxy.$api.request({
        method,
        url,
        data: payload,
        loading: true,
        successMsg,
        success() {
          onSuccess && onSuccess()
        },
      })
    }).catch(() => {})
  }

  return { confirmDelete }
}
