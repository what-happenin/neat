#!/usr/bin/env node
/**
 * NEAT 依赖许可证合规扫描（可重复执行的合规审计工具）
 *
 * 用途：扫描后端 NuGet 与前端 npm（pnpm）的全部依赖，产出《许可证台账》，
 *       并标记 GPL/AGPL 等传染性许可证以便逐个确认处置。
 *
 * 运行位置：本地一次性 / 发布前复核（不进构建镜像）。默认离线执行：
 *   - NuGet 端：读取各项目 obj/project.assets.json 的 libraries（含传递依赖），
 *               再从本地全局缓存 ~/.nuget/packages/{id}/{ver}/{id}.nuspec 读取 license 表达式；
 *   - npm 端：解析各 clients 子应用下的 pnpm-lock.yaml 的 packages 段，从 node_modules/{pkg}/package.json 读取 license。
 *     （注意：注释与正则里避免出现「星号+斜杠」的字符组合，否则会提前结束本块注释）
 *
 * 用法：
 *   node scripts/compliance/scan-licenses.mjs                    # 输出到 stdout
 *   node scripts/compliance/scan-licenses.mjs -o 台账路径.md      # 输出到文件
 *   node scripts/compliance/scan-licenses.mjs --root <仓库根>     # 显式指定仓库根
 *
 * 退出码：0 = 无传染性依赖；2 = 存在 GPL/AGPL 强传染性依赖或含未知许可证（仍会输出台账）。
 */

import fs from 'node:fs'
import path from 'node:path'
import os from 'node:os'
import { fileURLToPath } from 'node:url'

const __dirname = path.dirname(fileURLToPath(import.meta.url))

// ---------------------------------------------------------------------------
// 参数解析
// ---------------------------------------------------------------------------
const args = process.argv.slice(2)
function argVal(name, dflt) {
  const i = args.indexOf(name)
  return i >= 0 && args[i + 1] ? args[i + 1] : dflt
}
const root = path.resolve(argVal('--root', path.resolve(__dirname, '../..')))
const outFile = argVal('-o', null)

// ---------------------------------------------------------------------------
// 工具：递归收集文件（跳过 node_modules/bin 等目录；obj 需保留以读 assets.json）
// ---------------------------------------------------------------------------
function walk(dir, out = []) {
  if (!fs.existsSync(dir)) return out
  for (const ent of fs.readdirSync(dir, { withFileTypes: true })) {
    if (ent.name === 'node_modules' || ent.name === 'bin')
      continue
    const full = path.join(dir, ent.name)
    if (ent.isDirectory()) walk(full, out)
    else out.push(full)
  }
  return out
}

// ---------------------------------------------------------------------------
// 许可证风险分级（保守：识别到强传染性即标红）
// ---------------------------------------------------------------------------
const RE_STRONG = /(^|[^A-Za-z])(GPL|AGPL|SSPL|RPL)-?/i            // GPL/AGPL/SSPL/RPL（RPL=Reciprocal Public License，库级 Copyleft）
const RE_WEAK = /(^|[^A-Za-z])(LGPL|MPL|EPL|CDDL|OSL)-?/i        // 弱 Copyleft
const RE_PERMISSIVE = /(MIT|Apache-2\.0|BSD|ISC|Unlicense|Zlib|0BSD|MS-PL)/i

/** @returns {string} risk: strong / weak / permissive / unknown */
function classifyLicense(raw) {
  if (!raw) return 'unknown'
  const text = String(raw).toUpperCase()
  if (RE_STRONG.test(text)) return 'strong'
  if (RE_WEAK.test(text)) return 'weak'
  if (RE_PERMISSIVE.test(text)) return 'permissive'
  return 'unknown'
}

// ---------------------------------------------------------------------------
// NuGet 端：project.assets.json -> 包清单 -> nuspec license
// ---------------------------------------------------------------------------
/**
 * 从 LICENSE/COPYING 文本识别许可证类型（针对 nuspec 中 `<license type="file">` 的包）。
 * 命中常见开源许可证关键词即返回 SPDX 别名；无法识别返回 null。
 */
function detectLicenseFromText(text) {
  if (!text) return null
  const upper = text.toUpperCase().slice(0, 12000) // 只取头部控制体积
  if (upper.includes('GNU GENERAL PUBLIC LICENSE')) return 'GPL'
  if (upper.includes('GNU LESSER GENERAL PUBLIC LICENSE')) return 'LGPL'
  if (upper.includes('GNU AFFERO GENERAL PUBLIC LICENSE')) return 'AGPL'
  if (upper.includes('RECIPROCAL PUBLIC LICENSE')) return 'RPL-1.5'
  if (upper.includes('MOZILLA PUBLIC LICENSE')) return 'MPL-2.0'
  if (upper.includes('APACHE LICENSE') && upper.includes('VERSION 2.0')) return 'Apache-2.0'
  if (upper.includes('MIT LICENSE') || upper.includes('PERMISSION IS HEREBY GRANTED, FREE OF CHARGE')) return 'MIT'
  if (upper.includes('THE UNLICENSE')) return 'Unlicense'
  if (upper.includes('ISC LICENSE')) return 'ISC'
  if (upper.includes('BSD 3-CLAUSE')) return 'BSD-3-Clause'
  if (upper.includes('REDISTRIBUTION AND USE IN SOURCE AND BINARY FORMS')) return 'BSD-2-Clause'
  return null
}

function collectNuGet() {
  const serverDir = path.join(root, 'server')
  const assetsFiles = []
  for (const src of ['src', 'tests']) {
    const base = path.join(serverDir, src)
    if (!fs.existsSync(base)) continue
    walk(base).filter(f => f.endsWith('project.assets.json')).forEach(f => assetsFiles.push(f))
  }

  // libs: Map "pkgId/ver" -> { id, version, declared }
  const libs = new Map()
  for (const af of assetsFiles) {
    let json
    try { json = JSON.parse(fs.readFileSync(af, 'utf8')) } catch { continue }
    const lib = json?.libraries
    if (!lib) continue
    for (const [key, meta] of Object.entries(lib)) {
      if (meta?.type !== 'package') continue
      const slash = key.lastIndexOf('/')
      const id = key.slice(0, slash)
      const version = key.slice(slash + 1)
      const lower = (id + '/' + version).toLowerCase()
      if (!libs.has(lower)) libs.set(lower, { id, version, declared: null })
    }
  }

  // 从本地 NuGet 缓存读 nuspec 的 license 表达式（离线可靠）
  const nugetCache = path.join(os.homedir(), '.nuget', 'packages')
  const rows = []
  for (const { id, version } of libs.values()) {
    const lowerId = id.toLowerCase()
    const pkgCacheDir = path.join(nugetCache, lowerId, version)
    const nuspec = path.join(pkgCacheDir, `${lowerId}.nuspec`)
    let license = null
    if (fs.existsSync(nuspec)) {
      const xml = fs.readFileSync(nuspec, 'utf8')
      // 优先 <license type="expression">，其次 <licenseUrl>
      const expr = xml.match(/<license[^>]*>([^<]+)<\/license>/i)
      if (expr) {
        const raw = expr[1].trim().toLowerCase()
        if (raw === 'see license file' || raw === 'license.md' || raw.startsWith('license-files=')) license = null
        else license = expr[1].trim()
      }
      if (!license) {
        // type="file"：读包内 LICENSE 文件识别
        const fileM = xml.match(/<license type="file">([^<]+)<\/license>/i)
        if (fileM) {
          const licFile = path.join(pkgCacheDir, fileM[1].trim())
          if (fs.existsSync(licFile)) {
            const detected = detectLicenseFromText(fs.readFileSync(licFile, 'utf8'))
            if (detected) license = detected
          }
        }
      }
      if (!license) {
        const url = xml.match(/<licenseUrl[^>]*>([^<]+)<\/licenseUrl>/i)
        if (url && !/aka\.ms\/deprecateLicenseUrl/i.test(url[1])) license = url[1].trim().replace(/^https?:\/\//, '')
      }
    }
    rows.push({ ec: 'nuget', id, version, license, risk: classifyLicense(license) })
  }
  rows.sort((a, b) => a.id.localeCompare(b.id))
  return rows
}

// ---------------------------------------------------------------------------
// npm 端：pnpm-lock.yaml packages 段 -> node_modules/.pnpm package.json license
// ---------------------------------------------------------------------------
/**
 * 解析 pnpm store 内真实包目录名 → { id, version }；解析失败返回 null。
 *
 * 目录名形态（pnpm10）：
 *   - 普通包：'vue@3.5.43'
 *   - scope 包：'@antfu/eslint-config@7.7.3'
 *   - 带 peer 依赖后缀：'vue@3.5.43(sass@1.105.1)'（version 截到 '(' 即可）
 * 规则：匹配「可选的 @scope/ 前缀 + 包名 + @ + 以数字开头的版本号」
 */
function parseStoreDir(dirName) {
  const m = dirName.match(/^((?:@[^/@]+\/)?[^@]+)@(\d[^@()]*)/)
  if (!m) return null
  return { id: m[1], version: m[2] }
}

/**
 * 读取某个 npm 包的 license。
 * 优先真实 store 包（node_modules/.pnpm 内的 package.json）；其次顶层链接（node_modules/x/package.json）。
 */
function readPkgLicense(storeBase, pkgId, version) {
  // 1) 顶层直链（实际是符号链接到 .pnpm，package.json 可直接读）
  const top = path.join(storeBase, '..', pkgId, 'package.json')
  if (fs.existsSync(top)) {
    try {
      const pkg = JSON.parse(fs.readFileSync(top, 'utf8'))
      const lic = pickLicense(pkg)
      if (lic) return { license: lic, src: 'top-level' }
    } catch { /* 坏包就继续查 store */ }
  }
  // 2) .pnpm 真实包：虚拟存储目录命名约定 pnpm7+——
//    非 scope 包：'vue@3.5.43(peer...)'
//    scope 包  ：'@algolia+client-search@5.59.0(peer...)'（scope 名中分隔符为 '+'）
  const pnpmDir = path.join(storeBase, '.pnpm')
  if (fs.existsSync(pnpmDir)) {
    const dirKey = pkgId.startsWith('@')
      ? `${pkgId.replace('/', '+')}@${version}`
      : `${pkgId}@${version}`
    for (const ent of fs.readdirSync(pnpmDir)) {
      if (ent.startsWith(dirKey)) {
        // 真实包内 package.json（结构：.pnpm/<dirKey>(peer...)/node_modules/<pkgId>/package.json）
        const inner = path.join(pnpmDir, ent, 'node_modules', pkgId, 'package.json')
        if (fs.existsSync(inner)) {
          try {
            const pkg = JSON.parse(fs.readFileSync(inner, 'utf8'))
            const lic = pickLicense(pkg)
            if (lic) return { license: lic, src: 'store' }
          } catch { /* 继续 */ }
        }
        break
      }
    }
  }
  return { license: null, src: 'lock-only' }
}

function pickLicense(pkg) {
  if (typeof pkg.license === 'string') return pkg.license
  if (pkg.license?.type) return pkg.license.type
  if (Array.isArray(pkg.licenses)) return pkg.licenses.map(l => l.type).filter(Boolean).join(' | ')
  return null
}

function collectNpm() {
  const clientsDir = path.join(root, 'clients')
  if (!fs.existsSync(clientsDir)) return []
  const rows = []

  for (const client of fs.readdirSync(clientsDir)) {
    const lockPath = path.join(clientsDir, client, 'pnpm-lock.yaml')
    if (!fs.existsSync(lockPath)) continue

    // 提取 packages: 段下的键（两级缩进）：形如 'vue@3.5.43': 或 "@antfu/eslint-config@7.7.3":
    // 注意：必须按「行号」定位 packages: 段头，再切到下一个顶层键（如 snapshots:）为止；
    //       不可用 content.indexOf('packages:') 的字符下标直接当作行下标去 slice，否则会错位丢包。
    const content = fs.readFileSync(lockPath, 'utf8')
    const lines = content.split('\n')
    const startIdx = lines.findIndex(l => /^packages:\s*$/.test(l))
    if (startIdx === -1) continue
    const nextTop = lines.findIndex((l, i) => i > startIdx && /^\S/.test(l))
    const inPackages = lines.slice(startIdx + 1, nextTop === -1 ? undefined : nextTop)
    const keys = []
    for (const line of inPackages) {
      const m = line.match(/^ {2}(['"]?)(.+?)\1:$/)
      if (m) {
        const key = m[2].trim()
        // 兼容 'link:' / 'file:' / 'workspace:' 与纯『http://』 等特殊键，只留普通 npm 包（pkg@ver）
        if (key.includes('@') && !/^(link|file|workspace|http):/.test(key)) keys.push(key)
      }
    }

    // store 根 = clients/<client>/node_modules（.pnpm 位于其下）
    const storeBase = path.join(clientsDir, client, 'node_modules')

    for (const key of keys) {
      const parsed = parseStoreDir(key.trim().replace(/^['"]|['"]$/g, ''))
      if (!parsed) continue
      const { license, src } = readPkgLicense(storeBase, parsed.id, parsed.version)
      rows.push({
        ec: 'npm',
        id: parsed.id,
        version: parsed.version,
        license,
        risk: classifyLicense(license),
        src,
      })
    }
  }
  // 按包名去重（同 id 多版本时保留首个即可，台账聚焦“存在性”与风险）
  const seen = new Set()
  const uniq = rows.filter(r => {
    const k = `${r.ec}:${r.id}`
    if (seen.has(k)) return false
    seen.add(k)
    return true
  })
  uniq.sort((a, b) => a.id.localeCompare(b.id))
  return uniq
}

// ---------------------------------------------------------------------------
// 台账生成
// ---------------------------------------------------------------------------
function buildReport(rows) {
  const strong = rows.filter(r => r.risk === 'strong')
  const weak = rows.filter(r => r.risk === 'weak')
  const unknown = rows.filter(r => r.risk === 'unknown')
  const permissive = rows.filter(r => r.risk === 'permissive')
  const nugetTotal = rows.filter(r => r.ec === 'nuget').length
  const npmTotal = rows.filter(r => r.ec === 'npm').length
  const now = new Date().toISOString().slice(0, 10)

  const L = []
  L.push(`# NEAT 依赖许可证台账`)
  L.push(``)
  L.push(`> 生成时间：${now}（脚本：\`scripts/compliance/scan-licenses.mjs\`，可重复执行）`)
  L.push(`> 范围：后端 NuGet（含传递依赖）${nugetTotal} + 前端 npm ${npmTotal} = **${rows.length}** 个包`)
  L.push(``)
  L.push(`## 汇总`)
  L.push(``)
  L.push(`| 风险等级 | 数量 | 说明 |`)
  L.push(`| :-- | --: | :-- |`)
  L.push(`| 🔴 强传染性 (GPL/AGPL/SSPL) | ${strong.length} | 必须逐个确认处置（见下） |`)
  L.push(`| 🟡 弱 Copyleft (LGPL/MPL/EPL/CDDL/OSL) | ${weak.length} | 文件级/模块级传染，分发需保留声明 |`)
  L.push(`| 🟢 宽松 (MIT/Apache/BSD/ISC 等) | ${permissive.length} | 与 MIT 分发兼容 |`)
  L.push(`| ⚪ 未知/未声明 | ${unknown.length} | 需人工核实源仓库 LICENSE |`)
  L.push(``)

  if (strong.length) {
    L.push(`## 🔴 强传染性依赖（需处置）`)
    L.push(``)
    L.push(`| 生态 | 包 | 版本 | 许可证 |`)
    L.push(`| :-- | :-- | :-- | :-- |`)
    for (const r of strong) L.push(`| ${r.ec} | ${r.id} | ${r.version} | ${r.license ?? '未知'} |`)
    L.push(``)
  }
  if (unknown.length) {
    L.push(`## ⚪ 许可证未声明（待人工核实）`)
    L.push(``)
    L.push(`| 生态 | 包 | 版本 | 说明 |`)
    L.push(`| :-- | :-- | :-- | :-- |`)
    for (const r of unknown) L.push(`| ${r.ec} | ${r.id} | ${r.version} | ${r.src === 'lock-only' ? '本机未安装，未读到 package.json' : '本地无 license 字段，查源仓库'} |`)
    L.push(``)
  }

  L.push(`## 全量清单`)
  L.push(``)
  L.push(`| 生态 | 包 | 版本 | 许可证 | 风险 |`)
  L.push(`| :-- | :-- | :-- | :-- | :-- |`)
  const riskLabel = { strong: '🔴', weak: '🟡', permissive: '🟢', unknown: '⚪' }
  for (const r of rows) L.push(`| ${r.ec} | ${r.id} | ${r.version} | ${r.license ?? '未声明'} | ${riskLabel[r.risk]} |`)
  L.push(``)
  return L.join('\n')
}

// ---------------------------------------------------------------------------
// 执行
// ---------------------------------------------------------------------------
const rows = [...collectNuGet(), ...collectNpm()]
const report = buildReport(rows)
if (outFile) {
  const abs = path.resolve(outFile)
  fs.mkdirSync(path.dirname(abs), { recursive: true })
  fs.writeFileSync(abs, report, 'utf8')
  console.log(`已写入台账：${abs}`)
} else {
  console.log(report)
}

const strong = rows.filter(r => r.risk === 'strong')
process.exit(strong.length ? 2 : 0)
