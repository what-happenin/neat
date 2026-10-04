import { createApi } from '@/api/client-factory'
import { ManagerRoleApi as GeneratedManagerRoleApi } from '@/api/generated/system'

// 惰性实例化：避免与 request/http 的循环依赖触发 TDZ 错误
let api = null
const getApi = () => api || (api = createApi(GeneratedManagerRoleApi))

/**
 * 角色管理接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名，页面无感知。
 */
export const ManagerRoleApi = {
  /** 获取角色分页列表（返回原始响应，含 x-pagination 头） */
  getRoles(params = {}) {
    return getApi().adminManagerRoleGet(
      params.isActive,
      params.limit,
      params.siteId,
      params.keyword,
      params.status,
      params.orderBy,
      params.fields,
      params.format,
      params.pageIndex,
      params.pageSize,
    )
  },

  /** 获取角色详情 */
  getRole(id) {
    return getApi().adminManagerRoleIdGet(id).then(res => res.data)
  },

  /** 创建角色 */
  createRole(data) {
    return getApi().adminManagerRolePost(data).then(res => res.data)
  },

  /** 更新角色 */
  updateRole(id, data) {
    return getApi().adminManagerRoleIdPut(id, data).then(res => res.data)
  },

  /** 局部更新角色 */
  patchRole(id, patchDoc) {
    return getApi().adminManagerRoleIdPatch(id, patchDoc).then(res => res.data)
  },

  /** 批量删除角色 */
  deleteRoles(ids) {
    return getApi().adminManagerRoleBatchDelete(ids).then(res => res.data)
  },

  /** 获取角色授权菜单树 */
  getRoleMenuTree() {
    return getApi().adminManagerRoleMenuTreeGet().then(res => res.data)
  },

  /** 获取角色授权信息 */
  getAuthorize(id) {
    return getApi().adminManagerRoleIdAuthorizeGet(id).then(res => res.data)
  },

  /** 保存角色授权信息 */
  saveAuthorize(id, data) {
    return getApi().adminManagerRoleIdAuthorizePut(id, data).then(res => res.data)
  },
}
