# 简序 · Neat 底座模板

> **一套 .NET 10 + Vue 3 的企业级全栈开发底座：系统与权限内核，开箱即用。**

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
├─ server/                  # 后端：.NET 10 Clean Architecture
│  ├─ src/                  # 六个项目：Core / Domain / DataAccess / Contracts / Services / Web
│  │  └─ Web/               # 启动项目与 API（Controller / Filters / Extensions）
│  ├─ tests/                # UnitTests + IntegrationTests
│  └─ Neat.sln
├─ database/                # SQL 脚本
├─ deploy/                  # Nginx 配置、example.env、部署脚本
├─ scripts/                 # 仓库级工具脚本（构建门禁 / CI 门禁 / 文档维护 / 模板剪裁）
├─ .github/workflows/       # CI 门禁
└─ docker-compose.yml       # sqlserver + seq + redis + api + gateway 编排
```

---

## 技术栈

> **本表是全仓版本与组件的唯一事实源（SSOT）**。其它文档（含 `clients/docs` 与规则文件）提及版本时，必须与本表对齐——发现不一致时改文档，不要改这里去迁就文档。

| 领域 | 技术 |
| :--- | :--- |
| **后端** | .NET 10 / ASP.NET Core Web API、EF Core 10、原生 Microsoft DI、Hangfire、Serilog（文件日志）、内置限流（`System.Threading.RateLimiting`） |
| **管理端** | Vue 3、Vite、Pinia、Element Plus、vue-i18n |
| **文档站** | VitePress |
| **数据库** | SQL Server 2019（Docker），EF Core CodeFirst。当前单库（单一主连接）；读写分离为预留扩展（后期按需启用） |
| **工程化** | pnpm、ESLint（@antfu/eslint-config）、husky + lint-staged 提交钩子、Roslynator 分析器、NuGet 中央包管理、GitHub Actions 门禁 |

---

## 快速开始

### 环境要求

- **.NET SDK** 10.0.x（精确版本见 `server/global.json`，当前 `10.0.401`）
- **Node.js** 20+ 与 **pnpm** 10（CI 使用 Node 22 + pnpm 10）
- **Docker Desktop**（用于 SQL Server 与 Seq）

### 1. 安装依赖

admin 与 docs 各自独立安装：

```bash
cd clients/admin && pnpm install   # 管理后台（会自动注册 Git 提交钩子）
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
dotnet run --project server/src/Web
```

后端默认监听 <http://localhost:5200>，Swagger 分组文档在 <http://localhost:5200/swagger>。

> **注意**：JWT 密钥缺失或短于 32 字节、数据库连接串缺失时，应用都会**启动即失败**（刻意的快速失败设计）。
> 本地开发请把这两项写入 `server/src/Web/appsettings.Local.json`（已被 `.gitignore` 忽略），
> 或改用环境变量 `IdentitySettings__Jwt__SecretKey` / `ConnectionStrings__DefaultConnection` 注入。

### 5. 启动管理端与文档

各自独立启动：

```bash
cd clients/admin && pnpm dev    # 管理后台 → http://localhost:5173
cd clients/docs && pnpm dev     # 文档中心 → http://localhost:5184
```

---

## 提交与合并前自查

提交钩子只会对「暂存的前端文件」跑 ESLint（保证提交足够快），完整校验请手动或交给 CI：

```powershell
powershell -File scripts/ci/run-all-checks.ps1   # 后端编译 + 后端测试 + 前端校验 + 文档站校验
```

排障与配置说明见 [工程化基建使用指南](./clients/docs/ops/ci-cd/工程化基建使用指南.md)。

---

## 从模板启动一个新项目

1. **重命名**：全局替换 `Neat` → `MyProject`，改 `server/src/Web/appsettings.json` 连接串
2. **初始化**：`cd clients/admin && pnpm install` → `dotnet restore` → `dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext`
3. **开发**：在此之上新增业务域（遵守 [域与模块裁剪约定](./clients/docs/architecture/standards/域与模块裁剪约定.md) 的域与模块裁剪约定，将来也能被干净移除）

---

## 许可证

MIT License — Copyright © 2024-2026 **简序 · Neat**

发布范围与第三方组件的说明，见 [NOTICE](./NOTICE)。
