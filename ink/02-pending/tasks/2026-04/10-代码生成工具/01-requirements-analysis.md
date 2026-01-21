# 代码生成器 (Code Generator) 需求分析与架构设计

> **文档状态**: Draft
> **负责人**: 架构组
> **最后更新**: 2026-04-XX

## 1. 核心战略分析 (Q&A)

针对您提出的三个核心疑问，基于“百万级架构师”视角的深度解析：

### Q1: AI 工具如此强大，还有必要开发代码生成工具吗？

**结论：非常有必要。AI 与 代码生成器是互补关系，而非替代关系。**

*   **确定性 vs 概率性**：
    *   **代码生成器 (Deterministic)**：保证 100% 的一致性。它生成的代码会严格遵循你定义的架构规范（如 `PageContainer` 布局、`BaseService` 继承、命名约定）。它适合处理“机械性、重复性”的脚手架工作。
    *   **AI (Probabilistic)**：适合处理“逻辑性、创造性”的业务工作。AI 每次生成的代码风格可能略有差异，很难大规模保证所有模块目录结构、基类引用完全一致，除非通过极其详尽的 Prompt 约束（这本身就是一种成本）。
*   **最佳实践流程**：
    1.  **Code Gen**: 一键生成标准的 CRUD、DTO、API、前端列表页（完成 80% 的工作，保证骨架标准）。
    2.  **AI**: 在生成的骨架中填充复杂的业务逻辑验证、特定算法或复杂交互（完成剩余 20% 的核心价值）。

### Q2: 小团队使用，哪些功能是必要的？哪些是不必要的？

**原则：二八定律。只做高频、高痛点的功能。**

*   **✅ 必要功能 (Must-Have)**：
    *   **全链路脚手架**：输入一个 Entity，直接吐出 `Repository` -> `Service` -> `Controller` -> `Vue API` -> `Vue List/Edit`。这是提升效率的核心。
    *   **数据库/实体同步**：能读取 C# Entity 或 数据库表结构，自动生成 DTO（Input/Output）。
    *   **前端组件适配**：生成的 Vue 代码必须直接引用项目现有的封装组件（如 `ProTable`, `SearchForm`, `PageContainer`），而不是原生的 Element Plus 代码。
*   **❌ 不必要功能 (Nice-to-Have / Avoid)**：
    *   **可视化拖拽建模 (GUI Designer)**：开发维护成本极高，实用性低。程序员更习惯改代码配置而不是拖拽。
    *   **动态运行时生成 (Dynamic Runtime)**：即系统运行时动态编译代码。小团队调试困难，性能不可控，建议生成静态文件供开发者修改。
    *   **过于通用的配置**：不要试图做一个“万能生成器”，只做“Neat 架构专用生成器”。

### Q3: 项目内开发 vs 开源工具？

**结论：建议自研“轻量级”生成器，深度绑定项目架构。**

*   **开源工具 (如 Yeoman, MyGeneration)**：
    *   *缺点*：配置极其繁琐。要让开源工具生成完全符合 `Neat` 项目目录结构、命名规范、基类继承的代码，需要编写大量的模板和适配逻辑，工作量不亚于重写一个。
    *   *适用场景*：技术栈完全标准化的团队。
*   **自研工具 (推荐)**：
    *   *优点*：完全掌控。模板就是项目的代码片段，改模板即改规范。
    *   *成本*：基于 C# T4 模板或 Razor 引擎写一个控制台程序，核心逻辑仅需 2-3 天。
    *   *维护*：项目架构升级时，同步更新模板即可。

---

## 2. 架构设计与模块归属

### 模块归属决策

**您提到的路径**：
*   ❌ `server/Services/System` (不推荐)
*   ❌ `server/Domain/Entities/System` (不推荐)

**理由**：代码生成器是 **“开发时工具 (DevTool)”**，属于基础设施或工具链，**不属于** “运行时业务领域 (Domain)”。把它放在 `System` 目录下会污染业务核心，导致发布生产环境时包含不必要的代码。

**推荐方案**：
**方案 B (Web 集成 - DevTools 模块)**:
*   **路径**: `server/Areas/Dev` (后端) 和 `admin/src/pages/dev` (前端)。
*   **形式**: Web API + Vue Page (可视化界面)。
*   **用法**: 提供一个图形化界面，选择实体，勾选选项，一键生成。
*   **环境控制**: 仅在 `Development` 环境下启用，生产环境不加载该 Area。

---

## 3. 功能需求详细定义

### 3.1 核心流程 (GUI Workflow)
1.  **Select Entity**: 界面下拉框列出 `server/Domain/Entities` 下所有实体类 (通过反射获取)。
2.  **Configure**:
    *   **Module Name**: (e.g. `Logistics`)
    *   **Feature Name**: (e.g. `LogisticsOrder`)
    *   **Chinese Name**: (e.g. "物流订单")
    *   **Options**: [x] Service, [x] Controller, [x] Vue List, [x] Vue Edit, [x] Vue API
3.  **Preview & Generate**:
    *   点击 "Preview" 查看将要生成的文件路径和内容摘要。
    *   点击 "Generate" 写入文件。

### 3.2 模板规范 (Strict Compliance)

生成器必须严格遵守以下最近确立的架构规范，并以 **`SysApp` (Application Management)** 模块的代码作为标准模板：

1.  **前端布局 (Vue)**:
    *   **List Page**: 使用 `<PageContainer>` + `<SearchForm>` + `<ProTable>`。
    *   **Edit Page**: 使用 `<PageForm>` (Dialog 模式)。
    *   **API**: 封装 Axios 请求，分离 URL 定义。
2.  **后端规范 (.NET Core)**:
    *   **Controller**: 继承 `BaseController`，使用 RESTful 路由。
    *   **Service**: 继承 `BaseService`，使用 `IServiceCollection` 依赖注入。
    *   **DTO**: 包含 `Dto`, `Parameter` (Search), `Create/UpdateDto`。

### 3.3 技术选型：T4 vs Razor vs Scriban

*   **T4 (Text Template Transformation Toolkit)**: 微软老牌技术，主要用于 Visual Studio 设计时生成。优点是原生支持，缺点是依赖 VS 环境，运行时生成较麻烦。
*   **Razor**: ASP.NET Core 原生视图引擎。优点是语法熟悉 (`@Model.Name`)，缺点是通常用于生成 HTML，生成纯文本需要引用 `RazorLight` 等库，且编译较重。
*   **Scriban (推荐)**: 现代、轻量级、高性能的文本模板引擎。
    *   **优点**: 语法简单 (Liquid 风格 `{{ model.name }}` )，无编译依赖，非常适合在 Web API 中动态生成代码文件。
    *   **决策**: 本项目使用 **Scriban** (或简单的字符串替换 if templates are simple) 作为模板引擎，因为它是最适合 "Web Runtime Generation" 的方案。

## 4. 实施路线图 (Roadmap)

1.  **Phase 1 (Backend - Core)**:
    *   创建 `Dev` Area。
    *   实现 `CodeGenService`: 负责读取 Entity 元数据 (Reflection)。
    *   实现模板渲染逻辑 (Scriban)。
    *   提供 `Preview` 和 `Generate` API。
2.  **Phase 2 (Frontend - UI)**:
    *   在 Admin 中添加 `DevTools` 菜单。
    *   实现代码生成配置界面。
3.  **Phase 3 (Templates)**:
    *   提取 `SysApp` 的代码为 `.tpl` 模板文件。
    *   完善字段映射逻辑 (C# Type -> JS Type, C# Attribute -> UI Label)。

---

**决策建议**:
立即启动 **Phase 1**，在 `server/Areas/Dev` 下搭建后端基础架构。
