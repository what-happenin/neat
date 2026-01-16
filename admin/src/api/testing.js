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
  },

  /**
   * 获取题库选项列表
   * @param {Object} params { limit, ... }
   */
  getBankOptions(params) {
    return request.request({
      url: '/api/testing/question-banks/options',
      method: 'get',
      params: params
    })
  },

  // ==========================================
  // 题目分类管理 (Question Categories)
  // ==========================================

  /**
   * 获取分类列表/树
   * @param {Object} params { questionBankId, parentId, keyword, isactive, includeNone }
   */
  getCategories(params) {
    return request.request({
      url: '/api/testing/question-categories',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取分类详情
   * @param {Number} id 分类ID
   */
  getCategory(id) {
    return request.request({
      url: `/api/testing/question-categories/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建分类
   * @param {Object} data 分类对象
   */
  createCategory(data) {
    return request.request({
      url: '/api/testing/question-categories',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新分类
   * @param {Number} id 分类ID
   * @param {Object} data 分类对象
   */
  updateCategory(id, data) {
    return request.request({
      url: `/api/testing/question-categories/${id}`,
      method: 'put',
      data: data
    })
  },

  /**
   * 局部更新分类 (PATCH)
   * @param {Number} id 分类ID
   * @param {Array} patchOps Patch操作数组
   */
  patchCategory(id, patchOps) {
    return request.request({
      url: `/api/testing/question-categories/${id}`,
      method: 'patch',
      data: patchOps
    })
  },

  /**
   * 删除分类
   * @param {Array<Number>} ids ID数组
   */
  deleteCategories(ids) {
    return request.request({
      url: `/api/testing/question-categories?ids=${ids.join(',')}`,
      method: 'delete'
    })
  },

  /**
   * 获取分类选项列表
   * @param {Object} params { questionBankId, includeNone }
   */
  getCategoryOptions(params) {
    return request.request({
      url: '/api/testing/question-categories/options',
      method: 'get',
      params: params
    })
  },

  // ==========================================
  // 试卷管理 (Test Papers)
  // ==========================================

  /**
   * 获取试卷分页列表
   * @param {Object} params
   */
  getPapers(params) {
    return request.request({
      url: '/api/testing/test-papers',
      method: 'get',
      params: params
    })
  },

  /**
   * 获取试卷详情
   * @param {Number} id
   */
  getPaper(id) {
    return request.request({
      url: `/api/testing/test-papers/${id}`,
      method: 'get'
    })
  },

  /**
   * 创建试卷
   * @param {Object} data
   */
  createPaper(data) {
    return request.request({
      url: '/api/testing/test-papers',
      method: 'post',
      data: data
    })
  },

  /**
   * 更新试卷
   * @param {Number} id
   * @param {Object} data
   */
  updatePaper(id, data) {
    return request.request({
      url: `/api/testing/test-papers/${id}`,
      method: 'put',
      data: data
    })
  },

  /**
   * 局部更新试卷 (PATCH)
   * @param {Number} id
   * @param {Array} patchOps
   */
  patchPaper(id, patchOps) {
    return request.request({
      url: `/api/testing/test-papers/${id}`,
      method: 'patch',
      data: patchOps
    })
  },

  /**
   * 删除试卷
   * @param {Array<Number>} ids
   */
  deletePapers(ids) {
    return request.request({
      url: `/api/testing/test-papers?ids=${ids.join(',')}`,
      method: 'delete'
    })
  }
}

