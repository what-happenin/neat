import { createApi } from '@/api/client-factory'
import { ManagerApi as GeneratedManagerApi, ManagerRoleApi as GeneratedManagerRoleApi } from '@/api/generated/system'

const api = createApi(GeneratedManagerApi)
const roleApi = createApi(GeneratedManagerRoleApi)

/**
 * 管理员账号管理接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const ManagerUserApi = {
  /** 获取管理员分页列表（返回原始响应，含 x-pagination 头） */
  getManagers(params = {}) {
    return api.adminManagerGet(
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
    return api.adminManagerIdGet(id).then(res => res.data)
  },

  /** 创建管理员 */
  createManager(data) {
    return api.adminManagerPost(data).then(res => res.data)
  },

  /** 更新管理员 */
  updateManager(id, data) {
    return api.adminManagerIdPut(id, data).then(res => res.data)
  },

  /** 删除管理员（支持批量） */
  deleteManagers(ids) {
    return api.adminManagerBatchDelete(ids).then(res => res.data)
  },

  /** 解锁管理员账号 */
  unlockManager(id) {
    return api.adminManagerIdUnlockPost(id).then(res => res.data)
  },

  /** 批量更新状态 */
  updateStatusBatch(ids, status) {
    return api.adminManagerStatusBatchPatch({ ids, status }).then(res => res.data)
  },

  /** 导出管理员（blob） */
  exportManagers(params = {}) {
    return api.adminManagerExportGet(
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
    return roleApi.adminManagerRoleViewTopGet(500).then(res => res.data)
  },
}
