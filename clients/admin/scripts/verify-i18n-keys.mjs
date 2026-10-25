import { Buffer } from 'node:buffer'
/**
 * 键集一致性校验：zh-CN 与 en-US 全部 locale 模块的叶子 key 必须完全一致。
 *
 * 用法：pnpm verify:i18n（在 clients/admin 下执行）
 *
 * 背景：i18n 顶层命名空间由模块文件名决定（locales/index.ts 用 import.meta.glob 自动装载），
 * 切到 en-US 时若某模块 zh/en 键集不一致，界面会渲染成 key 字面量或显示缺项，
 * 且构建不报错。本脚本作为提交门禁（lint-staged）与 CI 的一环，兜住这类问题。
 *
 * 校验维度：
 *   1. zh-CN 与 en-US 的 common.ts + modules/*.ts —— 逐文件比对叶子 key 集合（缺/多即失败）；
 *   2. 模块文件名集合一致（新增/删除模块时必须同时维护两个语言包）。
 */
import { readdirSync, readFileSync, statSync } from 'node:fs'
import { dirname, join, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import ts from 'typescript'

const adminRoot = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const localeRoot = join(adminRoot, 'src', 'locales')
const LANGS = ['zh-CN', 'en-US']

function fileExists(p) {
  try {
    return statSync(p).isFile() || statSync(p).isDirectory()
  }
  catch {
    return false
  }
}

/** 递归收集对象的叶子 key（值非纯对象即叶子；数组按叶子处理） */
function flattenLeafKeys(obj, prefix = '') {
  const keys = new Set()
  for (const [k, v] of Object.entries(obj)) {
    const key = prefix ? `${prefix}.${k}` : k
    if (v && typeof v === 'object' && !Array.isArray(v)) {
      flattenLeafKeys(v, key).forEach(x => keys.add(x))
    }
    else {
      keys.add(key)
    }
  }
  return keys
}

/** 将 locale 模块 TS 源码转译为 ESM 后动态 import，取 default 导出对象（模块均为 export default {...}，无相对依赖） */
async function loadModuleObject(source, fileName) {
  const { outputText } = ts.transpileModule(source, {
    compilerOptions: {
      module: ts.ModuleKind.ESNext,
      target: ts.ScriptTarget.ESNext,
    },
    fileName,
  })
  const url = `data:text/javascript;base64,${Buffer.from(outputText).toString('base64')}`
  const mod = await import(url)
  return mod.default ?? {}
}

/** 读某语言的模块清单（common + modules/*.ts） */
function listModuleFiles(langRoot) {
  const roots = []
  const commonFile = join(langRoot, 'common.ts')
  if (fileExists(commonFile)) 
roots.push('common.ts')
  const moduleDir = join(langRoot, 'modules')
  if (fileExists(moduleDir)) {
    readdirSync(moduleDir)
      .filter(f => f.endsWith('.ts'))
      .sort()
      .forEach(f => roots.push(`modules/${f}`))
  }
  return roots
}

let failed = false

/** 加载 { lang: { file: Set<leafKeys> } } */
const bundles = {}
for (const lang of LANGS) {
  const langRoot = join(localeRoot, lang)
  const files = listModuleFiles(langRoot)
  bundles[lang] = {}
  for (const rel of files) {
    const source = readFileSync(join(langRoot, rel), 'utf8')
    const obj = await loadModuleObject(source, rel)
    bundles[lang][rel] = flattenLeafKeys(obj)
  }
}

// 1. 模块文件集合一致性
const fileSets = LANGS.map(lang => new Set(Object.keys(bundles[lang])))
for (const lang of LANGS) {
  for (const rel of fileSets[0]) {
    if (!fileSets[1].has(rel)) {
      failed = true
      console.log(`[缺模块] ${lang} 缺失语言包文件: ${rel}`)
    }
  }
}

// 2. 逐文件叶子 key 一致性
for (const rel of Object.keys(bundles[LANGS[0]])) {
  if (!bundles[LANGS[1]][rel]) 
continue
  const zhKeys = bundles['zh-CN'][rel]
  const enKeys = bundles['en-US'][rel]
  const missingInEn = [...zhKeys].filter(k => !enKeys.has(k))
  const missingInZh = [...enKeys].filter(k => !zhKeys.has(k))
  if (missingInEn.length) {
    failed = true
    console.log(`[en-US 缺 key] ${rel}:\n  ${missingInEn.join('\n  ')}`)
  }
  if (missingInZh.length) {
    failed = true
    console.log(`[zh-CN 缺 key] ${rel}:\n  ${missingInZh.join('\n  ')}`)
  }
}

const totalFiles = Object.keys(bundles['zh-CN']).length
console.log(`i18n 键集校验：${totalFiles} 个模块文件 / ${LANGS.join(', ')}`)

if (failed) {
  console.error('❌ 键集不一致，请先在两个语言包同步 key 后再提交。')
  process.exit(1)
}
console.log('✅ zh-CN 与 en-US 键集完全一致。')
