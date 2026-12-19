// 戒烟模块原型数据（写死，不对接后端）
// 删除模块 = 删 src/pages/quit-smoking/ 目录 + 清 src/quit-smoking/index.ts 清单

/** 戒烟数据契约（对应将来后端 QuitSmokingDto） */
export interface IQuitSmokingData {
  /** 累计戒烟时长（天，mock 起始值） */
  smokeFreeDays: number
  /** 戒烟前日均吸烟量（支/天） */
  beforeDailyCount: number
  /** 单盒烟价（元） */
  pricePerPack: number
  /** 每盒支数 */
  packCount: number
  /** 今日小目标（文案） */
  todayGoal: string
}

export const quitSmokingData: IQuitSmokingData = {
  smokeFreeDays: 17,
  beforeDailyCount: 20,
  pricePerPack: 20,
  packCount: 20,
  todayGoal: '今天比昨天少想一次烟',
}

// ---- 派生指标（写死 mock，将来由后端计算） ----
/** 已少吸支数 = 天数 × 日均量 */
export const savedCigarettes = quitSmokingData.smokeFreeDays * quitSmokingData.beforeDailyCount

/** 已节省金额（元） */
export const savedMoney = Math.round(
  (quitSmokingData.smokeFreeDays * quitSmokingData.beforeDailyCount / quitSmokingData.packCount)
  * quitSmokingData.pricePerPack * 10,
) / 10

/** 健康收益时间线节点（戒烟时刻起各节点恢复改善） */
export interface IHealthNode {
  key: string
  /** 距戒烟起点时长（小时/天/月） */
  after: string
  /** 节点标题 */
  title: string
  /** 身体改善描述 */
  desc: string
  /** 达成所需小时数（从戒烟时刻起累计小时，用于计算是否点亮） */
  hours: number
}

export const healthNodes: IHealthNode[] = [
  { key: 'n-20m', after: '20 分钟', title: '心率回落', desc: '心率下降，血压趋于平稳', hours: 0.3 },
  { key: 'n-8h', after: '8 小时', title: '血氧恢复', desc: '血液中一氧化碳浓度明显下降，血氧水平恢复正常', hours: 8 },
  { key: 'n-2d', after: '2 天', title: '味觉嗅觉回归', desc: '味蕾开始恢复，嗅觉更敏锐', hours: 48 },
  { key: 'n-3w', after: '3 周', title: '循环改善', desc: '肺功能提升，呼吸更顺畅，运动耐力增强', hours: 504 },
  { key: 'n-9m', after: '9 个月', title: '肺部开始修复', desc: '纤毛功能恢复，咳嗽与气短明显减少', hours: 6480 },
  { key: 'n-1y', after: '1 年', title: '冠心病风险减半', desc: '患冠心病的风险相比继续吸烟者降低一半', hours: 8760 },
]

/** 冲动应对卡片 */
export interface ICravingCard {
  key: string
  emoji: string
  title: string
  desc: string
  /** 应对步骤 */
  steps: string[]
}

export const cravingCards: ICravingCard[] = [
  {
    key: 'breathe',
    emoji: '🌬️',
    title: '深呼吸 4-7-8',
    desc: '吸气 4 秒 → 屏息 7 秒 → 呼气 8 秒，重复 4 轮',
    steps: ['用鼻子缓慢吸气 4 秒', '屏住呼吸 7 秒', '用嘴缓缓呼气 8 秒', '重复以上 4 轮，约 3 分钟'],
  },
  {
    key: 'water',
    emoji: '💧',
    title: '冷水洗脸',
    desc: '用冷水冲洗脸部 30 秒，激活身体、打断冲动',
    steps: ['起身走向洗手间', '冷水冲洗手腕和脸颊 30 秒', '深呼吸三次', '回座位喝一杯温水'],
  },
  {
    key: 'walk',
    emoji: '🚶',
    title: '快走 5 分钟',
    desc: '离开吸烟场景，快步走 5 分钟分散注意力',
    steps: ['立刻离开当前环境', '以略快步伐走 5 分钟', '注意观察沿途细节', '返回时通常冲动已消退'],
  },
  {
    key: 'friend',
    emoji: '💬',
    title: '给朋友发消息',
    desc: '把想吸烟的冲动说出来，得到支持与分心',
    steps: ['找一个信任的朋友', '直接说：我现在特别想吸', '让对方陪你聊 5 分钟', '结束时给自己一个小奖励'],
  },
]

/** 成就里程碑 */
export interface IMilestone {
  key: string
  /** 达成所需天数 */
  days: number
  title: string
  emoji: string
  desc: string
}

export const milestones: IMilestone[] = [
  { key: 'm-day1', days: 1, title: '第一天', emoji: '🎉', desc: '迈出第一步，最难的一天已经过去' },
  { key: 'm-day2', days: 2, title: '两天', emoji: '✨', desc: '身体的尼古丁基本排出，坚持住' },
  { key: 'm-week1', days: 7, title: '一周', emoji: '💪', desc: '身体开始自我修复，控制力大增' },
  { key: 'm-month1', days: 30, title: '一个月', emoji: '🏅', desc: '生理依赖基本消失，习惯正在重塑' },
  { key: 'm-month3', days: 90, title: '三个月', emoji: '🌟', desc: '复吸风险大幅下降，你真的很棒' },
  { key: 'm-year1', days: 365, title: '一周年', emoji: '🏆', desc: '冠心病风险减半，自由重回你手' },
]

/** 复吸重置（本地演示态：重置为 0 天） */
export const resetSmokeFreeDays = 0
