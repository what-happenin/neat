// 文件相关通用工具方法
// 说明：集中放置与文件、存储显示相关的工具函数，便于全局复用

/**
 * 将字节数格式化成人类可读的文件大小
 * @param {number} bytes - 字节数
 * @returns {string} - 形如 "12.5 MB" 的字符串
 */
export function formatFileSize(bytes) {
  if (bytes === undefined || bytes === null || isNaN(bytes)) return '-'
  if (bytes === 0) return '0 B'
  const k = 1024
  const sizes = ['B', 'KB', 'MB', 'GB', 'TB', 'PB']
  const i = Math.floor(Math.log(bytes) / Math.log(k))
  const idx = Math.min(i, sizes.length - 1)
  const value = bytes / Math.pow(k, idx)
  return `${Math.round(value * 100) / 100} ${sizes[idx]}`
}

// 预留：根据扩展名判断文件类别（图片/视频/文档/压缩包等）
export function getFileCategoryByExt(ext) {
  if (!ext) return 'unknown'
  const e = String(ext).replace(/^\./, '').toLowerCase()
  const images = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp']
  const videos = ['mp4', 'webm', 'ogg', 'mov', 'avi']
  const docs = ['pdf', 'doc', 'docx', 'xls', 'xlsx', 'ppt', 'pptx', 'txt', 'md']
  const zips = ['zip', 'rar', '7z']
  if (images.includes(e)) return 'image'
  if (videos.includes(e)) return 'video'
  if (docs.includes(e)) return 'document'
  if (zips.includes(e)) return 'archive'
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
 * @param {Object} options - 导出配置
 * @param {string} options.url - 导出接口 URL（如：'/testing/question/export'）
 * @param {Object} options.params - 查询参数（筛选条件，自动过滤空值）
 * @param {string} options.fileName - 自定义文件名（可选，默认从响应头 Content-Disposition 解析）
 * @param {boolean} options.loading - 是否显示全局 loading（默认 false）
 * @param {Function} options.onBefore - 导出前回调（用于设置自定义 loading 状态）
 * @param {Function} options.onSuccess - 导出成功回调，参数：fileName（解析后的文件名）
 * @param {Function} options.onError - 导出失败回调，参数：error（错误对象）
 * @param {Function} options.onFinally - 导出完成回调（无论成功失败都会执行，用于关闭 loading）
 * @param {Object} options.api - 项目的 api 实例（必须，包含 request 方法，如：proxy.$api）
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
 * @param {Object} options - 导入配置
 * @param {string} options.url - 导入接口 URL（如：'/testing/question/import'）
 * @param {File} options.file - 要上传的文件对象（必须）
 * @param {Object} options.extraData - 额外的表单数据（可选，如：{ questionBankId: 1 }）
 * @param {boolean} options.loading - 是否显示全局 loading（默认 false）
 * @param {Function} options.onBefore - 导入前回调（用于设置自定义 loading 状态）
 * @param {Function} options.onSuccess - 导入成功回调，参数：result（导入结果对象）
 * @param {Function} options.onError - 导入失败回调，参数：error（错误对象）
 * @param {Function} options.onFinally - 导入完成回调（无论成功失败都会执行，用于关闭 loading）
 * @param {Object} options.api - 项目的 api 实例（必须，包含 request 方法，如：proxy.$api）
 * 
 * @returns {Promise<Object>} 导入结果对象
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
export async function importFile(options) {
  const {
    url,
    file,
    extraData = {},
    loading = false,
    onBefore,
    onSuccess,
    onError,
    onFinally,
    api
  } = options

  if (!api || !api.request) {
    console.error('importFile: api 实例不能为空')
    return
  }

  if (!file) {
    console.error('importFile: file 参数不能为空')
    return
  }

  try {
    // 1. 执行导入前回调（设置 loading）
    if (onBefore) {
      onBefore()
    }

    // 2. 构建 FormData
    const formData = new FormData()
    formData.append('file', file)
    
    // 添加额外的表单数据
    Object.entries(extraData).forEach(([key, value]) => {
      if (value !== null && value !== undefined && value !== '') {
        formData.append(key, value)
      }
    })

    // 3. 发起请求
    let importResult = null
    await api.request({
      method: 'file', // 使用项目封装的 file 方法（multipart/form-data）
      url: url,
      data: formData,
      loading: loading,
      success: (res) => {
        importResult = res.data
        
        // 4. 成功回调
        if (onSuccess) {
          onSuccess(importResult)
        }
      },
      error: (error) => {
        console.error('导入失败:', error)
        if (onError) {
          onError(error)
        }
      },
      complete: () => {
        // 5. 完成回调
        if (onFinally) {
          onFinally()
        }
      }
    })

    return importResult
  } catch (error) {
    console.error('导入异常:', error)
    if (onError) {
      onError(error)
    }
    if (onFinally) {
      onFinally()
    }
    throw error
  }
}

export async function exportFile(options) {
  const {
    url,
    params = {},
    fileName,
    loading = false,
    onBefore,
    onSuccess,
    onError,
    onFinally,
    api
  } = options

  if (!api || !api.request) {
    console.error('exportFile: api 实例不能为空')
    return
  }

  try {
    // 1. 执行导出前回调（设置 loading）
    if (onBefore) {
      onBefore()
    }

    // 2. 构建查询字符串（过滤 null/undefined）
    const queryParams = Object.entries(params)
      .filter(([_, value]) => value !== null && value !== undefined && value !== '')
      .map(([key, value]) => `${encodeURIComponent(key)}=${encodeURIComponent(value)}`)
      .join('&')
    
    let fullUrl = url
    if (queryParams) {
      // 如果 URL 已有参数，则用 & 连接，否则用 ? 连接
      fullUrl += (url.includes('?') ? '&' : '?') + queryParams
    }

    // 3. 使用项目的 request 封装发起请求
    await api.request({
      method: 'down', // 使用项目封装的 down 方法（responseType: 'blob'）
      url: fullUrl,
      loading: loading, // 是否显示全局 loading
      success: (res) => {
        // 4. 获取文件名（优先解析 RFC 5987 标准的 filename*，支持 UTF-8 中文文件名）
        let downloadFileName = fileName
        if (!downloadFileName) {
          const contentDisposition = res.headers?.['content-disposition']
          if (contentDisposition) {
            // 优先解析 filename*=UTF-8''xxx（RFC 5987 标准，支持中文）
            const filenameStarMatch = contentDisposition.match(/filename\*=UTF-8''([^;]+)/)
            if (filenameStarMatch && filenameStarMatch[1]) {
              try {
                downloadFileName = decodeURIComponent(filenameStarMatch[1])
              } catch (e) {
                console.warn('解析 filename* 失败:', e)
              }
            }
            
            // 如果没有 filename*，则解析普通 filename
            if (!downloadFileName) {
              const filenameMatch = contentDisposition.match(/filename[^*][^;=\n]*=((['"]).*?\2|[^;\n]*)/)
              if (filenameMatch && filenameMatch[1]) {
                downloadFileName = filenameMatch[1].replace(/['"]/g, '')
                try {
                  downloadFileName = decodeURIComponent(downloadFileName)
                } catch (e) {
                  // 解码失败，使用原始文件名
                }
              }
            }
          }
        }
        if (!downloadFileName) {
          downloadFileName = `导出文件_${new Date().getTime()}.xlsx`
        }

        // 5. 下载文件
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
        if (onSuccess) {
          onSuccess(downloadFileName)
        }
      },
      error: (error) => {
        console.error('导出失败:', error)
        if (onError) {
          onError(error)
        }
      },
      complete: () => {
        // 7. 完成回调
        if (onFinally) {
          onFinally()
        }
      }
    })
  } catch (error) {
    console.error('导出异常:', error)
    if (onError) {
      onError(error)
    }
    if (onFinally) {
      onFinally()
    }
  }
}

