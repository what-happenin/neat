export default {
  moduleName: '系统管理',
  role: {
    title: '角色列表',
    editTitle: '编辑角色',
    authorizeTitle: '角色授权',
    basicInfo: '基本信息',
    name: '角色标识',
    namePlaceholder: '唯一标识，推荐使用英文',
    displayName: '角色名称',
    displayNamePlaceholder: '角色显示名称',
    isSystem: '属性', // or 系统默认
    isSystemTrue: '系统',
    isSystemFalse: '自定义',
    sortOrder: '排序',
    isActive: '状态',
    authorize: '授权',
    description: '备注描述',
    descriptionPlaceholder: '角色的详细描述信息',
    dataScope: '数据范围',
    menuPermission: '菜单权限',
    dataScopes: {
      all: '全部数据权限',
      custom: '自定义数据权限',
      dept: '本部门数据权限',
      deptAndChild: '本部门及以下数据权限',
      self: '仅本人数据权限'
    },
    tips: {
      systemRoleDelete: '系统默认角色不可删除',
      selectDelete: '请选择要删除的数据',
      deleteSuccess: '删除成功',
      saveSuccess: '修改成功',
      addSuccess: '新增成功',
      inputName: '请输入角色标识',
      inputDisplayName: '请输入角色名称',
      selectDataScope: '请选择数据范围'
    }
  }
}
