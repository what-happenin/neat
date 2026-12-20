// 图表示例页原型数据（写死，不对接后端）
// 约定（note/12 T4）：数据全部隔离在此，页面只消费接口返回形态，将来接真实 API 只需替换本文件导出

/** 数值统计卡 */
export interface IChartStat {
  key: string
  label: string
  value: number
  /** 千分位显示 */
  unit?: string
  type: 'info' | 'success' | 'warning' | 'danger'
}

export const chartStats: IChartStat[] = [
  { key: 'users', label: '用户总数', value: 12846, unit: '人', type: 'info' },
  { key: 'orders', label: '今日订单', value: 368, unit: '单', type: 'success' },
  { key: 'revenue', label: '本月营收', value: 96, unit: '万元', type: 'warning' },
  { key: 'active', label: '在线人数', value: 157, unit: '人', type: 'danger' },
]

/** 环形完成率（0-100） */
export const ringRate = 68

/** 进度维度列表 */
export interface IChartProgress {
  key: string
  label: string
  percent: number
  status: 'success' | 'warning' | 'danger' | 'info'
}

export const chartProgress: IChartProgress[] = [
  { key: 'perf', label: '性能评分', percent: 92, status: 'success' },
  { key: 'sec', label: '安全评分', percent: 85, status: 'success' },
  { key: 'func', label: '功能完成度', percent: 64, status: 'warning' },
  { key: 'compat', label: '兼容性', percent: 78, status: 'info' },
]

/** 周趋势柱状数据（双系列：成功 / 失败） */
export interface IWeekBar {
  label: string
  success: number
  fail: number
}

export const weekBars: IWeekBar[] = [
  { label: '周一', success: 12, fail: 2 },
  { label: '周二', success: 16, fail: 1 },
  { label: '周三', success: 9, fail: 3 },
  { label: '周四', success: 14, fail: 0 },
  { label: '周五', success: 18, fail: 2 },
  { label: '周六', success: 8, fail: 1 },
  { label: '周日', success: 5, fail: 0 },
]

/** 迷你折线数据（7 点，0-100） */
export interface ILinePoint {
  label: string
  value: number
}

export const linePoints: ILinePoint[] = [
  { label: '一', value: 30 },
  { label: '二', value: 48 },
  { label: '三', value: 42 },
  { label: '四', value: 65 },
  { label: '五', value: 58 },
  { label: '六', value: 80 },
  { label: '日', value: 72 },
]
