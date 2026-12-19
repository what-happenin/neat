// 设置页原型数据（写死，不对接后端）：版本更新提示 + 应用分享

/** 版本信息（检查更新弹窗用） */
export interface IAppVersion {
  current: string
  latest: string
}

export const versionInfo: IAppVersion = {
  current: 'v0.1.0',
  latest: 'v0.1.1',
}

/** 更新内容摘要 */
export const updateNotes: string[] = [
  '修复若干原型界面问题（消息/我的滚动条）',
  '新增通用能力：意见反馈 / 应用分享 / 列表骨架屏',
]

/** 分享对象信息 */
export const shareInfo = {
  appName: '简序 Neat',
  link: 'https://neat.example.com/mobile',
}
