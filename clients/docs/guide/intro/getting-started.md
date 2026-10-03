---
title: 快速开始 (Getting Started)
order: 999
lastUpdated: true
---

# 快速开始 (Getting Started)

本文带你在本地把 **Neat** 完整跑起来：数据库 → 后端 → 三个前端。按顺序执行即可，全程约 10-15 分钟（不含依赖下载）。

> **提示**：Neat 是双层项目——内核是企业级 .NET 8 + Vue 3 全栈底座，外壳是「简序」内容+学习+考试 SaaS。本文覆盖的是**完整仓库**的本地启动；若你只想用底座启动新项目，请改看[项目模板化实施手册](../../architecture/template/project-template-sop.md)。

---

## 1. 环境要求

| 组件 | 版本 | 说明 |
| :-- | :-- | :-- |
| **.NET SDK** | 8.0+ | 后端运行时与构建 |
| **Node.js** | 18+ | 前端三端 |
| **pnpm** | 9+ | Monorepo 包管理器，**不要用 npm/yarn** |
| **Docker Desktop** | 任意近期版本 | 提供 SQL Server 2019 与 Seq |

启用 pnpm（Node 自带 corepack，仓库已声明 `packageManager: pnpm@9.15.0`）：

```bash
corepack enable
```

数据库使用 **SQL Server 2019**，由 Docker 提供，无需本地安装。

---

## 2. 获取代码

```bash
git clone https://gitee.com/allenhong/neat.git
cd neat
```

---

## 3. 安装前端依赖

在**仓库根目录**执行一次即可，pnpm workspace 会装完 `clients/*` 与 `packages/*` 的全部依赖：

```bash
pnpm install
```

> **注意**：不需要 `cd clients/admin` 再单独安装。workspace 范围为 `clients/*` 与 `packages/*`（见 `pnpm-workspace.yaml`）。

---

## 4. 配置环境变量

### 4.1 根目录 `.env`（供 Docker 使用）

复制示例文件后填入真实值：

```bash
cp deploy/example.env .env
```

本地开发至少需要设置：

```bash
DB_PASSWORD=你的强密码        # SQL Server sa 密码（必填：缺失时 compose 直接报错退出）
DB_USER=sa
DB_NAME=neat
DB_PORT=14333                # 宿主机映射端口（仅在启用端口映射时生效，见第 5 节）
JWT_SECRET_KEY=至少32字节的随机长字符串
```

阿里云 OSS / 百炼相关变量本地开发可留空，仅影响文件上传与 AI 智能整理功能。

> ⚠️ `.env` 已被 `.gitignore` 忽略，**严禁提交**。其中包含数据库密码、阿里云 AccessKey 与 JWT 密钥。

### 4.2 后端本地配置（必须）

后端启动时会强制校验 JWT 密钥与数据库连接串，**缺失（或 JWT 短于 32 字节）将直接启动失败**（刻意的快速失败设计）。推荐把这两项写入 `server/src/Web/appsettings.Local.json`：该文件已被 `.gitignore` 忽略，且加载顺序在所有 appsettings 之后，会覆盖默认值。

```json
{
  "ConnectionStrings": {
    "WriteConnection": "server=localhost,14333;Encrypt=False;uid=sa;pwd=你的强密码;database=neat;TrustServerCertificate=true;",
    "ReadConnectionList": [
      "server=localhost,14333;Encrypt=False;uid=sa;pwd=你的强密码;database=neat;TrustServerCertificate=true;"
    ]
  },
  "IdentitySettings": { "Jwt": { "SecretKey": "至少32字节的随机长字符串" } }
}
```

> 提示：连接串里的 `localhost,14333` 需要宿主机可访问数据库端口，请按第 5 节启用端口映射；若不需要宿主机直连，可改为容器网络内的地址。

也可以改用环境变量注入：`ConnectionStrings__WriteConnection`、`ConnectionStrings__ReadConnectionList__0`、`IdentitySettings__Jwt__SecretKey`。

---

## 5. 启动数据库与日志服务

```bash
# docker-compose.yml 将 service_mesh 声明为 external 网络，首次必须手动创建
docker network create service_mesh

# 本地开发只需数据库与日志服务
docker compose up -d neat-sqlserver seq
```

> ⚠️ **常见坑**：直接执行 `docker compose up -d` 会因找不到 external 网络 `service_mesh` 而报错。若只想跑本地依赖，请显式指定服务名（如上）；`neat-api` 与 `neat-gateway` 是生产部署用的容器，本地开发不需要启动。

数据库端口**默认不对宿主机暴露**（容器网络内已互通，后端可正常连接）。需要从宿主机/局域网直连调试时，取消 `docker-compose.yml` 中 `neat-sqlserver` 的 `ports` 注释后再执行 `docker compose up -d neat-sqlserver`，之后即可用宿主机端口 `14333` 连接（用户 `sa`，密码为 `.env` 中的 `DB_PASSWORD`）。

> 提示：Seq 面板已改为仅绑定 `127.0.0.1`，只允许宿主机访问；如需调整端口可设置 `.env` 的 `SEQ_PORT`。

---

## 6. 初始化数据库结构

**应用启动不会自动执行 EF 迁移**，首次运行必须手动执行：

```bash
# 安装 EF Core CLI 工具（仅首次）
dotnet tool install --global dotnet-ef

# 应用迁移到数据库
dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext
```

参数说明：

- `-p server/src/DataAccess`：包含 `AppDbContext` 与 `Migrations` 的项目
- `-s server/src/Web`：启动项目，用于解析配置与连接串
- `-c AppDbContext`：**必填**，项目中存在多个 DbContext（另有对接老库的 `ExamDbContext`、`TeachingDbContext`）

设计时连接串按以下顺序解析：`server/src/Web/appsettings.json` 的 `ConnectionStrings:WriteConnection` → `appsettings.Development.json` → 环境变量 `NEAT_DESIGNTIME_CONNECTION` → 代码内兜底值。建议显式配置前两者之一。

迁移命令的完整说明见[迁移开发工作流](../../architecture/data-access/migration/dev-workflow.md)。

---

## 7. 启动后端

```bash
dotnet run --project server/src/Web
```

后端监听 <http://localhost:5200>，Swagger 分组文档：<http://localhost:5200/swagger>。

### 种子数据与默认账号

首次启动时，`Program.cs` 会自动执行全部 `IDataSeeder`（按 `Order` 排序），灌入组织架构、用户角色、系统参数、站点栏目、后台菜单与支付配置；`DemoDataSeeder` 仅在 Development 环境执行。

种子灌入的基线账号（密码统一 `Qwe!23`）：

| 账号 | 数据权限范围 |
| :-- | :-- |
| `superadmin` | All（全局） |
| `admin` | All（全局） |
| `schooladmin` | OrgAndChild（机构 100 及下级） |
| `teacher` | Self（仅本人） |
| `deptleader` | OrgOnly（机构 1020） |
| `sales` | Self（仅本人） |

> ⚠️ **安全提醒**：这些种子的 `Environment` 为 `"All"`，意味着**生产环境也会被灌入同样的弱口令账号**。部署到生产后必须立即修改密码，或调整种子策略。

---

## 8. 启动前端

```bash
# 并行启动 admin + web + docs 三端
pnpm dev
```

也可按需单独启动：

```bash
pnpm dev:admin    # 管理后台
pnpm dev:web      # 用户端
pnpm dev:docs     # 文档中心
```

---

## 9. 访问地址

| 服务 | 地址 | 说明 |
| :-- | :-- | :-- |
| 后端 API / Swagger | <http://localhost:5200/swagger> | 分组文档 |
| 管理后台 admin | <http://localhost:5173> | Vite 默认端口，用 `superadmin` 登录 |
| 用户端 web | <http://localhost:3000> | Nuxt 默认端口 |
| 文档中心 docs | <http://localhost:5184> | 显式指定端口 |
| Seq 日志 | <http://localhost:5341> | 结构化日志查询 |

admin 端通过 `clients/admin/.env.development` 的 `VITE_BASE_API=http://localhost:5200` 指向后端，若后端端口变更需同步修改。

### 验证清单

- [ ] <http://localhost:5200/swagger> 能打开并列出接口分组
- [ ] <http://localhost:5173> 能用 `superadmin` / `Qwe!23` 登录并看到后台菜单
- [ ] <http://localhost:3000> 能打开用户端首页
- [ ] <http://localhost:5341> 能看到后端启动日志

---

## 10. 常见问题

- **`docker compose up` 报 network service_mesh not found**：先执行 `docker network create service_mesh`（见 §5）。
- **后端启动即退出，日志提示 JWT 密钥无效**：密钥缺失或短于 32 字节，按 §4.2 配置。
- **`dotnet ef` 命令找不到**：未安装全局工具，执行 `dotnet tool install --global dotnet-ef`。
- **迁移报连接失败**：确认 `neat-sqlserver` 容器健康（`docker compose ps`），且设计时连接串指向 `localhost,14333`。
- **前端能打开但接口全 401**：token 过期或未登录；access token 有效期约 50 分钟，靠 RefreshToken 续期。
- **构建文档站报 `Cannot read properties of undefined (reading 'imports')`**：Windows 特有问题。从小写盘符目录（如 `c:\...`）执行会使路径大小写与 Rollup 的 `facadeModuleId` 不匹配，导致渲染阶段找不到页面 chunk。**用大写盘符进入目录（`C:\...`）后重试即可**。

---

## 11. 下一步

- [目录结构](./directory-structure) —— 各层职责与依赖方向
- [配置说明](./configuration) —— appsettings、环境变量与多环境
- [开发规范](../../architecture/standards/core-principles) —— 代码风格与协作流程
- [数据访问架构](../../architecture/data-access/) —— 仓储、工作单元与审计拦截器
