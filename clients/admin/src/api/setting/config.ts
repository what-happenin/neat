import http from '@/request/http'
import { createApi } from '@/api/client-factory'
import { ConfigApi as GeneratedConfigApi } from '@/api/generated/system'

// 惰性实例化：避免与 request/http 的循环依赖触发 TDZ 错误
let api = null
const getApi = () => api || (api = createApi(GeneratedConfigApi))

/**
 * 系统配置接口（薄包装层）
 * 收口到生成式 API；「账户注册设置」因生成式 API 尚未重新生成 register 端点，暂保留手写。
 */
export const ConfigApi = {
  // --- 基础站点配置 ---
  getSiteBase() {
    return getApi().apiConfigSiteBaseGet()
  },
  saveSiteBase(data) {
    return getApi().apiConfigSiteBasePost(data)
  },

  // --- 邮件服务配置 ---
  getEmail() {
    return getApi().apiConfigEmailGet()
  },
  saveEmail(data) {
    return getApi().apiConfigEmailPost(data)
  },

  // --- 短信服务配置 ---
  getSms() {
    return getApi().apiConfigSmsGet()
  },
  saveSms(data) {
    return getApi().apiConfigSmsPost(data)
  },

  // --- 存储服务配置 ---
  getStorage() {
    return getApi().apiConfigStorageGet()
  },
  saveStorage(data) {
    return getApi().apiConfigStoragePost(data)
  },

  // --- 账户注册设置（生成式旧 member 端点已废弃，后端已改为 register，暂保留手写） ---
  getMember() {
    return http.get('/api/admin/system/config/register', { returnRaw: true })
  },
  saveMember(data) {
    return http.post('/api/admin/system/config/register', data, { returnRaw: true })
  },
}
