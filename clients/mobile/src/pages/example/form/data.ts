// 表单/组件验证页原型数据（写死选项，不对接后端）

export interface IOption {
  label: string
  value: string
}

/** 来源渠道（自绘弹层选择） */
export const channelOptions: IOption[] = [
  { label: '手机端', value: 'app' },
  { label: '管理后台', value: 'admin' },
  { label: '外部系统', value: 'api' },
]

/** 预约日期（自绘弹层选择） */
export const dateOptions: IOption[] = [
  { label: '本周五 2026-12-26', value: '2026-12-26' },
  { label: '下周一 2026-12-29', value: '2026-12-29' },
  { label: '下周三 2026-12-31', value: '2026-12-31' },
]

/** 通知类型（wd-checkbox-group 复选） */
export const hobbyOptions: string[] = ['站内通知', '日报摘要', '系统消息']

/** 优先级（wd-radio-group 单选） */
export const priorityOptions: IOption[] = [
  { label: 'S 级（高）', value: 's' },
  { label: 'A 级（中）', value: 'a' },
  { label: 'B 级（低）', value: 'b' },
]
