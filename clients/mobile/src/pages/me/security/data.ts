// 账号安全数据（本地体验态，不对接后端）

/** 安全中心：等级与得分 */
export interface ISecurityLevel {
  level: string
  score: number
  suggestion: string
}

export const securityLevel: ISecurityLevel = {
  level: '中',
  score: 65,
  suggestion: '绑定手机并开启登录保护，可提升账号安全等级',
}

/** 账号绑定项 */
export interface IBindItem {
  key: string
  label: string
  value: string
  bound: boolean
}

export const bindItems: IBindItem[] = [
  { key: 'mobile', label: '手机号', value: '138****8000', bound: true },
  { key: 'email', label: '邮箱', value: '未绑定', bound: false },
]

/** 安全验证开关 */
export interface ISecuritySwitch {
  key: string
  title: string
  desc: string
  enabled: boolean
}

export const securitySwitches: ISecuritySwitch[] = [
  { key: 'loginProtect', title: '登录保护', desc: '异地登录需短信验证', enabled: true },
  { key: 'doubleVerify', title: '双重验证', desc: '登录时需短信验证码', enabled: false },
]

/** 登录设备 */
export interface IDeviceItem {
  id: number
  name: string
  os: string
  lastTime: string
  current?: boolean
}

export const devices: IDeviceItem[] = [
  { id: 1, name: 'Chrome · Windows', os: 'Windows 11', lastTime: '2026-12-19 09:02', current: true },
  { id: 2, name: 'WeChat 小程序', os: 'iOS 18', lastTime: '2026-12-18 21:40' },
  { id: 3, name: 'Safari · iPhone', os: 'iOS 18', lastTime: '2026-12-17 08:15' },
]
