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
    if (!paginationHeader) return
    let meta = null
    if (typeof paginationHeader === 'string') {
      try { meta = JSON.parse(paginationHeader) } catch (e) { meta = null }
    } else if (typeof paginationHeader === 'object') {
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

