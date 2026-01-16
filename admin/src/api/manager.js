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
  }
}
