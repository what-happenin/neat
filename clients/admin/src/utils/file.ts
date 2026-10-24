// 文件相关通用工具方法
// 说明：集中放置与文件、存储显示相关的工具函数，便于全局复用

import { ElLoading } from 'element-plus'
import service from '@/request/http'
import { loadFile } from '@/utils/url/file-url'

// 静态正则提到模块作用域，避免每次调用重复编译
const FILENAME_STAR_RE = /filename\*=UTF-8''([^;]+)/
const FILENAME_RE = /filename[^*][^;=\n]*=((['"]).*?\2|[^;\n]*)/
const LEADING_DOT_RE = /^\./
const QUOTE_RE = /['"]/g

// 文件资产类型判定（list/detail 等页面共用，避免各页重复维护正则）
const IMAGE_MIME_RE = /^image\//i
const IMAGE_EXT_RE = /\.(jpe?g|png|gif|bmp|webp|svg)$/i
const VIDEO_MIME_RE = /^video\//i

/** 文件资产字段子集（共用于类型判定与 URL 解析） */
export interface FileAssetLike {
  contentType?: string | null
  path?: string | null
  url?: string | null
}

/** 是否为图片资产（MIME image/* 或扩展名命中） */
export function isImageAsset(asset?: FileAssetLike | null): boolean {
  if (!asset)
    return false
  const ct = (asset.contentType ?? '').toLowerCase()
  return IMAGE_MIME_RE.test(ct) || IMAGE_EXT_RE.test(asset.path ?? '')
}

/** 是否为视频资产（MIME video/*） */
export function isVideoAsset(asset?: FileAssetLike | null): boolean {
  if (!asset)
    return false
  return VIDEO_MIME_RE.test((asset.contentType ?? '').toLowerCase())
}

/**
 * 解析资产完整可访问 URL：
 * - 优先利用后端下发的 url（OSS 场景为公网域名，后端是域名唯一知情方）；
 * - 缺失时回退 loadFile 拼接（本地存储/兼容兜底，绝对 URL 直通）。
 */
export function resolveAssetUrl(asset?: FileAssetLike | null): string {
  if (!asset)
    return ''
  return (asset.url as string | undefined) || loadFile(asset.path)
}

/**
 * 将字节数格式化成人类可读的文件大小
 * @param {number} bytes - 字节数
 * @returns {string} - 形如 "12.5 MB" 的字符串
 */
export function formatFileSize(bytes: number | null | undefined): string {
  // isNaN 形参声明为 number，此处仅在非 null/undefined 分支执行，故收窄断言
  if (bytes === undefined || bytes === null || Number.isNaN(bytes as number))
    return '-'
  if (bytes === 0)
    return '0 B'
  const k = 1024
  const sizes = ['B', 'KB', 'MB', 'GB', 'TB', 'PB']
  const i = Math.floor(Math.log(bytes) / Math.log(k))
  const idx = Math.min(i, sizes.length - 1)
  const value = bytes / k ** idx
  return `${Math.round(value * 100) / 100} ${sizes[idx]}`
}

// 预留：根据扩展名判断文件类别（图片/视频/文档/压缩包等）
export function getFileCategoryByExt(ext?: string | null): string {
  if (!ext)
    return 'unknown'
  const e = String(ext).replace(LEADING_DOT_RE, '').toLowerCase()
  const images = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp']
  const videos = ['mp4', 'webm', 'ogg', 'mov', 'avi']
  const docs = ['pdf', 'doc', 'docx', 'xls', 'xlsx', 'ppt', 'pptx', 'txt', 'md']
  const zips = ['zip', 'rar', '7z']
  if (images.includes(e))
    return 'image'
  if (videos.includes(e))
    return 'video'
  if (docs.includes(e))
    return 'document'
  if (zips.includes(e))
    return 'archive'
  return 'unknown'
}

/**
 * 通用文件导出/下载功能（支持多种文件格式）
 *
 * 支持的文件类型：
 * - Excel 文件：.xlsx, .xls（application/vnd.openxmlformats-officedocument.spreadsheetml.sheet）
 * - CSV 文件：.csv（text/csv）
 * - PDF 文件：.pdf（application/pdf）
 * - Word 文档：.docx, .doc（application/vnd.openxmlformats-officedocument.wordprocessingml.document）
 * - 压缩包：.zip, .rar, .7z（application/zip, application/x-rar-compressed）
 * - 图片文件：.jpg, .png, .gif 等（image/*）
 * - 其他二进制文件：只要后端返回 Blob 类型，均可下载
 *
 * 核心功能：
 * 1. 自动处理 Blob 文件下载（创建临时 a 标签触发浏览器下载）
 * 2. 智能解析文件名（优先解析 RFC 5987 标准的 filename*，支持 UTF-8 中文文件名）
 * 3. 支持 loading 状态管理（全局或自定义）
 * 4. 完善的错误处理和用户提示
 * 5. 自动携带 Token（使用项目的 request 封装）
 * 6. 自动过滤空参数（null/undefined/空字符串）
 * 7. 内存管理（下载完成后自动释放 Blob URL）
 *
 * @param {object} options - 导出配置
 * @param {string} options.url - 导出接口 URL（如：'/testing/question/export'）
 * @param {object} options.params - 查询参数（筛选条件，自动过滤空值）
 * @param {string} options.fileName - 自定义文件名（可选，默认从响应头 Content-Disposition 解析）
 * @param {boolean} options.loading - 是否显示全局 loading（默认 false）
 * @param {Function} options.onBefore - 导出前回调（用于设置自定义 loading 状态）
 * @param {Function} options.onSuccess - 导出成功回调，参数：fileName（解析后的文件名）
 * @param {Function} options.onError - 导出失败回调，参数：error（错误对象）
 * @param {Function} options.onFinally - 导出完成回调（无论成功失败都会执行，用于关闭 loading）
 * @param {object} options.api - 项目的 api 实例（必须，包含 request 方法，如：proxy.$api）
 *
 * @example
 * // 示例1：导出 Excel（使用全局 loading）
 * await exportFile({
 *   url: '/testing/question/export',
 *   params: { questionBankId: 1, type: 1 },
 *   loading: true,
 *   api: proxy.$api
 * })
 *
 * @example
 * // 示例2：下载压缩包（使用自定义 loading）
 * const exportLoading = ref(false)
 * await exportFile({
 *   url: '/api/backup/download',
 *   params: { date: '2025-12-22' },
 *   onBefore: () => { exportLoading.value = true },
 *   onFinally: () => { exportLoading.value = false },
 *   api: proxy.$api
 * })
 *
 * @example
 * // 示例3：导出 PDF（自定义文件名）
 * await exportFile({
 *   url: '/api/report/export-pdf',
 *   params: { reportId: 123 },
 *   fileName: '年度报告_2025.pdf',
 *   loading: true,
 *   api: proxy.$api
 * })
 */
/**
 * 通用文件导入功能（支持 Excel 批量导入）
 *
 * 核心功能：
 * 1. 自动处理文件上传（FormData 封装）
 * 2. 支持 loading 状态管理（全局或自定义）
 * 3. 完善的错误处理和结果展示
 * 4. 自动携带 Token（使用项目的 request 封装）
 * 5. 支持导入结果回调（成功/失败条数、错误详情）
 *
 * 适用场景：
 * - Excel 批量导入（用户、题目、订单等）
 * - CSV 数据导入
 * - 其他需要上传文件并后端处理的场景
 *
 * @param {object} options - 导入配置
 * @param {string} options.url - 导入接口 URL（如：'/testing/question/import'）
 * @param {File} options.file - 要上传的文件对象（必须）
 * @param {object} options.extraData - 额外的表单数据（可选，如：{ questionBankId: 1 }）
 * @param {boolean} options.loading - 是否显示全局 loading（默认 false）
 * @param {Function} options.onBefore - 导入前回调（用于设置自定义 loading 状态）
 * @param {Function} options.onSuccess - 导入成功回调，参数：result（导入结果对象）
 * @param {Function} options.onError - 导入失败回调，参数：error（错误对象）
 * @param {Function} options.onFinally - 导入完成回调（无论成功失败都会执行，用于关闭 loading）
 * @param {object} options.api - 项目的 api 实例（必须，包含 request 方法，如：proxy.$api）
 *
 * @returns {Promise<object>} 导入结果对象
 *
 * @example
 * // 示例1：基础用法
 * const file = event.target.files[0]
 * await importFile({
 *   url: '/testing/question/import',
 *   file: file,
 *   loading: true,
 *   api: proxy.$api
 * })
 *
 * @example
 * // 示例2：带额外参数和自定义 loading
 * const importLoading = ref(false)
 * const result = await importFile({
 *   url: '/testing/question/import',
 *   file: file,
 *   extraData: { questionBankId: 1 },
 *   onBefore: () => { importLoading.value = true },
 *   onSuccess: (result) => {
 *     console.log(`成功 ${result.successCount} 条，失败 ${result.failureCount} 条`)
 *     if (result.hasErrors) {
 *       console.log('错误详情:', result.errors)
 *     }
 *   },
 *   onFinally: () => { importLoading.value = false },
 *   api: proxy.$api
 * })
 */
/** 导入配置 */
export interface ImportFileOptions {
  /** 导入接口 URL */
  url: string
  /** 要上传的文件对象 */
  file: File
  /** 额外的表单数据 */
  extraData?: Record<string, unknown>
  /** multipart 文件字段名（默认 file；个别后端约定不同，如 area 导入为 uploadFile） */
  fileFieldName?: string
  /** 是否显示全局 loading */
  loading?: boolean
  onBefore?: () => void
  onSuccess?: (result: unknown) => void
  onError?: (error: unknown) => void
  onFinally?: () => void
  /** 项目的 api 实例（当前实现未使用，仅为兼容调用方保留） */
  api?: unknown
}

export async function importFile(options: ImportFileOptions): Promise<unknown> {
  const {
    url,
    file,
    extraData = {},
    fileFieldName = 'file',
    loading = false,
    onBefore,
    onSuccess,
    onError,
    onFinally,
  } = options

  if (!file) {
    console.error('importFile: file 参数不能为空')
    return
  }

  let loadingInstance: ReturnType<typeof ElLoading.service> | null = null
  try {
    // 1. 执行导入前回调（设置 loading）
    if (onBefore)
      onBefore()

    if (loading)
      loadingInstance = ElLoading.service({ body: true, lock: true })

    // 2. 构建 FormData（multipart/form-data）
    const formData = new FormData()
    formData.append(fileFieldName, file)

    // 添加额外的表单数据
    Object.entries(extraData).forEach(([key, value]) => {
      if (value !== null && value !== undefined && value !== '') {
        // FormData 仅接受 string | Blob，运行期由浏览器完成 ToString 转换，此处不做额外处理
        formData.append(key, value as string | Blob)
      }
    })

    // 3. 发起请求（http 拦截器统一处理错误提示与 loading 之外的逻辑）
    const res = await service<unknown>({
      method: 'post',
      url,
      data: formData,
      headers: { 'Content-Type': 'multipart/form-data' },
      returnRaw: true,
    })
    const importResult = res.data

    // 4. 成功回调
    if (onSuccess)
      onSuccess(importResult)

    return importResult
  }
  catch (error) {
    console.error('导入失败:', error)
    if (onError)
      onError(error)
    throw error
  }
  finally {
    if (loadingInstance)
      loadingInstance.close()
    if (onFinally)
      onFinally()
  }
}

/** 导出配置 */
export interface ExportFileOptions {
  /** 导出接口 URL */
  url: string
  /** 查询参数（自动过滤空值） */
  params?: Record<string, unknown>
  /** 自定义文件名（可选） */
  fileName?: string
  /** 是否显示全局 loading */
  loading?: boolean
  onBefore?: () => void
  onSuccess?: (fileName: string) => void
  onError?: (error: unknown) => void
  onFinally?: () => void
  /** 项目的 api 实例（当前实现未使用，仅为兼容调用方保留） */
  api?: unknown
}

export async function exportFile(options: ExportFileOptions): Promise<void> {
  const {
    url,
    params = {},
    fileName,
    loading = false,
    onBefore,
    onSuccess,
    onError,
    onFinally,
  } = options

  let loadingInstance: ReturnType<typeof ElLoading.service> | null = null
  try {
    // 1. 执行导出前回调（设置 loading）
    if (onBefore)
      onBefore()

    if (loading)
      loadingInstance = ElLoading.service({ body: true, lock: true })

    // 2. 构建查询字符串（过滤 null/undefined/空串）
    const queryParams = Object.entries(params)
      .filter(([, value]) => value !== null && value !== undefined && value !== '')
      // 过滤后仅剩可被 encodeURIComponent 接受的基础类型，此处收窄断言
      .map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(value as string | number | boolean)}`)
      .join('&')

    let fullUrl = url
    if (queryParams) {
      // 如果 URL 已有参数，则用 & 连接，否则用 ? 连接
      fullUrl += (url.includes('?') ? '&' : '?') + queryParams
    }

    // 3. 以 blob 形式下载
    const res = await service<Blob>({ method: 'get', url: fullUrl, responseType: 'blob', returnRaw: true })

    // 4. 获取文件名（优先解析 RFC 5987 标准的 filename*，支持 UTF-8 中文文件名）
    let downloadFileName = fileName
    if (!downloadFileName) {
      const contentDisposition = res.headers?.['content-disposition']
      if (contentDisposition) {
        const filenameStarMatch = contentDisposition.match(FILENAME_STAR_RE)
        if (filenameStarMatch && filenameStarMatch[1]) {
          try {
            downloadFileName = decodeURIComponent(filenameStarMatch[1])
          }
          catch (e) {
            console.warn('解析 filename* 失败:', e)
          }
        }
        // 如果没有 filename*，则解析普通 filename
        if (!downloadFileName) {
          const filenameMatch = contentDisposition.match(FILENAME_RE)
          if (filenameMatch && filenameMatch[1]) {
            const rawFileName = filenameMatch[1].replace(QUOTE_RE, '')
            downloadFileName = rawFileName
            try {
              downloadFileName = decodeURIComponent(rawFileName)
            }
            catch {
              // 解码失败，使用原始文件名
            }
          }
        }
      }
    }
    if (!downloadFileName) {
      downloadFileName = `导出文件_${Date.now()}.xlsx`
    }

    // 5. 触发浏览器下载
    const blob = res.data
    const blobUrl = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = blobUrl
    link.download = downloadFileName
    link.style.display = 'none'
    document.body.appendChild(link)
    link.click()

    // 延迟移除，确保下载完成
    setTimeout(() => {
      document.body.removeChild(link)
      window.URL.revokeObjectURL(blobUrl)
    }, 100)

    // 6. 成功回调
    if (onSuccess)
      onSuccess(downloadFileName)
  }
  catch (error) {
    console.error('导出失败:', error)
    if (onError)
      onError(error)
  }
  finally {
    if (loadingInstance)
      loadingInstance.close()
    if (onFinally)
      onFinally()
  }
}
