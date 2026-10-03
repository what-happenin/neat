import http from '@/request/http.js'

/**
 * 管理日志接口
 */
export const ManagerLogApi = {
  /**
   * 获取日志分页列表
   * @param {object} params 查询参数
   */
  getLogs(params) {
    return http.get('/api/admin/manager/manager-logs', {
      params,
      returnRaw: true,
    })
  },

  /**
   * 获取日志详情
   * @param {number} id 日志ID
   */
  getLog(id) {
    return http.get(`/api/admin/manager/manager-logs/${id}`)
  },

  /**
   * 清理日志
   * @param {number} daysAgo 保留天数
   */
  deleteLogs(daysAgo = 30) {
    return http.delete(`/api/admin/manager/manager-logs`, {
      params: { daysAgo },
    })
  },
}
