// QO 任务模块：枚举数据封装
// 仅供本模块（testing/qo）使用
// 与后端 Server/Model/Models/Testing/Enums/JobEnums.cs 保持一致

/**
 * 任务状态元数据项
 */
export interface JobStatusMetaItem {
  label: string
  tag: string
  enLabel: string
}

/**
 * 任务状态元数据
 * JobStatus: 0=待处理, 1=运行中, 2=已成功, 3=已失败, 4=部分成功, 5=已取消
 */
export const jobStatusMeta: Record<number, JobStatusMetaItem> = {
  0: { label: 'jobs.statusLabel.pending', tag: 'info', enLabel: 'Pending' },
  1: { label: 'jobs.statusLabel.running', tag: 'warning', enLabel: 'Running' },
  2: { label: 'jobs.statusLabel.succeeded', tag: 'success', enLabel: 'Succeeded' },
  3: { label: 'jobs.statusLabel.failed', tag: 'danger', enLabel: 'Failed' },
  4: { label: 'jobs.statusLabel.partiallySucceeded', tag: 'warning', enLabel: 'PartiallySucceeded' },
  5: { label: 'jobs.statusLabel.canceled', tag: 'info', enLabel: 'Canceled' },
}

export const jobCategoryMeta: Record<string, string> = {
  RegionImport: 'jobs.categoryLabel.regionImport',
}

/** key 模式与 statusLabel 一致：返回 i18n key，组件负责 t() 翻译 */
export const getJobCategoryText = (v: string): string => jobCategoryMeta[v] || v

/**
 * 获取任务状态元数据
 * @param v - 任务状态值
 * @returns 包含 label, tag, enLabel 的对象
 */
export const getJobStatusMeta = (v: number): JobStatusMetaItem => jobStatusMeta[v] || { label: '-', tag: 'info', enLabel: '-' }

/**
 * 获取任务状态文本（中文）
 * @param v - 任务状态值
 * @returns 中文标签
 */
export const getJobStatusText = (v: number): string => getJobStatusMeta(v).label

/**
 * 获取任务状态标签类型
 * @param v - 任务状态值
 * @returns Element Plus Tag 类型
 */
export const getJobStatusTagType = (v: number): string => getJobStatusMeta(v).tag

/**
 * 任务状态选项列表（用于下拉框筛选）
 */
export const jobStatusOptions = Object.entries(jobStatusMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label, // Return key, component must translate
}))

/**
 * 任务明细状态元数据
 * JobItemStatus: 0=待处理, 1=运行中, 2=已成功, 3=已失败, 4=部分成功, 5=已取消
 * 注：当前与 JobStatus 枚举值一致，未来可能独立扩展
 */
export const jobItemStatusMeta: Record<number, JobStatusMetaItem> = {
  0: { label: 'jobs.statusLabel.pending', tag: 'info', enLabel: 'Pending' },
  1: { label: 'jobs.statusLabel.running', tag: 'warning', enLabel: 'Running' },
  2: { label: 'jobs.statusLabel.succeeded', tag: 'success', enLabel: 'Succeeded' },
  3: { label: 'jobs.statusLabel.failed', tag: 'danger', enLabel: 'Failed' },
  4: { label: 'jobs.statusLabel.partiallySucceeded', tag: 'warning', enLabel: 'PartiallySucceeded' },
  5: { label: 'jobs.statusLabel.canceled', tag: 'info', enLabel: 'Canceled' },
}

/**
 * 获取任务明细状态元数据
 * @param v - 任务明细状态值
 * @returns 包含 label, tag, enLabel 的对象
 */
export const getJobItemStatusMeta = (v: number): JobStatusMetaItem => jobItemStatusMeta[v] || { label: '-', tag: 'info', enLabel: '-' }

/**
 * 获取任务明细状态文本（中文）
 * @param v - 任务明细状态值
 * @returns 中文标签
 */
export const getJobItemStatusText = (v: number): string => getJobItemStatusMeta(v).label

/**
 * 获取任务明细状态标签类型
 * @param v - 任务明细状态值
 * @returns Element Plus Tag 类型
 */
export const getJobItemStatusTagType = (v: number): string => getJobItemStatusMeta(v).tag

/**
 * 任务明细状态选项列表（用于下拉框筛选）
 */
export const jobItemStatusOptions = Object.entries(jobItemStatusMeta).map(([value, meta]) => ({
  value: Number(value),
  label: meta.label,
}))

/**
 * 题型与难度（表单）
 */
export const questionTypeMeta: Record<string, { label: string }> = {
  单选: { label: 'jobs.questionType.single' },
  多选: { label: 'jobs.questionType.multi' },
  判断: { label: 'jobs.questionType.judge' },
  填空: { label: 'jobs.questionType.fill' },
  问答: { label: 'jobs.questionType.qa' },
}
export const questionTypeOptions = Object.keys(questionTypeMeta).map(k => ({ value: k, label: questionTypeMeta[k].label }))

export const difficultyMeta: Record<string, { label: string }> = {
  简单: { label: 'jobs.difficulty.easy' },
  中等: { label: 'jobs.difficulty.medium' },
  困难: { label: 'jobs.difficulty.hard' },
}
export const difficultyOptions = Object.keys(difficultyMeta).map(k => ({ value: k, label: difficultyMeta[k].label }))
