import { createApi } from '@/api/client-factory'
import { ManagerMenuApi as GeneratedManagerMenuApi } from '@/api/generated/system'

const api = createApi(GeneratedManagerMenuApi)

/**
 * 菜单管理接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const ManagerMenuApi = {
  /** 获取所有菜单 */
  getAllMenus() {
    return api.adminManagerMenuGet().then(res => res.data)
  },

  /** 获取当前用户导航菜单树 */
  getNavTree() {
    return api.accountManagerMenuGet().then(res => res.data)
  },

  /** 获取菜单树 */
  getMenuTree(params = {}) {
    return api.adminManagerMenuGet(
      params.parentId,
      params.isIncludeHidden,
      params.siteId,
      params.keyword,
      params.status,
      params.orderBy,
      params.fields,
      params.format,
    ).then(res => res.data)
  },

  /** 获取菜单详情 */
  getMenu(id) {
    return api.adminManagerMenuNavIdGet(id).then(res => res.data)
  },

  /** 创建菜单 */
  createMenu(data) {
    return api.adminManagerMenuPost(data).then(res => res.data)
  },

  /** 更新菜单 */
  updateMenu(id, data) {
    return api.adminManagerMenuNavIdPut(id, data).then(res => res.data)
  },

  /** 局部更新菜单 */
  patchMenu(id, patchDoc) {
    return api.adminManagerMenuNavIdPatch(id, patchDoc).then(res => res.data)
  },

  /** 删除菜单 */
  deleteMenu(id) {
    return api.adminManagerMenuNavIdDelete(id).then(res => res.data)
  },

  /** 批量删除菜单 */
  deleteMenus(ids) {
    return api.adminManagerMenuDelete(ids.toString()).then(res => res.data)
  },

  /** 获取上级菜单选项 */
  getMenuOptions() {
    return api.adminManagerMenuGet().then(res => res.data)
  },
}
