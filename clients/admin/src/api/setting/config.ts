import http from '@/request/http'
import { createApi } from '@/api/client-factory'
import { ConfigApi as GeneratedConfigApi } from '@/api/generated/system'

const api = createApi(GeneratedConfigApi)

/**
 * 系统配置接口（薄包装层）
 * 收口到生成式 API；「账户注册设置」因生成式 API 尚未重新生成 register 端点，暂保留手写。
 */
export const ConfigApi = {
  // --- 基础站点配置 ---
  getSiteBase() {
    return api.apiConfigSiteBaseGet()
  },
  saveSiteBase(data) {
    return api.apiConfigSiteBasePost(data)
  },

  // --- 邮件服务配置 ---
  getEmail() {
    return api.apiConfigEmailGet()
  },
  saveEmail(data) {
    return api.apiConfigEmailPost(data)
  },

  // --- 短信服务配置 ---
  getSms() {
    return api.apiConfigSmsGet()
  },
  saveSms(data) {
    return api.apiConfigSmsPost(data)
  },

  // --- 存储服务配置 ---
  getStorage() {
    return api.apiConfigStorageGet()
  },
  saveStorage(data) {
    return api.apiConfigStoragePost(data)
  },

  // --- 账户注册设置（生成式旧 member 端点已废弃，后端已改为 register，暂保留手写） ---
  getMember() {
    return http.get('/api/admin/system/config/register', { returnRaw: true })
  },
  saveMember(data) {
    return http.post('/api/admin/system/config/register', data, { returnRaw: true })
  },
}
