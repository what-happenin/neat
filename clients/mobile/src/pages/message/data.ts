// 消息中心原型数据（写死，不对接后端）
// 字段命名贴近 neat 后端 DTO（Announcement / UserMessage），将来接后端时替换为真实 client 即可

/** 公告（系统/平台发布） */
export interface IAnnouncement {
  id: number
  title: string
  publishTime: string
  source: string
  isTop?: boolean
  content: string
}

/** 站内信（个人消息） */
export interface IUserMessage {
  id: number
  title: string
  sendTime: string
  type: 'system' | 'task' | 'approval'
  read: boolean
}

/** 列表分页大小（原型演示用：公告 6 条分 2 页、站内信 9 条分 3 页，便于演示触底加载） */
export const PAGE_SIZE = 4

export const announcements: IAnnouncement[] = [
  {
    id: 1,
    title: '关于 neat 移动端原型（v0.1）上线的说明',
    publishTime: '2026-12-19 09:30',
    source: '平台公告',
    isTop: true,
    content:
      '简序（Neat）移动端原型界面已上线首个版本。\n\n'
      + '本版覆盖登录 / 注册 / 忘记密码 / 首页 / 消息中心 / 个人中心等核心闭环界面，所有页面数据均为写死的演示数据，不对接后端接口。\n\n'
      + '欢迎体验并在「我的 → 关于」中查阅版本说明，任何界面问题可通过站内信反馈。',
  },
  {
    id: 2,
    title: '「消息中心」模块即将支持公告订阅',
    publishTime: '2026-12-18 16:00',
    source: '产品中心',
    isTop: true,
    content:
      '下个迭代将为消息中心新增「公告订阅」能力：\n\n'
      + '1. 支持按公告 / 站内信两类消息分页浏览；\n'
      + '2. 未读消息以红点与角标提示；\n'
      + '3. 公告支持置顶与搜索。\n\n'
      + '当前原型版本中该能力以写死数据演示，正式功能将在对接后端后开放。',
  },
  {
    id: 3,
    title: '简序后台新增定时任务执行统计看板',
    publishTime: '2026-12-17 14:20',
    source: '运维中心',
    content:
      '管理端「系统管理 → 定时任务」已上线执行统计看板，支持趋势图、成功/失败统计与执行日志查看。\n\n移动端原型将延续该看板的语义色与统计口径。',
  },
  {
    id: 4,
    title: '12 月安全巡检公告',
    publishTime: '2026-12-16 10:00',
    source: '安全中心',
    content:
      '本月安全巡检已完成：\n\n'
      + '1. 依赖版本升级与高危漏洞修复；\n'
      + '2. 登录鉴权链路审计；\n'
      + '3. 敏感信息脱敏复查。\n\n'
      + '未发现中高危问题，请放心使用。',
  },
  {
    id: 5,
    title: '新版跨端脚手架（uni-app + wot-ui）内部沉淀说明',
    publishTime: '2026-12-15 09:00',
    source: '技术中心',
    content:
      '基于 uni-app Vue3 + wot-ui v2 的移动端脚手架已在 neat 仓库 clients/mobile 落地，'
      + '支持 H5 与微信小程序一套代码运行。当前原型界面即在此脚手架上开发，'
      + '后续业务开发可复用本套工程与界面骨架。',
  },
  {
    id: 6,
    title: '关于 demo 环境的维护窗口通知',
    publishTime: '2026-12-14 18:00',
    source: '平台公告',
    content:
      'demo 环境计划于 2026-12-21 凌晨 02:00 - 04:00 进行例行维护，期间可能出现短暂不可用，敬请谅解。',
  },
]

export const userMessages: IUserMessage[] = [
  { id: 1, title: '系统提示：您的账号已通过安全校验', sendTime: '2026-12-19 08:12', type: 'system', read: false },
  { id: 2, title: '你关注的「定时任务」模块有更新', sendTime: '2026-12-18 15:40', type: 'task', read: false },
  { id: 3, title: '「跨端脚手架」技术评审已通过', sendTime: '2026-12-18 11:02', type: 'approval', read: false },
  { id: 4, title: '本周原型迭代待办已同步至「我的」', sendTime: '2026-12-17 17:21', type: 'task', read: false },
  { id: 5, title: '账号授权变更提醒', sendTime: '2026-12-17 09:15', type: 'system', read: false },
  { id: 6, title: '「消息中心」原型评审意见已收集', sendTime: '2026-12-16 16:44', type: 'approval', read: true },
  { id: 7, title: '环境维护通知（demo）', sendTime: '2026-12-15 10:00', type: 'system', read: true },
  { id: 8, title: '任务：安全巡检跟进', sendTime: '2026-12-14 14:30', type: 'task', read: true },
  { id: 9, title: '欢迎使用简序移动端原型', sendTime: '2026-12-14 09:00', type: 'system', read: true },
]

/** 站内信类型 → 展示标签 */
export const messageTypeLabel: Record<IUserMessage['type'], string> = {
  system: '系统',
  task: '任务',
  approval: '审批',
}

/** 未读站内信数量（内存态角标演示） */
export function unreadMessageCount(list: IUserMessage[]): number {
  return list.filter(item => !item.read).length
}
