---
title: 目录结构说明
order: 999
lastUpdated: true
tags: [neat, 目录结构, 底座]
summary: "Neat 的底座级目录职责：server 服务端工作区（src/tests/build 三分）、clients 前端应用，以及 database/deploy/scripts 顶层目录的定位；不涉及具体业务模块。"
---

# 目录结构说明

Neat 是「后端 (.NET 8) + 前端应用 + 文档站」的单仓库项目，前端 admin 与 docs 各自独立安装与启动。本文只说明**底座级**目录职责与分层约定，帮助新成员快速定位代码，**不涉及任何具体业务模块**。

> **一句话结论**：`server/` 就是 Neat 的完整服务端工作区——所有后端代码、测试与构建入口都在此闭环，内部只做 `src / tests / build` 一层必要分区，不再继续套娃。

## 1. 顶层结构

```text
neat/
├── server/              # 服务端工作区 (.NET 8, Clean Architecture)
├── clients/             # 前端应用集合 (admin / docs)
├── database/            # 数据库资源 (backups / scripts / seeds)
├── deploy/              # 部署资源 (docker / nginx / env 模板)
├── scripts/             # 仓库级工具脚本
├── docker-compose.yml   # 全栈容器编排 (保留在仓库根)
└── .env                 # 本地/容器环境变量 (真实密钥不入库)
```

## 2. 服务端工作区 (server/)

`server/` 是服务端统一收口的子工作区，内部只允许三类一级分区：

```text
server/
├── src/                  # 生产代码 (仅此目录放 .csproj 生产项目)
├── tests/                # 测试项目
├── build/                # 构建与镜像入口
├── Directory.Build.props # 覆盖 src/ 与 tests/ 的公共编译属性
└── Neat.sln              # 解决方案 (保留在 server 根，不提到仓库根)
```

解决方案与公共编译属性刻意留在 `server/` 根：这样 `server/` 就是一个边界清楚、可独立理解的完整后端工作区，而不是与前端、部署脚本再次平铺。

### 2.1 server/src/ —— 生产项目

`src/` 只放生产项目，采用 Clean Architecture 分层，依赖单向收口：

| 项目 | 职责 |
| :-- | :-- |
| `Contracts` | 接口与抽象契约（如 `IBaseService`），被各层依赖，不含实现 |
| `Domain` | 领域实体、DTO 与映射 |
| `Core` | 底层技术能力与横切基础设施：`Attributes/Constants/Enums/Exceptions/Extensions/Helpers/Models/Options` 与 `Infrastructure/` |
| `DataAccess` | EF Core 数据访问：DbContext、读写分离、迁移、种子、拦截器 |
| `Services` | 应用/业务服务实现 |
| `Web` | 启动与 API 入口：`Program.cs`、Controllers/Areas、Filters、Middlewares、HealthChecks |

依赖流向为 `Web → Services → DataAccess → Domain`，`Contracts` 与 `Core` 作为横切基础层被各层引用，**严禁反向依赖与跨层直达**。

### 2.2 Services 的内部口径

`Services` 只保留两类稳定子目录：

- `Modules/`：按业务域划分的服务实现（如 `Manager`、`Notification`、`OAuth`、`System`）。
- `Shared/`：多个业务模块共用的应用层能力（如 `BackgroundJobs`、`Foundation`）。

> **要点**：`BackgroundJobs` 属于共享应用能力而非业务模块，必须落在 `Services/Shared/`，不得回到 `Services` 根下。未来若外部适配规模变大，可再新增 `Integrations/`，但**不预建空目录**。

### 2.3 server/tests/ —— 测试

- `UnitTests/`：单元测试与架构围栏测试。
- `IntegrationTests/`：接口 / 数据集成测试。

测试代码不得夹回 `src/` 任一项目目录；新增测试项目统一归入 `server/tests/`。

### 2.4 server/build/ —— 构建入口

- `docker/Web.Dockerfile`：后端镜像构建入口（已从 `Web/` 项目目录中抽离）。
- `scripts/`：保留位，用于后续服务端专用构建 / 打包脚本。

> 注意：全栈编排的 `docker-compose.yml` 仍留在仓库根，因为它编排的是整个仓库而非仅后端。

## 3. 前端应用 (clients/)

| 目录 | 技术栈 | 定位 |
| :-- | :-- | :-- |
| `admin/` | Vue 3 + Vite + Element Plus | 管理后台 |
| `docs/` | VitePress | 本文档站 |

`admin` 用 `openapi-generator` 从后端 Swagger 生成类型化 API 客户端；共享工具内联在 `clients/admin/src/utils/shared/`。用户端 `web`（Nuxt 3）已废弃，不在底座范围内。

## 4. 支撑目录

- **`database/`**：`backups/`（备份）、`scripts/`（维护脚本）、`seeds/`（种子数据）。
- **`deploy/`**：容器与 nginx 配置、`example.env` 环境变量模板、部署脚本。
- **`scripts/`**：仓库级工具脚本（文档链接修复、模板裁剪等）。

> 上述目录的**命名规范**（全小写、下划线分隔、禁止中文与空格）见 [目录结构与脚本说明](../../architecture/standards/directory-structure-scripts.md)。

## 5. 关联文档

- [快速开始](./getting-started.md) —— 环境准备与首次运行
- [配置说明](./configuration.md) —— 配置系统与环境变量
- [API 设计规范](../../architecture/standards/api-design-specs.md) —— 后端接口的目录 / 路由 / 分组约定
