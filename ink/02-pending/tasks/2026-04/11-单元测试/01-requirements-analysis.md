# 需求分析：API自动化、日志体系与单元测试

> **文档日期**: 2026-04-10
> **状态**: 待评审
> **优先级**: 详见下文分析

## 1. 背景与核心问题

作为一个面向**独立开发者 (Solo Developer)** 的 **.NET 模板项目 (Template Project)**，我们需要在“功能丰富度”与“开发效率/上手难度”之间找到平衡点。

用户提出的三个需求：
1.  **API 契约自动化** (NSwag/OpenAPI)
2.  **结构化日志体系** (Serilog + Seq)
3.  **单元测试** (Unit Testing)

本文档将分析这三个需求对于“模板项目”的必要性、优先级及实施策略。

---

## 2. 需求详细分析

### 2.1 [DX] API 契约自动化 (API Contract Automation)

*   **现状**: 前端 (Vue/React) 需要手动编写 API 调用代码 (`request.get('/api/user')`) 和 TypeScript 类型定义 (`interface UserDto`).
*   **痛点**:
    *   **重复劳动**: 后端改了 DTO，前端要手动同步，容易漏改。
    *   **低级错误**: 拼写错误 (`useId` vs `userId`)、类型不匹配。
    *   **维护成本**: 随着项目变大，API 管理混乱。
*   **对于独立开发者的价值**: **极高**。独立开发者通常是全栈，一人分饰两角。自动化能减少 50% 的“无脑搬运”工作，让开发者专注于业务逻辑。
*   **对于模板项目的价值**: **核心竞争力**。一个现代化的 .NET + Vue 模板，如果还需要手写 API 调用，会被认为“落后”。
*   **推荐方案**: 集成 **NSwag** 或 **OpenAPI Generator**。
    *   后端: 配置 Swagger/OpenAPI 输出 JSON。
    *   前端: 配置脚本 (`npm run gen:api`) 自动生成 `src/api/client.ts` 和 `src/types/*.ts`。

### 2.2 [INFRA] 结构化日志体系 (Structured Logging)

*   **现状**: 可能仅使用 ASP.NET Core 默认日志，输出到 Console 或简单的文本文件。
*   **痛点**:
    *   **排查困难**: 生产环境报错时，只有一行 Exception，不知道上下文 (哪个用户？哪个请求参数？)。
    *   **无法检索**: 文本日志难以搜索 (如“查找 UserID=100 的所有错误”)。
    *   **无链路追踪**: 微服务或多模块调用时，无法串联请求。
*   **对于独立开发者的价值**: **高**。独立开发者没有运维团队，出现 Bug 必须快速定位。Seq (免费版) + Serilog 是 .NET 生态的神器，部署简单，查询强大。
*   **对于模板项目的价值**: **基础设施**。模板应该“开箱即用”地配置好这些基础设施，用户只需修改连接字符串。
*   **推荐方案**: **Serilog**。
    *   Sinks: Console (开发), File (保底), Seq (推荐), OpenTelemetry (未来扩展)。
    *   Enrichers: `LogContext`, `RequestId`, `UserId`, `MachineName`。

### 2.3 [TEST] 单元测试 (Unit Testing)

*   **现状**: 缺乏测试。
*   **痛点**:
    *   **重构恐惧**: 修改核心代码 (如 Auth, BaseService) 时，不敢保证不破坏现有功能。
    *   **回归测试成本**: 每次发布都要手动点一遍所有功能。
*   **对于独立开发者的价值**: **中/低 (在 MVP 阶段)**。
    *   独立开发者追求速度 (Time to Market)。写完业务代码再写测试，工作量翻倍。
    *   通常只对“复杂逻辑”或“核心工具类”写测试。CRUD 业务往往靠手动测试。
*   **对于模板项目的价值**: **高 (作为产品质量保证)**。
    *   **模板本身必须稳**：用户基于你的模板开发，如果模板的基础设施 (Auth, Cache, Helper) 有 Bug，用户会崩溃。
    *   **示例作用**：模板需要提供“如何写测试”的最佳实践代码 (Test Project Structure, Fixtures, Mocking)。
*   **推荐方案**: **xUnit + FluentAssertions + Moq**。
    *   **不要追求 100% 覆盖率**。
    *   **重点覆盖**: 核心基础设施 (Utilities, Extensions, Auth Handler) 和 关键业务流 (Order Calculation)。
    *   **集成测试 (Integration Test)**: 使用 `WebApplicationFactory` 对 API 进行端到端测试，这对 CRUD 类型的项目性价比最高。

---

## 3. 优先级与决策 (Prioritization)

作为“独立开发者模板”，我们的核心目标是 **提效** 和 **稳健**。

| 排名 | 需求项 | 优先级 | 理由 |
| :--- | :--- | :--- | :--- |
| **1** | **结构化日志体系** | **P0 (Must)** | 基础设施，成本低，收益大。一旦项目启动，日志就是救命稻草。模板必须内置。 |
| **2** | **API 契约自动化** | **P1 (Should)** | 极大的 DX (开发体验) 提升。这是区分“普通模板”和“高效模板”的关键特性。 |
| **3** | **单元测试** | **P2 (Could)** | 作为一个模板产品，需要有测试来保证基座质量。但对于用户来说，这是一个“可选项”。建议先搭建框架，写几个核心测试用例即可。 |

---

## 4. 实施路线图 (Roadmap)

### 第一阶段：基石稳固 (Log & Infra)
1.  引入 **Serilog** 全家桶。
2.  配置 **RequestID** 中间件 (确保每个请求有唯一 ID 并注入日志上下文)。
3.  配置 **GlobalExceptionFilter**，确保未捕获异常也能被结构化记录。
4.  Docker Compose 中添加 **Seq** 服务 (开发环境可选)。

### 第二阶段：开发提效 (API Gen)
1.  后端：优化 Swagger 配置，确保生成的 OperationId 规范 (如 `User_GetList` 而不是 `ApiUserGetListGet`)。
2.  前端：引入 `openapi-typescript-codegen` 或 NSwag CLI。
3.  编写 `npm run api` 脚本，实现一键同步。

### 第三阶段：质量保障 (Test)
1.  创建 `Neat.Test` 项目 (xUnit)。
2.  搭建 `IntegrationTestBase` (基于 WebApplicationFactory, 内存数据库或 TestContainer)。
3.  为 `Login` 接口和 `CodeGen` 工具类编写测试用例作为示例。

---

## 5. 结论

**全部都要做，但分步走。**

对于独立开发者而言，**日志**是运维的底线，**API 生成**是开发的加速器，**测试**是长期的保险。
建议立即着手实施 **日志体系** 和 **API 自动化**，这两者对用户体验的提升是最直接的。单元测试可以先搭建框架，后续逐步补充。
