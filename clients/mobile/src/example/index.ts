// 示例业务模块清单（T6 可插拔）：统一管理示例入口，框架页面只引用本文件
// 删除示例模块 = 删除 src/example/ 目录 + 将本清单置为 []（首页/工作台入口即自动清空，页面有 v-if 兜底）
// 新增示例入口 = 在 entrances 增加一项（icon 需入 uno.config safelist）

/** 示例入口 */
export interface IExampleEntrance {
  key: string
  title: string
  desc: string
  /** unocss carbon 图标（需入 safelist） */
  icon: string
  /** 目标页面地址 */
  target: string
}

/** 示例业务三件套 + 详情模板（DEMO 列表/表单/图表/详情） */
export const exampleEntrances: IExampleEntrance[] = [
  { key: 'demo-list', title: '列表示例', desc: '列表/搜索/分页', icon: 'i-carbon-list', target: '/pages/task/list' },
  { key: 'demo-form', title: '表单示例', desc: '表单/滑块验证码', icon: 'i-carbon-document', target: '/pages/example/form/index' },
  { key: 'demo-chart', title: '图表示例', desc: '环形/柱状/折线', icon: 'i-carbon-chart-line', target: '/pages/example/chart/index' },
  { key: 'demo-detail', title: '详情示例', desc: '详情页协议化模板', icon: 'i-carbon-document-view', target: '/pages/example/detail/index' },
]
