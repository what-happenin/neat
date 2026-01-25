# 文档整理进度报告与后续建议 (Progress Report)

## 1. 任务执行概览
截至目前，我们已完成文档项目的核心重构与业务模块回归。主要工作集中在目录结构标准化、导航修复以及核心业务模块（Identity, System, DataOrg）的迁移与清洗。

## 2. 已完成事项 (Completed)

### 2.1 基础设施与配置
- [x] **目录结构初始化**: 建立了 `archive` (归档) 和 `modules` (业务模块) 标准目录。
- [x] **导航修复**: 
  - 修正了 `.vitepress/config.mjs` 中的 `nav` 配置。
  - 首页 `index.md` 链接已更新，"组件指南" 更名为 "开发指南"。
  - 启用了本地搜索 (`provider: 'local'`)。

### 2.2 业务模块回归与清洗
- [x] **Identity (身份认证)**: 完整迁移至 `docs/modules/identity`。
- [x] **System (系统管理)**: 
  - 完整迁移至 `docs/modules/system`。
  - **文件名修复**: 将包含中文的文件名批量重命名为 `kebab-case` (如 `01-development-guide.md`)。
- [x] **DataOrg (数据组织)**:
  - 完整迁移至 `docs/modules/data-org`。
  - **深度清洗**: 
    - 归档了大量过程性文档（Issues, 测试文件, 提示词记录）至 `docs/archive`。
    - 重构了目录结构 (`02-smart-refinement` 下的子目录全英文标准化)。
    - 修复了所有 `index.md` 的链接引索。

### 2.3 废弃资源处理
- [x] **清理草稿**: 原 `ink/_draft/modules` 下的已迁移模块已移动至 `_migrated_backup` 备份。
- [x] **建立归档**: `docs/archive` 现已接管所有不适合发布的中间态文档。

## 3. 遗留问题与风险 (Pending)

- [ ] **构建验证**: 尚未运行 `pnpm build` 进行全量链接检查，可能仍存在少量死链。
- [ ] **内容排版**: 虽然文件名已修复，但部分旧文档内部的 Markdown 格式（如 Vue 插值 `{{ }}`、不规范的代码块）可能仍会导致构建警告。
- [ ] **Front Matter**: 部分老旧文档可能仍缺少 `description` 或 `title` 字段，影响搜索体验。

## 4. 后续建议 (Next Steps)

### 4.1 立即执行
1.  **本地构建测试**: 请在 `clients/docs` 目录下运行：
    ```bash
    pnpm install
    pnpm dev   # 检查侧边栏和页面渲染
    pnpm build # 检查是否有死链报错
    ```
2.  **样式微调**: 如果构建报错，请重点检查报错文件中的特殊字符（如 `<` `>` `{` `}`），需进行转义。

### 4.2 长期维护
1.  **新文档规范**: 严格执行 `05-content-standards-optimization.md` 中的规范，所有新文档必须包含标准 Front Matter。
2.  **定期归档**: 每季度检查 `modules` 下的文档，将过时的设计方案移入 `archive`。

## 5. 目录映射参考

| 模块 | 原路径 (Draft) | 新路径 (Docs) | 备注 |
| :--- | :--- | :--- | :--- |
| **Identity** | `ink/_draft/modules/identity` | `docs/modules/identity` | 直接迁移 |
| **System** | `ink/_draft/modules/system` | `docs/modules/system` | 文件名已标准化 |
| **DataOrg** | `ink/_draft/modules/dataorg` | `docs/modules/data-org` | 深度清洗 + 归档 |
