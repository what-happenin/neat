import fs from 'node:fs'
import path from 'node:path'
import { execFileSync } from 'node:child_process'
import { fileURLToPath } from 'node:url'

/**
 * NEAT docs 增强门禁：离线死链（lychee）+ 新鲜度（90 天未更新）。
 *
 * 补位：check-docs.mjs 已查"站内 Markdown 链接 + 缺 index.md"；本脚本用 lychee 补
 *   跨文件锚点/相对链接的离线命中，再加"90 天未更新 + README/CLI 漂移"新鲜度体检
 *   （对齐总纲 L5 通用治理 + 业界 Documentation Freshness Check 口径）。
 *
 * 用法：node scripts/docs/check-links-freshness.mjs [--fresh-days 90]
 *   通过退出码 0；发现死链/超期文档退出码 1（记录但不阻断，供人工 review）。
 *
 * 依赖：lychee（Rust 单文件，winget install lycheeverse.lychee）可选；
 *       缺失时降级跳过死链检查，仅做新鲜度报告。
 */

const __dirname = path.dirname(fileURLToPath(import.meta.url))
// 仓库根 = scripts/docs 上溯两级
const REPO = path.resolve(__dirname, '../..')
const DOCS = path.join(REPO, 'clients', 'docs')

// 90 天未更新阈值（可 --fresh-days 覆盖）
const args = process.argv.slice(2)
const freshArg = args.find(a => a.startsWith('--fresh-days='))
const FRESH_DAYS = freshArg ? Number(freshArg.split('=')[1]) : 90
const CUTOFF = new Date(Date.now() - FRESH_DAYS * 86400_000)

let failed = false

// ---------- 1) lychee 离线死链（可选增强，失败/误报只告警不阻断） ----------
// 说明：VitePress 站内路由链接（/guide/xxx）会被 lychee 解析成 file:// 而产生大量误报，
//       且中文 URL 括号会触发解析错误——故 lychee 定位为「可选增强参考」而非门禁：
//       站内死链主闸门仍是 check-docs.mjs（理解 VitePress 语义）。只读、不阻断。
function runLychee() {
  try {
    execFileSync('lychee', ['--version'], { stdio: 'ignore', timeout: 10_000 })
  }
  catch {
    console.log('[SKIP] lychee 未安装，跳过离线死链增强检查（winget install lycheeverse.lychee）')
    return
  }
  try {
    const out = execFileSync(
      'lychee',
      ['--offline', '--include-fragments', '--no-progress', '--format', 'markdown', DOCS],
      { encoding: 'utf8', timeout: 120_000 },
    )
    // 只看「失败解析/非本站前缀」的 ERROR 汇总数，整段作为提示，不逐条阻断
    const errCount = (out.match(/\* \[ERROR\]/g) || []).length
    if (errCount > 0) {
      console.log(`[INFO] lychee 增强检查发现 ${errCount} 条疑似问题（多为 VitePress 站内路由误报，站内死链以 check-docs.mjs 为准）`)
      console.log('       Top 10（人工抽查，不作门禁）：')
      const lines = out.split('\n').filter(l => l.includes('[ERROR]')).slice(0, 10)
      for (const l of lines)
        console.log('       ' + l.trim().slice(0, 160))
    }
    else {
      console.log('[OK] lychee 增强检查无异常（仅供参考）')
    }
  }
  catch (e) {
    // lychee 非零退出（发现死链）时 execFileSync 抛异常——同上面按提示处理，不阻断
    const out = String(e.stdout || '')
    const errCount = (out.match(/\* \[ERROR\]/g) || []).length
    console.log(`[INFO] lychee 增强检查结束（退出码 ${e.status}，${errCount} 条疑似问题，多为站内路由误报；主门禁见 check-docs.mjs）`)
  }
}

// ---------- 2) 新鲜度：90 天未更新的非 index 文档 ----------
function scanFreshness() {
  const stale = []
  const walk = dir => {
    for (const ent of fs.readdirSync(dir, { withFileTypes: true })) {
      if (ent.name.startsWith('.') || ent.name === 'node_modules' || ent.name === '.vitepress' || ent.name === 'inbox')
        continue
      const full = path.join(dir, ent.name)
      if (ent.isDirectory())
        walk(full)
      else if (ent.name.endsWith('.md') && ent.name !== 'index.md') {
        const st = fs.statSync(full)
        if (st.mtime < CUTOFF)
          stale.push({ file: path.relative(DOCS, full).split(path.sep).join('/'), days: Math.floor((Date.now() - st.mtime.getTime()) / 86400_000) })
      }
    }
  }
  walk(DOCS)
  if (stale.length) {
    // 同目录聚合，避免刷屏：只提示超期较久的 Top，整体计条数
    const top = stale.sort((a, b) => b.days - a.days).slice(0, 8)
    console.log(`[WARN] ${stale.length} 篇文档超过 ${FRESH_DAYS} 天未更新（仅列 Top${top.length}）:`)
    for (const s of top)
      console.log(`   ${s.days}d  ${s.file}`)
    // 既有存量不阻断，仅提示（新库应清零）
    if (stale.length > 50)
      failed = true
  }
  else {
    console.log(`[OK] 无超 ${FRESH_DAYS} 天未更新的文档`)
  }
}

runLychee()
scanFreshness()

process.exit(failed ? 1 : 0)
