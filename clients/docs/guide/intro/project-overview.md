---
title: 项目全景与现状基线
order: 999
lastUpdated: true
tags: [neat, 项目全景, 现状基线, 底座, 架构]
---

# 项目全景与现状基线

本文是 Neat 的**一页式总览**：定位、技术栈、monorepo 分层、底座能力矩阵、当前版本与建设进度。新人先读这篇建立全局认知，再进入[快速开始](./getting-started.md)动手。

> **一句话概览**：**Neat 是一个「.NET 8 + Vue 3 全栈开发底座」**（单人维护）。13 个业务域按可复用性分三类——**底座核心域 + 通用业务域保留、垂直业务域（DataOrg/Learning/Testing）可裁剪**；裁剪出的 `neat-template` 是纯净底座快照。作为能跑的项目功能已超 1.0；作为可复现交付的底座，模板裁剪流水线已跑通、`v0.0.7-template` 已发布，剩余缺口是 Redis/MQ 接线与测试用例补强。

---

## 1. 定位与技术栈 (Positioning & Stack)

> **定位（单层）**：**Neat 本身就是「.NET 8 + Vue 3 全栈开发底座」**。项目里的业务模块不是"待产品化的 SaaS 外壳"，而是**附带的、可按需裁剪的样例业务**——用来验证底座能力。底座的纯净交付物 = 从 Neat 裁剪出的 `neat-template` 快照（**生成物，只调试验证、不手改**）。精力只投两处：**底座功能开发** + **少部分通用业务功能**。

按"能否跨项目复用"把 13 个业务域分成三类，这也是裁剪的保留/删除边界：

| 类别 | 域 | 裁剪时 | 精力投入 |
| :-- | :-- | :-- | :-- |
| **底座核心域** | System、Manager、OAuth、Notification、OpenApi（+ Dev 代码生成） | 保留 | 主要 |
| **通用业务域** | Member、Payment、Article、Order、Apply | 保留 | 少部分 |
| **垂直业务域** | DataOrg、Learning、Testing | 可裁剪 | 不投入 |

- **后端栈**：.NET 8 / ASP.NET Core + EF Core + Autofac + Hangfire + Serilog + Seq + RateLimit；数据库 SQL Server 2019（Docker）；缓存抽象 `ICacheService`；文件存阿里云 OSS。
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

图例：✅ 完整 · 🟡 小缺口 · ⚠️ 半成品 · ❌ 缺失。

| 能力域 | 现状 | 判定 |
| :-- | :-- | :-- |
| 数据与持久化 | EF Core CodeFirst+Migrations、泛型仓储+UoW、审计拦截器自动注入、读写分离、种子 | ✅ |
| 认证授权 | Identity+JWT、启动密钥强校验、资源权限 279 处、密码/锁定策略、OAuth | ✅ |
| 多租户 | Site/Channel/Menu/SysApp 多站点底座成型 | ✅ |
| 后台作业 / 实时 | Hangfire(Cron+失败过滤)、SSE + SignalR | ✅ |
| 存储 / IO | 本地+阿里云 OSS、Excel/CSV/Zip 导入导出、OCR/PDF/Word 解析 | 🟡 |
| 可观测性 | Serilog+Seq、限流、健康检查双探针 | 🟡 |
| 前端 + 契约 | 三端齐全、OpenAPI 生成、内部代码生成器 `Dev/CodeGen` | 🟡 |
| **分布式缓存 / MQ** | `CacheExtensions` 只接 InMemory，Redis 包/配置齐备却无分支；`IMqService` 是占位 stub | ⚠️ |
| **回归安全网** | 集成测试底座就绪，真实用例较少；CI 关闭（以裁剪脚本内置构建校验代替） | ❌ |
| **模板裁剪流水线** | 白名单脚本 V3 已落地，一键产出双绿快照，`v0.0.7-template` 已发布 | ✅ |

> **要点**：数据访问、认证授权、多租户是最扎实的底座地基；模板裁剪流水线已跑通并发布快照。**当前主要缺口收敛为：分布式基础设施（Redis/MQ 接线）与测试用例补强**——单机跑没问题，多实例部署或对外复用即暴露短板。

---

## 4. 当前版本与建设进度 (Version & Progress)

- **版本线**：主干最新 tag 为 `v0.0.6`（`v0.0.7` 未打）；`main` 已含 v0.0.7 全部工作量 + 白名单裁剪脚本；模板快照 tag `v0.0.7-template` 已发布到 `neat-template` 仓。
- **仓库卫生**：经历史改写，`.git` pack 从 39.21 MiB 瘦身至 7.13 MiB（-82%），工作树哈希不变（零代码丢失）；`deploy-neat.ps1` 已移除 `git add .` 自动提交。
- **文档站**：一级导航精简为 5 项（开发指南 / 架构与规范 / 业务模块 / 运维手册 / 更新日志）；过程稿已清理；新增[域与模块裁剪约定](../../architecture/standards/domain-module-convention.md)。

**底座建设里程碑**：

| 里程碑 | 完成标志 | 状态 |
| :-- | :-- | :-- |
| M0 门面可用 | 陌生人照文档跑起三端 | ✅ 达成 |
| M1 基建就绪 | /health + CHANGELOG + 锁文件 + CI | ✅ 达成（CI 关闭，以脚本内置校验代替） |
| M2 模板复活 | 一条命令产出双绿快照并发布 | ✅ 达成（`v0.0.7-template` 已发布） |
| M3 底座稳定 | 模块可插拔 + 死链开启 | 🟡 文档分层已启动，其余进行中 |

> **结论**：M0–M2 全达成，Neat 已从"能整体 fork 的活体项目"升级为"可复现交付的底座"。**剩余临门一脚**：Redis/MQ 接线与核心域测试用例补强。

---

## 5. 延伸阅读 (Related Docs)

- [快速开始](./getting-started.md)：本地把 Neat 完整跑起来。
- [目录结构说明](./directory-structure.md)：Monorepo 布局与后端分层职责。
- [域与模块裁剪约定](../../architecture/standards/domain-module-convention.md)：业务域如何摆放才能被干净裁剪。
- [项目模板化实施手册 (SOP)](../../architecture/template/project-template-sop.md)：如何一键裁剪产出 `neat-template` 快照。
- [更新日志](../../changes/changelog.md)：各版本变更。
