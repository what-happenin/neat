import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

/**
 * NEAT 文档校验门禁（构建期静态检查）
 *
 * 用途：静态扫描 clients/docs，覆盖 VitePress 构建期检查不到的四类问题：
 *   1. 正文 Markdown 内联链接指向不存在的 .md 或目录；
 *   2. front-matter 中 link 字段（首页 hero / features）的死链；
 *   3. .vitepress/config.mjs 中 nav / sidebar 的死链；
 *   4. 一级、二级目录缺少 index.md。
 *
 * 运行位置：构建期（本地与 gateway 镜像内）执行，是 docs build 的前置步骤。
 *   引用方：clients/docs/package.json 的 build 与 check:docs；deploy/nginx/Dockerfile 的 COPY。
 *
 * 用法：node scripts/build/check-docs.mjs
 *   通过校验退出码 0；发现死链或缺 index.md 时退出码 1，阻断构建。
 */

const __dirname = path.dirname(fileURLToPath(import.meta.url))

// 文档中心根目录：本脚本位于 scripts/build/ 下，故上溯两级到仓库根，再进入 clients/docs
const DOCS = path.resolve(__dirname, '../../clients/docs')

// 不参与站点构建/检查的目录：依赖、VitePress 配置、素材、收件箱、治理区与 API 快照
// （governance/ 同 config.mjs 的 srcExclude：治理队列/台账等元数据不进站）
const SKIP_DIRS = new Set(['node_modules', '.vitepress', 'inbox', 'governance', 'public', 'images', 'assets', 'img', 'api-snapshot'])

// BODY_RE：正文内联链接 ](xxx)；FM_RE：front-matter 的 link: xxx；CFG_RE：config.mjs 的 link: 'xxx'
const BODY_RE = /\]\(([^)]+)\)/g
const FM_RE = /^[ \t]*link:[ \t]*['"]?([^'"\s]+)['"]?[ \t]*$/gm
const CFG_RE = /link:\s*'([^']+)'/g

// 问题收集桶：死链与被检查目录中缺失 index.md 的目录
const dead = []
const badIndex = []

// 转成相对 clients/docs、以 / 分隔的展示用路径（跨平台一致）
const relFromDocs = p => path.relative(DOCS, p).split(path.sep).join('/')

/**
 * 判断链接目标是否存在。
 * - 显式以 .md 结尾：只认该文件；
 * - 目录或省略扩展名：xxx.md 或 xxx/index.md 任一存在即算通过。
 */
function targetOk(base, rel) {
  const p = path.resolve(base, rel)
  if (rel.toLowerCase().endsWith('.md'))
    return fs.existsSync(p)
  return fs.existsSync(p + '.md') || fs.existsSync(path.join(p, 'index.md'))
}

/**
 * 校验单条链接。仅检查站内 Markdown 链接，跳过：
 * 空链接、页内锚点、外部协议（http/https/mailto/tel）、资源文件、含 [] 的 front-matter 占位符。
 * 检查前会剥离 #锚点 与 ?查询串。
 */
function checkUrl(raw, base, from) {
  let t = (raw || '').trim()
  if (!t || t[0] === '#' || /^(https?:|mailto:|tel:)/i.test(t))
    return
  if (/[[\]]/.test(t))
    return // 含中括号的占位符（front-matter），跳过
  const h = t.indexOf('#'); if (h >= 0) t = t.slice(0, h)
  const q = t.indexOf('?'); if (q >= 0) t = t.slice(0, q)
  if (!t)
    return
  const ext = path.extname(t).toLowerCase()
  if (ext && ext !== '.md')
    return // 资源文件/非 md，跳过
  let b = base
  let rel = t
  if (t[0] === '/') { b = DOCS; rel = t.replace(/^\/+/, '') } // 以 / 开头视为 docs 根下的绝对链接
  if (!targetOk(b, rel))
    dead.push(`${from}  ->  ${raw.trim()}`)
}

/** 校验单个 Markdown 文件：正文内联链接（跳过代码围栏）+ front-matter 的 link 字段 */
function checkFile(file) {
  const from = relFromDocs(file)
  const base = path.dirname(file)
  const content = fs.readFileSync(file, 'utf-8')

  // 正文链接（跳过代码围栏内的示例，避免把示例代码误判为死链）
  let inFence = false
  for (const line of content.split('\n')) {
    const s = line.trimStart()
    if (s.startsWith('```') || s.startsWith('~~~')) { inFence = !inFence; continue }
    if (inFence)
      continue
    BODY_RE.lastIndex = 0
    let m
    while ((m = BODY_RE.exec(line)) !== null)
      checkUrl(m[1], base, from)
  }

  // front-matter 里的 link（首页 hero / features）
  FM_RE.lastIndex = 0
  let fm
  while ((fm = FM_RE.exec(content)) !== null)
    checkUrl(fm[1], base, from + ' [front-matter]')
}

/**
 * 递归遍历文档目录：
 * - 隐藏目录（以 . 开头）直接跳过；
 * - 一级、二级目录必须含 index.md，否则记入 badIndex；
 * - 收集所有 .md 交由 checkFile 校验。
 */
function walk(dir) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    if (e.name.startsWith('.'))
      continue
    const full = path.join(dir, e.name)
    if (e.isDirectory()) {
      if (SKIP_DIRS.has(e.name))
        continue
      const depth = relFromDocs(full).split('/').length
      if (depth <= 2 && !fs.existsSync(path.join(full, 'index.md')))
        badIndex.push(relFromDocs(full))
      walk(full)
    }
    else if (e.name.endsWith('.md')) {
      checkFile(full)
    }
  }
}

walk(DOCS)

// 站点配置里的 nav / sidebar 链接也需校验（这些链接不在任何 .md 正文中）
const cfg = path.resolve(DOCS, '.vitepress/config.mjs')
if (fs.existsSync(cfg)) {
  const c = fs.readFileSync(cfg, 'utf-8')
  CFG_RE.lastIndex = 0
  let m
  while ((m = CFG_RE.exec(c)) !== null)
    checkUrl(m[1], DOCS, '.vitepress/config.mjs')
}

// 输出报告：有任一问题即以退出码 1 结束，阻断 VitePress 构建
if (badIndex.length) {
  console.log(`缺失 index.md 的目录 (${badIndex.length}):`)
  badIndex.forEach(d => console.log('  - ' + d))
}
if (dead.length) {
  console.log(`\n死链 (${dead.length}):`)
  dead.forEach(d => console.log('  - ' + d))
}
if (badIndex.length || dead.length) {
  console.log(`\n✖ docs 校验未通过：死链 ${dead.length}，缺 index.md 目录 ${badIndex.length}。`)
  process.exit(1)
}
console.log('✓ docs 校验通过：无死链，一级/二级目录均含 index.md。')
