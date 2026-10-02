---
title: 项目全景与现状基线
order: 999
lastUpdated: true
tags: [neat, 项目全景, 现状基线, 底座, 架构]
---

# 项目全景与现状基线

本文是 Neat 的**一页式总览**：定位、技术栈、monorepo 分层、底座能力矩阵、当前版本与建设进度、2.0 迭代规划。新人先读这篇建立全局认知，再进入[快速开始](./getting-started.md)动手。

> **一句话概览**：**Neat 是一个「.NET 8 + Vue 3 全栈开发底座」**（单人维护）。13 个业务域按可复用性分三类——**底座核心域 + 通用业务域保留、垂直业务域（DataOrg/Learning/Testing）可裁剪**；裁剪出的 `neat-template` 是纯净底座快照。作为能跑的项目功能已超 1.0；作为可复现交付的底座，模板裁剪流水线已跑通、`v0.0.7-template` 已发布，**当前版本（1.x）的能力矩阵已全部达成**。有意不做进本版的能力（消息队列、测试隔离、授权覆盖、限流挂载等）见第 5 节。

---

## 1. 定位与技术栈 (Positioning & Stack)

> **定位（单层）**：**Neat 本身就是「.NET 8 + Vue 3 全栈开发底座」**。项目里的业务模块不是"待产品化的 SaaS 外壳"，而是**附带的、可按需裁剪的样例业务**——用来验证底座能力。底座的纯净交付物 = 从 Neat 裁剪出的 `neat-template` 快照（**生成物，只调试验证、不手改**）。精力只投两处：**底座功能开发** + **少部分通用业务功能**。

按"能否跨项目复用"把 13 个业务域分成三类，这也是裁剪的保留/删除边界：

| 类别 | 域 | 裁剪时 | 精力投入 |
| :-- | :-- | :-- | :-- |
| **底座核心域** | System、Manager、OAuth、Notification、OpenApi（+ Dev 代码生成） | 保留 | 主要 |
| **通用业务域** | Member、Payment、Article、Order、Apply | 保留 | 少部分 |
| **垂直业务域** | DataOrg、Learning、Testing | 可裁剪 | 不投入 |

- **后端栈**：.NET 8 / ASP.NET Core + EF Core + Autofac + Hangfire + Serilog + Seq + RateLimit；数据库 SQL Server 2019（Docker）；缓存抽象 `ICacheService`（InMemory / Redis 双实现，Redis 连接失败可按配置回退内存）；文件存阿里云 OSS。
- **前端栈**：Nuxt 3（web，SSR）+ Vite + Vue 3（admin）+ VitePress（docs）；Element Plus + Pinia；pnpm 9 workspace + eslint(antfu) + husky。
- **契约**：前后端靠 **OpenAPI 生成**（swagger → typescript-fetch/axios），生成物在 `clients/*/api/generated/`。
- **交付物形态**：Neat = 底座活体开发仓（持续开发核心域与通用业务域）；`neat-template` = 裁剪出的纯净快照（冻结的生成物，只在裁剪后调试确认能编译能跑，不手改）。

---

## 2. Monorepo 结构与规模 (Layering & Scale)

**server（.NET 8 Clean Architecture，不含 Migrations/generated）：**

| 层 | 职责 | 规模 |
| :-- | :-- | :-- |
| Domain | 领域实体/模型（最大，复杂度集中点） | 257 文件 / ~25.3k 行 |
| Web | API：70 Controller + Filters + Extensions | 106 文件 / ~18.4k 行 |
| Services | 业务服务实现 | 96 文件 / ~15.1k 行 |
| Core | 常量/助手/权限码/基础设施 | 137 文件 / ~9.9k 行 |
| DataAccess | EF Core + Repository/UoW + 种子 | 52 文件 / ~4.2k 行 |
| Contracts | DTO 契约 | 69 文件 / ~2.5k 行 |

- **依赖方向**：Web → Services → DataAccess → Domain，Contracts/Core 横切。方向正确、分层清晰。
- **前端三端**：`clients/admin`（管理后台）、`clients/web`（C 端 Nuxt SSR）、`clients/docs`（本 VitePress 文档站）、`packages/shared`（`@app/shared`，`workspace:^`）。
- **业务域分布（13 域，反映重心）**：System(19) > Testing(9) > Member(7) > Article(6) > Learning(5)=Payment(5) > Apply(4)=Manager(4) > DataOrg(3)=Notification(3) > OpenApi(2) > OAuth(1)=Order(1)；另有 `Areas/Dev`（代码生成器）。详见[目录结构说明](./directory-structure.md)。

---

## 3. 底座能力矩阵 (Capability Matrix)

本表只列**当前版本（1.x）已完成**的能力，因此判定统一为 ✅；有意不做进本版的能力见第 5 节。

| 能力域 | 现状 | 判定 |
| :-- | :-- | :-- |
| 数据与持久化 | EF Core CodeFirst+Migrations、泛型仓储+UoW、审计拦截器自动注入、读写分离、种子 | ✅ |
| 认证授权 | Identity+JWT、启动密钥强校验、权限模型统一为 `PermissionAuthorize` 权限码（279 处，支持 `{参数}` 动态占位符，旧 `AuthorizeFilter` 已删除）、密码/锁定策略、OAuth | ✅ |
| 多租户 | Site/Channel/Menu/SysApp 多站点底座成型 | ✅ |
| 后台作业 / 实时 | Hangfire(Cron+失败过滤)、SSE + SignalR | ✅ |
| 存储 / IO | 本地+阿里云 OSS、Excel/CSV/Zip 导入导出、OCR/PDF/Word 解析 | ✅ |
| 可观测性 | Serilog+Seq 结构化日志、双探针健康检查（`/health` 就绪 + `/health/live` 存活） | ✅ |
| 前端 + 契约 | 三端齐全、OpenAPI 生成、内部代码生成器 `Dev/CodeGen` | ✅ |
| 分布式缓存 | `AddCacheModule` 支持 `Provider=InMemory\|Redis`，`RedisCacheService` 提供读写、SCAN 游标模式清理与故障回退，编排含 `neat-redis` | ✅ |
| 回归安全网 | 集成测试底座（真实库 + 事务框架）+ Manager/System 两大模块 P0 冒烟用例（集成 79 条 + 单元 3 条全绿） | ✅ |
| 模板裁剪流水线 | 白名单脚本 V3 已落地，一键产出双绿快照，`v0.0.7-template` 已发布 | ✅ |

> **要点**：数据访问、认证授权、多租户是最扎实的底座地基；模板裁剪流水线已跑通并发布快照；缓存已支持 Redis 多实例共享。**当前版本能力矩阵已全部达成**，下一步的增强项统一收敛在第 5 节。

---

## 4. 当前版本与建设进度 (Version & Progress)

- **版本线**：主干最新 tag 为 `v0.0.6`（`v0.0.7` 未打）；`main` 已含 v0.0.7 全部工作量 + 白名单裁剪脚本；模板快照 tag `v0.0.7-template` 已发布到 `neat-template` 仓。
- **仓库卫生**：经历史改写，`.git` pack 从 39.21 MiB 瘦身至 7.13 MiB（-82%），工作树哈希不变（零代码丢失）；`deploy-neat.ps1` 已移除 `git add .` 自动提交。
- **安全基线**：编排内**不再有任何默认口令**（缺少 `DB_PASSWORD` 时 `docker compose` 直接报错退出并给出提示）；数据库端口默认不对宿主机暴露、Seq 面板仅绑定回环地址；开发环境的明文连接串已从 `appsettings.Development.json` 移出；密钥生成、轮换与「历史泄露」处理流程见 `deploy/README.md`。
- **文档站**：一级导航精简为 5 项（开发指南 / 架构与规范 / 业务模块 / 运维手册 / 更新日志）；过程稿已清理；新增[域与模块裁剪约定](../../architecture/standards/domain-module-convention.md)；**死链门禁已恢复**——`ignoreDeadLinks` 由全局 `true` 收紧为「仅豁免 localhost」的精准白名单，178 篇文档零断链构建（`pnpm build:docs`）。

**底座建设里程碑**：

| 里程碑 | 完成标志 | 状态 |
| :-- | :-- | :-- |
| M0 门面可用 | 陌生人照文档跑起三端 | ✅ 达成 |
| M1 基建就绪 | /health + CHANGELOG + 锁文件 | ✅ 达成（构建校验以内置脚本代替，刻意不引入 CI） |
| M2 模板复活 | 一条命令产出双绿快照并发布 | ✅ 达成（`v0.0.7-template` 已发布） |

> **结论**：M0–M2 全达成，Neat 已从"能整体 fork 的活体项目"升级为"可复现交付的底座"，当前版本能力矩阵全绿；后续增强项统一收敛在第 5 节。

---

## 5. 2.0 迭代规划 (Roadmap)

本节收纳**有意不做进当前版本**的能力，作为 2.0 的迭代候选。它们不影响 1.x 的可用性——单实例部署与二次开发都够用；但要做多实例部署或对外复用时，会显出短板。某项一旦落地，即从本节移除并并入第 3 节的能力矩阵。

状态标记：⬜ = 待开始。

| 候选项 | 现状 | 2.0 目标 |
| :-- | :-- | :-- |
| ⬜ 消息队列 | `IMqService` 是占位 stub，未接真实 MQ | 接入真实 MQ，支撑异步解耦与事件驱动 |
| ⬜ 测试隔离 | 每用例事务回滚未真正生效，写入会落库 | 回滚真正生效，用例之间零污染 |
| ⬜ 授权覆盖 | 22 个控制器未挂授权特性 | 管理端 CRUD 补权限码，匿名端点显式声明 |
| ⬜ 限流挂载 | 策略已定义但无人使用，也无全局限流 | 登录/短信/支付回调挂严格策略 + 全局限流 |
| ⬜ 模块可插拔 | 业务域与底座仍存在耦合 | 可按配置裁剪与装配业务域 |
| ⬜ 前端生成物治理 | 存在零引用生成代码与生成器配置漂移 | 清死代码、统一生成真源、补校验脚本 |

- ⬜ **消息队列**：耗时动作（通知、索引、回调重试）目前同步做或靠 Hangfire 兜底。目标接入 RabbitMQ 或 Kafka（二选一）落地「发布/订阅 + 重试 + 死信」最小闭环；选型前需先确认是否接受多一个中间件容器。
- ⬜ **测试底座事务隔离**：框架已提供「每用例开事务、结束回滚」与 79 条冒烟用例，但实测回滚未真正生效——`TestServer` 不继承调用方的 `ExecutionContext`，`AsyncLocal` 在请求管线内读到 `null`，`AppDbContext` 回落到「启动连接」自动提交。候选方案：静态作用域 + 测试专用事务管理器，或每测试类独立库。
- ⬜ **授权覆盖收口**：69 个控制器中 22 个未挂任何授权特性，其中支付/验证码/OAuth 回调属刻意匿名，其余（Learning / Testing / Template 等管理端 CRUD）需补 `[PermissionAuthorize]`，并给匿名端点显式标注 `[AllowAnonymous]` 以消除歧义。
- ⬜ **限流策略挂载**：`StrictPolicy`（登录/短信）与 `GeneralPolicy` 已定义，但没有任何端点使用、也未配置 `GlobalLimiter`，等于限流实际未生效。
- ⬜ **模块可插拔**：业务域与底座仍有直接引用，裁剪依赖白名单脚本删代码，而非按配置装配。
- ⬜ **前端生成物与脚本治理**：`clients/web` 存在整套零引用生成代码（且残留 axios 与 fetch 两套产物）、生成器版本与生成类型在三处配置中不一致、根脚本缺少 `typecheck` / `test` 入口。
- ⬜ **其余打磨项**：此前标注为「小缺口」的存储/IO、可观测性、前端契约三处待逐项具体化；已知一例是生产环境 Serilog 的 Seq 地址与编排里的服务名/端口不一致。

> **不在规划内**：**CI 流水线刻意不引入**（以裁剪脚本内置构建校验代替，属设计选择而非缺口）；垂直业务域（DataOrg / Learning / Testing）作为可裁剪的样例业务，不投入迭代。

---

## 6. 延伸阅读 (Related Docs)

- [快速开始](./getting-started.md)：本地把 Neat 完整跑起来。
- [目录结构说明](./directory-structure.md)：Monorepo 布局与后端分层职责。
- [域与模块裁剪约定](../../architecture/standards/domain-module-convention.md)：业务域如何摆放才能被干净裁剪。
- [项目模板化实施手册 (SOP)](../../architecture/template/project-template-sop.md)：如何一键裁剪产出 `neat-template` 快照。
- [更新日志](../../changes/changelog.md)：各版本变更。
