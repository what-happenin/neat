import type { AxiosProgressEvent } from 'axios'
import { ElMessage } from 'element-plus'
import service from '@/request/http'

/**
 * useUpload —— 上传相关公共工具
 *
 * 收敛四个 Upload 组件（Image/Album/Text/Attach）中重复的上传请求与校验逻辑：
 *   1. 上传前校验（扩展名 + 大小），统一错误提示；
 *   2. 上传请求（FormData 构建 + model service.post + 进度回调），返回后端资产数据。
 *
 * 说明：各 Upload 组件返回结构不同（image→{filePath} / album→{thumbPath,filePath} /
 * attach→资产对象 / text→{filePath}），故 `requestUpload` 用泛型 `T` 承接，不由本层强约束。
 */

/** 上传前校验配置 */
export interface BeforeUploadOptions {
  /** 允许的扩展名列表（逗号分隔，大小写不敏感） */
  exts: string
  /** 允许的最大文件大小（单位 KB） */
  sizeLimitKB: number
}

/**
 * 上传前校验：扩展名 + 大小
 * @param file 选中的文件
 * @param options 校验配置（允许扩展名、大小上限）
 * @returns 合法返回 true；否则弹出错误提示并返回 false
 */
export function validateBeforeUpload(file: File, options: BeforeUploadOptions): boolean {
  // 1) 扩展名校验
  const fileName = file.name
  const extIndex = fileName.lastIndexOf('.')
  if (extIndex === -1) {
    ElMessage.error('错误：不支持的上传类型')
    return false
  }
  const ext = fileName.substring(extIndex + 1).toLowerCase()
  const extArr = options.exts.toLowerCase().split(',')
  if (!extArr.includes(ext)) {
    ElMessage.error('错误：不支持的上传类型')
    return false
  }

  // 2) 大小校验（转 KB）
  const sizeKB = Number.parseFloat(String(file.size / 1024))
  if (sizeKB > options.sizeLimitKB) {
    ElMessage.error(`错误：文件大小不能超过${options.sizeLimitKB}KB`)
    return false
  }
  return true
}

/** 上传请求参数 */
export interface RequestUploadParams {
  /** 待上传文件 */
  file: File
  /** 上传接口地址 */
  url: string
  /** 上传进度回调（0-100 整数百分比） */
  onProgress?: (percent: number) => void
}

/**
 * 通用上传请求：构建 FormData → service.post → 返回后端资产数据
 * @param params 上传参数（file / url / onProgress）
 * @returns 后端返回的数据（泛型 T，由各组件约束具体结构）
 */
export async function requestUpload<T>(params: RequestUploadParams): Promise<T> {
  const formData = new FormData()
  formData.append('file', params.file)

  // 说明：http 响应拦截器无 returnRaw 时已在运行期把返回解包为 data（类型声明仍为 AxiosResponse），
  // 故这里按运行期形状收窄断言为 T，返回即后端资产数据本身。
  const res = await service<unknown, T>({
    method: 'post',
    url: params.url,
    data: formData,
    headers: { 'Content-Type': 'multipart/form-data' },
    onUploadProgress: (event: AxiosProgressEvent) => {
      // 浏览器端上传进度事件始终带 total，断言仅为通过类型检查；运行期不变
      if (params.onProgress && event.total) {
        const percent = Math.abs(Number((event.loaded / event.total * 100).toFixed(0)))
        params.onProgress(percent)
      }
    },
  })
  return res as unknown as T
}
