import fs from 'node:fs'
import path from 'node:path'

/**
 * 文档文件名批量去数字前缀（一次性迁移辅助脚本）
 *
 * 用途：递归扫描目标目录，去掉文件名/目录名开头的数字前缀（如 `01-intro.md` → `intro.md`、
 *       `02_setup/` → `setup/`），并可导出 rename-map.json 供 fix-links.mjs 修正链接。
 *
 * 运行位置：本地一次性执行（非构建期、非服务器运行），属于历史文档重构的辅助工具。
 *
 * 用法：node scripts/docs/standardize-filenames.mjs [目标目录] [--dry-run]
 *   - 目标目录默认 ../modules，是「相对当前工作目录(CWD)」解析的历史路径；
 *     当前仓库文档模块位于 clients/docs/modules，建议显式传入该目录。
 *   - --dry-run：只打印将发生的重命名，不落盘（建议先跑一次确认）。
 *
 * 安全性：采用后序遍历（先处理子项再重命名父目录）；目标名已存在时跳过，不覆盖。
 */

// 目标目录与运行模式（由命令行参数解析）
const TARGET_DIR = path.resolve(process.argv[2] || '../modules')
const DRY_RUN = process.argv.includes('--dry-run')

console.log(`Scanning directory: ${TARGET_DIR}`)
console.log(`Mode: ${DRY_RUN ? 'DRY RUN' : 'EXECUTE'}`)

// 统计计数与重命名记录（记录用于后续生成 rename-map.json）
let renamedCount = 0
let skippedCount = 0
let errorsCount = 0
const renames = []

/**
 * 判断是否需要重命名：文件名以 1 个及以上数字开头，后跟 - _ 或 . 分隔符。
 * 例：01-intro.md、02_setup.md、1.introduction.md 需处理；intro.md 不处理。
 */
function shouldRename(name) {
  return /^\d+[-_.]/.test(name)
}

/** 生成新名：去掉开头的数字与分隔符 */
function getNewName(name) {
  return name.replace(/^\d+[-_.]/, '')
}

/**
 * 递归处理目录（后序遍历）。
 * 先递归子目录、再重命名当前层的文件、最后重命名子目录本身，
 * 保证「先改内容、后改容器」，避免父目录改名后子路径失效。
 */
function processDirectory(dir) {
  let items
  try {
    items = fs.readdirSync(dir, { withFileTypes: true })
  } catch (err) {
    console.error(`Error reading directory ${dir}:`, err)
    errorsCount++
    return
  }

  // 拆分文件与子目录，便于按序处理
  const files = items.filter(i => i.isFile())
  const subdirs = items.filter(i => i.isDirectory())

  // 1. 先递归进入子目录（此时父目录名尚未变动，路径稳定）
  for (const subdir of subdirs) {
    processDirectory(path.join(dir, subdir.name))
  }

  // 2. 重命名当前目录下的文件
  for (const file of files) {
    const oldName = file.name
    if (shouldRename(oldName)) {
      const newName = getNewName(oldName)
      if (!newName) {
        console.warn(`Skipping ${oldName}: New name would be empty.`)
        skippedCount++
        continue
      }

      const oldPath = path.join(dir, oldName)
      const newPath = path.join(dir, newName)

      // 目标已存在则跳过，绝不覆盖既有文件
      if (fs.existsSync(newPath)) {
        console.warn(`Skipping ${oldName} -> ${newName}: Target exists.`)
        skippedCount++
        continue
      }

      console.log(`[FILE] ${oldName} -> ${newName}`)
      if (!DRY_RUN) {
        try {
          fs.renameSync(oldPath, newPath)
          renames.push({ oldPath, newPath, oldName, newName, type: 'file' })
          renamedCount++
        } catch (err) {
          console.error(`Failed to rename ${oldPath}:`, err)
          errorsCount++
        }
      }
    }
  }

  // 3. 最后重命名子目录本身
  //    此时子目录内容已处理完毕，且 subdir.name 仍为改动前的名称，可安全改名
  for (const subdir of subdirs) {
    const oldName = subdir.name
    if (shouldRename(oldName)) {
      const newName = getNewName(oldName)
      if (!newName) {
        console.warn(`Skipping dir ${oldName}: New name would be empty.`)
        skippedCount++
        continue
      }

      const oldPath = path.join(dir, oldName)
      const newPath = path.join(dir, newName)

      if (fs.existsSync(newPath)) {
        console.warn(`Skipping dir ${oldName} -> ${newName}: Target exists.`)
        skippedCount++
        continue
      }

      console.log(`[DIR ] ${oldName} -> ${newName}`)
      if (!DRY_RUN) {
        try {
          fs.renameSync(oldPath, newPath)
          renames.push({ oldPath, newPath, oldName, newName, type: 'dir' })
          renamedCount++
        } catch (err) {
          console.error(`Failed to rename ${oldPath}:`, err)
          errorsCount++
        }
      }
    }
  }
}

// 执行入口：异常不中断退出码语义，仅打印致命错误
try {
  processDirectory(TARGET_DIR)
} catch (err) {
  console.error('Fatal error:', err)
}

console.log('--- Summary ---')
console.log(`Renamed: ${renamedCount}`)
console.log(`Skipped: ${skippedCount}`)
console.log(`Errors:  ${errorsCount}`)

// 正式执行且有重命名时，导出映射文件供 fix-links.mjs 使用
if (!DRY_RUN && renames.length > 0) {
  const mapFile = path.resolve(TARGET_DIR, 'rename-map.json')
  fs.writeFileSync(mapFile, JSON.stringify(renames, null, 2))
  console.log(`Rename map saved to ${mapFile}`)
}