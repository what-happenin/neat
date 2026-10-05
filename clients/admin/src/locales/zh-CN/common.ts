export default {
  search: '搜索',
  keyword: '关键字',
  operator: '操作',
  reset: '重置',
  add: '新增',
  edit: '编辑',
  delete: '删除',
  confirmDelete: '确认删除选中项吗？',
  save: '保存',
  cancel: '取消',
  back: '返回',
  confirm: '确定',
  close: '关闭',
  loading: '加载中...',
  success: '操作成功',
  error: '操作失败',
  createdTime: '创建时间',

  selectAll: '全选',
  unselectAll: '取消全选',
  expandAll: '展开',
  collapseAll: '收起',

  placeholder: {
    input: '请输入',
    select: '请选择',
  },
  status: {
    enable: '启用',
    disable: '禁用',
  },
  // 说明：此处原有一条重复声明 `tips: '提示'`，JS 语义下由本对象覆盖（后者生效），
  // 为保持运行期行为完全不变，TS 化时删除了被覆盖的那条（否则 TS1117 编译报错）。
  // 已知缺陷：zh-CN 的 common.tips 是对象、en-US 的 common.tips 是字符串，
  // 导致 `t('common.tips')` 与 `t('common.tips.saveSuccess')` 在不同语言下表现不一致，详见 note/ 记录。
  tips: {
    saveSuccess: '保存成功',
    saveError: '保存失败',
  },
  tabs: {
    info: '基本信息',
  },
}
