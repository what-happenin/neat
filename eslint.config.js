import antfu from '@antfu/eslint-config'

export default antfu({
  vue: true,
  typescript: true,
  ignores: [
    '**/dist',
    '**/node_modules',
    '**/generated',
    '**/public',
    '**/assets',
    '**/.output',
    '**/.nuxt',
    'ink',
    'server',
  ],
  rules: {
    'no-console': 'off',
    'vue/max-attributes-per-line': ['error', {
      singleline: { max: 5 },
      multiline: { max: 1 },
    }],
    'no-undef': 'off',
    'unused-imports/no-unused-vars': 'off',
    'no-unused-vars': 'off',
  },
})
