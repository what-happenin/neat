import { createApi } from '@/api/client-factory'
import { FileAssetApi as GeneratedFileAssetApi } from '@/api/generated/system'

// 惰性实例化：避免与 request/http 的循环依赖触发 TDZ 错误
let api = null
const getApi = () => api || (api = createApi(GeneratedFileAssetApi))

/**
 * 文件资产接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const SettingFileApi = {
  /** 获取文件资产分页列表（返回原始响应，含 x-pagination 头） */
  getFileAssets(params = {}) {
    return getApi().apiSystemFileAssetsGet(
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
    return getApi().apiSystemFileAssetsIdGet(id).then(res => res.data)
  },

  /** 删除文件资产 */
  deleteFileAssets(ids) {
    return getApi().apiSystemFileAssetsDelete(ids.join(',')).then(res => res.data)
  },
}
