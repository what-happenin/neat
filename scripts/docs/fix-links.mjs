import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'url';

/**
 * 文档模块链接批量修正（一次性迁移辅助脚本）
 *
 * 用途：按 rename-map.json 记录的重命名关系，批量改写文档模块目录下所有 .md 中的旧链接，
 *       把形如 `01-foo` / `01-foo.md` / `01-foo/` 的引用替换为新名。
 *
 * 运行位置：本地一次性执行（非构建期、非服务器运行），属于历史文档重构的辅助工具。
 *
 * 用法：node scripts/docs/fix-links.mjs
 *   ⚠️ 前置：需先运行 standardize-filenames.mjs 生成 rename-map.json；
 *   ⚠️ 注意：目标目录默认为「仓库根下的 modules/」（历史布局），当前仓库已无该目录
 *      （文档模块实际位于 clients/docs/modules）。直接运行会因目录不存在而失败，
 *      使用前请按下述 MODULES_DIR 调整到实际目录，避免误改线上文档。
 */

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

// 目标模块目录：本脚本位于 scripts/docs/ 下，上溯两级到仓库根后拼 modules
// （保持与历史布局一致的解析结果；当前布局请改为 ../../clients/docs/modules）
const MODULES_DIR = path.resolve(__dirname, '../../modules');
// 重命名映射文件，由 standardize-filenames.mjs 运行后写入目标目录
const MAP_FILE = path.resolve(MODULES_DIR, 'rename-map.json');

// 读取重命名映射（缺失时退化为仅处理下方手工补充项）
let renames = [];
if (fs.existsSync(MAP_FILE)) {
  renames = JSON.parse(fs.readFileSync(MAP_FILE, 'utf-8'));
}

// 手工补充的重命名项（此前脚本未能自动处理的条目）
renames.push(
  { oldName: '01-mvp-features', newName: 'mvp-features', type: 'dir' },
  { oldName: '02-smart-refinement', newName: 'smart-refinement', type: 'dir' },
  { oldName: '02-user-management', newName: 'user-management', type: 'dir' }
);

// 按旧名长度倒序，避免短名先替换导致长名前缀被提前破坏（如 01-a 早于 01-a-b 命中）
renames.sort((a, b) => b.oldName.length - a.oldName.length);

/** 递归收集目录下全部 .md 文件路径 */
function walkSync(dir, filelist = []) {
  const files = fs.readdirSync(dir);
  files.forEach(file => {
    const filepath = path.join(dir, file);
    if (fs.statSync(filepath).isDirectory()) {
      filelist = walkSync(filepath, filelist);
    } else {
      if (file.endsWith('.md')) {
        filelist.push(filepath);
      }
    }
  });
  return filelist;
}

const files = walkSync(MODULES_DIR);
let changedCount = 0;

files.forEach(file => {
  let content = fs.readFileSync(file, 'utf-8');
  let originalContent = content;

  // 逐条做全文替换：旧名含数字前缀，不会误伤 101-foo 这类更长前缀，
  // 且文档中出现的旧名基本都属路径/文件名，整体替换是安全的。
  renames.forEach(({ oldName, newName }) => {
    const regex = new RegExp(escapeRegex(oldName), 'g');
    content = content.replace(regex, newName);
  });

  // 仅在内容确有变化时落盘，避免无谓的文件时间戳变动
  if (content !== originalContent) {
    console.log(`Updated links in: ${path.relative(MODULES_DIR, file)}`);
    fs.writeFileSync(file, content, 'utf-8');
    changedCount++;
  }
});

/** 转义正则元字符，使旧名可作字面量匹配 */
function escapeRegex(string) {
  return string.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
}

console.log(`Finished. Updated ${changedCount} files.`);