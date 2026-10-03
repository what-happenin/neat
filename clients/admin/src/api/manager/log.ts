import { createApi } from '@/api/client-factory'
import { ManagerLogApi as GeneratedManagerLogApi } from '@/api/generated/system'

const api = createApi(GeneratedManagerLogApi)

/**
 * 管理日志接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const ManagerLogApi = {
  /** 获取日志分页列表（返回原始响应，含 x-pagination 头） */
  getLogs(params = {}) {
    return api.adminManagerLogGet(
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
    return api.adminManagerLogIdGet(id).then(res => res.data)
  },

  /** 清理日志 */
  deleteLogs(daysAgo = 30) {
    return api.adminManagerLogDelete({ params: { daysAgo } }).then(res => res.data)
  },
}
