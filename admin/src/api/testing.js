import request from '@/request/index.js'

/**
 * 测评模块接口封装
 * 包含：题库、试题、试卷、考试等
 */
export const TestingApi = {
  // ==========================================
  // 题库管理 (Question Banks)
  // ==========================================

  /**
   * 获取题库分页列表
   * @param {Object} params 查询参数 { keyword, courseId, isActive, pageIndex, pageSize, ... }
   */
  getBanks(params) {
    return request.request({
      url: '/api/testing/question-banks',
      method: 'get',
      data: params
    })
  },

  /**
   * 获取题库详情
   * @param {Number} id 题库ID
   */
  getBank(id) {
    return request.request({
      url: `/api/testing/question-banks/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建题库
   * @param {Object} data 题库对象
   */
  createBank(data) {
    return request.request({
      url: '/api/testing/question-banks',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新题库
   * @param {Number} id 题库ID
   * @param {Object} data 题库对象
   */
  updateBank(id, data) {
    return request.request({
      url: `/api/testing/question-banks/${id}`,
      method: 'put',
      data: data
    })
  },

  /**
   * 局部更新题库字段 (PATCH)
   * @param {Number} id 题库ID
   * @param {Array} patchOps Patch操作数组 [{ op: 'replace', path: '/isActive', value: true }]
   */
  patchBank(id, patchOps) {
    return request.request({
      url: `/api/testing/question-banks/${id}`,
      method: 'patch',
      data: patchOps
    })
  },

  /**
   * 删除题库 (支持批量)
   * @param {Array<Number>} ids ID数组
   */
  deleteBanks(ids) {
    return request.request({
      url: `/api/testing/question-banks?ids=${ids.join(',')}`,
      method: 'delete'
    })
  }
}
