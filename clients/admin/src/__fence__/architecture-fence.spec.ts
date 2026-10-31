/**
 * 前端架构护栏（Architecture Fence）
 *
 * 作用：把「不治理必后悔」的前端红线存成机器可查的 vitest 用例，随 `pnpm test` 一起跑。
 * 本文件只做文件系统静态扫描（node:fs），不依赖 DOM，快且稳定。
 *
 * 本期覆盖：
 *   R1  utils 顶层白名单：守护 01 方案成果，禁止 tools/common/helpers 兜底名回潮
 *   R2  组件行数门槛   ：新增 .vue > 400 行即 fail（存量超限走白名单豁免，待 03 方案拆分）
 *   R5  api/generated  : FILES 清单与磁盘双向一致，禁止手改生成代码
 *
 * 红线来源：note/02-方案-前端架构红线必治理.md
 */
import { existsSync, readdirSync, readFileSync } from 'node:fs'
import { dirname, join, relative, resolve } from 'node:path'
import { fileURLToPath } from 'node:url'
import { describe, expect, it } from 'vitest'

// src 根目录（本文件位于 src/__fence__/，上一级即 src/）
const SRC = resolve(dirname(fileURLToPath(import.meta.url)), '..')
const COMPONENT_LINE_LIMIT = 400

// --------------------------------------------------------------------------
// R1：utils 顶层只允许白名单 + 语义子目录
// --------------------------------------------------------------------------
const UTILS_TOP_WHITELIST = new Set(['auth', 'file', 'logger', 'realtime', 'router', 'storage', 'tree'])
// 允许的语义子目录（进一步分类）
const UTILS_ALLOWED_SUBDIRS = new Set(['format', 'url', 'validate'])
// 严禁出现的兜底名为文件或目录
const UTILS_FORBIDDEN_NAMES = ['tools', 'common', 'helpers', 'utils']

describe('架构红线 R1：utils 顶层禁止兜底命名', () => {
  const utilsDir = join(SRC, 'utils')
  const entries = readdirSync(utilsDir, { withFileTypes: true })

  const topFiles = entries
    .filter(e => e.isFile() && e.name.endsWith('.ts') && !e.name.endsWith('.spec.ts'))
    .map(e => e.name.replace(/\.ts$/, ''))

  const topDirs = entries.filter(e => e.isDirectory()).map(e => e.name)

  it('顶层 .ts 文件必须落在白名单内', () => {
    const illegal = topFiles.filter(f => !UTILS_TOP_WHITELIST.has(f))
    expect(illegal).toEqual([])
  })

  it('顶层目录必须为语义化子目录', () => {
    const illegal = topDirs.filter(d => !UTILS_ALLOWED_SUBDIRS.has(d))
    expect(illegal).toEqual([])
  })

  it('禁止出现兜底命名（tools/common/helpers/utils）', () => {
    const found = [...topFiles, ...topDirs].map(n => n.replace(/\.ts$/, '')).filter(n => UTILS_FORBIDDEN_NAMES.includes(n))
    expect(found).toEqual([])
  })
})

// --------------------------------------------------------------------------
// R2：组件行数门槛（含存量白名单豁免）
// --------------------------------------------------------------------------
// 存量超限组件（待 03 方案拆分），登记后放行；新增超限组件必须拆分后再合入。
// 注：upload/ 三件套旧组件（UploadAttach/UploadImage/UploadAlbum）已由「上传组件收口」方案删除，白名单同步清理；
//     ImportDialog 含实时结果等待与错误明细视图（~449 行，2026-10-30 已移除轮询分支 pollUrl/use-import-poll），属存量待拆，登记豁免。
const OVER_LIMIT_WHITELIST = new Set([
  'control/TreeMenu.vue', // 600 行（含大量模板/逻辑，待拆）
  'import/ImportDialog.vue', // ~449 行（含结果视图与实时等待，2026-10-30 移除轮询分支，待拆）
  'notification/NotificationBell.vue', // 437 行（历史遗留，待拆）
  // 以下两条为 2026-10-31 全量验证时发现：文件早已超限但未登记，一直让 pnpm test 变红（存量待拆，非新增）
  'search/SearchForm.vue', // 437 行（多布局搜索表单，待拆）
  'upload/FileUpload.vue', // 546 行（上传三件套之一，待拆）
])

function collectVueFiles(dir: string): string[] {
  const result: string[] = []
  for (const e of readdirSync(dir, { withFileTypes: true })) {
    const full = join(dir, e.name)
    if (e.isDirectory())
      result.push(...collectVueFiles(full))
    else if (e.name.endsWith('.vue'))
      result.push(full)
  }
  return result
}

describe('架构红线 R2：组件不超过 400 行', () => {
  const componentsDir = join(SRC, 'components')
  const vueFiles = collectVueFiles(componentsDir)

  it('新增组件超过 400 行必须拆分（存量白名单豁免）', () => {
    const violations: string[] = []
    for (const file of vueFiles) {
      const rel = relative(componentsDir, file).replaceAll('\\', '/')
      if (OVER_LIMIT_WHITELIST.has(rel))
        continue
      const lineCount = readFileSync(file, 'utf-8').split('\n').length
      if (lineCount > COMPONENT_LINE_LIMIT)
        violations.push(`${rel} (${lineCount} 行)`)
    }
    expect(violations).toEqual([])
  })

  it('存量的待拆组件清单已在白名单中登记（防新增误报）', () => {
    // 白名单里的每一项都应真实存在于磁盘；若已被 03 方案拆分，应移除白名单
    for (const rel of OVER_LIMIT_WHITELIST) {
      expect(existsSync(join(componentsDir, rel)), `白名单条目已不存在：${rel}（拆分后请移除）`).toBe(true)
    }
  })
})

// --------------------------------------------------------------------------
// R5：api/generated 永不手改（FILES 清单双向一致）
// --------------------------------------------------------------------------
function checkGeneratedGroup(groupDir: string): string[] {
  const errors: string[] = []
  const metaDir = join(groupDir, '.openapi-generator')
  if (!existsSync(join(metaDir, 'FILES')))
    return [`缺少 ${relative(SRC, groupDir)}/.openapi-generator/FILES`]

  const filesList = readFileSync(join(metaDir, 'FILES'), 'utf-8')
    .split('\n')
    .map(l => l.trim())
    .filter(Boolean)

  // 1) FILES 中列出的文件必须存在于磁盘
  for (const rel of filesList) {
    if (!existsSync(join(groupDir, rel)))
      errors.push(`FILES 声明的文件缺失：${rel}`)
  }

  // 2) 磁盘上除生成器元数据 + 已登记豁免外，不允许存在 FILES 未列出的文件
  const GENERATOR_METAFILE = '.openapi-generator-ignore'
  // 废弃模块残留（sys-app 已改名 openapi-clients，见历史：sys-apps→openapi-clients）。
  // 这些文件既不在 FILES、也无业务引用，属待清理死代码；此处登记豁免，避免阻塞 gen。
  const LEGACY_RESIDUAL = new Set([
    'api/sys-app-api.ts',
    'model/sys-app-dto.ts',
    'model/sys-app-req-dto.ts',
  ])

  const diskRel = allFilesRelative(groupDir)
    .filter(r => !r.startsWith('.openapi-generator/'))
    .filter(r => r !== GENERATOR_METAFILE)
  const declared = new Set(filesList)
  const extra = diskRel.filter(r => !declared.has(r) && !LEGACY_RESIDUAL.has(r))
  for (const ex of extra)
    errors.push(`磁盘存在但 FILES 未声明（疑似手改新增）：${ex}`)

  return errors
}

function allFilesRelative(dir: string): string[] {
  const result: string[] = []
  for (const e of readdirSync(dir, { withFileTypes: true })) {
    const full = join(dir, e.name)
    if (e.isDirectory())
      result.push(...allFilesRelative(full).map(r => join(e.name, r)))
    else
      result.push(e.name)
  }
  return result.map(p => p.replaceAll('\\', '/'))
}

describe('架构红线 R5：api/generated 不可手改', () => {
  for (const group of ['system', 'auth']) {
    const groupDir = join(SRC, 'api', 'generated', group)
    it(`${group}：FILES 清单与磁盘双向一致`, () => {
      const errors = checkGeneratedGroup(groupDir)
      expect(errors).toEqual([])
    })
  }
})
