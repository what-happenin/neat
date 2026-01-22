# 代码生成器设计与实现文档

> **创建日期**: 2026-04-10
> **状态**: 已实现
> **作者**: Neat 团队

## 1. 概述 (Overview)

本代码生成器旨在为 Neat 架构项目提供自动化的 CRUD 代码生成能力。通过扫描后端 Domain 层的实体定义，自动生成符合项目架构规范的 Service、Controller、DTO 以及前端 Vue 页面代码，极大地减少重复性劳动，保证代码风格的一致性。

## 2. 架构设计 (Architecture)

代码生成器采用 **前后端分离** 的架构设计，后端提供元数据扫描和模板渲染服务，前端提供可视化配置和预览界面。

### 2.1 后端架构 (Backend)

*   **位置**: `server/Web/Areas/Dev` (独立的 Dev Area，避免污染核心业务逻辑)
*   **核心服务**: `CodeGenService`
*   **模板引擎**: [Scriban](https://github.com/scriban/scriban) (轻量级、高性能的文本模板引擎)
*   **依赖注入**: 通过 `ServiceCollectionExtensions.AddProjectServices` 自动注册。

### 2.2 前端架构 (Frontend)

*   **位置**: `admin/src/pages/devtool/codegen.vue`
*   **组件库**: Element Plus
*   **交互**:
    1.  加载实体列表 (`/api/dev/codegen/entities`)
    2.  用户配置生成选项 (模块名、功能名、是否生成页面等)
    3.  实时预览代码 (`/api/dev/codegen/preview`)
    4.  执行生成 (`/api/dev/codegen/generate`)

## 3. 核心逻辑实现 (Core Logic)

### 3.1 实体扫描 (Entity Scanning)

为了动态获取可生成的实体，`CodeGenService` 使用 C# 反射机制扫描 `Domain` 程序集。

**实现细节**:
*   目标程序集: `Domain`
*   筛选条件:
    1.  必须是类 (`IsClass`) 且非抽象 (`!IsAbstract`)。
    2.  **必须满足以下任一条件**:
        *   实现了 `IEntity<T>` 泛型接口 (涵盖绝大多数业务实体)。
        *   或者位于 `Domain.Entities` 命名空间下且包含 `Id` 属性 (涵盖 `SysConfig` 等特殊实体)。
*   元数据提取:
    *   `Name`: 类名 (如 `SysUser`)
    *   `Description`: 优先读取 `[Comment]` 特性 (EF Core)，其次读取 `[Description]` 特性。

### 3.2 模板渲染 (Template Rendering)

使用 Scriban 模板引擎将配置数据注入到预定义的 `.scriban` 模板中。

*   **模板位置**: `server/Web/Templates/CodeGen/`
*   **支持模板**:
    *   `Service.scriban`: 生成 `I{Name}Service` 和 `{Name}Service`。
    *   `Controller.scriban`: 生成 RESTful API 控制器。
    *   `Dto.scriban`: 生成 `ReqDto` (输入) 和 `Dto` (输出)。
    *   `VueApi.scriban`: 生成前端 API 调用文件 (`api/{module}/{feature}.js`)。
    *   `VuePage.scriban`: 生成前端列表页和编辑页 (计划中)。

### 3.3 路径解析与文件生成

生成器会根据 `ModuleName` 智能推断文件输出路径，遵循 Neat 架构规范：

*   **后端**: `server/Web/Areas/{Module}/` (如果模块存在) 或 `server/Web/Controllers/{Module}/`。
*   **前端**: 对应前端项目的 `src/api` 和 `src/pages` 目录。

## 4. 前端界面优化 (Frontend UX)

为了提供更好的开发者体验，前端界面进行了以下优化：

*   **智能推断**:
    *   选择实体后，自动从命名空间推断 `ModuleName` (如 `Domain.Entities.System` -> `System`)。
    *   自动推断 `FeatureName` (如 `SysUser` -> `User`)。
    *   自动读取实体注释作为 `ChineseName`。
*   **代码预览**:
    *   集成 `highlight.js` 实现 C#、JavaScript、Vue 代码的高亮显示。
    *   支持一键复制预览代码。
*   **安全保护**:
    *   生成前弹出确认框，提示文件覆盖风险。

## 5. 后续规划 (Future)

*   **[P2] 列表/编辑页模板**: 完善 `VuePage.scriban`，支持生成基于 `PageContainer` 和 `PageForm` 的标准 CRUD 页面。
*   **[P3] 字段级配置**: 允许在前端勾选哪些字段需要在列表中显示，哪些字段需要搜索。
*   **[P3] 多模板支持**: 支持选择不同的代码风格模板 (如纯后端、后台管理、移动端 API)。

---
*文档生成于 2026-04-10，基于 Neat v0.0.1 版本。*
