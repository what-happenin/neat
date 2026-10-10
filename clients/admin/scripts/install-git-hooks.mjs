/**
 * 安装 Git 提交钩子（husky 注册器）——由 package.json 的 prepare 脚本调用。
 *
 * 为什么需要这个包装脚本，而不是直接写 `"prepare": "husky"`：
 *   husky v9 的安装器有两条硬约束（见 node_modules/husky/index.js）：
 *     1. 必须在**含 .git 的仓库根目录**执行，否则直接返回 ".git can't be found"（什么都不做）；
 *     2. hooks 目录参数是**相对仓库根的路径，且不允许包含 ".."**。
 *   本仓库是「一个 git 仓库 + 多个前端包」的结构（clients/admin、clients/docs），
 *   husky 配置刻意放在 clients/admin 下（不在仓库根新建 package.json / .husky），
 *   因此 prepare 必须：切到仓库根 → 用 `clients/admin/.husky` 这个相对路径注册。
 *   而 `cd ../..` 在各种 Windows shell 下并不可靠（实测在 pnpm 的 cmd 环境里未生效），
 *   故改用 Node 计算绝对路径，跨平台一致。
 *
 * 用法：pnpm install 时自动执行；也可手动 `pnpm run prepare` 重新接线。
 * 幂等：重复执行只会重写 .husky/_ 下的分发器，不会动你写在 .husky/ 下的钩子。
 */

import { execFileSync, execSync } from 'node:child_process'
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

/** 本文件位于 <包目录>/scripts/，上溯一级即包目录（clients/admin）。 */
const packageDir = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')

/** 纯提示用途：让 prepare 的输出能自解释。 */
const log = message => console.log(`[git-hooks] ${message}`)

/** husky 可执行文件所在目录：跨平台由 PATH 解析（Windows 命中 husky.CMD，Linux 命中 shell 包装）。 */
const huskyBinDir = path.join(packageDir, 'node_modules', '.bin', 'husky')

// 依赖尚未安装时（例如只跑了 `pnpm install --ignore-scripts`），静默跳过：
// 让安装流程不被中断，同时给出可执行的补救命令。
if (!fs.existsSync(huskyBinDir) && !fs.existsSync(`${huskyBinDir}.CMD`)) {
  log('未找到 husky（依赖可能尚未安装），已跳过钩子注册。可稍后手动执行：pnpm run prepare')
  process.exit(0)
}

/** 仓库根：husky 硬性要求在这里执行。 */
/**
 * 在非 git 仓库（如 Docker 构建上下文，源码被 COPY 且无 .git 目录）中应优雅跳过，
 *  否则 git rev-parse 抛异常会中断 pnpm install，导致前端镜像构建失败。
 */
let repoRoot
try {
  repoRoot = execFileSync('git', ['rev-parse', '--show-toplevel'], { cwd: packageDir })
    .toString()
    .trim()
}
 catch {
  log('当前目录不是 git 仓库（常见于 Docker 构建环境），跳过 git 钩子注册。')
  process.exit(0)
}

/** 传给 husky 的 hooks 目录：相对仓库根、正斜杠、不含 ".."。 */
const huskyDir = path.relative(repoRoot, path.join(packageDir, '.husky')).split(path.sep).join('/')

if (huskyDir.startsWith('..')) {
  // 说明 .husky 不在仓库内（例如包被复制到别处），这种结构 husky 无法注册。
  throw new Error(`[git-hooks] .husky 不在 git 仓库内，无法注册钩子：${huskyDir}`)
}

log(`仓库根：${repoRoot}`)
log(`hooks 目录：${huskyDir}`)

execSync(`husky "${huskyDir}"`, {
  cwd: repoRoot, // 关键：必须在仓库根执行
  stdio: 'inherit',
  env: {
    ...process.env,
    // 把本包的 .bin 前置，确保解析到 clients/admin 自己的 husky，而不是全局或其他包的版本
    PATH: `${path.join(packageDir, 'node_modules', '.bin')}${path.delimiter}${process.env.PATH ?? ''}`,
  },
})

log('钩子注册完成：core.hooksPath 已指向 上述 hooks 目录/_')
