---
title: Neat 项目部署指南
order: 15
lastUpdated: true
category: devops/deployment
tags: [neat, dotnet10, vue3, sql-server, deployment]
summary: "Neat 全栈项目的 Docker 容器化部署指南：编排结构、环境变量、发布入口（deploy-neat.ps1 / update_app.sh）与测试/生产环境差异。"
---

# Neat 项目部署指南

> **目标**：基于 Docker Compose 全栈容器化部署 Neat（.NET 10 API + Vue3 管理端 + VitePress 文档站 + SQL Server/Redis）。
> **部署目录**：生产 `/srv/app/neat`，测试 `/home/hongjy/neat`。

## 1. 架构与组件

| 组件 | 技术 | 容器服务名 | 构建入口 |
| :-- | :-- | :-- | :-- |
| 后端 API | .NET 10 | `neat-api` | `server/build/docker/Web.Dockerfile` |
| 前端网关 | Nginx（含 Admin + Docs 构建产物） | `neat-gateway` | `deploy/nginx/Dockerfile` |
| 数据库 | SQL Server 2019 | `neat-sqlserver` | 官方镜像 |
| 缓存 | Redis 7.4 | `neat-redis` | 官方镜像 |

> 说明：前端只有 `clients/admin`（Vue3 管理端）与 `clients/docs`（VitePress 文档站），**已无 Nuxt Web 端**。网关镜像在构建阶段同时编译两者，产物打进 Nginx 镜像。
>
> 日志由后端 Serilog 落到宿主机 `deploy/logs/app`（挂载自容器 `/app/logs`），编排中**已不再内置 Seq 日志面板**；如需强检索能力请自行接入。

## 2. 目录结构

```text
仓库根/
├── docker-compose.yml               # 生产编排（默认）
├── deploy/
│   ├── compose/docker-compose.test.yml  # 测试环境差异覆盖
│   ├── data/{mssql,redis}/              # 数据持久化（运行时产物，已忽略）
│   ├── logs/{app,nginx}/                # 应用(Serilog) / Nginx 日志（已忽略）
│   ├── nginx/                           # 网关镜像与配置
│   ├── scripts/
│   │   ├── deploy-neat.ps1              # 开发机（Windows）发布入口
│   │   └── update_app.sh                # 服务器本机更新
│   ├── example.env                      # .env 模板
│   └── README.md
├── server/build/docker/Web.Dockerfile  # 后端 API 镜像
└── .env                                # 环境变量（不提交，复制自 example.env）
```

## 3. 环境变量（.env）

复制 `deploy/example.env` 为根目录 `.env` 并填写。核心必填项：

| 变量 | 用途 | 缺失行为 |
| :-- | :-- | :-- |
| `DB_PASSWORD` | SQL Server `sa` 口令 | compose 直接报错退出（刻意快速失败，无默认口令） |
| `JWT_SECRET_KEY` | JWT 签名密钥（≥32 字节） | 后端启动即失败 |

```bash
cp deploy/example.env .env
openssl rand -base64 24   # 生成 DB_PASSWORD / JWT_SECRET_KEY，每次一个
```

其余（OSS、百炼 API Key、缓存开关等）按需填写。敏感项只存 `.env`，**严禁进仓库或明文写进文档**。

## 4. 发布入口

两个脚本职责不同，勿混用：

| 入口 | 运行位置 | 行为 | 适用场景 |
| :-- | :-- | :-- | :-- |
| `deploy/scripts/deploy-neat.ps1` | Windows 开发机 | 校验工作区干净 → git push → SSH 服务器 `git reset --hard` + compose 重建 | 本地一键发布 |
| `deploy/scripts/update_app.sh` | 服务器本机 | `git pull` + compose 重建 + 清理悬空镜像 | 服务器上手动更新 |

### 4.1 deploy-neat.ps1（开发机）

```powershell
.\deploy\scripts\deploy-neat.ps1                    # 生产，全部模块
.\deploy\scripts\deploy-neat.ps1 Frontend           # 生产，仅前端
.\deploy\scripts\deploy-neat.ps1 Backend            # 生产，仅后端
.\deploy\scripts\deploy-neat.ps1 -Env Test          # 测试，全部模块
.\deploy\scripts\deploy-neat.ps1 Backend -Env Test  # 测试，仅后端
```

- 用 Windows 自带 **PowerShell 5.1** 即可；若提示未签名，执行 `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned`。
- 脚本会强制服务器与 `origin/<当前分支>` 同步（`git reset --hard`），**未提交的本地改动不会部署**，服务器本地改动会被丢弃。
- 支持参数：位置参数 `All`/`Frontend`/`Backend`（模块），`-Env`（目标环境，默认 `Prod`），`-SkipGit`（跳过推送）。

### 4.2 update_app.sh（服务器本机）

```bash
chmod +x deploy/scripts/update_app.sh
./deploy/scripts/update_app.sh
```

流程：`git pull` → `docker compose up -d --build --remove-orphans` → `docker image prune -f`。

## 5. 环境差异（Prod vs Test）

`deploy-neat.ps1` 用 `-Env` 选择环境，差异已固化在 `deploy/compose/docker-compose.test.yml`：

| 差异项 | 生产（默认） | 测试（-Env Test） |
| :-- | :-- | :-- |
| 服务器 / 部署目录 | `192.168.1.200` / `/srv/app/neat` | `192.168.233.129` / `/home/hongjy/neat` |
| 后端环境 | `Production` | `Test`（含验证码豁免等开发行为） |
| 外部网络 | `service_mesh` | 复用 `hub_network` |
| 端口直连 | 网关不暴露（走 Hub 反代）；DB 默认映射 `14333` | 额外暴露 `18080`(Web/Docs)/`18081`(Admin)，DB 沿用 `14333` |
| 编排 | 仅 `docker-compose.yml` | 叠加 `docker-compose.test.yml` |

> 因差异已入库，服务器可安全 `git reset --hard` 覆盖，不再需要事后手工打补丁。

## 6. 端口与网络

- `neat-gateway` 与 `neat-redis` 的 `ports` **默认注释掉**，仅容器网络内互通（`neat-api → neat-sqlserver:1433`、`→ neat-redis:6379`）。生产由外部 Hub Nginx 反代，不走网关直接暴露。
- `neat-sqlserver` 默认已映射 `${DB_PORT:-14333}:1433`（`.env` 的 `DB_PORT` 可调），供开发机从局域网直连调试（内网部署，风险可控）；若上公网请改回注释，保持数据库不对外暴露。

## 7. 常见操作

```bash
# 基于现有镜像重启动
docker compose up -d

# 强制重建
docker compose up -d --build

# 查看状态 / 日志
docker compose ps
docker compose logs -f --tail=100 neat-api

# 单独重建后端
docker compose up -d --build --no-deps neat-api
```

## 8. 延伸阅读

- `deploy/README.md`：编排与结构细节。
- [Docker 构建指南](./Docker构建指南.md)：Docker 基础与网关镜像。
- [Ubuntu 自动化部署](./Ubuntu自动化部署.md)：单机发布 vs 服务器更新。
- [部署逻辑与流程答疑 (FAQ)](./FAQ-Neat项目部署逻辑与流程答疑.md)：部署逻辑答疑。
