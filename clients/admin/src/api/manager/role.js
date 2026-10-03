import http from '@/request/http.js'

/**
 * 管理员角色管理接口
 */
export const ManagerRoleApi = {
  /**
   * 获取角色分页列表
   * @param {object} params 查询参数
   */
  getRoles(params) {
    return http.get('/api/admin/system/manager-roles', {
      params,
      returnRaw: true,
    })
  },

  /**
   * 获取角色详情
   * @param {number} id 角色ID
   */
  getRole(id) {
    return http.get(`/api/admin/system/manager-roles/${id}`)
  },

  /**
   * 创建角色
   * @param {object} data 角色对象
   */
  createRole(data) {
    return http.post('/api/admin/system/manager-roles', data)
  },

  /**
   * 更新角色
   * @param {number} id 角色ID
   * @param {object} data 角色对象
   */
  updateRole(id, data) {
    return http.put(`/api/admin/system/manager-roles/${id}`, data)
  },

  /**
   * 局部更新角色
   * @param {number} id 角色ID
   * @param {Array} patchDoc JSON Patch Document
   */
  patchRole(id, patchDoc) {
    return http.patch(`/api/admin/system/manager-roles/${id}`, patchDoc)
  },

  /**
   * 删除角色
   * @param {Array<number>} ids ID数组
   */
  deleteRoles(ids) {
    const queryString = ids.map(id => `ids=${id}`).join('&')
    return http.delete(`/api/admin/system/manager-roles/batch?${queryString}`)
  },

  /**
   * 获取角色授权专用的菜单树 (包含 Resource 按钮权限)
   * Used in authorize.vue
   */
  getRoleMenuTree() {
    return http.get('/api/admin/system/manager-roles/menu-tree')
  },

  /**
   * 保存角色权限 (Old endpoint, kept for compatibility)
   */
  saveRoleMenus(roleId, menuIds) {
    return http.post(`/api/admin/system/manager-roles/${roleId}/menus`, menuIds)
  },

  /**
   * 获取角色授权信息
   * @param {number} id 角色ID
   */
  getAuthorize(id) {
    return http.get(`/api/admin/system/manager-roles/${id}/authorize`)
  },

  /**
   * 保存角色授权信息
   * @param {number} id 角色ID
   * @param {object} data { roleId, dataScope, menuIds }
   */
  saveAuthorize(id, data) {
    return http.put(`/api/admin/system/manager-roles/${id}/authorize`, data)
  },
}
