# Ubuntu DataOrg 部署与更新指南

本指南专注于在 Ubuntu 服务器上部署和更新 DataOrg 系统（包含 Vue 管理端、Nuxt 用户端、.NET 8 API）。
采用 `docker-compose` 全栈容器化部署，配合 `update_app.sh` 脚本实现一键更新。

## 1. 目录结构

建议在服务器用户主目录下创建项目目录（例如 `~/dataorg`）：

```text
~/dataorg/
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
git clone <你的Git仓库地址> dataorg
cd dataorg
```

### 2.2 检查配置
1.  **docker-compose.yml**: 确认数据库密码、端口映射是否符合需求。
2.  **server/API/appsettings.json**: 确认生产环境配置（如连接字符串、百炼 API Key）。
    *   建议使用 `appsettings.Production.json` 或环境变量覆盖敏感信息。

### 2.3 启动服务
```bash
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
cd ~/dataorg
./deploy/scripts/update_app.sh
```

### 3.2 脚本执行流程
1.  **Git Pull**: 拉取最新代码。
2.  **Docker Build**: 重新构建 API 和 Nginx 镜像（包含前端编译）。
3.  **Docker Up**: 重启容器（仅重建有变动的服务）。
4.  **Prune**: 清理悬空的旧镜像，释放磁盘空间。

## 4. 故障排查

### 4.1 容器无法启动
查看日志：
```bash
docker compose logs -f [service_name]
# 例如：
docker compose logs -f dataorg-api
```

### 4.2 数据库连接失败
*   检查 `dataorg-sqlserver` 容器是否健康 (`docker ps`)。
*   检查 `appsettings.json` 中的连接字符串是否指向 `dataorg-sqlserver` (容器名) 或正确 IP。

### 4.3 权限问题
如果脚本提示 Permission denied：
```bash
chmod +x deploy/scripts/update_app.sh
```

### 4.4 端口冲突
如果宿主机 80/443/18080 等端口被占用，请修改 `docker-compose.yml` 中的 `ports` 映射。

## 5. 高级配置

### 5.1 数据备份
定期备份 `deploy/data/mssql` 目录。

### 5.2 HTTPS 配置
在 `deploy/nginx/conf.d` 中修改 Nginx 配置，挂载证书文件到容器中，并开启 443 监听。
