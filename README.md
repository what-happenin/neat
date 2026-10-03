# 简序 · Neat

> **一套 .NET 8 + Vue 3 的企业级全栈开发底座，以及基于它构建的「简序」SaaS 参考实现。**

Neat 采用**双层结构**：

- **内核（底座）** —— 可复用的企业级全栈开发底座：Clean Architecture 分层、EF Core 数据访问基座（仓储 + 工作单元 + 审计拦截器）、JWT + 基于资源的权限体系（含组织与行级数据权限）、OpenAPI 契约生成、Docker 编排。这一层会以**精简快照**的形式发布到模板仓库，供快速启动新项目；快照只含系统/权限内核，不含任何业务模块与用户端。
- **外壳（简序 SaaS）** —— 底座能力的参考实现：内容、学习、考试测评三大业务域，配会员、订单与微信/支付宝支付，构成完整商业闭环。

**核心理念**：Neat 是唯一的"活体"项目，Template 只是它在特定阶段的"精简快照"——单向流动，Bug 一律回主干修，再择机重新发布快照。

---

## 核心特性 (Features)

- 🏗️ **完整的企业级底座**
  标准 Clean Architecture 六层分层，依赖方向清晰（Web → Services → DataAccess → Domain，Contracts/Core 横切）。

- 🛡️ **成熟的鉴权与数据权限**
  ASP.NET Core Identity + JWT Bearer，基于资源的权限码（`Resource.Method`）覆盖 279 处，另有行级数据权限（DataScope）；JWT 密钥缺失或过短时**启动即快速失败**。

- 🧩 **智能整理 (Smart Refine)**
  基于预设模板，将非结构化文件（文档、表格、图片 OCR）清洗为标准数据结构，接入阿里云百炼大模型。

- 📱 **多端协同**
  管理后台（Vue 3 + Vite）、用户端（Nuxt 3 SSR）、文档中心（VitePress），三端通过 OpenAPI 生成的客户端调用后端。

- 📦 **前后端契约自动生成**
  后端 Swagger 分组输出 → `openapi-generator-cli` 生成 TypeScript 客户端（admin 用 axios，web 用 fetch）。**生成物不手改**，契约变更改后端后重新生成。

---

## 项目结构 (Structure)

```text
neat/
├─ clients/                 # 前端三端（pnpm workspace）
│  ├─ admin/                # 管理后台：Vue 3 + Vite + Element Plus + Pinia
│  ├─ web/                  # 用户端：Nuxt 3 SSR
│  └─ docs/                 # 文档中心：VitePress
├─ server/                  # 后端：.NET 8 Clean Architecture
│  ├─ Web/                  # 启动项目与 API（Controller / Filters / Extensions）
│  ├─ Services/             # 业务服务实现
│  ├─ Domain/               # 领域实体与 DTO
│  ├─ DataAccess/           # AppDbContext + 仓储/UoW + Migrations + Seeders + 外部库桥
│  ├─ Contracts/            # 接口契约
│  ├─ Core/                 # 常量 / 助手 / 权限码 / 基础设施
│  ├─ tests/                # UnitTests + IntegrationTests
│  └─ Neat.sln
├─ packages/shared/         # 前端共享工具（tree / validator）
├─ database/                # SQL 脚本：scripts/{release,ops,版本} + seeds + backups
├─ deploy/                  # Nginx 配置、example.env、部署脚本
├─ docker-compose.yml       # sqlserver + seq + api + gateway 编排
└─ pnpm-workspace.yaml
```

---

## 技术栈 (Tech Stack)

| 领域 | 技术 |
| :--- | :--- |
| **后端** | .NET 8 / ASP.NET Core Web API、EF Core、Autofac、Hangfire、Serilog + Seq、AspNetCoreRateLimit |
| **管理端** | Vue 3、Vite、Pinia、Element Plus、vue-i18n |
| **用户端** | Nuxt 3（SSR）、Element Plus |
| **文档站** | VitePress |
| **数据库** | SQL Server 2019（Docker），读写分离（WriteConnection + ReadConnectionList） |
| **存储与 AI** | 阿里云 OSS、阿里云百炼大模型、阿里云 OCR |
| **工程化** | pnpm 9 workspace、ESLint（@antfu/eslint-config）、husky + lint-staged |

---

## 快速开始 (Quick Start)

> 完整步骤（含数据库初始化与常见坑）见 **[快速开始文档](clients/docs/guide/getting-started.md)**。以下为最短路径。

### 环境要求

- **.NET SDK** 8.0+
- **Node.js** 18+ 与 **pnpm** 9+
- **Docker Desktop**（用于 SQL Server 与 Seq）

### 1. 安装依赖

```bash
# 在仓库根目录执行一次，即可装完 clients/* 与 packages/* 的全部依赖
pnpm install
```

### 2. 启动数据库

```bash
# service_mesh 是 compose 声明的 external 网络，首次需手动创建
docker network create service_mesh

# 本地开发只需数据库与日志服务
docker compose up -d neat-sqlserver seq
```

数据库连接信息通过根目录 `.env` 提供（参考 `deploy/example.env`）：`DB_PASSWORD` 是**必填项**，缺失时 compose 会直接报错退出并提示配置方式，不再提供任何兜底弱口令。

> 提示：数据库端口**默认不对宿主机暴露**（容器网络内 `neat-api → neat-sqlserver:1433` 已互通）。需要从宿主机或局域网直连调试时，取消 `docker-compose.yml` 中 `neat-sqlserver` 的 `ports` 注释，并按需调整 `.env` 的 `DB_PORT`（默认 14333）。Seq 面板已改为仅绑定 `127.0.0.1`，本机可访问、不对外暴露。

### 3. 初始化数据库结构

应用启动**不会自动执行 EF 迁移**，首次运行需手动执行：

```bash
dotnet tool install --global dotnet-ef   # 仅首次

# -c 必填：项目中存在多个 DbContext
dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext
```

### 4. 启动后端

```bash
dotnet run --project server/src/Web
```

后端默认监听 <http://localhost:5200>，Swagger 分组文档在 <http://localhost:5200/swagger>。

> **注意**：JWT 密钥缺失或短于 32 字节、数据库连接串缺失时，应用都会**启动即失败**（这是刻意的快速失败设计）。
> 本地开发请先把这两项写入 `server/src/Web/appsettings.Local.json`（该文件已被 `.gitignore` 忽略，且加载顺序最后、会覆盖其他 appsettings），
> 或改用环境变量 `IdentitySettings__Jwt__SecretKey` / `ConnectionStrings__WriteConnection` 注入。**任何密钥都不要提交到仓库。**

### 5. 启动前端

```bash
pnpm dev          # 并行启动 admin + web + docs 三端
# 或按需单独启动
pnpm dev:admin    # 管理后台 → http://localhost:5173
pnpm dev:web      # 用户端   → http://localhost:3000
pnpm dev:docs     # 文档中心 → http://localhost:5184
```

### 本地服务地址一览

| 服务 | 地址 |
| :--- | :--- |
| 后端 API / Swagger | <http://localhost:5200/swagger> |
| 管理后台 admin | <http://localhost:5173> |
| 用户端 web | <http://localhost:3000> |
| 文档中心 docs | <http://localhost:5184> |
| Seq 日志 | <http://localhost:5341> |

---

## 常用命令 (Commands)

```bash
pnpm lint         # ESLint 检查全仓库
pnpm build        # 构建 clients/* 全部前端
```

后端契约变更后重新生成前端客户端（需后端已在 5200 运行）：

```bash
pnpm --filter @app/admin gen:system    # admin：typescript-axios
pnpm --filter @app/web   gen:system    # web：typescript-fetch
```

后端测试：

```bash
dotnet build server/Neat.sln
dotnet test  server/Neat.sln           # IntegrationTests 需连通 SQL Server
```

集成测试连接串取环境变量 `NEAT_TEST_DB`，未设置时回落到本地 `Neat_Test` 库，且必须含 `MultipleActiveResultSets=True`。

---

## 部署 (Deployment)

生产环境通过 `docker-compose.yml` 编排四个服务：`neat-sqlserver`、`seq`、`neat-api`、`neat-gateway`（Nginx 托管 Vue/Nuxt 静态产物）。

- **环境变量**：参考 `deploy/example.env`，在仓库根创建 `.env`（含数据库密码、阿里云 AccessKey、百炼 ApiKey、JWT 密钥）。
- **Nginx 配置**：`deploy/nginx/`（`nginx.conf` + `conf.d/{web,admin,api}.conf`）。
- **详细流程**：见文档中心「运维手册」，含 Docker 构建、阿里云 ACR、Ubuntu 自动部署与 HTTPS 证书。

> ⚠️ `.env` 与任何密钥文件**严禁提交**到仓库。`docker-compose.yml` 已清除全部默认口令：缺少 `DB_PASSWORD` 时 compose 直接报错退出，生产环境务必通过 `.env` 注入强随机口令（可用 `openssl rand -base64 24` 生成）。

---

## 文档中心 (Documentation)

文档站（`clients/docs`）分为五个部分：

- **开发规范 (Standards)** —— 代码风格、API 设计、配置、Git 工作流、模块化准则
- **开发指南 (Guide)** —— 快速开始、基础设施组件（日志/缓存/OSS/AI/异常处理）、前端契约与布局
- **架构设计 (Architecture)** —— 数据访问、数据权限、读写分离、多数据库、种子数据、**项目模板化 SOP**
- **业务模块 (Modules)** —— Identity、System、DataOrg 等模块设计
- **运维手册 (Ops)** —— 部署、HTTPS、故障排查

本地阅读：`pnpm dev:docs` → <http://localhost:5184>。

---

## 模板快照 (Template)

底座会以精简快照发布到独立模板仓库，用于快速启动新项目：

- **模板仓库**：<https://gitee.com/allenhong/neat-template>
- **裁剪策略**：只保留系统/权限内核 `System`/`Manager`/`OAuth`/`Notification`/`OpenApi`；`Member`/`Payment`/`Article`/`Order`/`Apply`/`DataOrg`/`Learning`/`Testing` 等业务模块一律不进公开模板
- **范围口径**：快照只含 `server` + `clients/admin` + `clients/docs`；**用户端 `clients/web` 不随快照发布**（发布范围以剪裁产物实际内容为准）
- **数据库基线**：剪裁产出自建迁移基线（清空历史迁移后重建 `InitialCreate`），主项目历史迁移不受影响
- **操作流程**：见 `clients/docs/architecture/template/project-template-sop.md`

> 裁剪在临时分支 `template-prune` 上进行，**严禁合并回主干**。

---

## 许可证 (License)

MIT License — Copyright © 2024-2026 **简序 · Neat**

发布范围与第三方组件的说明，见 [NOTICE](./NOTICE)。
