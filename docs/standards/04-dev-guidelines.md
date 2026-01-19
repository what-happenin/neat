---
title: 04-dev-guidelines.md - 模版化开发规范
---

# 04-dev-guidelines.md - 模版化开发规范

## 🎯 目标
为了让 `Neat` 项目能随时顺滑地裁剪出 `Neat-Template`，我们需要在主分支（Main）的日常开发中遵守以下规范。
**核心原则**: **核心模块 (Core) 不应依赖 业务模块 (Business)，业务模块之间应尽量解耦。**

## 🔐 数据权限开发规范 (Data Permission)

针对 **10人左右研发团队** 的规模，我们采用 **“单表组织 + 策略注入”** 的轻量级方案。

### 1. 核心模型设计
*   **组织表 (`SysOrg`)**: 采用 **单表结构**，通过 `Type` 字段区分“学校”、“部门”或“班级”。
    *   **优势**: 统一过滤逻辑，避免 `SchoolId`, `ClassId` 多字段维护。
    *   **树形结构**: 利用 `Path` (如 `/1/5/12/`) 实现高效的“本部门及以下”查询。
*   **多对多关联 (`SysUserOrg`)**: 用于处理 **跨部门/跨班级** 场景（如：老师A既教1班也教2班）。
*   **权限模式 (`DataScopeMode`)**:
    *   `Self`: 仅自己 (个人数据)
    *   `OrgOnly`: 本部门 (班主任看本班)
    *   `OrgAndChild`: 本部门及子部门 (校长看全校)
    *   `Custom`: 自定义 (跨班级教学，需配合 `SysUserOrg`)
    *   `All`: 全部数据 (超管)

### 2. 实战场景举例
> **场景**: 某学校系统，有校长、班主任、科任老师三种角色。

| 角色 | 场景描述 | 配置方式 | 底层逻辑 (自动生成) |
| :--- | :--- | :--- | :--- |
| **普通老师** | 只能看自己上传的课件/作业 | `ScopeMode = Self` | `WHERE CreateId = @CurrentUserId` |
| **班主任** | 能看本班(3年2班)所有学生数据 | `ScopeMode = OrgOnly` | `WHERE OrgId = @MyClassId` |
| **校长** | 能看全校(含所有年级/班级)数据 | `ScopeMode = OrgAndChild` | `WHERE OrgId IN (SELECT Id FROM SysOrg WHERE Path LIKE '/School/%')` |
| **科任老师** | 同时教 **3年1班** 和 **3年2班** | `ScopeMode = Custom` <br> `SysUserOrg` 关联两个班级 | `WHERE OrgId IN (Class1_Id, Class2_Id)` |

### 3. 开发接入指南
业务开发人员 **无需编写任何过滤代码**，只需遵循以下步骤：

1.  **实体继承接口**: 业务实体 (如 `Student`, `ExamPaper`) 必须继承 `IDataScoped` 或 `IDataScoped<long>`。
    ```csharp
    public class Student : IDataScoped
    {
        public long? OrgId { get; set; }      // 数据归属组织
        public int? CreateId { get; set; }    // 数据创建人
        // ...
    }
    ```
2.  **正常写查询**:
    ```csharp
    // ✅ 正确: 直接查，过滤器会自动生效
    public List<Student> GetStudents() {
        return _db.Students.ToList(); 
    }
    
    // ❌ errors: 不要手写 Where(x => x.OrgId == ...)
    ```
3.  **特殊场景绕过**: 如需后台统计或特权操作，使用 `BypassQueryFilters`。
    ```csharp
    _db.BypassQueryFilters = true;
    var allData = _db.Students.ToList();
    ```

---

## 📏 后端开发规范 (C#)

### 1. 严格的层级依赖
*   ✅ **允许**: `Business Module` -> `System Module` (Core)
*   ✅ **允许**: `Business Module` -> `Shared`
*   ❌ **禁止**: `System Module` -> `Business Module` (例如：System 不应该引用 Learning 的实体)
*   ❌ **禁止**: `Shared` -> `Business Module`

### 2. DbContext 隔离 (未来优化方向)
目前 `AppDbContext` 包含了所有 DbSet，这是裁剪的最大痛点。
**建议**:
*   使用 `Fluent API` 配置分离：将每个实体的配置写在单独的 `IEntityTypeConfiguration<T>` 实现中，并在 `AppDbContext` 中动态加载。
    ```csharp
    // 推荐：自动加载当前程序集下所有的配置，删除 dll 后自动失效
    modelBuilder.ApplyConfigurationsFromAssembly(typeof(LearningModule).Assembly); 
    ```
*   如果必须在 DbContext 中显式声明 `DbSet`，请按模块分块注释，方便 regex 识别和删除。

### 3. 依赖注入 (DI) 模块化
不要在 `Program.cs` 中写死 `builder.Services.AddScoped<ICourseService, CourseService>();`。
**建议**:
*   每个模块（如 Learning）应有一个独立的 `LearningModuleExtensions.cs` 或 `Startup.cs`。
*   主程序 `Program.cs` 只需调用 `builder.Services.AddLearningModule()`。
*   这样裁剪时只需删除一行代码。

### 4. 避免硬编码的 Switch/Case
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

### 2. 国际化 (i18n)
*   业务模块的语言包必须独立文件 (`locales/zh-CN/learning.js`)。
*   禁止在 `locales/zh-CN/common.js` 中放入业务特定的词汇。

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
