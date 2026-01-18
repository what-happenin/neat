import request from '@/request/index.js'

/**
 * 系统设置 - 文件资产接口
 * 对应后端 System 模块 (FileAsset)
 */
export const SettingFileApi = {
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
