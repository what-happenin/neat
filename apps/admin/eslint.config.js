import antfu from '@antfu/eslint-config'

export default antfu({
  // 启用 Vue 支持
  vue: true,
  // 启用 TypeScript 支持
  typescript: true,

  // 覆盖规则 (根据团队习惯调整)
  rules: {
    'no-console': 'off', // 允许 console
    'vue/max-attributes-per-line': ['error', {
      singleline: { max: 5 },
      multiline: { max: 1 },
    }],
  },

  // 忽略文件
  ignores: [
    'public',
    'dist',
    'src/api/generated', // 忽略生成的代码
  ],
})
