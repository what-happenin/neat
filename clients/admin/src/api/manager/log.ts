import { createApi } from '@/api/client-factory'
import { ManagerLogApi as GeneratedManagerLogApi } from '@/api/generated/system'

// 惰性实例化：避免与 request/http 的循环依赖触发 TDZ 错误
let api = null
const getApi = () => api || (api = createApi(GeneratedManagerLogApi))

/**
 * 管理日志接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const ManagerLogApi = {
  /** 获取日志分页列表（返回原始响应，含 x-pagination 头） */
  getLogs(params = {}) {
    return getApi().adminManagerLogGet(
      params.startTime,
      params.endTime,
      params.logStatus,
      params.statusCode,
      params.controllerName,
      params.iP,
      params.method,
      params.browserInfo,
      params.siteId,
      params.keyword,
      params.status,
      params.orderBy,
      params.fields,
      params.format,
      params.pageIndex,
      params.pageSize,
    )
  },

  /** 获取日志详情 */
  getLog(id) {
    return getApi().adminManagerLogIdGet(id).then(res => res.data)
  },

  /** 清理日志 */
  deleteLogs(daysAgo = 30) {
    return getApi().adminManagerLogDelete({ params: { daysAgo } }).then(res => res.data)
  },
}
