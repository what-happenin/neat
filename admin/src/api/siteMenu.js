import request from '@/request/index.js'

/**
 * 站点菜单接口封装
 */
export const SiteMenuApi = {
  /**
   * 获取菜单树
   * @param {Object} params 查询参数 (keyword, isActive, parentId)
   */
  getTree(params) {
    return request.request({
      url: '/admin/site/menu/tree',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取轻量级选项树（用于下拉选择器）
   * @param {Object} params 查询参数 (keyword, parentId, isActive, limit)
   */
  getOptions(params) {
    return request.request({
      url: '/admin/site/menu/options',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取菜单详情
   * @param {Number} id 菜单ID
   */
  get(id) {
    return request.request({
      url: `/admin/site/menu/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建菜单
   * @param {Object} data 菜单对象
   */
  create(data) {
    return request.request({
      url: '/admin/site/menu',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新菜单
   * @param {Number} id 菜单ID
   * @param {Object} data 菜单对象
   */
  update(id, data) {
    return request.request({
      url: `/admin/site/menu/${id}`,
      method: 'put',
      data: data
    })
  },

  /**
   * 局部更新菜单
   * @param {Number} id 菜单ID
   * @param {Array} patchOps Patch操作
   */
  patch(id, patchOps) {
    return request.request({
      url: `/admin/site/menu/${id}`,
      method: 'patch',
      data: patchOps
    })
  },

  /**
   * 删除菜单
   * @param {Number} id 菜单ID
   */
  delete(id) {
    return request.request({
      url: `/admin/site/menu/${id}`,
      method: 'delete'
    })
  },

  /**
   * 批量删除菜单
   * @param {Array<Number>} ids ID数组
   */
  batchDelete(ids) {
    return request.request({
      url: `/admin/site/menu?ids=${ids.join(',')}`,
      method: 'delete'
    })
  }
}
