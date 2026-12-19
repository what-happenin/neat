// 个人中心原型数据（写死，不对接后端）
// 字段命名贴近 neat 后端 Profile DTO；登录态实际昵称/头像来自 store/user（T5 模拟登录写入）

/** 资料编辑菜单项 */
export interface IMeMenu {
  key: string
  title: string
  desc: string
  /** unocss carbon 图标（已入 safelist） */
  icon: string
  target: string
  /** true = tab 页（switchTab），false = 普通页（navigateTo） */
  isTab?: boolean
}

/** 菜单按组分（T3：对齐成熟 App 分组） */
export interface IMeMenuGroup {
  title?: string
  items: IMeMenu[]
}

export const menuGroups: IMeMenuGroup[] = [
  {
    title: '工作与消息',
    items: [
      { key: 'message', title: '消息中心', desc: '公告与站内信', icon: 'i-carbon-notification', target: '/pages/message/index', isTab: true },
      { key: 'announcement', title: '公告', desc: '查看系统公告与发文', icon: 'i-carbon-bullhorn', target: '/pages/message/index', isTab: true },
    ],
  },
  {
    // 账号安全已收敛到设置页（第三批决策：只放设置）
    title: '通用',
    items: [
      { key: 'settings', title: '设置', desc: '账号与偏好', icon: 'i-carbon-settings', target: '/pages/settings/index' },
      { key: 'about', title: '关于', desc: '版本与说明', icon: 'i-carbon-information', target: '/pages/about/index' },
    ],
  },
]

/** 原型版本信息（关于页用） */
export const appInfo = {
  name: '简序 Neat',
  version: 'v0.1.0',
  description: '简序（Neat）企业数字化工作台的移动端客户端，跨端统一体验。',
  techStack: [
    '跨端框架：uni-app（Vue3）',
    'UI 组件库：wot-ui v2',
    '脚手架：unibest 模板',
    '状态管理：Pinia',
  ],
}
