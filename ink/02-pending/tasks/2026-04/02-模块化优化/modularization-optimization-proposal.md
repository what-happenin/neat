---
title: 模块化架构优化方案 (2026版)
status: Proposal
author: System Architect
---

# 模块化架构优化方案

## 1. 核心目标 (Goals)

针对 **单体架构 (Monolith)** 下的 **小团队 (1-5人)** 开发模式，实现 "逻辑模块化，物理一体化"。
主要为了解决以下痛点：
1.  **可裁剪性 (Prunability)**: 能快速移除不用的业务模块（如移除 "在线学习" 模块），生成干净的 `Neat-Template`。
2.  **代码清晰度 (Clarity)**: 避免 `System` 目录无限膨胀，业务逻辑与基础设施混杂。
3.  **生成器友好 (Gen-Friendly)**: 结构规范化，便于代码生成器批量生成样板代码。

---

## 2. 后端重构方案 (Backend Refactoring)

### 2.1 菜单种子数据 (Menu Seeder)
**现状**: `MenuSeeder.Data.cs` 单文件 300+ 行，包含所有模块菜单。
**优化**: 利用 C# `partial class` 特性进行物理拆分，保持逻辑聚合。

*   **文件结构**:
    ```text
    Server/DBFactory/Seeders/System/
    ├── MenuSeeder.cs          (主入口，定义 List<MenuNode> 聚合逻辑)
    ├── MenuSeeder.System.cs   (GetSystemMenus, GetHomeMenus)
    ├── MenuSeeder.Content.cs  (GetContentMenus - CMS模块)
    ├── MenuSeeder.Learning.cs (GetLearningMenus - 学习模块)
    └── MenuSeeder.Testing.cs  (GetAssessmentMenus - 考试模块)
    ```
*   **优势**:
    *   裁剪时直接删除 `MenuSeeder.Learning.cs` 文件即可。
    *   主文件 `MenuSeeder.cs` 中只需注释掉一行 `list.AddRange(GetLearningMenus());`。
    *   多人开发时减少 Git 冲突。

### 2.2 权限常量 (Permission Constants)
**现状**: `Permissions.cs` 单文件包含所有模块常量。
**优化**: 同样使用 `partial class` 拆分嵌套类。

*   **代码示例**:
    ```csharp
    // Permissions.cs (Core)
    public static partial class Permissions { }

    // Permissions.System.cs
    public static partial class Permissions 
    {
        public static class System { ... }
    }

    // Permissions.Learning.cs
    public static partial class Permissions 
    {
        public static class Learning { ... }
    }
    ```
*   **优势**: 彻底解耦。删除业务模块文件后，编译报错会集中在引用处，便于清理。

### 2.3 System 模块瘦身 (System Slimming)
**现状**: `Services/System` 包含 20+ 个 Service，不仅有基础功能 (User, Org)，还有业务功能 (Site, Payment)。
**策略**: 区分 **"内核 (Kernel)"** 与 **"扩展 (Extension)"**。

| 分类 | 包含内容 | 建议位置 | 说明 |
| :--- | :--- | :--- | :--- |
| **Kernel (不可裁剪)** | User, Role, Menu, Org, Log, Config, FileAsset, Area, Auth, Job | `Services/System/*` | 系统的骨架，所有业务都依赖。 |
| **CMS Extension** | Site, Channel, Article (SiteService, SiteChannelService) | `Services/CMS/*` | 内容管理是独立业务，不应混在 System 中。 |
| **Payment Extension** | Payment, Order (PaymentService) | `Services/Payment/*` | 支付模块独立性强，易变动。 |
| **Message Extension** | NotifyTemplate, Sms | `Services/Message/*` | 消息通知模块。 |

*   **行动**:
    1.  在 `Services` 下新建 `CMS`, `Payment`, `Message` 目录。
    2.  将 `System` 中非 Kernel 的 Service 迁移出去。
    3.  `API/Controllers/System` 同步进行拆分。

---

## 3. 前端重构方案 (Frontend Refactoring)

### 3.1 多语言文件拆分 (Locales)
**现状**: `admin/src/locales/zh-CN/` 下平铺文件。
**优化**: 建立模块化目录结构。

*   **目录结构**:
    ```text
    locales/zh-CN/
    ├── index.js          (入口，自动导入 modules 下所有文件)
    ├── common.js         (全局通用：确人，取消，保存成功)
    ├── layout.js         (框架布局：菜单，顶栏)
    └── modules/          (业务模块)
        ├── system.js     (用户，角色，部门)
        ├── cms.js        (文章，栏目)
        ├── learning.js   (课程，学员)
        └── testing.js    (试卷，题库)
    ```
*   **技术实现**:
    在 `index.js` 中使用 `import.meta.glob` 自动加载 `modules/*.js`，这样新增模块无需修改入口文件，实现**零侵入**扩展。

### 3.2 路由与 Store 模块化
*   **Router**: 保持现有的 `router/modules/*.js` 结构，非常棒。
*   **Store**: 推荐使用 Pinia 的 Setup Store 模式，按业务拆分 `stores/modules/learning.js`。

---

## 4. 实施清单 (Action Checklist)

### Phase 1: 物理文件结构调整 (低风险)
- [ ] **Backend**: 重构 `Permissions.cs` 为 Partial Class 结构。
- [ ] **Backend**: 重构 `MenuSeeder.cs` 为 Partial Class 结构。
- [ ] **Frontend**: 重构 `locales` 目录，引入自动加载机制。

### Phase 2: System 模块拆解 (中风险)
- [ ] **Backend**: 创建 `Services/CMS`，迁移 `Site`, `Channel` 相关代码。
- [ ] **Backend**: 创建 `Services/Payment`，迁移 `Payment` 相关代码。
- [ ] **Backend**: 修正命名空间 (Namespace)，解决引用报错。

### Phase 3: 依赖检查 (高风险)
- [ ] **Check**: 确保 Kernel 模块不依赖 Extension 模块 (例如：System 不应该引用 CMS 的实体)。
- [ ] **Check**: 使用 `ArchUnit` 或简单的单元测试检查循环依赖。

---

## 5. 总结 (Conclusion)

这套方案不需要引入复杂的微服务或插件机制，仅仅通过**良好的文件组织结构 (File Organization)** 和 **C# / JS 语言特性 (Partial Class / Glob Import)**，就能达到 "100万年薪" 级别的架构清晰度。

对于小团队，**物理隔离 > 逻辑隔离**。看着清爽的文件树，比复杂的解耦设计模式更能提升开发效率。
