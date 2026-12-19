// 意见反馈原型数据（写死选项，不对接后端）
export interface IFeedbackType {
  label: string
  value: string
}

export const feedbackTypes: IFeedbackType[] = [
  { label: '功能建议', value: 'suggestion' },
  { label: '体验问题', value: 'ux' },
  { label: '缺陷报告', value: 'bug' },
  { label: '其他', value: 'other' },
]
