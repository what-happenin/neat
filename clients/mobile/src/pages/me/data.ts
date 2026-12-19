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

/** 个人中心菜单列表 */
export const menuList: IMeMenu[] = [
  { key: 'message', title: '消息中心', desc: '公告与站内信', icon: 'i-carbon-notification', target: '/pages/message/index', isTab: true },
  { key: 'announcement', title: '公告', desc: '查看系统公告与发文', icon: 'i-carbon-bullhorn', target: '/pages/message/index', isTab: true },
  { key: 'security', title: '账号安全', desc: '密码与登录设备', icon: 'i-carbon-security', target: '/pages/me/security/index' },
  { key: 'settings', title: '设置', desc: '通知与偏好', icon: 'i-carbon-settings', target: '/pages/settings/index' },
  { key: 'about', title: '关于', desc: '版本与说明', icon: 'i-carbon-information', target: '/pages/about/index' },
]

/** 原型版本信息（关于页用） */
export const appInfo = {
  name: '简序 Neat',
  version: 'v0.1.0',
  description: 'neat 移动端原型，基于 uni-app Vue3 + wot-ui v2 构建，数据为写死演示、不对接后端。',
  techStack: [
    '跨端框架：uni-app（Vue3）',
    'UI 组件库：wot-ui v2',
    '脚手架：unibest 模板',
    '状态管理：Pinia',
  ],
}
