import http from '@/request/http.js'

/**
 * 菜单管理接口
 */
export const ManagerMenuApi = {
  /**
   * 获取所有菜单
   */
  getAllMenus() {
    return http.get('/api/admin/manager/manager-menus')
  },

  /**
   * 获取当前用户导航菜单树
   * Use this for Sidebar/Router (Client View)
   */
  getNavTree() {
    return http.get('/account/manager/menu')
  },

  /**
   * 获取菜单树
   * @param {object} params 查询参数 (keyword, isActive)
   */
  getMenuTree(params) {
    return http.get('/api/admin/manager/manager-menus', { params })
  },

  /**
   * 获取菜单详情
   * @param {number} id 菜单ID
   */
  getMenu(id) {
    return http.get(`/api/admin/manager/manager-menus/${id}`)
  },

  /**
   * 创建菜单
   * @param {object} data 菜单对象
   */
  createMenu(data) {
    return http.post('/api/admin/manager/manager-menus', data)
  },

  /**
   * 更新菜单
   * @param {number} id 菜单ID
   * @param {object} data 菜单对象
   */
  updateMenu(id, data) {
    return http.put(`/api/admin/manager/manager-menus/${id}`, data)
  },

  /**
   * 局部更新菜单
   * @param {number} id 菜单ID
   * @param {Array} patchDoc JSON Patch Document
   */
  patchMenu(id, patchDoc) {
    return http.patch(`/api/admin/manager/manager-menus/${id}`, patchDoc)
  },

  /**
   * 删除菜单
   * @param {number} id 菜单ID
   */
  deleteMenu(id) {
    return http.delete(`/api/admin/manager/manager-menus/${id}`)
  },

  /**
   * 批量删除菜单
   * @param {Array<number>} ids 菜单ID数组
   */
  deleteMenus(ids) {
    return http.delete(`/api/admin/manager/manager-menus?ids=${ids.toString()}`)
  },

  /**
   * 获取上级菜单选项 (用于下拉框)
   */
  getMenuOptions() {
    return http.get('/api/admin/manager/manager-menus')
  },
}
