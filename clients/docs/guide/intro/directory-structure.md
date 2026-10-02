---
title: 目录结构说明
order: 999
lastUpdated: true
tags: [neat, 目录结构, monorepo, 底座]
summary: "Neat pnpm monorepo 的底座级目录职责说明：server 后端分层、clients 前端应用、packages 共享包与 database/deploy/scripts 等顶层目录的定位；不涉及任何具体业务模块。"
---

# 目录结构说明

Neat 是一个基于 **pnpm workspace** 的 Monorepo：后端 (.NET 8)、多前端应用、文档站与共享包在同一仓库内统一管理。本文只说明**底座级**目录职责与分层约定，帮助新成员快速定位代码，**不涉及任何具体业务模块**的实现细节。

## 1. 顶层结构

```text
neat/
├── server/              # 后端服务 (.NET 8, Clean Architecture 分层)
├── clients/             # 前端应用集合 (admin / web / docs)
├── packages/            # 前端共享包 (@app/shared)
├── database/            # 数据库资源 (backups / scripts / seeds)
├── deploy/              # 部署资源 (docker / nginx / env 模板)
├── scripts/             # 仓库级工具脚本
├── docker-compose.yml   # 本地/服务器容器编排
├── pnpm-workspace.yaml  # pnpm 工作区定义
├── package.json         # 工作区根清单
├── .husky/              # Git 钩子 (lint-staged 提交前校验)
└── .env                 # 本地/容器环境变量 (真实密钥不入库)
```

## 2. 后端分层 (server/)

`server/` 是 .NET 8 解决方案 (`Neat.sln`)，采用 Clean Architecture 分层。`Web` 作为组合根引用其余各项目；`Contracts` 为最内层抽象，被各层依赖且不含实现。公共编译属性集中在 `Directory.Build.props`。

| 项目 | 职责 |
| :-- | :-- |
| `Contracts` | 接口与抽象契约 (如 `IBaseService`)，被各层依赖，不含实现 |
| `Domain` | 领域实体与 DTO (含 `Dtos/Config` 配置结构) |
| `Core` | 基础设施与通用能力：`Common/Helpers` (纯工具)、`Common/Infrastructure` (Storage / Cache / Security / Email / Sms 等设施服务)、`Options` (强类型配置类) |
| `DataAccess` | EF Core 数据访问：DbContext、读写分离、数据库迁移 |
| `Services` | 应用/业务服务实现 |
| `Web` | API 入口：Controllers、`Program.cs`、`Extensions` 注册、`appsettings.*` |
| `Background` | 后台任务 / 作业 |
| `tests/` | `UnitTests` 与 `IntegrationTests` |

> **要点**：`Core` 区分「纯工具类 (Helpers)」与「设施服务 (Infrastructure)」——前者无外部依赖、可直接调用，后者面向接口 + DI 管理、可替换可测试。分层原则详见 [技术设施层构建与分层方案](../infrastructure/core-setup/program-refactoring.md)。

## 3. 前端应用 (clients/)

| 目录 | 技术栈 | 定位 |
| :-- | :-- | :-- |
| `admin/` | Vue 3 + Vite + Element Plus | 管理后台 (`@app/admin`) |
| `web/` | Nuxt 3 | 用户端站点 |
| `docs/` | VitePress | 本文档站 (`@app/docs`) |

三个前端通过 `packages/shared` (`@app/shared`) 复用公共代码；`admin` / `web` 均用 `openapi-generator` 从后端 Swagger 生成类型化 API 客户端。

## 4. 支撑目录

- **`database/`**：`backups/` (备份)、`scripts/` (维护脚本)、`seeds/` (种子数据)。
- **`deploy/`**：容器与 nginx 配置、`example.env` 环境变量模板、部署脚本。
- **`scripts/`**：仓库级工具脚本（文档链接修复、文件名标准化等）。

> 上述目录的**命名规范**（全小写、下划线分隔、禁止中文与空格）见 [目录结构与脚本说明](../../architecture/standards/directory-structure-scripts.md)。

## 5. 关联文档

- [快速开始](./getting-started.md) —— 环境准备与首次运行
- [配置说明](./configuration.md) —— 配置系统与环境变量
- [配置系统架构设计](../infrastructure/configuration/configuration-architecture.md) —— 文件 + 数据库混合策略的实现细节
