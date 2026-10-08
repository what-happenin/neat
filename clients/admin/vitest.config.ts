import { fileURLToPath } from 'node:url'
import { defineConfig } from 'vitest/config'

// 前端单测配置刻意与 vite.config.ts 分开：
// vite.config.ts 面向「应用构建」（含插件链与生产模式分支），单测只需要别名与环境；
// 分开后，改构建配置不会意外改变测试的模块解析行为，反之亦然。
export default defineConfig({
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  test: {
    // 首批只覆盖纯逻辑（utils / composables），不需要 DOM 环境——跑得越快越好。
    // 将来若要测组件，再单独引入 jsdom + @vue/test-utils，并把 environment 改成 jsdom。
    environment: 'node',
    include: ['src/**/*.spec.ts'],
    // 生成代码不测：src/api/generated 由 openapi-generator-cli 产出（契约变更走 pnpm gen:*）
    exclude: ['src/api/generated/**', '**/node_modules/**'],
    // 覆盖率：跑 `pnpm test:coverage` 时生成（provider 依赖 @vitest/coverage-v8）。
    // 只统计纯逻辑目录（utils/composables），文件级阈值不设硬门禁——用于「看补测死角」而非打卡。
    coverage: {
      provider: 'v8',
      reportsDirectory: 'coverage',
      include: ['src/utils/**', 'src/composables/**', 'src/request/*.ts'],
      exclude: ['**/*.spec.ts', '**/index.ts'],
    },
  },
})
