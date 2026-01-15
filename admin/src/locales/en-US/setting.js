export default {
  app: {
    title: '3rd-party App Config',
    name: 'App Name',
    appKey: 'App Key',
    appSecret: 'App Secret',
    ownerUserId: 'Owner User',
    rateLimit: 'Rate Limit (Per Min)',
    permissions: 'Scopes',
    callbackUrl: 'Callback URL',
    isActive: 'Is Active',
    sortOrder: 'Sort Order',
    createdTime: 'Created Time',
    description: 'Description',
    placeholder: {
      name: 'Name/Desc/Key',
      ownerUserId: 'Owner User ID',
      active: 'Status',
      inputName: 'Required, max 200 chars',
      inputAppKey: 'Required, unique recommended',
      inputAppSecret: 'Auto-generated if empty, keep it safe',
      inputPermissions: 'e.g. read:user write:order, space separated',
      inputRateLimit: 'Max requests per minute, 0 for system default',
      inputSort: 'Smaller number first',
      inputDesc: 'Max 1000 chars'
    },
    validate: {
      nameRequired: 'App name is required, max 200 chars',
      nameMax: 'App name cannot exceed 200 chars',
      appKeyRequired: 'App Key is required, max 200 chars',
      appKeyMax: 'App Key cannot exceed 200 chars',
      sortRequired: 'Sort order is required',
      sortPattern: 'Sort order must be a positive integer',
      rateLimitPattern: 'Rate limit must be a non-negative integer'
    },
    tips: {
      appKey: 'Unique identifier for the app, human-readable recommended.',
      appSecret: 'Shown only once on creation/reset. Cannot be retrieved later.',
      permissions: 'OAuth2 Scope format recommended for backend authorization policies.',
      rateLimit: 'Configure based on app importance and expected traffic.'
    },
    dialog: {
      add: 'Add App',
      edit: 'Edit App'
    }
  },
  file: {
    title: 'File Assets',
    originalName: 'Original Name',
    path: 'Path',
    size: 'Size',
    extension: 'Ext',
    storageProvider: 'Storage',
    sha256: 'Hash',
    contentType: 'MIME Type',
    createdTime: 'Created Time',
    metaJson: 'Meta Info',
    placeholder: {
      name: 'Search by filename'
    },
    dialog: {
      detail: 'File Detail',
      upload: 'Upload File'
    },
    upload: {
      clickToUpload: 'Click to Upload',
      start: 'Start Upload',
      dragTip: 'Drag file here or click to upload',
      tip: 'Any file type, max 100MB recommended'
    }
  }
}
