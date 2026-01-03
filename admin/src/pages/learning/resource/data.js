// 课程资源模块：枚举数据封装
// 仅供本模块（resource）使用
// 与后端 Server/Model/Models/Learning/Enums/CourseEnums.cs 保持一致

/**
 * 资源类型元数据
 * ResourceType: 1=文档, 2=视频, 3=音频, 4=图片, 5=链接
 */
export const resourceTypeMeta = {
  1: { label: '文档', tag: 'info' },
  2: { label: '视频', tag: 'success' },
  3: { label: '音频', tag: 'warning' },
  4: { label: '图片', tag: 'danger' },
  5: { label: '链接', tag: '' },
}

/**
 * 获取资源类型元数据
 * @param {number} v - 资源类型值
 * @returns {object} 包含 label 和 tag 的对象
 */
export const getResourceTypeMeta = (v) => resourceTypeMeta[v] || { label: '-', tag: '' }

/**
 * 资源类型选项列表（用于下拉框）
 */
export const resourceTypeOptions = Object.entries(resourceTypeMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))
