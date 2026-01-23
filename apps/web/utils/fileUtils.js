
// 文件操作工具类
import { ElMessage } from 'element-plus'

/**
 * 导出/下载文件 (复用管理端逻辑)
 * @param {Object} options 配置项
 * @param {string} options.url 请求URL
 * @param {Object} options.params 请求参数
 * @param {string} [options.fileName] 自定义文件名
 * @param {boolean} [options.loading=false] 是否显示Loading
 * @param {Function} [options.onBefore] 请求前回调
 * @param {Function} [options.onSuccess] 成功回调
 * @param {Function} [options.onError] 失败回调
 * @param {Function} [options.onFinally] 完成回调
 * @param {Function} [options.api] API请求方法 (useHttp)
 */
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
    api // 必须传入 useHttp 或类似封装
  } = options

  if (!api) {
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
    await api({
      method: 'get',
      url: fullUrl,
      responseType: 'blob', // 关键：指定返回类型为 blob
      loading: loading, // 是否显示全局 loading
      success: (res) => {
        // useHttp 的 success 回调返回的是 { status, contentType, pagination, data }
        // 这里的 res 实际上是 handleSuccess 返回的对象
        // 而 Blob 数据在 res.data 中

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
        const blob = res.data // 假设 res.data 是 Blob
        if (!blob) {
            console.error('下载失败：响应内容为空')
            if (onError) onError(new Error('响应内容为空'))
            return
        }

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
