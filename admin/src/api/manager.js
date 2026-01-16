import request from '@/request/index.js'

/**
 * 系统管理员模块接口封装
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
    return request.request({
      url: '/admin/manager',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取管理员详情
   * @param {Number} id 管理员ID
   */
  getManager(id) {
    return request.request({
      url: `/admin/manager/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建管理员
   * @param {Object} data 管理员对象
   */
  createManager(data) {
    return request.request({
      url: '/admin/manager',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新管理员
   * @param {Number} id 管理员ID
   * @param {Object} data 管理员对象
   */
  updateManager(id, data) {
    return request.request({
      url: `/admin/manager/${id}`,
      method: 'put',
      data: data
    })
  },

  /**
   * 删除管理员 (支持批量)
   * @param {Array<Number>} ids ID数组
   */
  deleteManagers(ids) {
    return request.request({
      url: `/admin/manager/batch?ids=${ids.join(',')}`,
      method: 'delete'
    })
  },

  /**
   * 解锁管理员账号
   * @param {Number} id 管理员ID
   */
  unlockManager(id) {
    return request.request({
      url: `/admin/manager/${id}/unlock`,
      method: 'post'
    })
  },

  /**
   * 批量更新状态
   * @param {Array<Number>} ids ID数组
   * @param {Number} status 状态值
   */
  updateStatusBatch(ids, status) {
    return request.request({
      url: `/admin/manager/status/batch`,
      method: 'patch',
      params: { ids: ids.join(','), status }
    })
  },

  /**
   * 导出管理员
   * @param {Object} params 查询参数
   */
  exportManagers(params) {
    return request.request({
      url: '/admin/manager/export',
      method: 'down',
      params: params
    })
  },

  /**
   * 获取管理员角色选项
   */
  getRoleOptions() {
    return request.request({
      url: '/admin/manager/role/view/0',
      method: 'get'
    })
  },

  // ==========================================
  // 管理日志 (Manager Logs)
  // ==========================================

  /**
   * 获取日志分页列表
   * @param {Object} params 查询参数
   */
  getLogs(params) {
    return request.request({
      url: '/admin/manager/log',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取日志详情
   * @param {Number} id 日志ID
   */
  getLog(id) {
    return request.request({
      url: `/admin/manager/log/${id}`,
      method: 'get'
    })
  },

  /**
   * 清理日志
   * @param {Number} daysAgo 保留天数
   */
  deleteLogs(daysAgo = 30) {
    return request.request({
      url: `/admin/manager/log`,
      method: 'delete',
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
    return request.request({
      url: '/api/system/manager-roles',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取角色详情
   * @param {Number} id 角色ID
   */
  getRole(id) {
    return request.request({
      url: `/api/system/manager-roles/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建角色
   * @param {Object} data 角色对象
   */
  createRole(data) {
    return request.request({
      url: '/api/system/manager-roles',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新角色
   * @param {Number} id 角色ID
   * @param {Object} data 角色对象
   */
  updateRole(id, data) {
    return request.request({
      url: `/api/system/manager-roles/${id}`,
      method: 'put',
      data: data
    })
  },
  patchRole(id, patchOps) {
    return request.request({
      url: `/api/system/manager-roles/${id}`,
      method: 'patch',
      data: patchOps
    })
  },
  /**
   * 删除角色 (支持批量)
   * @param {Array<Number>} ids ID数组
   */
  deleteRoles(ids) {
    return request.request({
      url: `/api/system/manager-roles?ids=${ids.join(',')}`,
      method: 'delete'
    })
  },

  // ==========================================
  // 角色授权 (Role Authorization)
  // ==========================================

  /**
   * 获取菜单树 (用于授权)
   */
  getMenuTree() {
    return request.request({
      url: '/api/system/manager-roles/menu-tree',
      method: 'get'
    })
  },

  /**
   * 获取角色授权信息
   * @param {Number} id 角色ID
   */
  getAuthorize(id) {
    return request.request({
      url: `/api/system/manager-roles/${id}/authorize`,
      method: 'get'
    })
  },

  /**
   * 保存角色授权信息
   * @param {Number} id 角色ID
   * @param {Object} data 授权信息 { roleId, dataScope, menuIds }
   */
  saveAuthorize(id, data) {
    return request.request({
      url: `/api/system/manager-roles/${id}/authorize`,
      method: 'put',
      data: data
    })
  },

  // ==========================================
  // 组织架构 (Organization)
  // ==========================================

  /**
   * 获取组织树
   * @param {Object} params 查询参数
   */
  getOrgTree(params) {
    return request.request({
      url: '/api/system/sysorg/tree',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取组织选项树
   * @param {Object} params 查询参数
   */
  getOrgOptions(params) {
    return request.request({
      url: '/api/system/sysorg/options',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取组织详情
   * @param {Number} id 组织ID
   */
  getOrg(id) {
    return request.request({
      url: `/api/system/sysorg/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建组织
   * @param {Object} data 组织对象
   */
  createOrg(data) {
    return request.request({
      url: '/api/system/sysorg',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新组织
   * @param {Number} id 组织ID
   * @param {Object} data 组织对象
   */
  updateOrg(id, data) {
    return request.request({
      url: `/api/system/sysorg/${id}`,
      method: 'put',
      data: data
    })
  },

  /**
   * 局部更新组织
   * @param {Number} id 组织ID
   * @param {Array} patchOps Patch操作
   */
  patchOrg(id, patchOps) {
    return request.request({
      url: `/api/system/sysorg/${id}`,
      method: 'patch',
      data: patchOps
    })
  },

  /**
   * 删除组织
   * @param {Number} id 组织ID
   */
  deleteOrg(id) {
    return request.request({
      url: `/api/system/sysorg/${id}`,
      method: 'delete'
    })
  }
}
