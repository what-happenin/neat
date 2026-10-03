---
title: 代码开发规范
order: 30
lastUpdated: true
---

# 代码开发规范

> 适用团队：1-10人 | 技术栈：.NET 8 + Vue 3

本规范旨在降低沟通成本，统一代码风格。遵循“约定大于配置”原则，在保持现有架构风格的基础上进行规范。

---

## 1. 核心原则 (Core Principles)

1. **一致性**：保持现有代码风格，不随意的“个人创新”。
2. **可读性**：代码是写给人看的，逻辑清晰优于炫技。
3. **安全性**：始终假设输入是不可信的（参数校验、空值检查）。
4. **复用性**：优先使用项目现有的工具类和封装（如 `useListHelpers`, `PaginationList`）。

---

## 2. 后端规范 (.NET 8 / C#)

### 2.1 命名约定

遵循微软官方 C# 编码规范：

* **类/接口/方法/属性**：`PascalCase` (e.g., `UserService`, `GetById`)
* **私有字段**：`_camelCase` (e.g., `_dbContext`)
* **局部变量/参数**：`camelCase` (e.g., `userId`)
* **接口**：以 `I` 开头 (e.g., `IUserService`)
* **异步方法**：以 `Async` 结尾 (e.g., `GetListAsync`)，控制器 Action 除外。

### 2.2 代码结构

* **控制器 (API)**：只负责参数接收、校验调用、返回结果。**禁止在控制器写复杂业务逻辑**。
    * **参数规范**：可以少量 Id 作为独立参数（如 `Get(int id)`），但禁止使用多个独立参数（如 `Get(int id, string type, bool active)`）。必须使用 **参数对象 (Parameter Object/DTO)** 封装（如 `Get([FromQuery] UserQuery query)`）。
* **服务层 (Service)**：核心业务逻辑，通过依赖注入 (DI) 使用。
    * **禁止横向调用**：严禁 Service 之间互相调用（如 `UserService` 调用 `OrderService`），以避免循环依赖和耦合。
    * **跨模块查询**：如需获取其他模块数据，推荐使用扩展方法，在DbFactory 封装Extension 方法，实在不行 再使用 `IDbContextFactory` 创建短生命周期的 `DbContext` 直接查询（推荐只读 `WriteRoRead.Read`）。
    * **方法粒度**：保持方法短小精悍。复杂逻辑（超过 50 行）必须拆分为多个私有方法，并添加**中文注释**说明步骤。
* **仓储/数据库**：使用 EF Core，遵循读写分离原则 (`WriteRoRead` 枚举)。

### 2.3 异常与空值处理

* **空值检查**：调用对象方法前必须检查 `null`。
    * 推荐：`user?.Name` 或 `list ?? new List<T>()`
* **异常抛出**：业务errors抛出 `ResponseException`，由全局过滤器统一捕获处理。
    * `throw new ResponseException("库存不足");`
* **返回格式**：统一使用 `ResponseMessage<T>` 或标准 HTTP 状态码（目前项目已有封装）。

### 2.4 依赖注入

* 优先构造函数注入。
* 避免使用 `IServiceProvider` 手动获取服务（Service Locator 模式），除非在工厂或特殊场景下。

### 2.5 命名空间 (Namespace)

* **一致性**：命名空间必须与文件夹结构保持一致 (`IDE0130`)。
    * 例如：`API/Controllers/Manager` 目录下的 Controller，命名空间应为 `API.Controllers.Manager`。
    * 目的：便于代码导航和避免命名冲突。

### 2.6 现代 C# 语法 (C# 12+)

* **集合初始化**：优先使用集合表达式 `[]` 代替 `new List<T>()` (`IDE0028`)。
    * `List<string> list = [];`
* **主构造函数**：推荐在 Controller 和 Service 中使用主构造函数注入依赖。

### 2.7 Model 层规范 (Model Layer)

模型层按**域**组织（详见《域与模块裁剪约定》与《实体与数据建模规范》）：

* **Entities (实体)**：
    * **位置**：`server/src/Domain/Entities/{域}`
    * **命名空间**：`Domain.Entities.{域}` (e.g., `Domain.Entities.System`)
    * **用途**：数据库表映射对象，必须继承 `Domain/Abstractions/Entities` 下的基类，**严禁**直接作为 API 参数或返回值。
* **DTOs (传输对象)**：
    * **位置**：`server/src/Domain/Dtos/{域}`
    * **命名空间**：`Domain.Dtos.{域}` (e.g., `Domain.Dtos.System`)
    * **用途**：API 输入 (Input) / 输出 (Output) 对象，通常对应 ViewModel。
* **Parameters (参数类)**：
    * **基础参数**：`Domain/Abstractions/Dtos` (如 `PageParameter`)。
    * **业务参数**：`Domain/Dtos/{域}`。
* **Profiles (映射)**：`server/src/Domain/Profiles/{域}`，AutoMapper `Profile` 子类，由程序集扫描自动注册。
* **Enums (枚举)**：
    * **域枚举**：`server/src/Domain/Enums/{域}`。
    * **通用枚举**：`server/src/Domain/Enums/System`（如 `EnableStatus`）。
* **表映射配置**：`server/src/DataAccess/Configurations/{域}ModuleConfiguration.cs`，实现 `IEntityTypeConfiguration<T>`，由 `ApplyConfigurationsFromAssembly` 自动加载。

---

## 3. 前端规范 (Vue 3 / Admin / Web)

### 3.1 命名约定

* **文件/组件名**：`PascalCase` (e.g., `UserList.vue`, `EditForm.vue`)。
* **目录名**：`kebab-case` (e.g., `user-manager`, `role-setting`)。
* **变量/函数**：`camelCase` (e.g., `getUserList`, `isLoading`)。

### 3.2 Vue 3 风格

* **Script Setup**：统一使用 `<script setup>` 语法糖。
* **组合式 API**：优先使用 Composition API。
* **Hooks 复用**：列表页优先使用 `utils/useListHelpers.js` (或类似封装) 处理分页、查询逻辑。

### 3.3 状态管理 (Pinia)

* Store 命名：`use{Name}Store` (e.g., `useUserStore`)。
* 不要在 Store 中存储过多的 UI 临时状态。

### 3.4 UI 组件库 (Element Plus)

* 遵循 Element Plus 官方用法。
* 图标按需引入，避免全量打包。

### 3.5 样式开发 (CSS/SCSS)

* **变量复用**：必须复用 `style.scss` 中的 CSS 变量（如 `--main-color`, `--primary-color`）和字号变量，保证移动端与 PC 端主题一致。
* **工具类复用**：布局调整优先使用通用工具类（如 `.mart-20`, `.font-size-14`），减少重复的 CSS 代码编写。

### 3.6 交互体验

* **滚动条**：局部滚动区域（如侧边栏、弹窗内容）**禁止**使用原生滚动条或 CSS 修改滚动条样式。必须使用 Element Plus 的 `<el-scrollbar>` 组件，以避免布局挤压和样式不统一的问题。

---

## 4. 数据库规范

实体建模细则以《实体与数据建模规范》为准，这里只列与数据库直接相关的硬约束：

* **表名**：在 `{域}ModuleConfiguration` 中显式 `ToTable("Xxx")`，采用**单数 PascalCase**（如 `Site`、`ManagerMenu`、`OAuthProvider`），且**不带域前缀**。
* **主键**：统一命名 `Id`，类型写在实体基类泛型参数上（默认 `int`，数据量大时用 `long`）。
* **审计字段**：由 `AuditableEntity` / `FullAuditableEntity` 统一提供（`CreatedTime`、`CreatedBy`、`CreateId`、`ModifiedTime`、`ModifiedBy`、`OrgId`、`IsDeleted`、`DeletedTime`），实体中**禁止**再手写 `AddBy` / `AddTime` / `UpdateTime` 之类字段。
* **状态与布尔**：布尔用 `bool`；状态用枚举（如 `EnableStatus`，落库 `tinyint`），禁止裸 `byte` / `int`。
* **迁移**：只追加、不修改历史迁移；数据库基线的重置只发生在模板剪裁产物内。

---

## 5. Git 工作流

* **主分支 (main/master)**：生产环境代码，随时可发布。
* **开发分支 (dev)**：日常开发集成。
* **提交信息 (Commit Message)**：
    * `feature: 新增用户登录功能`
    * `bugfix: 修复订单金额计算errors`
    * `docs: 更新接口文档`
    * `refactor: 重构权限校验逻辑`

---

## 6. 工具与环境

* **IDE**: Visual Studio 2022 / VS Code / Trae / Cursor
* **后端格式化**: 遵循项目根目录 `.editorconfig` 配置。
* **前端格式化**: 建议配置 ESLint + Prettier (如项目未配置，建议统一安装 VS Code 插件)。

---

## 7. 编译器警告与代码洁癖 (Compiler Warnings)

对于小团队项目，保持编译输出整洁（Zero Warnings）有助于快速发现真正的问题。

### 7.1 处理策略

1. **优先修复 (Fix)**:
    * 特别是涉及空引用风险 (`CS8602`, `CS8618`)、类型安全、语法errors (`CS1570`) 的警告，必须修复。
    * 例如：`XML comment has badly formed XML` -> 转义 `&` 为 `&amp;`。

2. **局部抑制 (Suppress Locally)**:
    * 当确信代码安全且无法通过简单重构解决时，使用 `#pragma warning disable` 包裹，并**必须**添加注释说明原因。
    * 例如：Seeder 中的 `EF1002` (SQL Injection)，因为表名是受控的。

    ```csharp
    #pragma warning disable EF1002 // 表名来自配置，安全
    await _context.Database.ExecuteSqlRawAsync(...);
    #pragma warning restore EF1002
    ```

3. **全局配置 (Global Config)**:
    * 对于过时的 API (`CS0618`) 或不需要的文档规范 (`CS1591`)，在 `.editorconfig` 中统一设置为 `severity = none`。

> **新人上手指南**：
>
> 1. 先看 `Server/Model` 理解数据结构。
> 2. 模仿 `Server/Services` 中的现有 Service 写业务。
> 3. 前端列表页直接复制现有 `list.vue` 修改，保留 `useListHelpers` 逻辑。
