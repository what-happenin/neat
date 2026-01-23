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
    return http.get('/admin/manager/log', {
      params,
      returnRaw: true,
    })
  },

  /**
   * 获取日志详情
   * @param {number} id 日志ID
   */
  getLog(id) {
    return http.get(`/admin/manager/log/${id}`)
  },

  /**
   * 清理日志
   * @param {number} daysAgo 保留天数
   */
  deleteLogs(daysAgo = 30) {
    return http.delete(`/admin/manager/log`, {
      params: { daysAgo },
    })
  },
}
