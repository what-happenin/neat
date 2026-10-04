import { createApi } from '@/api/client-factory'
import { ManagerApi as GeneratedManagerApi, ManagerRoleApi as GeneratedManagerRoleApi } from '@/api/generated/system'

// 惰性实例化：避免与 request/http 的循环依赖触发 TDZ 错误
let api = null
let roleApi = null
const getApi = () => api || (api = createApi(GeneratedManagerApi))
const getRoleApi = () => roleApi || (roleApi = createApi(GeneratedManagerRoleApi))

/**
 * 管理员账号管理接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const ManagerUserApi = {
  /** 获取管理员分页列表（返回原始响应，含 x-pagination 头） */
  getManagers(params = {}) {
    return getApi().adminManagerGet(
      params.RoleId,
      params.OrgId,
      params.CreateTimeStart,
      params.CreateTimeEnd,
      params.LoginTimeStart,
      params.LoginTimeEnd,
      params.IsLocked,
      params.limit,
      params.siteId,
      params.Keyword,
      params.Status,
      params.OrderBy,
      params.fields,
      params.format,
      params.pageIndex,
      params.pageSize,
    )
  },

  /** 获取管理员详情 */
  getManager(id) {
    return getApi().adminManagerIdGet(id).then(res => res.data)
  },

  /** 创建管理员 */
  createManager(data) {
    return getApi().adminManagerPost(data).then(res => res.data)
  },

  /** 更新管理员 */
  updateManager(id, data) {
    return getApi().adminManagerIdPut(id, data).then(res => res.data)
  },

  /** 删除管理员（支持批量） */
  deleteManagers(ids) {
    return getApi().adminManagerBatchDelete(ids).then(res => res.data)
  },

  /** 解锁管理员账号 */
  unlockManager(id) {
    return getApi().adminManagerIdUnlockPost(id).then(res => res.data)
  },

  /** 批量更新状态 */
  updateStatusBatch(ids, status) {
    return getApi().adminManagerStatusBatchPatch({ ids, status }).then(res => res.data)
  },

  /** 导出管理员（blob） */
  exportManagers(params = {}) {
    return getApi().adminManagerExportGet(
      params.RoleId,
      params.OrgId,
      params.CreateTimeStart,
      params.CreateTimeEnd,
      params.LoginTimeStart,
      params.LoginTimeEnd,
      params.IsLocked,
      params.limit,
      params.siteId,
      params.Keyword,
      params.Status,
      params.OrderBy,
      params.fields,
      params.format,
      { responseType: 'blob' },
    )
  },

  /** 获取管理员角色选项 */
  getRoleOptions() {
    return getRoleApi().adminManagerRoleViewTopGet(500).then(res => res.data)
  },
}
