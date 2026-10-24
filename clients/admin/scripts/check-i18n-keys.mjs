// 静态校验：页面里用到的 i18n key 是否都能在对应的 locales 模块中解析到。
// 用法：node scripts/check-i18n-keys.mjs   （在 clients/admin 下执行）
// 背景：i18n 的顶层命名空间由模块文件名决定（locales/index.js 用 import.meta.glob 自动装载），
//       因此模块改名/漏改引用时构建不会报错，只会在界面上显示成 key 字面量。此脚本用于兜住这类问题。
import { readdirSync, readFileSync, statSync } from 'node:fs'
import { dirname, join, resolve } from 'node:path'
import { fileURLToPath, pathToFileURL } from 'node:url'

const adminRoot = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const srcRoot = join(adminRoot, 'src')
const modulesDir = join(srcRoot, 'locales/zh-CN/modules')

function walk(dir) {
  return readdirSync(dir).flatMap((name) => {
    const p = join(dir, name)
    return statSync(p).isDirectory() ? walk(p) : [p]
  })
}

const namespaces = {}
for (const file of readdirSync(modulesDir).filter(f => f.endsWith('.js'))) {
  const ns = file.replace(/\.js$/, '')
  const mod = await import(pathToFileURL(join(modulesDir, file)).href)
  const keys = new Set()
  const flatten = (obj, prefix) => {
    for (const [k, v] of Object.entries(obj)) {
      const key = prefix ? `${prefix}.${k}` : k
      if (v && typeof v === 'object') { flatten(v, key) }
      else { keys.add(key) }
    }
  }
  flatten(mod.default ?? {}, '')
  namespaces[ns] = keys
}

const known = Object.keys(namespaces).join('|')
const re = new RegExp(`[.$]t\\('(${known})\\.([\\w.]+)'\\)`, 'g')

let used = 0
let missing = 0
for (const file of walk(srcRoot)) {
  if (!file.endsWith('.vue') && !file.endsWith('.js')) { continue }
  if (file.includes('api/generated') || file.includes('api\\generated')) { continue }
  const text = readFileSync(file, 'utf8')
  for (const m of text.matchAll(re)) {
    used++
    if (!namespaces[m[1]].has(m[2])) {
      missing++
      console.log(`缺 key: ${m[1]}.${m[2]}  <-  ${file.replace(srcRoot, 'src')}`)
    }
  }
}

console.log(`i18n 命名空间: ${known}`)
console.log(`检查引用 ${used} 处，缺失 ${missing} 处`)
process.exitCode = missing > 0 ? 1 : 0
