// 首页原型数据（写死，不对接后端）
// 字段命名贴近 neat DTO；公告头条复用消息中心的 announcements（同源，避免双份写死）
import type { IAnnouncement } from '@/pages/message/data'
import { announcements } from '@/pages/message/data'
import { exampleEntrances } from '@/example'

/** 快捷功能入口 */
export interface IQuickEntry {
  key: string
  title: string
  desc: string
  /** unocss carbon 图标（已入 safelist） */
  icon: string
  /** 目标页面地址 */
  target: string
  /** true = tab 页（switchTab），false = 普通页（navigateTo） */
  isTab: boolean
}

/** 示例能力入口（T6 可插拔：引用 example 模块清单，删除示例模块自动清空） */
export const demoEntries = exampleEntrances

/** 最新动态 */
export interface IFeedItem {
  id: number
  title: string
  time: string
  source: string
  /** 关联公告 id（有则点击可进详情） */
  annId?: number
}

/** 首页公告头条（取最新 2 条） */
export const noticeList: IAnnouncement[] = announcements.slice(0, 2)

/** 快捷功能入口 */
export const quickEntries: IQuickEntry[] = [
  { key: 'message', title: '消息中心', desc: '公告与站内信', icon: 'i-carbon-notification', target: '/pages/message/index', isTab: true },
  { key: 'profile', title: '个人中心', desc: '资料与设置', icon: 'i-carbon-user', target: '/pages/me/me', isTab: true },
  { key: 'settings', title: '设置', desc: '账号与偏好', icon: 'i-carbon-settings', target: '/pages/settings/index', isTab: false },
  { key: 'feedback', title: '意见反馈', desc: '建议与问题', icon: 'i-carbon-help', target: '/pages/feedback/index', isTab: false },
]

/** 最新动态列表 */
export const feedList: IFeedItem[] = [
  { id: 1, title: '移动端（v0.1）已上线，覆盖登录 / 消息 / 个人中心', time: '2026-12-19 09:30', source: '平台公告', annId: 1 },
  { id: 2, title: '「定时任务」执行统计看板已部署至管理端', time: '2026-12-17 14:20', source: '运维中心' },
  { id: 3, title: '12 月安全巡检完成，未发现中高危问题', time: '2026-12-16 10:00', source: '安全中心' },
  { id: 4, title: '跨端脚手架（uni-app + wot-ui）内部沉淀文档已归档', time: '2026-12-15 09:00', source: '技术中心' },
  { id: 5, title: 'demo 环境将于 12-21 凌晨例行维护', time: '2026-12-14 18:00', source: '平台公告', annId: 6 },
]
