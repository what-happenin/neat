import { createApi } from '@/api/client-factory'
import { CodeGenApi as GeneratedCodeGenApi } from '@/api/generated/system'

const api = createApi(GeneratedCodeGenApi)

/**
 * 代码生成器接口（薄包装层）
 * 收口到生成式 API，对外保持语义化方法名。
 */
export const CodeGenApi = {
  /** 获取所有实体列表 */
  getEntities() {
    return api.apiDevCodeGenEntitiesGet()
  },

  /** 预览生成代码 */
  preview(data) {
    return api.apiDevCodeGenPreviewPost(data)
  },

  /** 执行生成 */
  generate(data) {
    return api.apiDevCodeGenGeneratePost(data)
  },
}
