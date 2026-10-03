---
title: 配置说明
order: 999
lastUpdated: true
tags: [neat, 配置, appsettings, 环境变量, 底座]
summary: "Neat 底座级配置概览：文件+数据库混合策略、后端多环境 appsettings 与加载优先级、密钥与环境变量约定、前端 .env 与 Options 模式。只讲机制与约定，不含具体业务配置项；深入实现链接到配置系统架构文档。"
---

# 配置说明

Neat 采用 **「文件 + 数据库」混合配置策略**，结合 ASP.NET Core 的 `Options` 模式：基础设施与密钥走静态文件/环境变量，业务规则走数据库动态配置。本文是**底座级入口概览**，只讲配置机制与约定；具体实现与「如何新增业务配置」见 [配置系统架构设计](../infrastructure/configuration/configuration-architecture.md)。

## 1. 配置分层

| 层级 | 存储位置 | 适用 | 生效方式 |
| :-- | :-- | :-- | :-- |
| **L1 静态配置** | `appsettings.*` / 环境变量 | 基础设施、密钥、不可变参数 | 需重启 |
| **L2 动态配置** | 数据库 `SysConfig` 表 | 业务规则、运营开关 | 实时 (含缓存) |

> **安全红线**：密码、密钥、Token 等敏感信息**只能**放环境变量或 `appsettings`，**严禁**写入数据库 `SysConfig`；配置接口对前端**脱敏**（只返回状态标识，不返回明文）。

## 2. 后端多环境配置 (appsettings)

配置文件位于 `server/src/Web/`，按环境拆分，由 `ASPNETCORE_ENVIRONMENT` 选择：

```text
appsettings.json              # 基础配置 (所有环境共用)
appsettings.Development.json  # 开发环境覆盖
appsettings.Local.json        # 本地个人覆盖 (不入库)
appsettings.Production.json   # 生产环境覆盖
```

**加载优先级**（后者覆盖前者）：`appsettings.json` < `appsettings.{Environment}.json` < 环境变量 < 命令行参数。

基础 `appsettings.json` 的**主要配置节**（底座级）：

| 配置节 | 用途 |
| :-- | :-- |
| `Serilog` | 结构化日志 (Console / File / Seq) |
| `ConnectionStrings` | 数据库类型、读写分离策略与连接串 |
| `IdentitySettings` | 密码策略、账户锁定、JWT 参数 |
| `CacheSettings` | 缓存开关与提供者 (InMemory / Redis) |
| `FileServer` | 文件存储提供者 (如 `aliyun-oss`) |
| `Aliyun` | OSS / 百炼 / OCR / 短信 等集成参数 |

### 连接串与读写分离

`ConnectionStrings` 支持一写多读：`WriteConnection` 为写库、`ReadConnectionList` 为读库数组，配合 `DBType`、`Strategy` 实现读写分离。下例为**占位符**，真实密钥请放环境变量，**勿硬编码、勿提交**：

```json
{
  "ConnectionStrings": {
    "DBType": "SqlServer",
    "Strategy": "Random",
    "WriteConnection": "server=.;Database=Neat;User Id=sa;Password=<from-env>;",
    "ReadConnectionList": [
      "server=.;Database=Neat;User Id=sa;Password=<from-env>;"
    ]
  }
}
```

读写分离机制详见 [读写分离架构](../../architecture/data-access/read-write-splitting/)；设计时迁移使用环境变量 `NEAT_DESIGNTIME_CONNECTION`（见 [快速开始](./getting-started.md)）。

## 3. 环境变量与密钥

- **来源**：生产/容器环境通过环境变量注入密钥，模板见 `deploy/example.env`（含 `DB_PASSWORD`、`DB_NAME`、`WEB_PORT`、`ADMIN_PORT`、`ALIYUN_ACCESS_KEY_ID/SECRET`、`ALIYUN_BAILIAN_API_KEY`、`JWT_SECRET_KEY` 等）。
- **约定**：`.env` 只放非敏感或占位值；真实密钥不入库。仓库根 `.env` 供 `docker-compose` 使用。
- **强类型绑定**：静态配置统一走 `Options` 模式——在 `server/src/Core/Options` 定义配置类，在 `server/src/Web/Extensions` 绑定配置节，服务中注入 `IOptions<T>` 使用。

## 4. 前端配置

- **admin (Vue 3 + Vite)**：环境变量文件 `.env`（共用）、`.env.development`、`.env.production`；变量以 `VITE_` 前缀，通过 `import.meta.env.VITE_*` 读取（如 `VITE_APP_TITLE`、API 地址）。
- **web (Nuxt 3)**：运行时配置在 `nuxt.config.ts` 的 `runtimeConfig` 中定义。

## 5. 动态配置 (L2)

业务规则类配置存于数据库 `SysConfig` 表（Key-Value + JSON 结构），实时生效并带缓存，无需重启。**这属于业务层能力**，本节仅说明其存在与边界；新增业务配置的完整流程见 [配置系统架构设计](../infrastructure/configuration/configuration-architecture.md) 与 [配置系统使用指南](../infrastructure/configuration/configuration-guide.md)。

## 6. 关联文档

- [目录结构说明](./directory-structure.md) —— Monorepo 与后端分层
- [配置管理规范](../../architecture/standards/configuration-spec.md) —— 配置口径与命名约定
- [配置系统架构设计](../infrastructure/configuration/configuration-architecture.md) —— 混合策略实现细节
