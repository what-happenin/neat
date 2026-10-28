import { defineConfig } from '@playwright/test'

/**
 * neat admin 前端 E2E 测试配置
 *
 * 分工约定：
 * - 单测：Vitest（src 下纯逻辑，见 vitest.config.ts）
 * - API 集成测试：Vitest（tests/integration，真实 HTTP 打后端，不渲染 DOM）
 * - E2E（本配置）：@playwright/test（tests/e2e，真实浏览器验证 UI 交互）
 *
 * 登录态复用：auth.setup.ts 先登录一次存 storageState（tests/e2e/.auth/user.json），
 * 各用例 use.storageState 直接已登录态启动，免重复登录（官方推荐模式）。
 *
 * 运行：
 *   npx playwright test            # 全部 E2E（默认无头：后台跑不弹窗，适合批量/CI）
 *   npx playwright test --headed   # 强制有头（观察单条操作）
 *   npx playwright test --ui       # UI 调试：浏览器常驻不反复开关，左用例右回放
 *   npx playwright show-report     # 查看 HTML 报告（通过/失败/截图/视频）
 *
 * 结果怎么看：
 *   - 终端会打印逐条结果；`6 passed` / `1 failed` 即汇总
 *   - 失败会留证据：截图+trace 在 tests/e2e/.artifacts/（对应 last-run）
 *   - 想看完整报告：npx playwright show-report
 */
export default defineConfig({
  testDir: './tests/e2e',
  timeout: 60_000,
  // 串行：登录/接口受后端限流（StrictPolicy）与页面状态耦合，文件并行易互相干扰
  fullyParallel: false,
  retries: 0,
  reporter: [['html', { open: 'never' }]],
  // setup 项目：先跑登录，产出 storageState 供所有用例复用
  projects: [
    {
      name: 'setup',
      testMatch: /auth\.setup\.ts/,
    },
    {
      name: 'e2e',
      testMatch: /.*\.spec\.ts/,
      dependencies: ['setup'],
      use: {
        // 用例共享 auth.setup 登录态，无需重复登录
        storageState: 'tests/e2e/.auth/user.json',
      },
    },
  ],
  use: {
    baseURL: 'http://localhost:5173',
    // 默认无头：后台跑不弹窗（批量/CI 友好）；
    // 需要看真实操作时本章节用 `--headed` 单条观察，或 `--ui` 常驻调试
    channel: 'chrome',
    headless: true,
    // 无头时也保证窗口大小稳定，便于用例按固定坐标/尺寸操作
    viewport: { width: 1440, height: 900 },
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
    // 视频需 ffmpeg（独立安装项）；默认关闭，需要时 `npx playwright install ffmpeg` 再开
    video: 'off',
  },
  outputDir: 'tests/e2e/.artifacts',
})
