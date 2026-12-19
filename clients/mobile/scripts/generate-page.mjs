#!/usr/bin/env node
/**
 * 页面骨架 CLI（T7）：一条命令生成新页面（.vue + data.ts）+ SOP 提示
 *
 * 用法：
 *   node scripts/generate-page.mjs <页面路径> <导航标题> [--tab]
 *
 * 示例：
 *   node scripts/generate-page.mjs example/order 订单列表
 *   node scripts/generate-page.mjs me/wallet 我的钱包 --tab
 *
 * 约定：
 *   - 页面路径相对 src/pages/（如 example/order 生成 pages/example/order/index.vue）
 *   - 默认生成普通页（navigateTo）；--tab 生成 tab 页（需另行接入 pages.config.ts 的 tabBar）
 *   - data.ts 为数据分层契约（页面数据隔离在此，将来接真实 API 只改本文件）
 *   - 已存在文件不覆盖；生成后打印 SOP 检查点
 * 输出：
 *   - <页面>/index.vue
 *   - <页面>/data.ts
 * 文档参考：hermes/sop-new-page.md、note/12 T4 数据分层契约
 */
import { existsSync, mkdirSync, writeFileSync } from 'node:fs'
import process from 'node:process'
import { join, resolve } from 'node:path'

const PAGES_ROOT = resolve(process.cwd(), 'src/pages')

// ---- 解析参数 ----
const args = process.argv.slice(2)
const isTab = args.includes('--tab')
const pagePath = args.find(a => !a.startsWith('--'))
const titleArg = args.includes('--title') ? args[args.indexOf('--title') + 1] : undefined

if (!pagePath) {
  console.error('❌ 用法：node scripts/generate-page.mjs <页面路径> <导航标题> [--tab]')
  console.error('   示例：node scripts/generate-page.mjs example/order 订单列表')
  process.exit(1)
}

// 导航标题：优先 --title，否则取路径最后一段
const navTitle = titleArg || pagePath.split('/').slice(-1)[0]

const pageDir = join(PAGES_ROOT, pagePath)
const vueFile = join(pageDir, 'index.vue')
const dataFile = join(pageDir, 'data.ts')

// ---- 幂等保护：不覆盖已存在文件 ----
if (existsSync(vueFile) || existsSync(dataFile)) {
  console.error(`❌ 已存在页面，终止（防覆盖）：${pagePath}`)
  process.exit(1)
}

// ---- 生成模板 ----
const vueTemplate = `<script lang="ts" setup>
// ${navTitle} · 原型页（T7 骨架生成）：页面数据全部来自 ./data（数据分层契约）
// 数据写死见 data.ts，不对接后端；将来接真实 API 只替换 data.ts 导出即可
definePage({
  style: {
    navigationBarTitleText: '${navTitle}',
  },
})
</script>

<template>
  <view class="${pagePath.split('/').at(-1) || 'page'}-page">
    <!-- 新页面骨架：首页内容区（页面根容器 min-height:100% + 页底/卡片底色用 token 变量） -->
  </view>
</template>

<style lang="scss" scoped>
.${pagePath.split('/').at(-1) || 'page'}-page {
  min-height: 100%;
  padding: 24rpx;
  background-color: var(--t-bg-page, #f7f8fa);
}
</style>
`

const dataTemplate = `// ${navTitle} 原型数据（T7 骨架生成：写死，不对接后端）
// 数据分层契约：页面只 import 本文件并消费"接口返回形态"，将来切真实 API 只改本文件导出

/** 列表项（示例契约，按业务调整） */
export interface I${toPascal(pagePath.split('/').at(-1) || 'Page')}Item {
  id: number
  title: string
}

/** 列表（示例数据） */
export const ${toCamel(pagePath.split('/').at(-1) || 'page')}List: I${toPascal(pagePath.split('/').at(-1) || 'Page')}Item[] = [
  { id: 1, title: '示例数据 1' },
  { id: 2, title: '示例数据 2' },
]
`

// ---- 写入 ----
mkdirSync(pageDir, { recursive: true })
writeFileSync(vueFile, vueTemplate, 'utf-8')
writeFileSync(dataFile, dataTemplate, 'utf-8')

// ---- 输出 ----
console.log('✅ 页面骨架已生成：')
console.log(`  - ${vueFile}`)
console.log(`  - ${dataFile}`)
console.log('')
console.log('📋 接下来（SOP 检查点）：')
console.log('  1. dev 模式：重启 dev server，或确认 vite-plugin-uni-pages 已扫描到新页面')
if (isTab)
  console.log('  2. [tab 页] 在 src/pages.config.ts 的 tabBar.list 中加入该页，并处理 tabbar 图标')
else
  console.log(`  2. 普通页：通过 uni.navigateTo({ url: '/pages/${pagePath}' }) 跳入`)
console.log('  3. 修改 data.ts 为真实数据契约')
console.log('  4. 跑 pnpm type-check && pnpm lint 通过后再继续')
console.log('  5. 样式用视觉 token 变量（var(--t-*)），不要硬编码色值')

// ---- 工具 ----
function toPascal(s) {
  return s.split(/[-_/\s]+/).filter(Boolean).map(w => w[0].toUpperCase() + w.slice(1)).join('')
}
function toCamel(s) {
  const p = toPascal(s)
  return p[0].toLowerCase() + p.slice(1)
}
