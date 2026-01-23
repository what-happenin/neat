---
title: Ubuntu 自动化部署
order: 30
lastUpdated: true
---

# Ubuntu 部署与更新指南

本指南用于在 Ubuntu 服务器上部署和更新一个全栈系统（Vue 管理端、Nuxt 用户端、.NET 8 API）。
采用 `docker compose` 全栈容器化部署，配合 `update_app.sh` 脚本实现一键更新。

## 1. 目录结构

建议在服务器用户主目录下创建项目目录（例如 `~/your-project`）：

```text
~/your-project/
├── docker-compose.yml       # 服务编排文件
├── deploy/
│   ├── nginx/               # Nginx 配置与 Dockerfile
│   │   ├── Dockerfile       # 前端多阶段构建脚本
│   │   ├── nginx.conf       # 全局配置
│   │   └── conf.d/          # 站点配置 (web.conf, admin.conf, api.conf)
│   ├── scripts/
│   │   └── update_app.sh    # 一键更新脚本
│   └── data/                # 数据持久化目录 (自动生成)
│       └── mssql/           # 数据库文件
├── server/                  # 后端源码
├── web/                     # Nuxt 前端源码
├── admin/                   # Vue 前端源码
└── ...
```

## 2. 首次部署

### 2.1 拉取代码
```bash
cd ~
git clone <你的Git仓库地址> your-project
cd your-project
```

### 2.2 检查配置
1.  **docker-compose.yml**: 确认数据库密码、端口映射是否符合requirements。
2.  **server/API/appsettings.json**: 确认生产环境配置（如连接字符串、百炼 API Key）。
    *   建议使用 `appsettings.Production.json` 或环境变量覆盖敏感信息。

### 2.3 启动服务
```bash
# 确保日志与数据目录存在（如未随上传带来）
mkdir -p deploy/logs/nginx deploy/data/mssql
# 赋予当前用户写权限（如需要）
chmod -R u+rwX deploy

# 2) 把卷目录改给 UID 10001（官方镜像 mssql 用户）
sudo chown -R 10001:0 ./deploy/data/mssql
sudo chmod -R 770      ./deploy/data/mssql

# 赋予脚本执行权限
chmod +x deploy/scripts/update_app.sh

# 首次启动（也会执行构建）
./deploy/scripts/update_app.sh
```

或者手动启动：
```bash
docker compose up -d --build
```

## 3. 日常更新

当代码有更新（Git 仓库有新提交）时，只需在服务器执行更新脚本。

### 3.1 执行更新脚本
```bash
cd ~/your-project
./deploy/scripts/update_app.sh
```

### 3.2 脚本执行流程
1.  **Git Pull**: 拉取最新代码。
2.  **Docker Build**: 重新构建 API 和 Nginx 镜像（包含前端编译）。
3.  **Docker Up**: 重启容器（仅重建有变动的服务）。
4.  **Prune**: 清理悬空的旧镜像，释放磁盘空间。

## 4. 单容器手动管理 (进阶)

当遇到构建失败需要排查，或只需要更新特定服务（如仅前端代码变动）时，无需运行全量更新脚本。可使用以下 Docker Compose 命令精确控制单个容器。

### 4.1 常用服务名速查
*   **前端/网关**: `gateway` (包含 Vue 管理端和 Nuxt 用户端)
*   **后端 API**: `api`
*   **数据库**: `sqlserver`

### 4.2 单独构建与更新 (最常用)
当你修改了代码，需要重新编译并应用到特定容器时：

```bash
# 语法：docker compose up -d --build --no-deps [服务名]
# 参数说明：
#   --build: 强制根据最新代码重新构建镜像
#   --no-deps: 不重启依赖它的其他服务 (避免牵一发而动全身)

# 场景 1：前端代码更新 (Nuxt/Vue)
# 解决 "Nuxt项目构建问题" 后，仅需重跑这一步
docker compose up -d --build --no-deps neat-gateway

# 场景 2：后端代码更新 (.NET API)
docker compose up -d --build --no-deps neat-api
```

### 4.3 单独停止与启动
仅控制容器运行状态，不涉及代码构建。

```bash
# 停止特定服务
docker compose stop neat-[服务名]
# 示例：docker compose stop neat-api

# 启动特定服务
docker compose start neat-[服务名]

# 重启特定服务
docker compose restart neat-[服务名]
```

### 4.4 查看实时日志
排查特定服务报错时使用。

```bash
# 实时跟踪最后 100 行日志 (Ctrl+C 退出)
docker compose logs -f --tail=100 [服务名]

# 示例：查看前端构建/运行日志
docker compose logs -f --tail=100 neat-gateway
docker compose logs -f --tail=100 neat-api
docker compose logs -f --tail=100 neat-sqlserver
```

## 5. 故障排查

### 5.1 容器无法启动
查看日志：
```bash
docker compose logs -f [service_name]
# 例如：
docker compose logs -f neat-api
```

### 5.2 数据库连接失败
*   检查 `sqlserver` 服务是否健康 (`docker compose ps`)。
*   检查连接字符串是否指向容器网络内可解析的服务名（例如 `sqlserver`）或正确 IP。

### 5.3 权限问题
如果脚本提示 Permission denied：
```bash
chmod +x deploy/scripts/update_app.sh
```

### 5.4 端口冲突
如果宿主机 80/443/18080 等端口被占用，请修改 `docker-compose.yml` 中的 `ports` 映射。

## 6. 高级配置

### 6.1 数据备份
定期备份 `deploy/data/mssql` 目录。

### 6.2 HTTPS 配置
在 `deploy/nginx/conf.d` 中修改 Nginx 配置，挂载证书文件到容器中，并开启 443 监听。


