---
title: 模块化与架构规范
order: 60
lastUpdated: true
---

# 模块化与架构规范

## 🎯 目标
为了让 `Neat` 项目能随时顺滑地裁剪出 `Neat-Template`，我们需要在主分支（Main）的日常开发中遵守以下规范。
**核心原则**: **核心模块 (Core) 不应依赖 业务模块 (Business)，业务模块之间应尽量解耦。**

## 📏 后端开发规范 (C#)

### 1. 严格的层级依赖
*   ✅ **允许**: `Business Module` -> `System Module` (Core)
*   ✅ **允许**: `Business Module` -> `Shared`
*   ❌ **禁止**: `System Module` -> `Business Module` (例如：System 不应该引用 Learning 的实体)
*   ❌ **禁止**: `Shared` -> `Business Module`

### 2. 权限常量拆分 (Permissions)
为了避免 `Permissions.cs` 无限膨胀，采用 `partial class` 按业务模块拆分：
*   **文件位置**: `Common/Constants/`
*   **命名规范**: `Permissions.{Module}.cs` (如 `Permissions.Article.cs`, `Permissions.Learning.cs`)
*   **结构保持**: 依然使用嵌套静态类，保持调用方式不变 (e.g. `Permissions.Article.View`)。

### 3. 种子数据拆分 (Seeder)
`MenuSeeder` 同样按业务模块拆分为多个 Partial Class：
*   **文件位置**: `DBFactory/Seeders/System/`
*   **命名规范**: `MenuSeeder.{Module}.cs` (如 `MenuSeeder.Content.cs`, `MenuSeeder.Learning.cs`)
*   **实现方式**: 每个文件实现一个私有方法 `Get{Module}Menus()`，在主文件的 `Menus` 属性中聚合。

### 4. DbContext 隔离 (未来优化方向)
目前 `AppDbContext` 包含了所有 DbSet，这是裁剪的最大痛点。
**建议**:
*   使用 `Fluent API` 配置分离：将每个实体的配置写在单独的 `IEntityTypeConfiguration<T>` 实现中，并在 `AppDbContext` 中动态加载。
    ```csharp
    // 推荐：自动加载当前程序集下所有的配置，删除 dll 后自动失效
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(LearningModule).Assembly); 
    ```
*   如果必须在 DbContext 中显式声明 `DbSet`，请按模块分块注释，方便 regex 识别和删除。

### 5. 依赖注入 (DI) 模块化
不要在 `Program.cs` 中写死 `builder.Services.AddScoped<ICourseService, CourseService>();`。
**建议**:
*   每个模块（如 Learning）应有一个独立的 `LearningModuleExtensions.cs` 或 `Startup.cs`。
*   主程序 `Program.cs` 只需调用 `builder.Services.AddLearningModule()`。
*   这样裁剪时只需删除一行代码。

### 6. 避免硬编码的 Switch/Case
不要在通用 Service 中根据业务类型写 Switch。
*   ❌ **Bad**:
    ```csharp
    // OrderService.cs
    if (type == "Course") { ... }
    else if (type == "Product") { ... }
    ```
*   ✅ **Good**: 使用策略模式 (Strategy Pattern) 或事件总线 (EventBus)，让业务模块订阅订单创建事件。

---

## 🎨 前端开发规范 (Vue)

### 1. 路由模块化
*   保持 `router/modules/*.js` 的文件结构。
*   不要在 `router/index.js` 中直接写死业务路由，必须通过 `import ... from './modules/xxx'` 引入。
*   **最佳实践**: 建立一个 `modules/index.js` 统一导出所有路由，裁剪时只需修改这个文件。

### 2. 国际化 (i18n) 模块化
采用**零侵入**的自动加载机制：
*   **目录结构**: `locales/{lang}/modules/` (如 `locales/zh-CN/modules/learning.js`)。
*   **自动加载**: `locales/{lang}/index.js` 使用 `import.meta.glob` 自动扫描 `modules` 目录下的所有文件。
*   **新增模块**: 只需在 `modules` 目录下新建 JS 文件，无需修改入口代码。

### 3. 组件解耦
*   **通用组件** (`components/Global`) 不得引用任何业务模块的代码。
*   如果 `JobItem.vue` 需要展示 `Exam` 信息，请使用 **插槽 (Slot)** 或 **动态组件 (component :is)**。
    ```vue
    <!-- 推荐: 动态加载业务组件，找不到时不报错 -->
    <component :is="extensionComponent" v-if="extensionComponent" />
    ```

### 4. 提前删除/隔离的代码
有些代码虽然不影响功能，但在裁剪时很碍事，建议平时就保持隔离：
*   **示例代码 (Examples)**: `utils` 或 `hooks` 中的 Demo 代码，请使用 `System` 模块的 API 举例，不要用 `Learning` 或 `Testing`。
*   **枚举定义**: 业务相关的 Enum 定义在业务模块的 constants 文件中，不要混入全局 constants。

## 🧹 预裁剪检查 (Pre-Prune Check)
每次提交代码前，思考一个问题：
> "如果我删除了 Learning 文件夹，这段代码会报错吗？"
如果会，且这段代码在 System 模块中，说明你引入了不必要的耦合。
