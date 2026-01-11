import http from '@/request'

export default {
  // 获取组织树
  getTree(params) {
    return http.request({
      url: '/api/system/sysorg/tree',
      method: 'get',
      data: params
    })
  },
  
  // 获取详情
  get(id) {
    return http.request({
      url: `/api/system/sysorg/${id}`,
      method: 'get'
    })
  },
  
  // 获取选项树
  getOptions(params) {
    return http.request({
      url: '/api/system/sysorg/options',
      method: 'get',
      data: params
    })
  },
  
  // 创建
  create(data) {
    return http.request({
      url: '/api/system/sysorg',
      method: 'post',
      data
    })
  },
  
  // 更新
  update(id, data) {
    return http.request({
      url: `/api/system/sysorg/${id}`,
      method: 'put',
      data
    })
  },
  
  // 局部更新 (用于排序/状态)
  patch(id, data) {
    return http.request({
      url: `/api/system/sysorg/${id}`,
      method: 'patch',
      data
    })
  },

  // 删除
  delete(id) {
    return http.request({
      url: `/api/system/sysorg/${id}`,
      method: 'delete'
    })
  }
}
