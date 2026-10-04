import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

// NEAT 文档校验门禁：静态扫描 docs，覆盖 VitePress 构建期检查不到的部分
//（front-matter / nav 的绝对链接、目录 index.md 缺失）。
// 用法：node scripts/check-docs.mjs   （发现问题时以退出码 1 结束）

const __dirname = path.dirname(fileURLToPath(import.meta.url))
const DOCS = path.resolve(__dirname, '../clients/docs')

// 不参与站点构建/检查的目录
const SKIP_DIRS = new Set(['node_modules', '.vitepress', 'inbox', 'public', 'images', 'assets', 'img'])
const BODY_RE = /\]\(([^)]+)\)/g
const FM_RE = /^[ \t]*link:[ \t]*['"]?([^'"\s]+)['"]?[ \t]*$/gm
const CFG_RE = /link:\s*'([^']+)'/g

const dead = []
const badIndex = []

const relFromDocs = p => path.relative(DOCS, p).split(path.sep).join('/')

function targetOk(base, rel) {
  const p = path.resolve(base, rel)
  if (rel.toLowerCase().endsWith('.md'))
    return fs.existsSync(p)
  return fs.existsSync(p + '.md') || fs.existsSync(path.join(p, 'index.md'))
}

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
  if (t[0] === '/') { b = DOCS; rel = t.replace(/^\/+/, '') }
  if (!targetOk(b, rel))
    dead.push(`${from}  ->  ${raw.trim()}`)
}

function checkFile(file) {
  const from = relFromDocs(file)
  const base = path.dirname(file)
  const content = fs.readFileSync(file, 'utf-8')

  // 正文链接（跳过代码围栏）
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

// 站点配置里的 nav / sidebar 链接
const cfg = path.resolve(DOCS, '.vitepress/config.mjs')
if (fs.existsSync(cfg)) {
  const c = fs.readFileSync(cfg, 'utf-8')
  CFG_RE.lastIndex = 0
  let m
  while ((m = CFG_RE.exec(c)) !== null)
    checkUrl(m[1], DOCS, '.vitepress/config.mjs')
}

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
