// 戒烟业务模块清单（第七批 T5 可分离验证）：统一管理戒烟模块入口，框架只引用本文件
// 删除戒烟模块 = 删除 src/pages/quit-smoking/ 目录 + 将本清单置为 []（工作台入口自动消失）
// 新增戒烟页面 = 在 entrances 增加一项（目标页为普通页 navigateTo）

/** 戒烟模块入口 */
export interface IQuitSmokingEntrance {
  key: string
  title: string
  desc: string
  /** unocss carbon 图标（需入 safelist） */
  icon: string
  /** 目标页面地址 */
  target: string
}

/** 戒烟业务 4 页入口 */
export const quitSmokingEntrances: IQuitSmokingEntrance[] = [
  { key: 'qs-overview', title: '戒烟总览', desc: '已戒天数与反馈', icon: 'i-carbon-tree-view-alt', target: '/pages/quit-smoking/overview' },
  { key: 'qs-benefits', title: '健康收益', desc: '恢复时间线', icon: 'i-carbon-favorite', target: '/pages/quit-smoking/benefits' },
  { key: 'qs-craving', title: '冲动加油站', desc: '戒断应急指南', icon: 'i-carbon-flash-filled', target: '/pages/quit-smoking/craving' },
  { key: 'qs-milestones', title: '成就里程碑', desc: '坚持勋章墙', icon: 'i-carbon-trophy', target: '/pages/quit-smoking/milestones' },
]
