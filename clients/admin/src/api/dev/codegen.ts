import { createApi } from '@/api/client-factory'
import { CodeGenApi as GeneratedCodeGenApi } from '@/api/generated/system'

// 惰性实例化：避免与 request/http 的循环依赖触发 TDZ 错误
let api = null
const getApi = () => api || (api = createApi(GeneratedCodeGenApi))

/**
 * 代码生成器接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const CodeGenApi = {
  /** 获取所有实体列表 */
  getEntities() {
    return getApi().apiDevCodeGenEntitiesGet()
  },

  /** 预览生成代码 */
  preview(data) {
    return getApi().apiDevCodeGenPreviewPost(data)
  },

  /** 执行生成 */
  generate(data) {
    return getApi().apiDevCodeGenGeneratePost(data)
  },
}
