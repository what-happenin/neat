import antfu from '@antfu/eslint-config'

export default antfu({
  vue: true,
  typescript: true,
  ignores: [
    '**/dist',
    '**/node_modules',
    // 生成代码红线：src/api/generated 由 openapi-generator-cli 产出，不可手改（契约变更走 pnpm gen:*）
    '**/generated',
    '**/public',
    '**/assets',
    '**/.output',
    '**/.nuxt',
    'ink',
  ],
  rules: {
    // -----------------------------------------------------------------------
    // 第 1 组：语法与语义正确性 —— 强制 error
    // 依据《05-前端工程治理》R10 第一阶段：这类的错误不允许只警告。
    // 开启前已用 `eslint . --rule '{...}'` 逐条试跑，确认存量违规为 0 才由 off 直接转 error；
    // 若将来某条出现误报，请先确认是真问题，再改这里并写明理由。
    // -----------------------------------------------------------------------
    'vue/valid-v-for': 'error', // 模板语法错误（如 v-for 缺 key 表达式）不再静默通过
    'vue/valid-v-else': 'error',
    'vue/no-lone-template': 'error',
    'vue/no-template-shadow': 'error',
    'vue/no-v-text-v-html-on-component': 'error', // 组件上误用 v-text/v-html 会破坏插槽语义
    'vue/require-prop-type-constructor': 'error',
    'vue/require-valid-default-prop': 'error',
    'no-dupe-keys': 'error',
    'no-eval': 'error',
    'array-callback-return': 'error',
    'ts/no-unsafe-function-type': 'error',

    // -----------------------------------------------------------------------
    // 第 2 组：有存量，先 warn（R10 第二阶段）
    // 行尾注释是 2026-10-06 开启时的存量条数（试跑口径）。
    // 策略：清理完一类即将该条转 error；warn 不阻塞提交钩子与 CI（eslint 仅以 error 决定退出码）。
    // -----------------------------------------------------------------------
    'eqeqeq': 'warn', // 12
    'vue/eqeqeq': 'warn', // 4
    'vue/no-mutating-props': 'warn', // 6：要改成 emit，属设计改动，需单独排期
    'ts/no-use-before-define': 'warn', // 3
    'unused-imports/no-unused-vars': 'warn', // 63：多为遗留 catch(e) 与迁移后失效的回调参数，逐个确认后再删
    'no-unused-vars': 'warn', // 15
    'vue/no-unused-vars': 'warn', // 1
    'vue/no-unused-refs': 'warn', // 2
    'ts/no-empty-object-type': 'warn', // 14
    'vue/custom-event-name-casing': 'warn', // 4
    'vue/no-deprecated-v-on-native-modifier': 'warn', // 1
    'node/handle-callback-err': 'warn', // 1
    'unicorn/prefer-number-properties': 'warn', // 1

    // -----------------------------------------------------------------------
    // 第 3 组：刻意保持 off（每条写明理由，避免后人"顺手打开"踩坑）
    // -----------------------------------------------------------------------
    // TS 项目的未定义变量由 vue-tsc 类型检查覆盖；no-undef 对浏览器全局（window 等）易误报
    'no-undef': 'off',
    // 浏览器端代码访问 process 属正常用法，Vite 会在构建期做替换
    'node/prefer-global/process': 'off',
    // 正则类属性能优化建议，与本次"正确性"目标无关，暂不引入噪音
    'regexp/no-super-linear-backtracking': 'off',
    'regexp/no-useless-lazy': 'off',
    'regexp/no-unused-capturing-group': 'off',
    'regexp/strict': 'off',
    // 纯格式化类：交由编辑器与 vue/max-attributes-per-line 承担，暂不做全量重排
    'style/no-trailing-spaces': 'off',
    'style/comma-dangle': 'off',
    'style/no-tabs': 'off',
    'style/indent': 'off',
    'style/max-statements-per-line': 'off',

    // 业务取舍：控制台输出在调试期是有用信号，不做限制
    'no-console': 'off',
    'vue/max-attributes-per-line': ['error', {
      singleline: { max: 5 },
      multiline: { max: 1 },
    }],
  },
})
