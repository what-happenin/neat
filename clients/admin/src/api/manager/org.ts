import { createApi } from '@/api/client-factory'
import { SysOrgApi as GeneratedSysOrgApi } from '@/api/generated/system'

// 惰性实例化：避免与 request/http 的循环依赖触发 TDZ 错误
let api = null
const getApi = () => api || (api = createApi(GeneratedSysOrgApi))

/**
 * 组织架构管理接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const ManagerOrgApi = {
  /** 获取组织树 */
  getOrgTree(params = {}) {
    return getApi().apiSystemSysOrgTreeGet(
      params.keyword,
      params.isActive,
      params.parentId,
    ).then(res => res.data)
  },

  /** 获取组织选项（轻量级，用于下拉） */
  getOrgOptions(params = {}) {
    return getApi().apiSystemSysOrgOptionsGet(
      params.keyword,
      params.parentId,
      params.isActive,
      params.limit,
    ).then(res => res.data)
  },

  /** 获取组织详情 */
  getOrg(id) {
    return getApi().apiSystemSysOrgIdGet(id).then(res => res.data)
  },

  /** 创建组织 */
  createOrg(data) {
    return getApi().apiSystemSysOrgPost(data).then(res => res.data)
  },

  /** 更新组织 */
  updateOrg(id, data) {
    return getApi().apiSystemSysOrgIdPut(id, data).then(res => res.data)
  },

  /** 局部更新组织 */
  patchOrg(id, patchDoc) {
    return getApi().apiSystemSysOrgIdPatch(id, patchDoc).then(res => res.data)
  },

  /** 删除组织 */
  deleteOrg(id) {
    return getApi().apiSystemSysOrgIdDelete(id).then(res => res.data)
  },

  /** 批量删除组织 */
  deleteOrgs(ids) {
    return Promise.all(ids.map(id => ManagerOrgApi.deleteOrg(id)))
  },
}
