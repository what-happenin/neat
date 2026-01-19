export default {
  moduleName: 'System Management',
  role: {
    title: 'Role List',
    editTitle: 'Edit Role',
    authorizeTitle: 'Role Authorization',
    basicInfo: 'Basic Information',
    name: 'Role Identifier',
    namePlaceholder: 'Unique identifier, English recommended',
    displayName: 'Role Name',
    displayNamePlaceholder: 'Display name of the role',
    isSystem: 'Attribute',
    isSystemTrue: 'System',
    isSystemFalse: 'Custom',
    sortOrder: 'Sort Order',
    isActive: 'Status',
    authorize: 'Authorize',
    description: 'Description',
    descriptionPlaceholder: 'Detailed description of the role',
    dataScope: 'Data Scope',
    menuPermission: 'Menu Permission',
    dataScopes: {
      all: 'All Data Permissions',
      custom: 'Custom Data Permissions',
      dept: 'Department Data Permissions',
      deptAndChild: 'Department & Child Data Permissions',
      self: 'Self Data Permissions Only'
    },
    tips: {
      systemRoleDelete: 'System default role cannot be deleted',
      selectDelete: 'Please select data to delete',
      deleteSuccess: 'Deleted successfully',
      saveSuccess: 'Saved successfully',
      addSuccess: 'Added successfully',
      inputName: 'Please input role identifier',
      inputDisplayName: 'Please input role name',
      selectDataScope: 'Please select data scope'
    }
  }
}
