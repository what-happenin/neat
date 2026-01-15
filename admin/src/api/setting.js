import request from '@/request/index.js'

/**
 * 系统设置模块接口封装
 * 对应后端 System 模块
 */
export const SettingApi = {
  // ==========================================
  // 三方应用配置 (SysApp)
  // ==========================================

  /**
   * 获取三方应用分页列表
   * @param {Object} params 查询参数 { keyword, isActive, ownerUserId, orderBy, pageIndex, pageSize, ... }
   */
  getApps(params) {
    return request.request({
      url: '/api/system/sys-apps',
      method: 'get',
      data: params
    })
  },

  /**
   * 获取三方应用详情
   * @param {Number} id 应用ID
   */
  getApp(id) {
    return request.request({
      url: `/api/system/sys-apps/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建三方应用
   * @param {Object} data 应用对象
   */
  createApp(data) {
    return request.request({
      url: '/api/system/sys-apps',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新三方应用
   * @param {Number} id 应用ID
   * @param {Object} data 应用对象
   */
  updateApp(id, data) {
    return request.request({
      url: `/api/system/sys-apps/${id}`,
      method: 'put',
      data: data
    })
  },

  /**
   * 局部更新三方应用字段 (PATCH)
   * @param {Number} id 应用ID
   * @param {Array} patchOps Patch操作数组 [{ op: 'replace', path: '/isActive', value: true }]
   */
  patchApp(id, patchOps) {
    return request.request({
      url: `/api/system/sys-apps/${id}`,
      method: 'patch',
      data: patchOps
    })
  },

  /**
   * 删除三方应用 (支持批量)
   * @param {Array<Number>} ids ID数组
   */
  deleteApps(ids) {
    return request.request({
      url: `/api/system/sys-apps?ids=${ids.join(',')}`,
      method: 'delete'
    })
  },

  /**
   * 获取三方应用下拉列表（轻量 options）
   * @param {Object} params 查询参数 { keyword, isActive, limit, ... }
   */
  getAppOptions(params) {
    return request.request({
      url: '/api/system/sys-apps/options',
      method: 'get',
      data: params
    })
  },

  // ==========================================
  // 文件资产 (FileAsset)
  // ==========================================

  /**
   * 获取文件资产分页列表
   * @param {Object} params
   */
  getFileAssets(params) {
    return request.request({
      url: '/api/system/file-assets',
      method: 'get',
      data: params
    })
  },

  /**
   * 获取文件资产详情
   * @param {Number} id
   */
  getFileAsset(id) {
    return request.request({
      url: `/api/system/file-assets/${id}`,
      method: 'get'
    })
  },

  /**
   * 删除文件资产
   * @param {Array<Number>} ids
   */
  deleteFileAssets(ids) {
    return request.request({
      url: `/api/system/file-assets?ids=${ids.join(',')}`,
      method: 'delete'
    })
  }
}
