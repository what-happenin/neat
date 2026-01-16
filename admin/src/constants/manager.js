export const ManagerStatus = {
  NORMAL: 0,
  PENDING_VERIFY: 1,
  PENDING_AUDIT: 2,
  DISABLED: 3,
  
  // Helper to get options for select
  getOptions() {
    return [
      { label: '正常', value: this.NORMAL, type: 'success' },
      { label: '待验证', value: this.PENDING_VERIFY, type: 'warning' },
      { label: '待审核', value: this.PENDING_AUDIT, type: 'warning' },
      { label: '禁用', value: this.DISABLED, type: 'danger' }
    ]
  },
  
  getLabel(value) {
    const option = this.getOptions().find(x => x.value === value)
    return option ? option.label : '未知'
  },

  getType(value) {
    const option = this.getOptions().find(x => x.value === value)
    return option ? option.type : 'info'
  }
}
