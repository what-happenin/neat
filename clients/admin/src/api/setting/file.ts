import { createApi } from '@/api/client-factory'
import { FileAssetApi as GeneratedFileAssetApi } from '@/api/generated/system'

const api = createApi(GeneratedFileAssetApi)

/**
 * 文件资产接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const SettingFileApi = {
  /** 获取文件资产分页列表（返回原始响应，含 x-pagination 头） */
  getFileAssets(params = {}) {
    return api.apiSystemFileAssetsGet(
      params.storageProvider,
      params.sha256,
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

  /** 获取文件资产详情 */
  getFileAsset(id) {
    return api.apiSystemFileAssetsIdGet(id).then(res => res.data)
  },

  /** 删除文件资产 */
  deleteFileAssets(ids) {
    return api.apiSystemFileAssetsDelete(ids.join(',')).then(res => res.data)
  },
}
