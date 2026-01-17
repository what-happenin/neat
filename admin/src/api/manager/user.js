import http from '@/request/http.js'

/**
 * 管理员账号管理接口
 */
export const ManagerUserApi = {
  /**
   * 获取管理员分页列表
   * @param {Object} params 查询参数
   */
  getManagers(params) {
    return http.get('/admin/manager', { 
      params, 
      returnRaw: true // 需要获取 x-pagination 头
    })
  },

  /**
   * 获取管理员详情
   * @param {Number} id 管理员ID
   */
  getManager(id) {
    return http.get(`/admin/manager/${id}`)
  },

  /**
   * 创建管理员
   * @param {Object} data 管理员对象
   */
  createManager(data) {
    return http.post('/admin/manager', data)
  },

  /**
   * 更新管理员
   * @param {Number} id 管理员ID
   * @param {Object} data 管理员对象
   */
  updateManager(id, data) {
    return http.put(`/admin/manager/${id}`, data)
  },

  /**
   * 删除管理员 (支持批量)
   * @param {Array<Number>} ids ID数组
   */
  deleteManagers(ids) {
    // 手动将数组转换为后端期望的 ids=1&ids=2 格式
    const queryString = ids.map(id => `ids=${id}`).join('&')
    return http.delete(`/admin/manager/batch?${queryString}`)
  },

  /**
   * 解锁管理员账号
   * @param {Number} id 管理员ID
   */
  unlockManager(id) {
    return http.post(`/admin/manager/${id}/unlock`)
  },

  /**
   * 批量更新状态
   * @param {Array<Number>} ids ID数组
   * @param {Number} status 状态值
   */
  updateStatusBatch(ids, status) {
    return http.patch(`/admin/manager/status/batch`, { 
      ids: ids.join(','), 
      status 
    })
  },

  /**
   * 导出管理员
   * @param {Object} params 查询参数
   */
  exportManagers(params) {
    return http.get('/admin/manager/export', {
      params,
      responseType: 'blob',
      returnRaw: true
    })
  },

  /**
   * 获取管理员角色选项
   */
  getRoleOptions() {
    return http.get('/admin/manager/role/view/0')
  }
}
