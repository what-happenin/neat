import http from '@/request/http.js'

/**
 * 组织架构管理接口
 */
export const ManagerOrgApi = {
  /**
   * 获取组织树 (完整结构)
   * @param {Object} params { keyword, isActive, parentId }
   */
  getOrgTree(params) {
    return http.get('/api/system/sysorg/tree', { params })
  },

  /**
   * 获取组织选项 (轻量级，用于下拉)
   * @param {Object} params { keyword, isActive, parentId }
   */
  getOrgOptions(params) {
    return http.get('/api/system/sysorg/options', { params })
  },

  /**
   * 获取组织详情
   * @param {Number} id 
   */
  getOrg(id) {
    return http.get(`/api/system/sysorg/${id}`)
  },

  /**
   * 创建组织
   * @param {Object} data 
   */
  createOrg(data) {
    return http.post('/api/system/sysorg', data)
  },

  /**
   * 更新组织
   * @param {Number} id 
   * @param {Object} data 
   */
  updateOrg(id, data) {
    return http.put(`/api/system/sysorg/${id}`, data)
  },

  /**
   * 局部更新组织
   * @param {Number} id 
   * @param {Array} patchDoc JSON Patch Document
   */
  patchOrg(id, patchDoc) {
    return http.patch(`/api/system/sysorg/${id}`, patchDoc)
  },

  /**
   * 删除组织
   * @param {Number} id 
   */
  deleteOrg(id) {
    return http.delete(`/api/system/sysorg/${id}`)
  },

  /**
   * 批量删除组织 (前端并发模拟)
   * @param {Array<Number>} ids 
   */
  deleteOrgs(ids) {
    return Promise.all(ids.map(id => this.deleteOrg(id)))
  }
}
