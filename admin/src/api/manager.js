import request from '@/request/index.js'

/**
 * 系统管理模块接口封装
 */
export const ManagerApi = {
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
