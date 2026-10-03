# 简序 · Neat 底座模板

> **一套 .NET 8 + Vue 3 的企业级全栈开发底座：系统与权限内核，开箱即用。**

本仓库是由 **Neat** 主项目通过裁剪脚本单向导出的**精简快照**，只保留系统/权限内核，用于快速启动新项目。

---

## 包含什么

- **后端**：`System`、`Manager`、`OAuth`、`Notification`、`OpenApi`
- **管理端**：`clients/admin`（Vue 3 + Vite + Element Plus + Pinia）
- **文档站**：`clients/docs`（VitePress）

## 不包含什么

- **业务模块**：内容、会员、订单、报名、学习、实训等——属于主项目的业务外壳，不进公开模板
- **用户端**：前台 C 端不在本模板范围内

> 裁剪是**单向流动**：不在本仓库里改代码。发现缺陷请回 Neat 主项目修复，再重新导出快照。

---

## 项目结构

```text
neat/
├─ clients/                 # 前端应用（各自独立安装与启动）
│  ├─ admin/                # 管理后台：Vue 3 + Vite + Element Plus + Pinia
│  └─ docs/                 # 文档中心：VitePress
├─ server/                  # 后端：.NET 8 Clean Architecture
│  ├─ Web/                  # 启动项目与 API（Controller / Filters / Extensions）
│  ├─ Services/             # 服务实现
│  ├─ Domain/               # 领域实体与 DTO
│  ├─ DataAccess/           # AppDbContext + 仓储/UoW + Migrations + Seeders
│  ├─ Contracts/            # 接口契约
│  ├─ Core/                 # 常量 / 助手 / 权限码 / 基础设施
│  ├─ tests/                # UnitTests + IntegrationTests
│  └─ Neat.sln
├─ database/                # SQL 脚本
├─ deploy/                  # Nginx 配置、example.env、部署脚本
├─ docker-compose.yml       # sqlserver + seq + api + gateway 编排
```

---

## 技术栈

| 领域 | 技术 |
| :--- | :--- |
| **后端** | .NET 8 / ASP.NET Core Web API、EF Core、Autofac、Hangfire、Serilog + Seq、AspNetCoreRateLimit |
| **管理端** | Vue 3、Vite、Pinia、Element Plus、vue-i18n |
| **文档站** | VitePress |
| **数据库** | SQL Server 2019（Docker），读写分离（WriteConnection + ReadConnectionList） |
| **工程化** | pnpm、ESLint（@antfu/eslint-config） |

---

## 快速开始

### 环境要求

- **.NET SDK** 8.0+
- **Node.js** 18+ 与 **pnpm** 9+
- **Docker Desktop**（用于 SQL Server 与 Seq）

### 1. 安装依赖

admin 与 docs 各自独立安装：

```bash
cd clients/admin && pnpm install   # 管理后台
cd clients/docs && pnpm install    # 文档中心
```

### 2. 启动数据库

```bash
docker network create service_mesh      # compose 声明的 external 网络，首次需手动创建
docker compose up -d neat-sqlserver seq
```

数据库连接信息通过根目录 `.env` 提供（参考 `deploy/example.env`）：`DB_PASSWORD` 是**必填项**，缺失时 compose 会直接报错退出。

### 3. 初始化数据库结构

```bash
dotnet tool install --global dotnet-ef   # 仅首次
dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext
```

### 4. 启动后端

```bash
dotnet run --project server/Web
```

后端默认监听 <http://localhost:5200>，Swagger 分组文档在 <http://localhost:5200/swagger>。

> **注意**：JWT 密钥缺失或短于 32 字节、数据库连接串缺失时，应用都会**启动即失败**（刻意的快速失败设计）。
> 本地开发请把这两项写入 `server/src/Web/appsettings.Local.json`（已被 `.gitignore` 忽略），
> 或改用环境变量 `IdentitySettings__Jwt__SecretKey` / `ConnectionStrings__WriteConnection` 注入。

### 5. 启动管理端与文档

各自独立启动：

```bash
cd clients/admin && pnpm dev    # 管理后台 → http://localhost:5173
cd clients/docs && pnpm dev     # 文档中心 → http://localhost:5184
```

---

## 从模板启动一个新项目

1. **重命名**：全局替换 `Neat` → `MyProject`，改 `server/src/Web/appsettings.json` 连接串
2. **初始化**：`cd clients/admin && pnpm install` → `dotnet restore` → `dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext`
3. **开发**：在此之上新增业务域（遵守 `clients/docs/architecture/standards/domain-module-convention.md` 的域与模块裁剪约定，将来也能被干净移除）

---

## 许可证

MIT License — Copyright © 2024-2026 **简序 · Neat**

发布范围与第三方组件的说明，见 [NOTICE](./NOTICE)。
