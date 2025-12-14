// 章节内容模块：枚举数据封装
// 仅供本模块（content）使用
// 与后端 Server/Model/Models/Learning/Enums/CourseEnums.cs 保持一致

/**
 * 内容类型元数据
 * ContentType: 1=视频, 2=文档, 3=音频, 4=图片, 5=测验, 6=作业, 7=讨论, 11=实训任务
 */
export const contentTypeMeta = {
  1: { label: '视频', tag: 'success' },
  2: { label: '文档', tag: 'info' },
  3: { label: '音频', tag: 'warning' },
  4: { label: '图片', tag: 'danger' },
  5: { label: '测验', tag: 'warning' },
  6: { label: '作业', tag: 'danger' },
  7: { label: '讨论', tag: 'info' },
  11: { label: '实训任务', tag: 'success' },
}

/**
 * 获取内容类型元数据
 * @param {number} v - 内容类型值
 * @returns {object} 包含 label 和 tag 的对象
 */
export const getContentTypeMeta = (v) => contentTypeMeta[v] || { label: '-', tag: '' }

/**
 * 内容类型选项列表（用于下拉框）
 */
// 仅保留“文档(2)”与“实训任务(11)”两类用于下拉选择（其它类型暂不对外暴露）
export const contentTypeOptions = [
  { value: 2, label: contentTypeMeta[2].label },
  { value: 11, label: contentTypeMeta[11].label },
]

/**
 * 难度级别元数据
 * DifficultyLevel: 1=简单, 2=中等, 3=困难
 */
export const difficultyLevelMeta = {
  1: { label: '简单', tag: 'success' },
  2: { label: '中等', tag: 'warning' },
  3: { label: '困难', tag: 'danger' },
}

/**
 * 获取难度级别元数据
 * @param {number} v - 难度级别值
 * @returns {object} 包含 label 和 tag 的对象
 */
export const getDifficultyLevelMeta = (v) => difficultyLevelMeta[v] || { label: '-', tag: '' }

/**
 * 难度级别选项列表（用于下拉框）
 */
export const difficultyLevelOptions = Object.entries(difficultyLevelMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))

/**
 * 任务类型元数据
 * TaskType: 1=练习, 2=操作, 3=练习+操作
 */
export const taskTypeMeta = {
  1: { label: '练习', tag: 'info' },
  2: { label: '操作', tag: 'warning' },
  3: { label: '练习+操作', tag: 'success' },
}

/**
 * 获取任务类型元数据
 * @param {number} v - 任务类型值
 * @returns {object} 包含 label 和 tag 的对象
 */
export const getTaskTypeMeta = (v) => taskTypeMeta[v] || { label: '-', tag: '' }

/**
 * 任务类型选项列表（用于下拉框）
 */
export const taskTypeOptions = Object.entries(taskTypeMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))

