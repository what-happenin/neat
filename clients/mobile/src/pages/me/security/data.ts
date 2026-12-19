// 账号安全原型数据（写死，不对接后端）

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
