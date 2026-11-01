/**
 * lint-staged 配置：定义「提交时对暂存文件执行什么检查」。
 *
 * 设计原则（与 CI 的分工）：
 *   1. 这里只做「快且可自动修复」的事——所以默认带 --fix，修完自动 `git add` 回暂存区；
 *   2. 全量 lint、类型检查（vue-tsc）、构建都交给 CI（见 scripts/ci/run-all-checks.ps1）；
 *   3. 只处理前端源码，不改动后端（server/）与文档站（clients/docs）的产物。
 *
 * 路径说明：本文件位于 clients/admin，lint-staged 以该包目录为工作目录执行，
 *          因此 glob 写成包内相对路径即可。
 */
export default {
  // ---- 前端源码：ESLint 自动修复 -------------------------------------------
  // 覆盖 vue / ts / js 及 Vite、ESLint 自身的配置文件（.mjs/.cjs）。
  // 用函数形式是为了剔除 lint-staged 传入的「绝对路径」差异，保证与 `eslint .` 行为一致；
  // 这里直接透传文件名，交由 eslint.config.js 的 ignores 规则决定是否跳过（如 dist、generated）。
  '*.{vue,ts,tsx,js,mjs,cjs}': filenames => `eslint --fix ${filenames.join(' ')}`,

  // ---- 语言包门禁：zh-CN / en-US 键集一致性 --------------------------------
  // 任一语言包文件被改动/新增时，强制全量校验 zh↔en 叶子 key 完全一致，
  // 防止"补了英文漏了中文/删了 key 只删了一边"导致英文态渲染出 key 字面量。
  'src/locales/**/*.{ts}': () => 'pnpm verify:i18n',

  // ---- 说明：为什么没有配置 *.scss / *.md --------------------------------
  // · 样式文件的规范问题由 ESLint 的 style 规则与团队 review 覆盖，当前无独立 CLI 检查器；
  // · 文档站的 Markdown 校验另有专门门禁：scripts/build/check-docs.mjs（由 CI 执行）。
}
