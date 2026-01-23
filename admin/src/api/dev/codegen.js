import request from '@/request/index.js'

/**
 * 开发工具 - 代码生成器接口
 */
export const CodeGenApi = {
  /**
   * 获取所有实体列表
   */
  getEntities() {
    return request.request({
      url: '/api/dev/codegen/entities',
      method: 'get',
    })
  },

  /**
   * 预览生成代码
   * @param {object} data 配置信息
   */
  preview(data) {
    return request.request({
      url: '/api/dev/codegen/preview',
      method: 'post',
      data,
    })
  },

  /**
   * 执行生成
   * @param {object} data 配置信息
   */
  generate(data) {
    return request.request({
      url: '/api/dev/codegen/generate',
      method: 'post',
      data,
    })
  },
}
