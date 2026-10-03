import request from '@/request/index.js'

/**
 * 站点菜单接口封装
 */
export const SiteMenuApi = {
  /**
   * 获取菜单树
   * @param {object} params 查询参数 (keyword, isActive, parentId)
   */
  getTree(params) {
    return request.request({
      url: '/api/admin/system/site-menus/tree',
      method: 'get',
      params,
    })
  },

  /**
   * 获取轻量级选项树（用于下拉选择器）
   * @param {object} params 查询参数 (keyword, parentId, isActive, limit)
   */
  getOptions(params) {
    return request.request({
      url: '/api/admin/system/site-menus/options',
      method: 'get',
      params,
    })
  },

  /**
   * 获取菜单详情
   * @param {number} id 菜单ID
   */
  get(id) {
    return request.request({
      url: `/api/admin/system/site-menus/${id}`,
      method: 'get',
    })
  },

  /**
   * 创建菜单
   * @param {object} data 菜单对象
   */
  create(data) {
    return request.request({
      url: '/api/admin/system/site-menus',
      method: 'post',
      data,
    })
  },

  /**
   * 更新菜单
   * @param {number} id 菜单ID
   * @param {object} data 菜单对象
   */
  update(id, data) {
    return request.request({
      url: `/api/admin/system/site-menus/${id}`,
      method: 'put',
      data,
    })
  },

  /**
   * 局部更新菜单
   * @param {number} id 菜单ID
   * @param {Array} patchOps Patch操作
   */
  patch(id, patchOps) {
    return request.request({
      url: `/api/admin/system/site-menus/${id}`,
      method: 'patch',
      data: patchOps,
    })
  },

  /**
   * 删除菜单
   * @param {number} id 菜单ID
   */
  delete(id) {
    return request.request({
      url: `/api/admin/system/site-menus/${id}`,
      method: 'delete',
    })
  },

  /**
   * 批量删除菜单
   * @param {Array<number>} ids ID数组
   */
  batchDelete(ids) {
    return request.request({
      url: `/api/admin/system/site-menus?ids=${ids.join(',')}`,
      method: 'delete',
    })
  },
}
