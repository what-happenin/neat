---
title: 03-manual-cleanup-checklist.md - 手动清理经验总结
---

# 03-manual-cleanup-checklist.md - 手动清理经验总结

## 📝 背景
`prune_template.py` 脚本可以自动删除大部分业务模块（Files & Folders），但由于 C# 和 Vue 的静态编译特性，脚本很难安全地处理“引用残留”。
以下记录了脚本执行后，必须人工介入清理的“顽固污渍”，作为下次优化的 checklist。

## 🚀 核心清理清单 (Checklist)

### 1. 后端 (Server - .NET)

#### 1.1 全局引用 (`GlobalUsings.cs`)
**现象**: 编译报错 `CS0234: 命名空间“Model.Entities”中不存在类型或命名空间名“Learning”`。
**操作**: 
*   检查 `server/Services/GlobalUsings.cs`
*   检查 `server/API/GlobalUsings.cs`
*   **Action**: 删除所有 `using Model.Entities.Learning;`, `using Model.Entities.Testing;` 等已删除模块的命名空间。

#### 1.2 数据库上下文 (`AppDbContext.cs`)
**现象**: 编译报错 `CS0246: 未能找到类型或命名空间名“Course”`。
**操作**: 
*   打开 `server/DBFactory/Database/AppDbContext.cs`。
*   **Action**: 删除 `public DbSet<Course> Courses { get; set; }` 等所有与已删除模块相关的 DbSet 属性。
*   **Action**: 删除文件顶部的 `using` 引用。

#### 1.3 扩展方法 (`QueryableExtensions.cs`)
**现象**: 编译报错，找不到 `WhereActive()` 或特定实体的查询扩展。
**操作**: 
*   打开 `server/DBFactory/Extensions/QueryableExtensions.cs`。
*   **Action**: 删除针对 `Course`, `Exam` 等特定实体的扩展方法。

#### 1.4 服务注册 (`Program.cs`)
**现象**: 编译报错 `CS1061: “IServiceCollection”未包含“AddDataOrgModule”的定义`。
**操作**: 
*   打开 `server/API/Program.cs`。
*   **Action**: 删除 `builder.Services.AddDataOrgModule();` 等模块注册代码。

#### 1.5 定时任务 (`HangfireJobRegistrar.cs`)
**现象**: 编译报错，找不到 `DailyStatsAggregationJob` 等 Job 类型。
**操作**: 
*   打开 `server/Services/BackgroundJobs/Scheduling/HangfireJobRegistrar.cs`。
*   **Action**: 删除相关 Job 的 `AddOrUpdate` 注册代码。

---

### 2. 前端 (Client - Vue/Vite)

#### 2.1 路由配置 (`router/config.js` / `index.js`)
**现象**: 前端编译报错或运行时白屏，提示 `Module not found`。
**操作**: 
*   打开 `admin/src/router/config.js`。
*   **Action**: 删除 `import ... from './modules/learning'`。
*   **Action**: 删除 `routes` 数组中的 `...LearningRoutes` 展开操作。

#### 2.2 国际化 (`locales/*.js`)
**现象**: 虽然可能不报错，但会残留无用的语言包引用。
**操作**: 
*   打开 `admin/src/locales/zh-CN/index.js` 和 `en-US/index.js`。
*   **Action**: 删除 `import testing from './testing'` 及对应的 export。
*   **Action**: 手动删除 `admin/src/locales/*/testing.js` 文件（如果脚本没删干净）。

#### 2.3 跨模块组件引用 (`*.vue`)
**这是最耗时的部分**。业务模块之间可能存在偶发的强耦合。
**典型案例**: 
*   `admin/src/pages/setting/jobs/item.vue` (通用设置页面) 引用了 `testing` 模块的 `QuestionForm` 组件。
*   `admin/src/utils/fileUtils.js` 中包含特定模块的下载示例代码。

**操作**: 
*   **Search**: 全局搜索 `import ... from '@/.../testing'` 或 `from '@/.../learning'`。
*   **Action**: 
    *   如果只是示例代码（如 utils）：直接删除或替换为 System 模块的示例。
    *   如果是功能耦合（如 jobs）：注释掉相关代码（Dialog, Button），并添加 `TODO` 标记，表明这是因为裁剪而禁用的功能。
    *   **不要直接删除** 可能会破坏页面结构的代码，优先选择注释或伪造空实现。

## 💡 提速建议 (Tips)

1.  **先后端，后前端**: 后端编译器检查更严格，先修好后端能保证 API 定义清晰。
2.  **利用编译器**: 不要肉眼找，直接运行 `dotnet build` 和 `npm run build`，根据errors列表逐个击破。
3.  **占位符**: 遇到前端删除困难的组件，可以暂时用 `div` 空标签替代，先保证编译通过。
