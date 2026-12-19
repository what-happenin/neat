// 工作台数据看板原型数据（写死，不对接后端）
import { exampleEntrances } from '@/example'

/** 统计卡片 */
export interface IStatCard {
  key: string
  label: string
  value: number
  type: 'success' | 'warning' | 'danger' | 'info'
}

export const statCards: IStatCard[] = [
  { key: 'total', label: '任务总数', value: 128, type: 'info' },
  { key: 'running', label: '进行中', value: 23, type: 'warning' },
  { key: 'success', label: '已成功', value: 94, type: 'success' },
  { key: 'failed', label: '待处理', value: 11, type: 'danger' },
]

/** 今日任务完成率（0-100，环形进度） */
export const completeRate = 68

/** 本周趋势（写死：happy 成功数 / fail 失败数） */
export interface IWeekTrend {
  label: string
  success: number
  fail: number
}

export const weekTrend: IWeekTrend[] = [
  { label: '周一', success: 12, fail: 1 },
  { label: '周二', success: 16, fail: 2 },
  { label: '周三', success: 9, fail: 0 },
  { label: '周四', success: 14, fail: 3 },
  { label: '周五', success: 18, fail: 1 },
  { label: '周六', success: 8, fail: 0 },
  { label: '周日', success: 5, fail: 2 },
]

/** 工作台快捷入口（note/12 T2：扩为 6 宫格，后 3 项为示例业务 DEMO） */
export interface IDashEntry {
  key: string
  title: string
  desc: string
  icon: string
  target?: string
  isTab?: boolean
  /** true = 示例业务 DEMO */
  demo?: boolean
}

export const dashEntries: IDashEntry[] = [
  { key: 'task', title: '任务中心', desc: '全部任务列表', icon: 'i-carbon-task', target: '/pages/task/list' },
  { key: 'message', title: '消息中心', desc: '公告与站内信', icon: 'i-carbon-notification', target: '/pages/message/index', isTab: true },
  { key: 'qrcode', title: '扫码', desc: '扫码与二维码', icon: 'i-carbon-qr-code' },
  // 戒烟业务模块（第七批 T5）：总览为入口，其余 3 页在总览内导航；删除模块 = 清 quit-smoking 清单 + 目录
  {
    key: 'quit-smoking',
    title: '戒烟助手',
    desc: '已戒天数/健康收益',
    icon: 'i-carbon-tree-view-alt',
    target: '/pages/quit-smoking/overview',
  },
  // T6 示例模块可插拔：demo 项来自 example 模块清单，删除示例模块自动清空
  ...exampleEntrances.map(e => ({ ...e, demo: true })),
]

/** 待办/最近更新（点击进任务中心） */
export interface ITodoItem {
  id: number
  title: string
  time: string
  status: 'pending' | 'running' | 'success' | 'failed'
}

export const todoList: ITodoItem[] = [
  { id: 1, title: '每日数据同步任务执行失败，待重试', time: '2026-12-19 09:02', status: 'failed' },
  { id: 2, title: '报表生成任务进行中（10:00 定时）', time: '2026-12-19 10:00', status: 'running' },
  { id: 3, title: '安全巡检已完成，结果正常', time: '2026-12-18 22:15', status: 'success' },
  { id: 4, title: '下周发布计划待确认', time: '2026-12-18 17:40', status: 'pending' },
]

export const todoStatusLabel: Record<ITodoItem['status'], string> = {
  pending: '待处理',
  running: '进行中',
  success: '已完成',
  failed: '失败',
}

/** 演示二维码内容 */
export const demoQrText = 'https://neat.example.com/prototype/demo'

/** 平台最新动态（自原首页迁入，整合重复内容） */
export interface IFeedItem {
  id: number
  title: string
  time: string
  source: string
  /** 关联公告 id（有则点击可进详情） */
  annId?: number
}

export const feedList: IFeedItem[] = [
  { id: 1, title: '移动端（v0.1）已上线，覆盖登录 / 消息 / 个人中心', time: '2026-12-19 09:30', source: '平台公告', annId: 1 },
  { id: 2, title: '「定时任务」执行统计看板已部署至管理端', time: '2026-12-17 14:20', source: '运维中心' },
  { id: 3, title: '12 月安全巡检完成，未发现中高危问题', time: '2026-12-16 10:00', source: '安全中心' },
  { id: 4, title: '跨端脚手架（uni-app + wot-ui）内部沉淀文档已归档', time: '2026-12-15 09:00', source: '技术中心' },
  { id: 5, title: 'demo 环境将于 12-21 凌晨例行维护', time: '2026-12-14 18:00', source: '平台公告', annId: 6 },
]
