---
title: 模块集成规划：数字整理 (DataOrg)
---

# 模块集成规划：数字整理 (DataOrg)

## 1. 模块概述
本方案旨在将“数字整理”功能作为一个独立的业务模块集成到现有 DTCMS 系统中。
鉴于系统中已存在或预留了 `Organization` (组织/部门) 相关的概念，为避免命名冲突并保持语义清晰，本模块统一采用 **`DataOrg`** (Data Organization) 作为技术标识。

模块将与现有的“教学管理”、“测评管理”保持同级。

## 2. 菜单结构规划 (Menu Structure)

| 层级 | 中文名称 | 英文标识 (Name) | 路由/控制器 (Link/Controller) | 说明 |
| :--- | :--- | :--- | :--- | :--- |
| **一级菜单** | **数字整理** | `sys_data_org` | `DataOrg` | 顶部/左侧主导航 |
| **二级分组** | **整理中心** | `data_org_center` | `DataOrgCenter` | *(预留分组，暂不开发)* |
| **三级菜单** | **功能工作台** | `data_org_workspace` | `/data-org/workspace` | *(预留功能，暂不开发)* |
| **二级分组** | **智能导入** | `data_org_import` | `DataOrgImport` | **核心功能分组** |
| **三级菜单** | **导入任务** | `data_org_import_list` | `/data-org/import/list` | **核心入口**：管理导入任务列表，发起新导入 |
| **三级菜单** | **历史记录** | `data_org_import_history` | `/data-org/import/history` | (可选) 查看过往的历史归档 |

> **设计调整说明**：
> 1.  **取消工作台首页**：鉴于目前仅有“智能导入”一个核心功能，用户点击一级菜单展开后，可直接点击“导入任务”进入列表页，减少操作路径。
> 2.  **命名优化**：
>     *   模块标识定为 `DataOrg`，数据库 Schema 建议使用 `dataorg`，以区别于系统组织架构 (`org`)。
>     *   工具名称定为 **“智能导入” (Smart Import)**，简洁明了。
> 3.  **预留结构**：“整理中心”和“工作台”作为预留项保留在规划中，但初期不进行开发，避免界面空洞。

## 3. 核心功能规划

### 3.1 导入任务管理 (Import Task List)
- **页面路由**：`/data-org/import/list`
- **页面定位**：数字整理模块的默认启动页。
- **功能包含**：
  - **任务列表**：展示所有进行中和已完成的整理任务。
  - **新建任务**：点击“新建”按钮，弹出或跳转到上传界面。
  - **状态管理**：查看任务状态（解析中、待校对、已完成）。
  - **快捷操作**：预览、下载结果、删除。

### 3.2 智能整理助手 (Smart Organizer)
- **功能定位**：具体的业务执行界面。
- **业务流程**：
  1.  **上传**：拖拽上传多格式文件 (PDF/Word/Excel/Image)。
  2.  **解析**：后端 `DataOrg` 模块自动提取结构化数据。
  3.  **校对**：在数据表格中预览并修正解析结果。
  4.  **导出**：生成标准化 Excel。

## 4. 技术架构建议

### 4.1 命名规范
- **Project/Namespace**: `DataOrg`
- **Database Schema**: `dataorg` (例如表名：`dataorg.Task`, `dataorg.ImportRecord`)
  > **注意**：不使用 `org` 作为 Schema，因为 `org` 通常保留给组织架构（Organization/Department）使用。
- **Controller Prefix**: `DataOrg` (例如 `DataOrgImportController`)
- **Frontend Route**: `/data-org/`

### 4.2 扩展性
未来如果增加“格式转换”功能，只需新增二级分组“格式转换 (`data_org_convert`)”及相应的三级菜单即可，无需改动现有结构。
