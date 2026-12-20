// 定时任务管理模块：共享类型与工具函数
// 数据来源于后端任务管理 API（api/admin/system/tasks），DTO 与生成的 RecurringJobViewDto 对齐。

/** 任务参数项 */
export interface TaskArgItem {
  key: string
  value: string
}

/** 定时任务（周期任务）配置 */
export interface RecurringTask {
  /** 数据库主键（后端操作用） */
  dbId: number
  /** 任务唯一标识（JobId，如 system:cleanup-logs） */
  id: string
  displayName: string
  description: string
  cron: string
  enabled: boolean
  /** 执行超时（秒，配置字段） */
  timeoutSeconds: number
  /** 失败最大重试次数（配置字段） */
  maxRetry: number
  /** 任务参数（键值对） */
  args: TaskArgItem[]
  /** 任务标签（分组） */
  tag?: string
  lastRunAt?: string
  lastRunResult: 'success' | 'failed' | 'none'
  nextRunAt?: string
  createdAt?: string
  remark: string
  /** 累计执行次数 */
  runCount: number
  /** 成功率（0-100） */
  successRate: number
  /** 最近一次失败原因 */
  lastError?: string
}

/** 执行历史记录 */
export interface TaskHistoryItem {
  /** Hangfire 作业 JobId */
  id: string
  /** 任务 Id（周期任务 JobId） */
  taskId?: string
  displayName: string
  runAt: string
  status: 'success' | 'failed' | 'running'
  durationMs?: number
  exception?: string
}

/** 头部统计 */
export interface TaskStats {
  total: number
  enabled: number
  totalRuns: number
  todayRuns: number
  failed7d: number
  avgDurationMs: number
}

/** 近 30 天执行趋势点 */
export interface TrendPoint {
  date: string
  success: number
  failed: number
}

/** 可注册任务目录项（新增/复制选型） */
export interface TaskCatalogItem {
  jobId: string
  displayName: string
  tag?: string
  description?: string
}

/**
 * 由后端 RecurringJobViewDto 映射为前端任务模型。
 * @param dto 后端周期任务视图 DTO
 */
export function toTask(dto: {
  id?: number
  jobId?: string
  displayName?: string
  description?: string
  remark?: string
  tag?: string
  cron?: string
  enabled?: boolean
  timeoutSeconds?: number
  maxRetry?: number
  args?: Array<{ key?: string, value?: string }> | null
  createdAt?: string
  lastRunAt?: string
  lastRunResult?: string
  nextRunAt?: string
  lastError?: string
  runCount?: number
  successRate?: number
}): RecurringTask {
  const result = dto.lastRunResult === 'success' ? 'success' : dto.lastRunResult === 'failed' ? 'failed' : 'none'
  return {
    dbId: dto.id ?? 0,
    id: dto.jobId ?? '',
    displayName: dto.displayName ?? dto.jobId ?? '',
    description: dto.description ?? '',
    cron: dto.cron ?? '',
    enabled: dto.enabled ?? false,
    timeoutSeconds: dto.timeoutSeconds ?? 600,
    maxRetry: dto.maxRetry ?? 3,
    args: (dto.args ?? []).map(a => ({ key: a.key ?? '', value: a.value ?? '' })),
    tag: dto.tag || undefined,
    lastRunAt: dto.lastRunAt || undefined,
    lastRunResult: result,
    nextRunAt: dto.nextRunAt || undefined,
    createdAt: dto.createdAt || undefined,
    remark: dto.remark ?? '',
    runCount: dto.runCount ?? 0,
    successRate: dto.successRate ?? 0,
    lastError: dto.lastError || undefined,
  }
}

/** 根据 JobId 提取任务域（冒号前缀），如 "system:cleanup-logs" → "system" */
export function taskDomain(id: string): string {
  const idx = id.indexOf(':')
  return idx > 0 ? id.slice(0, idx) : id
}

/**
 * 任务分组标签：优先用任务自带的 tag；
 * 缺失时回退取 JobId 前缀（如 "system:cleanup-logs" → "system"），保证老数据有兜底。
 */
export function taskTag(task: Pick<RecurringTask, 'id' | 'tag'>): string {
  return task.tag?.trim() || taskDomain(task.id)
}

/** 从任务列表提取全部分组标签（用于筛选下拉） */
export function collectTags(tasks: RecurringTask[]): string[] {
  return [...new Set(tasks.map(t => taskTag(t)))]
}

/** Cron 简易校验（5 段：分 时 日 月 周） */
export const CRON_PATTERN = /^[0-9*,/\-?\s]+$/

/**
 * 执行历史 DTO → 前端历史模型映射。
 * @param dto 后端执行历史 DTO（RecurringJobHistoryDto）
 */
export function toHistoryItem(dto: {
  jobId?: string | null
  taskId?: string | null
  displayName?: string | null
  runAt?: string | null
  status?: string | null
  durationMs?: number | null
  exception?: string | null
}): TaskHistoryItem {
  const status = dto.status === 'failed' ? 'failed' : dto.status === 'running' ? 'running' : 'success'
  return {
    id: dto.jobId ?? '',
    taskId: dto.taskId ?? undefined,
    displayName: dto.displayName ?? '',
    runAt: dto.runAt ?? '',
    status,
    durationMs: dto.durationMs ?? undefined,
    exception: dto.exception ?? undefined,
  }
}

/** 状态元数据（Element Plus Tag 类型） */
export const historyStatusMap = {
  success: { label: '成功', type: 'success' },
  failed: { label: '失败', type: 'danger' },
  running: { label: '运行中', type: 'warning' },
} as const

export const formatDuration = (ms: number) => (ms >= 1000 ? `${(ms / 1000).toFixed(2)}s` : `${ms}ms`)
