import http from '@/request/http.js'

/**
 * 系统管理员模块接口封装 (Refactored to use http.js)
 */
export const ManagerApi = {
  // ==========================================
  // 管理员管理 (Manager Users)
  // ==========================================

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
    // 修复：原代码可能存在参数传递问题，这里使用 JSON Body 传递
    // 如果后端强制要求 QueryString，请改为: http.patch(..., null, { params: { ... } })
    // 假设后端接受 Body 或 QueryString 均可，优先 Body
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
      returnRaw: true // Blob 类型通常需要手动处理下载，http.js 会透传
    })
  },

  /**
   * 获取管理员角色选项
   */
  getRoleOptions() {
    return http.get('/admin/manager/role/view/0')
  },

  // ==========================================
  // 管理日志 (Manager Logs)
  // ==========================================

  /**
   * 获取日志分页列表
   * @param {Object} params 查询参数
   */
  getLogs(params) {
    return http.get('/admin/manager/log', {
      params,
      returnRaw: true
    })
  },

  /**
   * 获取日志详情
   * @param {Number} id 日志ID
   */
  getLog(id) {
    return http.get(`/admin/manager/log/${id}`)
  },

  /**
   * 清理日志
   * @param {Number} daysAgo 保留天数
   */
  deleteLogs(daysAgo = 30) {
    return http.delete(`/admin/manager/log`, {
      params: { daysAgo }
    })
  },

  // ==========================================
  // 角色管理 (Manager Roles)
  // ==========================================

  /**
   * 获取角色分页列表
   * @param {Object} params 查询参数
   */
  getRoles(params) {
    return http.get('/api/system/manager-roles', {
      params,
      returnRaw: true
    })
  },

  /**
   * 获取角色详情
   * @param {Number} id 角色ID
   */
  getRole(id) {
    return http.get(`/api/system/manager-roles/${id}`)
  },

  /**
   * 创建角色
   * @param {Object} data 角色对象
   */
  createRole(data) {
    return http.post('/api/system/manager-roles', data)
  },

  /**
   * 更新角色
   * @param {Number} id 角色ID
   * @param {Object} data 角色对象
   */
  updateRole(id, data) {
    return http.put(`/api/system/manager-roles/${id}`, data)
  },

  /**
   * 删除角色
   * @param {Array<Number>} ids ID数组
   */
  deleteRoles(ids) {
    // 手动将数组转换为后端期望的 ids=1&ids=2 格式
    const queryString = ids.map(id => `ids=${id}`).join('&')
    return http.delete(`/api/system/manager-roles/batch?${queryString}`)
  },
  
  /**
   * 获取所有菜单
   */
  getAllMenus() {
    return http.get('/api/system/manager-roles/menu-tree')
  },

  /**
   * 获取所有菜单树 (Alias for getAllMenus, used in authorize.vue)
   */
  getMenuTree() {
    return this.getAllMenus()
  },
  
  /**
   * 保存角色权限 (Old endpoint, kept for compatibility if needed, but authorize.vue uses saveAuthorize)
   */
  saveRoleMenus(roleId, menuIds) {
    return http.post(`/api/system/manager-roles/${roleId}/menus`, menuIds)
  },

  /**
   * 获取角色授权信息
   * @param {Number} id 角色ID
   */
  getAuthorize(id) {
    return http.get(`/api/system/manager-roles/${id}/authorize`)
  },

  /**
   * 保存角色授权信息
   * @param {Number} id 角色ID
   * @param {Object} data { roleId, dataScope, menuIds }
   */
  saveAuthorize(id, data) {
    return http.put(`/api/system/manager-roles/${id}/authorize`, data)
  },

  // ==========================================
  // 组织架构管理 (SysOrg)
  // ==========================================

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
    // 后端暂无批量删除接口，使用并发删除
    return Promise.all(ids.map(id => this.deleteOrg(id)))
  }
}
