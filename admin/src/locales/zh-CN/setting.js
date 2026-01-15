export default {
  app: {
    title: '三方应用配置',
    name: '应用名称',
    appKey: 'AppKey',
    appSecret: 'AppSecret',
    ownerUserId: '负责人用户',
    rateLimit: '每分钟限流',
    permissions: '权限范围（Scopes）',
    callbackUrl: '回调地址',
    isActive: '是否启用',
    sortOrder: '排序',
    createdTime: '创建时间',
    description: '应用描述',
    placeholder: {
      name: '名称/描述/Key',
      ownerUserId: '负责人用户ID',
      active: '启用状态',
      inputName: '必填，200字符内',
      inputAppKey: '必填，建议唯一、可读性强',
      inputAppSecret: '留空自动生成，注意妥善保管',
      inputPermissions: '例如：read:user write:order，多项用空格分隔',
      inputRateLimit: '每分钟最大请求数，0 表示使用系统默认',
      inputSort: '数字越小越前',
      inputDesc: '1000字符内'
    },
    validate: {
      nameRequired: '请输入应用名称，必填且不超过200字符',
      nameMax: '应用名称长度不能超过200字符',
      appKeyRequired: '请输入 AppKey，必填且不超过200字符',
      appKeyMax: 'AppKey 长度不能超过200字符',
      sortRequired: '请输入排序值',
      sortPattern: '排序值只允许正整数',
      rateLimitPattern: '限流值只允许非负整数'
    },
    tips: {
      appKey: '用于三方系统标识当前应用，建议不可重复，可读性强。',
      appSecret: '只在创建或重置时展示一次，后续仅支持重置，不可明文回显。',
      permissions: '建议使用类似 OAuth2 Scope 的格式，后端可据此做策略授权。',
      rateLimit: '建议根据应用的重要程度和调用频率进行分级配置。'
    },
    dialog: {
      add: '新增三方应用',
      edit: '编辑三方应用'
    }
  },
  file: {
    title: '文件资产管理',
    originalName: '原始文件名',
    path: '文件路径',
    size: '大小',
    extension: '扩展名',
    storageProvider: '存储节点',
    sha256: '文件哈希',
    contentType: 'MIME类型',
    createdTime: '上传时间',
    metaJson: '扩展信息',
    placeholder: {
      name: '输入文件名搜索'
    },
    dialog: {
      detail: '文件资产详情',
      upload: '上传文件'
    },
    upload: {
      clickToUpload: '点击上传',
      start: '开始上传',
      dragTip: '将文件拖到此处，或点击上传',
      tip: '支持任意文件格式，建议不超过 100MB'
    }
  }
}
