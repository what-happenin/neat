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

