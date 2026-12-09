---
title: Ubuntu 自动化部署
order: 35
lastUpdated: true
---

# Ubuntu 自动化部署

本指南用于在 Ubuntu 服务器上部署和更新 Neat（Vue3 管理端 + VitePress 文档站 + .NET 10 API），采用 `docker compose` 全栈容器化部署，配合 `update_app.sh` 脚本实现一键更新。

## 1. 目录结构

建议在服务器用户主目录下创建项目目录（生产为 `/srv/app/neat`，测试为 `/home/hongjy/neat`）：

```text
~/your-project/
├── docker-compose.yml              # 服务编排文件
├── .env                            # 环境变量（复制自 deploy/example.env 并填写）
├── deploy/
│   ├── nginx/                      # 网关 Dockerfile 与 Nginx 配置
│   ├── scripts/
│   │   ├── update_app.sh           # 服务器本机一键更新脚本
│   │   └── deploy-neat.ps1         # 开发机发布脚本（服务器上无用）
│   ├── compose/                    # 测试环境差异覆盖文件
│   ├── data/                       # 数据持久化目录（自动生成）
│   │   ├── mssql/                  # 数据库文件
│   │   └── redis/                  # Redis 持久化
│   └── logs/                       # 日志目录（运行时产物）
│       ├── app/                    # 后端 Serilog 文件日志
│       └── nginx/                  # Nginx 日志
├── server/                         # 后端源码（含 build/docker/Web.Dockerfile）
├── clients/
│   ├── admin/                      # Vue3 管理端源码
│   └── docs/                       # VitePress 文档站源码
└── ...
```

> 注意：前端已无 Nuxt Web 端，只有 `clients/admin`（管理端）与 `clients/docs`（文档站），两者由网关镜像在构建阶段编译。

## 2. 首次部署

### 2.1 拉取代码

```bash
cd ~
git clone <你的Git仓库地址> your-project
cd your-project
```

### 2.2 配置环境变量

复制模板并填写，`DB_PASSWORD` 与 `JWT_SECRET_KEY` 为必填：

```bash
cp deploy/example.env .env
openssl rand -base64 24   # 生成密钥，每次一个
```

### 2.3 准备目录与权限

```bash
# 确保日志与数据目录存在（如未随仓库携带）
mkdir -p deploy/logs/app deploy/logs/nginx deploy/data/mssql deploy/data/redis

# 把卷目录改给 UID 10001（官方镜像 mssql 用户），否则 SQL Server 无法启动
sudo chown -R 10001:0 ./deploy/data/mssql
sudo chmod -R 770      ./deploy/data/mssql

# 赋予脚本执行权限
chmod +x deploy/scripts/update_app.sh
```

### 2.4 启动服务

```bash
# 首次启动（也会执行构建），或手动 docker compose up -d --build
./deploy/scripts/update_app.sh
```

## 3. 日常更新

代码有更新时，在服务器执行更新脚本：

```bash
cd ~/your-project
./deploy/scripts/update_app.sh
```

脚本流程：

1. **Git Pull**：拉取最新代码。
2. **Docker Build**：重新构建 API 与网关镜像（包含前端编译）。
3. **Docker Up**：`up -d --build --remove-orphans` 重启容器。
4. **Prune**：`docker image prune -f` 清理悬空旧镜像。

## 4. 单容器手动管理 (进阶)

运行完整更新脚本前，如需仅更新某一服务，可用 Compose 命令精确控制。

### 4.1 常用服务名速查

| 服务 | compose key | 说明 |
| :-- | :-- | :-- |
| 前端网关 | `neat-gateway` | Nginx，含 Admin + Docs 静态产物与 API 反代 |
| 后端 API | `neat-api` | .NET 10 Web API |
| 数据库 | `neat-sqlserver` | SQL Server 2019 |
| 缓存 | `neat-redis` | Redis 7.4 |

### 4.2 单独构建与更新（最常用）

```bash
# 语法：docker compose up -d --build --no-deps [服务名]
# --no-deps：不重启依赖它的其他服务

# 场景 1：后端代码更新 (.NET API)
docker compose up -d --build --no-deps neat-api

# 场景 2：前端代码更新（Admin / Docs 改动，重编译网关镜像）
docker compose up -d --build --no-deps neat-gateway
```

### 4.3 单独停止与启动

```bash
docker compose stop neat-api
docker compose start neat-api
docker compose restart neat-gateway
```

### 4.4 查看实时日志

```bash
docker compose logs -f --tail=100 neat-api
docker compose logs -f --tail=100 neat-gateway
docker compose logs -f --tail=100 neat-sqlserver
```

## 5. 故障排查

### 5.1 容器无法启动

```bash
docker compose logs -f --tail=100 <service_name>
```

### 5.2 数据库连接失败

- 检查 `neat-sqlserver` 是否健康：`docker compose ps`。
- 检查连接串是否指向容器网络内可解析的服务名 `neat-sqlserver`。

### 5.3 权限问题

脚本提示 Permission denied：

```bash
chmod +x deploy/scripts/update_app.sh
```

### 5.4 端口冲突

生产环境数据库端口默认已映射 `14333→1433`（`.env` 的 `DB_PORT` 可调），供局域网直连调试；网关与 Redis 端口默认注释掉，由外部 Hub Nginx 反代。测试环境叠加 `deploy/compose/docker-compose.test.yml` 额外暴露网关 `18080`/`18081`。如需调整，修改 `docker-compose.yml` 或测试覆盖文件中的 `ports`。

## 6. 高级配置

### 6.1 数据备份

定期备份 `deploy/data/mssql` 目录。

### 6.2 生产 SSL

生产走外部 Hub 网关统一 HTTPS，网关镜像本身不直接对外，Nginx 配置见 `deploy/nginx/conf.d`。
