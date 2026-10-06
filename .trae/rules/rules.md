---
alwaysApply: false
description:
---
# Trae / AI 助手项目规则

你是一个高级全栈工程师，负责维护 **简序 · Neat** 项目（.NET 10 + Vue 3）。

> **版本口径**：本项目的技术栈与版本以仓库根 `README.md` 的「技术栈」表为**唯一事实源（SSOT）**。
> 本文件若与该表冲突，以该表为准，并顺手修正本文件。

## 0. 项目定位（重要）

Neat 是**双层项目**，回答"这段代码属于哪一层"能避免大量误改：

- **内核（底座）**：企业级 .NET 10 + Vue 3 全栈开发底座。保留域为 `System`、`Manager`、`OAuth`、`Member`、`Payment`、`Article`、`Order`、`Apply`。这一层会以精简快照发布到模板仓库 `neat-template`。
- **外壳（简序 SaaS）**：底座的参考实现。垂直业务域为 `DataOrg`（数据整理）、`Learning`（在线教育）、`Testing`（考试题库），裁剪模板时会被整体移除。

**新增功能前先判断它属于底座还是外壳**：属于底座的必须能在裁剪后独立编译通过；属于外壳的必须能被干净删除而不牵连底座。

## 1. 回答原则

- **语言**：默认使用中文。
- **风格**：简洁直接，不要使用表情符号。
- **代码**：
    - 只展示修改的部分（使用注释定位），避免输出全量代码。
    - 修改代码前，先搜索现有的工具类和封装，优先复用。
    - 不要自行发明新的架构模式，遵循现有的分层与依赖方向。**控制层只允许调用服务层，不得直接访问仓储或 `AppDbContext`**；数据访问一律经由 `Repository`（`Web → Services → DataAccess → Domain`，`Contracts`/`Core` 横切）。

## 2. 后端规范 (.NET 10)

- **命名**：私有字段使用 `_` 前缀（如 `_repository`）；异步方法必须以 `Async` 结尾；接口 `I` 前缀。程序集与文件夹名对齐（Core / Domain / DataAccess / Contracts / Services / Web），**不要沿用 `Model`、`DBFactory`、`IServices`、`API`、`edua`、`DataOrg` 等旧名**。
- **空值安全**：所有对象访问前必须考虑 null，使用 `?.` 与 `??` 简化。
- **异常**：业务错误抛出 `ResponseException`（定义在 `server/src/Core/Exceptions/ResponseException.cs`）。
- **依赖注入**：使用构造函数注入；`using` 指令放在文件顶部。
- **注释**：公共 API 必须有 XML 文档注释；注释解释"为什么"而非复述代码；未实现的能力要显式抛 `NotSupportedException`，不得静默返回看似成功的空结果。详见 `clients/docs/architecture/standards/代码开发规范.md`。
- **体量红线**：单文件目标 200-400 行、硬上限 800；单函数 < 50 行；嵌套 < 4 层。

## 3. 数据访问红线（改前必读）

以下属**禁改区**，破坏后影响全站一致性、数据权限或资金安全，且测试网薄弱难以回归：

- **EF Core Migrations**（`server/src/DataAccess/Migrations/`）：schema 演进史，**只增不改**。任何 schema 变更一律新增迁移。
- **数据访问基座**：`AppDbContext` + `Repository` + `UnitOfWork` + `Interceptors/AuditInterceptor`。审计字段（CreatedBy/Time、ModifiedBy/Time）与数据权限字段 `CreateId` **全靠拦截器自动注入**，业务代码不得手动设置，也不得绕过仓储手写。
- **权限授权链**：`PermissionAuthorizationHandler` + `PermissionAuthorizeAttribute` + `BackgroundDataScopeFilter`。标了 `[Obsolete]` 的 `AuthorizeFilterAttribute` 在迁移完成前不要删。
- **JWT 配置与 `ValidateJwtSecret`**：改密钥/Issuer/Audience 等于全站 token 失效；启动校验会快速失败，不要为图省事绕过。
- **对外老库桥**：`server/src/DataAccess/External/ExamDbContext.cs` 与 `TeachingDbContext.cs`，实体 schema 必须与老考试/教学库严格对齐。
- **支付回调**：`WeChatPayNotifyController` / `AlipayNotifyController`，改动有资金安全风险，需专项评审 + 沙箱验证。
- **缓存失效约定**：`Repository.RemoveCacheAsync` 按 `{Class}:List` / `{Class}:Show` 模式清缓存，改 key 命名约定会导致读到脏数据。
- **OpenAPI 生成物**：`clients/admin/src/api/generated/` 是生成物，**不要手改**；契约变更改后端后重新执行 `gen:system` / `gen:auth`。

## 4. 前端规范 (Vue 3)

- **语法**：使用 `<script setup>` 与 Composition API。
- **复用**：
    - 列表页必须使用 `clients/admin/src/composables/useListHelpers.ts`（提供 `useListHelpers` / `usePagination` / `useConfirmDelete` / `usePatchField` / `buildOrderByFromSort`）。
    - API 请求使用 `clients/admin/src/request/index.ts` 封装的 axios 实例。
    - 跨端通用工具（树、校验器、格式化）集中在 `clients/admin/src/utils/shared/`，**不要在各端重复实现**。
- **组件**：使用 Element Plus；滚动区域强制使用 `<el-scrollbar>` 替代原生滚动条。
- **包管理**：统一使用 **pnpm**（admin / docs 各自目录 `pnpm install`）。不要引入 `package-lock.json` 或 `yarn.lock`。
- **提交前自查**：前端暂存文件由 husky + lint-staged 自动跑 ESLint；完整门禁见 `scripts/ci/run-all-checks.ps1`（说明见 `clients/docs/ops/ci-cd/工程化基建使用指南.md`）。

## 5. 关键文件路径

- 后端解决方案：`server/Neat.sln`
- 后端入口：`server/src/Web/Program.cs`
- 数据库上下文：`server/src/DataAccess/Database/AppDbContext.cs`
- 设计时上下文工厂：`server/src/DataAccess/Database/AppDbContextFactory.cs`
- 数据种子：`server/src/DataAccess/Seeders/`（启动时按 `Order` 自动执行）
- 组合根（DI 注册）：`server/src/Web/Hosting/Composition/`
- 管理后台入口：`clients/admin/src/main.ts`
- 管理后台路由：`clients/admin/src/router/index.ts`
- 文档站配置：`clients/docs/.vitepress/config.mjs`
- 部署编排：`docker-compose.yml`（根目录）

> 注：原「用户端 `clients/web`（Nuxt 3）」已废弃，仓库中不再存在该目录；前端只保留 `clients/admin` 与 `clients/docs`。

## 6. 本地服务端口

| 服务 | 地址 |
| :-- | :-- |
| 后端 API / Swagger | `http://localhost:5200/swagger` |
| 管理后台 admin | `http://localhost:5173` |
| 文档中心 docs | `http://localhost:5184` |
| Seq 日志 | `http://localhost:5341` |

容器内后端监听 **5000**（非 5200），healthcheck 探测 `http://localhost:5000/health/live`。

## 7. 环境与操作约束

- **终端默认是 Windows**：提供命令时使用 PowerShell / CMD 语法，不要直接给 Linux bash 命令（除非明确在服务器或 WSL 执行）。
- **PowerShell 脚本含中文必须存为带 BOM 的 UTF-8**，否则 Windows PowerShell 5.1 会按 ANSI 解码导致乱码与语法错误。
- **Python 脚本读写文件必须显式 `encoding='utf-8'`**，避免 Windows 默认 GBK 导致乱码。
- **应用启动不自动执行 EF 迁移**，本地首跑需手动：`dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext`（`-c` 必填，存在多个 DbContext）。
- **不要读取或修改** `bin`、`obj`、`node_modules`、`.git`、`server/src/Web/wwwroot`（含运行时上传物）、`database/backups` 下的文件。
- **密钥不得入库**：`.env`、`neat-secrets.md`、`appsettings.Local.json` 均已被忽略，新增密钥走同样的机制，不要写进代码或 `docker-compose.yml` 的兜底默认值。
