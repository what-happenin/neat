// 定时任务管理模块：共享类型与原型演示数据
// 仅供本模块（system/tasks）使用；与后端任务管理 API（api/admin/system/tasks）就绪后替换为真实请求。

/** 任务配置项 */
export interface TaskArgItem {
  key: string
  value: string
}

/** 定时任务（周期任务）配置 */
export interface RecurringTask {
  id: string
  displayName: string
  description: string
  cron: string
  enabled: boolean
  /** 执行超时（秒） */
  timeoutSeconds: number
  /** 失败最大重试次数 */
  maxRetry: number
  /** 任务参数（如日志清理的 RetentionDays） */
  args: TaskArgItem[]
  /** 任务标签（分组用，数据源携带；缺失时前端回退取 JobId 前缀） */
  tag?: string
  lastRunAt: string
  lastRunResult: 'success' | 'failed' | 'none'
  nextRunAt: string
  createdAt: string
  remark: string
  /** 累计执行次数 */
  runCount: number
  /** 成功率（0-100） */
  successRate: number
  /** 最近一次失败原因（有失败时） */
  lastError?: string
}

/** 执行历史记录 */
export interface TaskHistoryItem {
  id: string
  taskId: string
  displayName: string
  runAt: string
  status: 'success' | 'failed' | 'running'
  durationMs: number
  exception?: string
  /** 执行日志片段（原型演示） */
  log?: string[]
}

/** 头部统计 */
export interface TaskStats {
  total: number
  enabled: number
  failed7d: number
  avgDurationMs: number
  /** 累计执行次数 */
  totalRuns: number
  /** 今日执行次数 */
  todayRuns: number
}

/** 近 30 天执行趋势点 */
export interface TrendPoint {
  date: string
  success: number
  failed: number
}

/** 原型演示数据：定时任务列表 */
export const demoRecurringTasks: RecurringTask[] = [
  {
    id: 'system:cleanup-logs',
    tag: '系统维护',
    displayName: '清理系统日志',
    description: '清理登录日志与审计日志，默认保留 90 天，可调 RetentionDays 参数',
    cron: '0 2 * * *',
    enabled: true,
    timeoutSeconds: 600,
    maxRetry: 3,
    args: [{ key: 'RetentionDays', value: '90' }],
    lastRunAt: '2026-12-18 02:00:01',
    lastRunResult: 'success',
    nextRunAt: '2026-12-19 02:00:00',
    createdAt: '2026-11-01 10:00:00',
    remark: '每日 02:00 执行',
    runCount: 47,
    successRate: 95.7,
    lastError: '2026-12-01 数据库连接超时',
  },
  {
    id: 'auth:cleanup-expired-refresh-tokens',
    tag: '认证清理',
    displayName: '清理过期刷新令牌',
    description: '清理过期的 RefreshToken 记录，防止会话残留',
    cron: '0 3 * * *',
    enabled: true,
    timeoutSeconds: 300,
    maxRetry: 2,
    args: [],
    lastRunAt: '2026-12-18 03:00:00',
    lastRunResult: 'success',
    nextRunAt: '2026-12-19 03:00:00',
    createdAt: '2026-11-01 10:00:00',
    remark: '每日 03:00 执行',
    runCount: 48,
    successRate: 100,
  },
  {
    id: 'notification:cleanup-user-messages',
    tag: '通知清理',
    displayName: '清理历史站内信',
    description: '清理 6 个月前的历史站内信消息',
    cron: '0 0 1 * *',
    enabled: false,
    timeoutSeconds: 600,
    maxRetry: 3,
    args: [{ key: 'RetentionMonths', value: '6' }],
    lastRunAt: '2026-12-01 00:00:02',
    lastRunResult: 'failed',
    nextRunAt: '--',
    createdAt: '2026-11-01 10:00:00',
    remark: '每月 1 日 00:00 执行（当前停用）',
    runCount: 3,
    successRate: 66.7,
    lastError: '2026-12-01 TimeoutException: 数据库连接超时',
  },
  {
    id: 'stats:daily-aggregation',
    tag: '统计报表',
    displayName: '每日统计汇总（预留）',
    description: '预留任务：日活/访问统计聚合，尚未启用',
    cron: '0 1 * * *',
    enabled: false,
    timeoutSeconds: 900,
    maxRetry: 1,
    args: [],
    lastRunAt: '--',
    lastRunResult: 'none',
    nextRunAt: '--',
    createdAt: '2026-11-05 14:00:00',
    remark: '预留 JobId，未在注册器启用',
    runCount: 0,
    successRate: 0,
  },
  // —— 以下为演示扩充数据（覆盖多域，用于观察分页/分组效果）——
  {
    id: 'system:refresh-caches',
    tag: '系统维护',
    displayName: '刷新缓存',
    description: '定期预热并刷新热点缓存，避免首次访问慢',
    cron: '0 */1 * * *',
    enabled: true,
    timeoutSeconds: 300,
    maxRetry: 3,
    args: [{ key: 'Keys', value: 'hot:*,dict:*' }],
    lastRunAt: '2026-12-18 10:00:01',
    lastRunResult: 'success',
    nextRunAt: '2026-12-18 11:00:00',
    createdAt: '2026-11-10 09:00:00',
    remark: '每小时整点执行',
    runCount: 900,
    successRate: 99.9,
  },
  {
    id: 'auth:cleanup-expired-verify-codes',
    tag: '认证清理',
    displayName: '清理过期验证码',
    description: '清理邮箱/短信验证码表中已过期的记录',
    cron: '0 */30 * * *',
    enabled: true,
    timeoutSeconds: 120,
    maxRetry: 2,
    args: [],
    lastRunAt: '2026-12-18 10:30:00',
    lastRunResult: 'success',
    nextRunAt: '2026-12-18 11:00:00',
    createdAt: '2026-11-10 09:30:00',
    remark: '每 30 分钟执行',
    runCount: 1500,
    successRate: 100,
  },
  {
    id: 'auth:cleanup-expired-lockouts',
    tag: '认证清理',
    displayName: '清理过期锁定记录',
    description: '清理账号锁定/尝试失败记录，释放锁定状态',
    cron: '0 */2 * * *',
    enabled: false,
    timeoutSeconds: 120,
    maxRetry: 2,
    args: [],
    lastRunAt: '--',
    lastRunResult: 'none',
    nextRunAt: '--',
    createdAt: '2026-11-12 11:00:00',
    remark: '每 2 小时执行（当前停用）',
    runCount: 0,
    successRate: 0,
  },
  {
    id: 'notification:cleanup-expired-announcements',
    tag: '通知清理',
    displayName: '清理过期公告',
    description: '将已过期公告标记下线，清理无效展示位',
    cron: '0 4 * * *',
    enabled: true,
    timeoutSeconds: 300,
    maxRetry: 3,
    args: [],
    lastRunAt: '2026-12-18 04:00:00',
    lastRunResult: 'success',
    nextRunAt: '2026-12-19 04:00:00',
    createdAt: '2026-11-15 10:00:00',
    remark: '每日 04:00 执行',
    runCount: 30,
    successRate: 100,
  },
  {
    id: 'member:cleanup-expired-members',
    tag: '会员运营',
    displayName: '清理过期会员',
    description: '扫描并更新过期会员状态为已失效',
    cron: '0 5 * * *',
    enabled: true,
    timeoutSeconds: 600,
    maxRetry: 3,
    args: [],
    lastRunAt: '2026-12-18 05:00:01',
    lastRunResult: 'success',
    nextRunAt: '2026-12-19 05:00:00',
    createdAt: '2026-11-18 09:00:00',
    remark: '每日 05:00 执行',
    runCount: 20,
    successRate: 100,
  },
  {
    id: 'member:daily-signin-summary',
    tag: '会员运营',
    displayName: '每日签到汇总',
    description: '聚合每日签到数据，生成签到统计报表',
    cron: '0 23 * * *',
    enabled: false,
    timeoutSeconds: 900,
    maxRetry: 2,
    args: [],
    lastRunAt: '--',
    lastRunResult: 'none',
    nextRunAt: '--',
    createdAt: '2026-11-20 10:00:00',
    remark: '每日 23:00 执行（当前停用）',
    runCount: 0,
    successRate: 0,
  },
  {
    id: 'content:cleanup-draft-expired',
    tag: '内容管理',
    displayName: '清理过期草稿',
    description: '清理超过保留期的未发布内容草稿',
    cron: '0 6 * * *',
    enabled: true,
    timeoutSeconds: 600,
    maxRetry: 2,
    args: [{ key: 'RetentionDays', value: '30' }],
    lastRunAt: '2026-12-18 06:00:02',
    lastRunResult: 'success',
    nextRunAt: '2026-12-19 06:00:00',
    createdAt: '2026-11-22 09:00:00',
    remark: '每日 06:00 执行',
    runCount: 12,
    successRate: 91.7,
    lastError: '2026-12-10 IOException: 临时目录写入失败',
  },
  {
    id: 'content:daily-content-stats',
    tag: '内容管理',
    displayName: '每日内容统计',
    description: '聚合内容访问/互动数据，生成内容日报',
    cron: '0 0 0 * * *',
    enabled: false,
    timeoutSeconds: 900,
    maxRetry: 1,
    args: [],
    lastRunAt: '--',
    lastRunResult: 'none',
    nextRunAt: '--',
    createdAt: '2026-11-25 10:00:00',
    remark: '预留任务，未启用',
    runCount: 0,
    successRate: 0,
  },
]

/** 简单确定性伪随机（固定种子保证每次渲染形态一致，便于原型演示稳定） */
function seededRandom(seed: number): () => number {
  let s = seed >>> 0
  return () => {
    s = (s * 1664525 + 1013904223) >>> 0
    return s / 0xFFFFFFFF
  }
}

/** 每日参与执行的启用任务（含工作日/周末执行规模与失败率） */
interface DailyJob {
  taskId: string
  displayName: string
  /** 工作日每日执行次数 */
  weekdayRuns: number
  /** 周末每日执行次数（保留核心任务，形成低谷） */
  weekendRuns: number
  /** 单次失败概率 */
  failRate: number
}

const HISTORY_DAILY_JOBS: DailyJob[] = [
  { taskId: 'system:refresh-caches', displayName: '刷新缓存', weekdayRuns: 30, weekendRuns: 12, failRate: 0.05 },
  { taskId: 'auth:cleanup-expired-verify-codes', displayName: '清理过期验证码', weekdayRuns: 36, weekendRuns: 24, failRate: 0.05 },
  { taskId: 'system:cleanup-logs', displayName: '清理系统日志', weekdayRuns: 6, weekendRuns: 6, failRate: 0.03 },
  { taskId: 'auth:cleanup-expired-refresh-tokens', displayName: '清理过期刷新令牌', weekdayRuns: 4, weekendRuns: 4, failRate: 0.02 },
  { taskId: 'content:cleanup-draft-expired', displayName: '清理过期草稿', weekdayRuns: 4, weekendRuns: 4, failRate: 0.03 },
  { taskId: 'notification:cleanup-expired-announcements', displayName: '清理过期公告', weekdayRuns: 2, weekendRuns: 2, failRate: 0.04 },
  { taskId: 'member:cleanup-expired-members', displayName: '清理过期会员', weekdayRuns: 2, weekendRuns: 2, failRate: 0.02 },
]

/**
 * 生成近 30 天执行历史（原型演示）：
 * - 工作日每日约 80+ 次、周末约 50 次（保留核心任务），形成「工作日高、周末低谷」的真实节奏；
 * - 失败按任务低概率抽样（整体约 3~4%，每天失败个位数），贴近真实稳定运行的服务。
 */
function buildDemoHistory(): TaskHistoryItem[] {
  const rand = seededRandom(20261218)
  const history: TaskHistoryItem[] = []

  const now = new Date()
  for (let i = 29; i >= 0; i--) {
    const d = new Date(now)
    d.setDate(d.getDate() - i)
    const date = `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
    const isWeekend = d.getDay() === 0 || d.getDay() === 6

    HISTORY_DAILY_JOBS.forEach((job, jobIdx) => {
      const runs = isWeekend ? job.weekendRuns : job.weekdayRuns
      // 低频任务偶发漏跑（约 1.5%），高频任务几乎不漏
      if (job.weekdayRuns <= 4 && rand() < 0.015)
        return

      for (let k = 0; k < runs; k++) {
        // 本任务单日多次执行在 24 小时内均匀错开
        const hour = Math.floor(k * 24 / runs)
        const minute = Math.floor(rand() * 60)
        const second = Math.floor(rand() * 60)
        const failed = rand() < job.failRate
        history.push({
          id: `hf-${date.replaceAll('-', '')}-${jobIdx}-${k}`,
          taskId: job.taskId,
          displayName: job.displayName,
          runAt: `${date} ${String(hour).padStart(2, '0')}:${String(minute).padStart(2, '0')}:${String(second).padStart(2, '0')}`,
          status: failed ? 'failed' : 'success',
          durationMs: 150 + Math.floor(rand() * 2600),
          exception: failed ? 'TimeoutException: 数据库连接超时' : undefined,
        })
      }
    })
  }
  // 按时间升序，与真实历史一致
  history.sort((a, b) => a.runAt.localeCompare(b.runAt))
  return history
}

/** 原型演示数据：执行历史（近 30 天生成 + 少量带日志细节的记录） */
export const demoHistoryItems: TaskHistoryItem[] = [
  // —— 带完整日志片段的代表性记录 ——
  {
    id: 'hf-20261218-07001',
    taskId: 'system:cleanup-logs',
    displayName: '清理系统日志',
    runAt: '2026-12-18 02:00:01',
    status: 'success',
    durationMs: 1240,
    log: [
      '[02:00:00.501] INFO  任务启动',
      '[02:00:00.520] INFO  读取 RetentionDays=90',
      '[02:00:01.002] INFO  登录日志清理完成：删除 1280 条',
      '[02:00:01.241] INFO  审计日志清理完成：删除 326 条',
      '[02:00:01.320] INFO  任务完成，总耗时 1.24s',
    ],
  },
  {
    id: 'hf-20261218-07002',
    taskId: 'auth:cleanup-expired-refresh-tokens',
    displayName: '清理过期刷新令牌',
    runAt: '2026-12-18 03:00:00',
    status: 'success',
    durationMs: 320,
    log: [
      '[03:00:00.200] INFO  任务启动',
      '[03:00:00.320] INFO  任务完成，总耗时 320ms',
    ],
  },
  {
    id: 'hf-20261217-07003',
    taskId: 'system:cleanup-logs',
    displayName: '清理系统日志',
    runAt: '2026-12-17 02:00:00',
    status: 'success',
    durationMs: 890,
  },
  {
    id: 'hf-20261201-07004',
    taskId: 'notification:cleanup-user-messages',
    displayName: '清理历史站内信',
    runAt: '2026-12-01 00:00:02',
    status: 'failed',
    durationMs: 510,
    exception: 'TimeoutException: 数据库连接超时 (A connection attempt failed because the connected party did not properly respond after a period of time...)',
    log: [
      '[00:00:02.001] INFO  任务启动',
      '[00:00:02.200] INFO  查询 6 个月前的站内信',
      '[00:00:02.510] ERROR TimeoutException: 数据库连接超时',
      '[00:00:02.510] ERROR    at Provider.DbContext.OpenConnectionAsync()',
      '[00:00:02.511] ERROR    at CleanupUserMessagesJob.ExecuteAsync()',
    ],
  },
  // —— 近 30 天日常执行记录（驱动趋势图与抽屉列表） ——
  ...buildDemoHistory(),
]

/** 计算头部统计（演示） */
export function computeStats(tasks: RecurringTask[], history: TaskHistoryItem[]): TaskStats {
  const done = history.filter(h => h.status !== 'running')
  const avg = done.length > 0 ? Math.round(done.reduce((s, h) => s + h.durationMs, 0) / done.length) : 0
  const today = new Date().toISOString().slice(0, 10)
  return {
    total: tasks.length,
    enabled: tasks.filter(t => t.enabled).length,
    failed7d: history.filter(h => h.status === 'failed').length,
    avgDurationMs: avg,
    totalRuns: tasks.reduce((s, t) => s + t.runCount, 0),
    todayRuns: history.filter(h => h.runAt.startsWith(today)).length,
  }
}

/** 根据 JobId 提取任务域（冒号前缀），如 "system:cleanup-logs" → "system" */
export function taskDomain(id: string): string {
  const idx = id.indexOf(':')
  return idx > 0 ? id.slice(0, idx) : id
}

/**
 * 任务分组标签：优先用任务自带的 tag（数据源携带，可编辑）；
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

/** 状态元数据（Element Plus Tag 类型） */
export const historyStatusMap = {
  success: { label: '成功', type: 'success' },
  failed: { label: '失败', type: 'danger' },
  running: { label: '运行中', type: 'warning' },
} as const

export const formatDuration = (ms: number) => (ms >= 1000 ? `${(ms / 1000).toFixed(2)}s` : `${ms}ms`)
