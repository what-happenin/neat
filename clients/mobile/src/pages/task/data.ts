// 任务中心原型数据（写死，不对接后端）—— 通用列表页模板的载体

export type TaskStatus = 'pending' | 'running' | 'success' | 'failed'

export interface ITaskRecord {
  time: string
  result: string
  status: TaskStatus
}

export interface ITask {
  id: number
  name: string
  code: string
  status: TaskStatus
  owner: string
  createTime: string
  description: string
  records: ITaskRecord[]
}

/** 分段筛选标签（key 与状态对应，all 为全部） */
export type TaskFilter = 'all' | TaskStatus

export const filterTabs: { key: TaskFilter, label: string }[] = [
  { key: 'all', label: '全部' },
  { key: 'running', label: '进行中' },
  { key: 'success', label: '已完成' },
  { key: 'failed', label: '失败' },
]

export const taskStatusLabel: Record<TaskStatus, string> = {
  pending: '待执行',
  running: '进行中',
  success: '已完成',
  failed: '失败',
}

/** 分页大小（10 条数据分 2 页，便于演示触底加载） */
export const TASK_PAGE_SIZE = 5

export const tasks: ITask[] = [
  {
    id: 1,
    name: '每日数据同步任务',
    code: 'TASK-SYNC-001',
    status: 'running',
    owner: '系统调度',
    createTime: '2026-12-19 10:00',
    description: '每日定时将外部数据同步至本地库，含全量 + 增量两阶段。',
    records: [
      { time: '2026-12-19 10:00:15', result: '开始执行：全量阶段', status: 'running' },
      { time: '2026-12-19 09:59:58', result: '前置检查通过', status: 'success' },
    ],
  },
  {
    id: 2,
    name: '营收报表生成',
    code: 'TASK-RPT-018',
    status: 'success',
    owner: '财务中心',
    createTime: '2026-12-18 22:00',
    description: '每日 22 点生成当日营收报表并推送负责人。',
    records: [
      { time: '2026-12-18 22:00:40', result: '完成：推送财务中心', status: 'success' },
      { time: '2026-12-18 22:00:31', result: '报表数据汇总完成', status: 'success' },
    ],
  },
  {
    id: 3,
    name: '库存预警扫描',
    code: 'TASK-INV-003',
    status: 'failed',
    owner: '仓储系统',
    createTime: '2026-12-19 02:00',
    description: '低频商品库存预警扫描，低于阈值通知采购。',
    records: [
      { time: '2026-12-19 02:00:05', result: '失败：数据源连接超时', status: 'failed' },
      { time: '2026-12-19 02:00:03', result: '开始执行', status: 'success' },
    ],
  },
  {
    id: 4,
    name: '用户活跃度周报',
    code: 'TASK-ACT-007',
    status: 'success',
    owner: '运营中心',
    createTime: '2026-12-16 09:00',
    description: '每周一生成上周用户活跃度周报并归档。',
    records: [
      { time: '2026-12-18 09:00:12', result: '完成：归档运营中心', status: 'success' },
    ],
  },
  {
    id: 5,
    name: '会话清理任务',
    code: 'TASK-SYS-021',
    status: 'pending',
    owner: '系统调度',
    createTime: '2026-12-20 00:30',
    description: '清理过期登录会话与临时文件，保留近 7 天。',
    records: [
      { time: '2026-12-20 00:30:00', result: '排队中：等待调度', status: 'pending' },
    ],
  },
  {
    id: 6,
    name: '订单对账核对',
    code: 'TASK-BILL-012',
    status: 'running',
    owner: '财务中心',
    createTime: '2026-12-19 11:30',
    description: '线上与线下订单对账，异常单进入人工复核。',
    records: [
      { time: '2026-12-19 11:30:05', result: '进行中：已核对 60%', status: 'running' },
    ],
  },
  {
    id: 7,
    name: '数据备份任务',
    code: 'TASK-BAK-009',
    status: 'success',
    owner: '运维中心',
    createTime: '2026-12-19 03:00',
    description: '每天凌晨全量备份数据库并异地保存。',
    records: [
      { time: '2026-12-19 03:00:50', result: '完成：异地保存成功', status: 'success' },
    ],
  },
  {
    id: 8,
    name: '邮件推送任务',
    code: 'TASK-MAIL-004',
    status: 'failed',
    owner: '运营中心',
    createTime: '2026-12-19 08:30',
    description: '向订阅用户推送每日简报邮件。',
    records: [
      { time: '2026-12-19 08:30:22', result: '失败：邮件服务限流', status: 'failed' },
    ],
  },
  {
    id: 9,
    name: '图片压缩任务',
    code: 'TASK-MED-006',
    status: 'success',
    owner: '内容中心',
    createTime: '2026-12-18 20:00',
    description: '对上传图片批量压缩并替换原图。',
    records: [
      { time: '2026-12-18 20:05:18', result: '完成：共压缩 1264 张', status: 'success' },
    ],
  },
  {
    id: 10,
    name: '埋点离线汇总',
    code: 'TASK-LOG-011',
    status: 'pending',
    owner: '数据平台',
    createTime: '2026-12-20 01:00',
    description: '汇总昨日埋点日志到数仓离线表。',
    records: [
      { time: '2026-12-20 01:00:00', result: '排队中：等待调度', status: 'pending' },
    ],
  },
]
