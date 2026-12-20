# 简序 · Neat

**.NET 10 + Vue 3 的企业级全栈开发底座：系统与权限内核，开箱即用。**

Neat 把几乎所有后台项目都要重写一遍的「系统管理 + 权限体系」做成了开箱即用的内核：

- **权限**：基于 Claim 的功能权限 + 五种数据权限（全部 / 本人 / 本组织 / 组织及下级 / 自定义）
- **系统基础**：用户、角色、菜单、组织、字典、配置、公告、审计日志、定时任务、文件上传、OAuth 登录
- **前后端一体**：管理后台与文档站同仓维护，前端接口代码由后端 Swagger 自动生成，不会手写两遍
- **可裁剪**：按域 / 模块裁剪，既可用于起步新项目，也不背上用不到的包袱

仓库地址：<https://github.com/what-happenin/neat>；文档站：《[快速开始](clients/docs/guide/intro/快速开始.md)》与完整开发文档。MIT 协议开源，可直接用于商业项目。

---

## 在线体验

- **管理后台**：<https://admin.neatu.cn/> —— 演示账号 `demo` / `Demo!23`（只读：可浏览全部模块，无增删改与授权权限）
- **文档站**：<https://neatu.cn/docs/>

> 演示站点为公开环境，请勿上传真实数据，演示数据会不定期重置；如需体验增删改等管理操作，请本地部署后自行创建管理员账号。

---

## 包含什么

- **后端**：`System`、`Manager`、`OAuth`、`Notification`、`OpenApi`
- **管理端**：`clients/admin`（Vue 3 + Vite + Element Plus + Pinia）
- **文档站**：`clients/docs`（VitePress）

## 不包含什么

- **业务模块**：内容、会员、订单、报名、学习、实训等——属于主项目的业务外壳，不进公开模板
- **用户端**：前台 C 端不在本模板范围内

> 裁剪是**单向流动**：本仓库是模板快照，不在快照里改代码。发现缺陷请回 Neat 主项目修复，再重新导出快照（详见 [NOTICE](./NOTICE)）。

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
└─ docker-compose.yml       # sqlserver + redis + api + gateway 编排
```

---

## 技术栈

> 版本以本表为准，其它文档提及版本时与此表对齐；发现不一致时改文档，不改这里。

| 领域 | 技术 |
| :--- | :--- |
| **后端** | .NET 10 / ASP.NET Core Web API、EF Core 10、原生 Microsoft DI、Hangfire、Serilog（文件日志）、内置限流（`System.Threading.RateLimiting`） |
| **管理端** | Vue 3、Vite、Pinia、Element Plus、vue-i18n |
| **文档站** | VitePress |
| **数据库** | SQL Server 2019（Docker），EF Core CodeFirst。当前单库（单一主连接）；读写分离为预留扩展（后期按需启用） |
| **工程化** | pnpm、ESLint（@antfu/eslint-config）、husky + lint-staged 提交钩子、Roslynator 分析器、NuGet 中央包管理、GitHub Actions 门禁 |

---

## 快速开始

完整的按步骤启动指引见文档站《[快速开始](clients/docs/guide/intro/快速开始.md)》（环境要求 → 获取代码 → 安装依赖 → 配置数据库 → 启动后端 → 启动前端）。

本地跑起来只需 3 步骨架：

```bash
# 1. 获取代码
git clone https://github.com/what-happenin/neat.git && cd neat

# 2. 安装前端依赖（admin 与 docs 各自独立）
cd clients/admin && pnpm install
cd ../docs && pnpm install && cd ../..

# 3. 配置 .env（参考 deploy/example.env）→ 启动数据库 → 迁移 → 启动后端与前端
cp deploy/example.env .env    # 配置 DB_PASSWORD 等必填项
```

> ⚠️ **两个最容易踩的坑**：
> - `.env` 的 `DB_PASSWORD` 必须填，缺失时 `docker compose` 直接报错退出。
> - JWT 密钥缺失或短于 32 字节时后端**启动即失败**（刻意设计）。详见[快速开始](clients/docs/guide/intro/快速开始.md)第 4 节。

---

## 部署与变更日志

- **gzip 压缩**：默认启用——生产经 nginx（`deploy/nginx/nginx.conf` 的 `gzip` 段）压缩静态与网关流量，后端（`UseResponseCompression`）作为本地/直连 https 兜底。SSE 实时通道（`text/event-stream`）不在压缩白名单内，流式推送不受影响。
- **变更日志**：仓库根 [`CHANGELOG.md`](./CHANGELOG.md) 是**对外升级口径入口**（模板快照 + CHANGELOG + 迁移脚本）；文档站 `clients/docs/changes/版本变更日志.md` 是内网完整记录。**发布新版本前须同步更新根 CHANGELOG.md**。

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
3. **开发**：在此之上新增业务域（遵守 [域与模块裁剪约定](./clients/docs/architecture/standards/域与模块裁剪约定.md)，将来也能被干净移除）

---

## 许可证

本项目以 **MIT 协议**开源，Copyright © 2024-2026 **简序 · Neat**。

软件**按现状提供、不提供任何担保**；用于生产环境前请自行完成安全评估与配置加固（含更换全部示例密钥与默认口令）。详见 [LICENSE](./LICENSE) 与 [SECURITY.md](./SECURITY.md)，第三方组件声明见 [NOTICE](./NOTICE)。
