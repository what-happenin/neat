// 详情页协议化模板（T5）：数据写死见本文件，页面只消费接口返回形态
// 将来接真实业务：把 detailList 替换为 api/xxx.ts 的异步返回即可，页面零改动

/** 详情头部信息卡 */
export interface IDetailHeader {
  key: string
  title: string
  status: string
  statusType: 'success' | 'warning' | 'danger' | 'info'
  summary: string
}

/** 分组信息项 */
export interface IDetailGroup {
  key: string
  title: string
  fields: Array<{ label: string, value: string }>
}

/** 底部操作 */
export interface IDetailAction {
  key: string
  title: string
  type: 'primary' | 'success' | 'warning' | 'danger' | 'info'
}

/** 详情数据契约（对应后端 DetailDto） */
export interface IDetailData {
  header: IDetailHeader
  groups: IDetailGroup[]
  actions: IDetailAction[]
}

/** 原型详情数据 */
export const detailData: IDetailData = {
  header: {
    key: 'demo-order',
    title: '订单详情 · NO.20261219001',
    status: '进行中',
    statusType: 'warning',
    summary: '示例详情模板：头部信息卡 + 分组信息 + 底部操作栏，新业务详情页可照此套用。',
  },
  groups: [
    {
      key: 'base',
      title: '基本信息',
      fields: [
        { label: '订单编号', value: 'NO.20261219001' },
        { label: '客户名称', value: '简序演示客户' },
        { label: '下单时间', value: '2026-12-19 10:30:00' },
        { label: '订单金额', value: '￥1,280.00' },
      ],
    },
    {
      key: 'delivery',
      title: '交付信息',
      fields: [
        { label: '交付方式', value: '线上交付' },
        { label: '负责人', value: '张工' },
        { label: '预计完成', value: '2026-12-22' },
      ],
    },
    {
      key: 'remark',
      title: '备注',
      fields: [
        { label: '备注说明', value: '原型数据示例，页面结构可直接复用。' },
      ],
    },
  ],
  actions: [
    { key: 'edit', title: '编辑', type: 'primary' },
    { key: 'cancel', title: '取消订单', type: 'danger' },
  ],
}

/** 操作反馈（原型 toast 文案） */
export const actionFeedback: Record<string, string> = {
  edit: '编辑功能开发中',
  cancel: '已取消（原型演示）',
}
