import http from '@/request/http.js'

/**
 * 组织架构管理接口
 */
export const ManagerOrgApi = {
  /**
   * 获取组织树 (完整结构)
   * @param {object} params { keyword, isActive, parentId }
   */
  getOrgTree(params) {
    return http.get('/api/admin/system/sys-org/tree', { params })
  },

  /**
   * 获取组织选项 (轻量级，用于下拉)
   * @param {object} params { keyword, isActive, parentId }
   */
  getOrgOptions(params) {
    return http.get('/api/admin/system/sys-org/options', { params })
  },

  /**
   * 获取组织详情
   * @param {number} id
   */
  getOrg(id) {
    return http.get(`/api/admin/system/sys-org/${id}`)
  },

  /**
   * 创建组织
   * @param {object} data
   */
  createOrg(data) {
    return http.post('/api/admin/system/sys-org', data)
  },

  /**
   * 更新组织
   * @param {number} id
   * @param {object} data
   */
  updateOrg(id, data) {
    return http.put(`/api/admin/system/sys-org/${id}`, data)
  },

  /**
   * 局部更新组织
   * @param {number} id
   * @param {Array} patchDoc JSON Patch Document
   */
  patchOrg(id, patchDoc) {
    return http.patch(`/api/admin/system/sys-org/${id}`, patchDoc)
  },

  /**
   * 删除组织
   * @param {number} id
   */
  deleteOrg(id) {
    return http.delete(`/api/admin/system/sys-org/${id}`)
  },

  /**
   * 批量删除组织 (前端并发模拟)
   * @param {Array<number>} ids
   */
  deleteOrgs(ids) {
    return Promise.all(ids.map(id => this.deleteOrg(id)))
  },
}
