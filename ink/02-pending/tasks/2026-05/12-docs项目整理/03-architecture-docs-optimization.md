# 架构文档优化与规范整理方案

## 1. 目标
1.  **修复链接断裂**: 修正 `architecture` 模块下因目录重命名（移除数字前缀）导致的 Markdown 链接失效问题。
2.  **规范化命名**: 确保所有目录和文件遵循“物理路径英文、显示标题中文”的原则。
3.  **更新规范文档**: 修正 `documentation-guidelines.md` 中的过时信息，使其与当前的 VitePress 自动化侧边栏方案保持一致。

## 2. 现状分析
- **物理结构**: `clients/docs/architecture/data-access/` 下的子目录已成功移除数字前缀（如 `01-architecture` -> `architecture`）。
- **链接问题**: `data-access/index.md` 仍引用旧的数字前缀路径（如 `[架构设计](01-architecture/)`），导致链接失效。
- **规范文档**: 
    - 仍包含“图片资源应存放在 `docs/public/assets`”等可能过时的建议（VitePress 推荐相对路径或 `public` 根目录）。
    - 需明确“不推荐物理目录带序号”的规则。

## 3. 执行计划

### 3.1 修复 `architecture` 模块
- **修正 `architecture/data-access/index.md`**:
    - `01-architecture/` -> `architecture/`
    - `02-data-permission/` -> `data-permission/`
    - `03-seed-data/` -> `seed-data/`
    - `04-migration/` -> `migration/`
    - `06-read-write-splitting/` -> `read-write-splitting/`
    - `07-multi-database/` -> `multi-database/`
- **检查并修正子目录 `index.md`**: 确保 `title` 字段为中文，且内容链接正确。

### 3.2 优化 `documentation-guidelines.md`
- **更新目录命名规范**: 强调禁止物理目录带序号，推荐使用 `order` 字段排序。
- **更新图片引用规范**: 推荐使用相对路径引用图片（`./assets/image.png`），或 `public` 目录绝对路径。
- **更新侧边栏生成说明**: 提及当前项目使用 `config.mjs` 脚本动态生成侧边栏，无需手动维护 `sidebar` 配置。

## 4. 验证
- 确认所有链接点击可跳转。
- 确认 VitePress 侧边栏显示正常的中文标题且排序正确。
