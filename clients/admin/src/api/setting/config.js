import request from '@/request/index.js'

/**
 * 系统配置接口 (Refactored)
 * 对应后端 ConfigController
 */
export const ConfigApi = {
  // --- 基础站点配置 ---
  getSiteBase() {
    return request.request({ url: '/api/admin/system/config/site-base', method: 'get' })
  },
  saveSiteBase(data) {
    return request.request({ url: '/api/admin/system/config/site-base', method: 'post', data })
  },

  // --- 邮件服务配置 ---
  getEmail() {
    return request.request({ url: '/api/admin/system/config/email', method: 'get' })
  },
  saveEmail(data) {
    return request.request({ url: '/api/admin/system/config/email', method: 'post', data })
  },

  // --- 短信服务配置 ---
  getSms() {
    return request.request({ url: '/api/admin/system/config/sms', method: 'get' })
  },
  saveSms(data) {
    return request.request({ url: '/api/admin/system/config/sms', method: 'post', data })
  },

  // --- 存储服务配置 ---
  getStorage() {
    return request.request({ url: '/api/admin/system/config/storage', method: 'get' })
  },
  saveStorage(data) {
    return request.request({ url: '/api/admin/system/config/storage', method: 'post', data })
  },

  // --- 会员配置 ---
  getMember() {
    return request.request({ url: '/api/admin/system/config/register', method: 'get' })
  },
  saveMember(data) {
    return request.request({ url: '/api/admin/system/config/register', method: 'post', data })
  },
}
