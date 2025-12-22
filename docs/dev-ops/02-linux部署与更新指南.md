# ASP.NET Web 项目服务器部署与更新指南

> **目标**：20分钟内完成服务器部署，10分钟内完成代码更新  
> **策略**：流程标准化、命令模板化、快速复用

---

## 📋 部署检查清单

- [ ] Ubuntu 20.04+ 服务器（2C4G，30GB+）
- [ ] sudo 权限用户
- [ ] 项目文件（代码 + 构建产物）
- [ ] 域名解析（可选）
- [ ] 端口规划（避免冲突）

---

## 1. 环境准备（5分钟）

### 1.1 安装 Docker

```bash
# 一键安装 Docker + Compose
curl -fsSL https://get.docker.com | sudo bash
sudo apt-get install -y docker-compose-plugin

# 当前用户免 sudo
sudo usermod -aG docker $USER
newgrp docker

# 验证版本
docker --version
docker compose version

# 开机自启
sudo systemctl enable docker
```

### 1.2 配置镜像加速（国内推荐）

```bash
# 创建配置目录
sudo mkdir -p /etc/docker

# 编辑配置（使用 nano 或 vim）
sudo nano /etc/docker/daemon.json
```

**配置内容**：

```json
{
  "registry-mirrors": [
    "https://docker.m.daocloud.io",
    "https://dockerproxy.com"
  ],
  "dns": ["223.5.5.5", "8.8.8.8"]
}
```

**应用配置**：

```bash
sudo systemctl daemon-reload
sudo systemctl restart docker

# 验证
docker info | grep -i "Registry Mirrors" -A2
```

---

## 2. 部署项目（10分钟）

### 2.1 方式一：Git 拉取（推荐）

```bash
# 创建部署目录
mkdir -p /home/$(whoami)/myapp && cd /home/$(whoami)/myapp

# 克隆项目（替换为实际仓库地址）
git clone --depth=1 --single-branch -b main https://gitee.com/xxx/myapp.git .

# 或指定分支/标签
git clone --depth=1 --single-branch -b release/v1.0.0 <仓库地址> .

# 创建必要目录
mkdir -p deploy/logs/nginx deploy/data/mssql

# 设置权限
chmod -R u+rwX deploy
sudo chown -R 10001:0 deploy/data/mssql  # SQL Server 容器用户
sudo chmod -R 770 deploy/data/mssql
```

### 2.2 方式二：手动上传

```bash
# 本地打包（Windows/Mac）
tar -czf myapp.tar.gz docker-compose.yml deploy/ Server/ Admin/dist/

# 上传到服务器（使用 scp 或 WinSCP）
scp myapp.tar.gz user@server:/home/user/

# 服务器解压
cd /home/$(whoami)
tar -xzf myapp.tar.gz
cd myapp

# 创建目录并设置权限（同上）
```

### 2.3 权限建议

```bash
# 确保日志与数据目录存在（如未随上传带来）
mkdir -p deploy/logs/nginx deploy/data/mssql
# 赋予当前用户写权限（如需要）
chmod -R u+rwX deploy

# 2) 把卷目录改给 UID 10001（官方镜像 mssql 用户）
sudo chown -R 10001:0 ./deploy/data/mssql
sudo chmod -R 770      ./deploy/data/mssql
# 如用 macOS / WSL2 可省略 chmod，Linux 需保证 group 可写
```

### 2.3 预拉取镜像（可选，避免超时）

#### 2.4 镜像加速

- <https://1ms.run/user?menu=10> 毫秒镜像加速

- <https://gist.github.com/y0ngb1n/7e8f16af3242c7815e7ca2f0833d3ea6> (国内镜像加速方案)

- 获取阿里云专属加速地址（现在只支持阿里云的服务器。本地虚拟机器不支持）
<https://help.aliyun.com/zh/acr/user-guide/accelerate-the-pulls-of-docker-official-images>

```bash
docker pull nginx:1.25
docker pull mcr.microsoft.com/dotnet/sdk:8.0
docker pull mcr.microsoft.com/dotnet/aspnet:8.0

# # 列出所有 sqlserver 所有可用的 tag 挑选一个2019以上合适的版本
sudo apt install jq
curl -s https://mcr.microsoft.com/v2/mssql/server/tags/list | jq .
docker pull mcr.microsoft.com/mssql/server:2019-CU32-GDR5-ubuntu-20.04 #建议固定一个版本 不要:latest
```

---

## 3. 启动服务（5分钟）

### 3.1 首次启动

```bash
# 构建镜像
docker compose build

# 启动服务（指定项目名避免冲突）
docker compose -p myapp up -d

# 查看状态
docker compose ps

# 查看日志
docker compose logs --tail=100 app-api  # 查询最新的日志
docker compose logs -f app-nginx
docker compose logs -f app-sqlserver
docker compose logs -f app-admin
docker compose logs -f app-web # 前台项目
```

### 3.2 验证服务

```bash
# 前端访问
curl -I http://127.0.0.1:18080/

# API 访问
curl -I http://127.0.0.1:18080/api/

# 查看容器状态
docker compose ps
```

---

## 4. Hub 反向代理配置

### 4.1 子域名方式（推荐）

在 Hub 的 Nginx 配置目录添加站点配置：

```bash
# 创建配置文件
sudo nano /path/to/hub/nginx/conf/myapp.conf
```

**HTTP 配置**：

```nginx
server {
    listen 80;
    server_name app.example.com;
    
    # ACME 验证（Let's Encrypt）
    location ^~ /.well-known/acme-challenge/ {
        alias /usr/share/nginx/html/.well-known/acme-challenge/;
        try_files $uri =404;
    }
    
    # 反向代理
    location / {
        proxy_pass http://127.0.0.1:18080/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

**HTTPS 配置**：

```nginx
server {
    listen 443 ssl;
    server_name app.example.com;
    
    ssl_certificate /etc/nginx/ssl/app.example.com.crt;
    ssl_certificate_key /etc/nginx/ssl/app.example.com.key;
    
    # 动态解析（容器 IP 变化时更稳定）
    resolver 127.0.0.11 ipv6=off valid=30s;
    set $app_backend 127.0.0.1:18080;
    
    location / {
        proxy_pass http://$app_backend;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto https;
        proxy_set_header X-Forwarded-Host $host;
        proxy_set_header X-Forwarded-Port 443;
        proxy_redirect off;
    }
}
```

**重载配置**：

```bash
# Hub 容器内重载
docker exec hub-nginx nginx -t
docker exec hub-nginx nginx -s reload

# 或重启容器
docker restart hub-nginx
```

## 5. 代码更新流程（10分钟）

### 5.1 Git 更新方式

```bash
# 进入项目目录
cd /home/$(whoami)/myapp

# 拉取最新代码
git pull

# 或切换到指定版本
git fetch --all --tags
git checkout release/v1.0.1

# 重新构建并启动
docker compose build app-api
docker compose up -d app-api

# 查看日志确认
docker compose logs --tail=50 app-api
```

### 5.2 手动上传更新

```bash
# 本地打包更新文件
tar -czf update.tar.gz Server/ Admin/dist/

# 上传到服务器
scp update.tar.gz user@server:/home/user/myapp/

# 服务器解压
cd /home/$(whoami)/myapp
tar -xzf update.tar.gz

# 重新构建
docker compose build app-api
docker compose up -d app-api
```

### 5.3 仅更新前端

```bash
# 上传新的 dist 目录
scp -r Admin/dist/ user@server:/home/user/myapp/Admin/

# 重启 Nginx（重新加载静态文件）
docker compose restart app-nginx
```

### 5.4 仅更新配置

```bash
# 修改配置文件
nano deploy/nginx/conf.d/app.conf

# 热重载 Nginx
docker compose exec app-nginx nginx -s reload

# 或重启容器
docker compose restart app-nginx
```

---

## 6. 常用运维命令

### 6.1 服务管理

```bash
# 启动所有服务
docker compose up -d

# 停止所有服务
docker compose down

# 重启单个服务
docker compose restart app-api
docker compose restart app-nginx

# 查看服务状态
docker compose ps

# 查看资源占用
docker stats
```

### 6.2 日志查看

```bash
# 查看最近日志
docker compose logs --tail=100 app-api

# 实时跟踪日志
docker compose logs -f app-nginx

# 查看所有服务日志
docker compose logs --tail=50

# 查看特定容器日志
docker logs app-api
docker logs app-nginx
```

### 6.3 进入容器

```bash
# 进入后端容器
docker exec -it app-api bash

# 进入 Nginx 容器
docker exec -it app-nginx sh

# 进入数据库容器
docker exec -it app-sqlserver bash

# 执行 SQL 命令
docker exec -it app-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P 'YourPassword'
```

### 6.4 数据备份

```bash
# 停止服务
docker compose down

# 备份数据目录
tar -czf backup-$(date +%F).tar.gz deploy/data/

# 备份数据库（SQL Server）
docker exec app-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P 'YourPassword' \
  -Q "BACKUP DATABASE [YourDB] TO DISK = N'/var/opt/mssql/backup/db.bak'"

# 从容器复制备份文件
docker cp app-sqlserver:/var/opt/mssql/backup/db.bak ./backup/

# 恢复服务
docker compose up -d
```

### 6.5 数据库还原

```bash
# 上传备份文件到服务器
scp db.bak user@server:/home/user/myapp/deploy/data/mssql/backup/

# 设置权限
sudo chown 10001:0 deploy/data/mssql/backup/db.bak

# 还原数据库
docker exec -it app-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P 'YourPassword' \
  -Q "RESTORE DATABASE [YourDB] FROM DISK = N'/var/opt/mssql/backup/db.bak' WITH REPLACE"
```

---

## 7. 快速排障

### 7.1 常见问题

| 问题 | 排查命令 | 解决方案 |
|------|---------|---------|
| 端口不通 | `docker compose ps` | 检查容器状态、防火墙 |
| 502 错误 | `docker compose logs app-nginx` | 检查后端服务、配置文件 |
| 前端空白 | `ls -la Admin/dist/` | 检查 dist 目录、挂载路径 |
| API 连接失败 | `docker compose logs app-api` | 检查数据库连接串、网络 |
| 数据库连接失败 | `docker exec -it app-sqlserver bash` | 检查密码、端口、权限 |
| 镜像拉取超时 | `docker info` | 配置镜像加速器 |

### 7.2 排查步骤

```bash
# 1. 检查容器状态
docker compose ps

# 2. 查看容器日志
docker compose logs --tail=100

# 3. 检查端口占用
sudo netstat -tulpn | grep 18080

# 4. 检查防火墙
sudo ufw status

# 5. 测试网络连通
curl -I http://127.0.0.1:18080/

# 6. 进入容器排查
docker exec -it app-api bash
docker exec -it app-nginx sh

# 7. 检查配置文件
cat deploy/nginx/conf.d/app.conf
cat Server/API/appsettings.json
```

### 7.3 紧急恢复

```bash
# 停止所有服务
docker compose down

# 清理容器和网络
docker system prune -f

# 重新启动
docker compose up -d

# 如果还有问题，重新构建
docker compose build --no-cache
docker compose up -d
```

---

## 8. 性能优化

### 8.1 资源限制

在 `docker-compose.yml` 中添加：

```yaml
services:
  app-api:
    deploy:
      resources:
        limits:
          cpus: '2'
          memory: 2G
        reservations:
          cpus: '1'
          memory: 512M
```

### 8.2 日志轮转

```bash
# 配置 Docker 日志大小
sudo nano /etc/docker/daemon.json
```

```json
{
  "log-driver": "json-file",
  "log-opts": {
    "max-size": "10m",
    "max-file": "3"
  }
}
```

```bash
# 重启 Docker
sudo systemctl restart docker
```

### 8.3 定期清理

```bash
# 清理未使用的镜像
docker image prune -a -f

# 清理未使用的容器
docker container prune -f

# 清理未使用的卷
docker volume prune -f

# 清理未使用的网络
docker network prune -f

# 一键清理所有
docker system prune -a -f --volumes
```

---

## 9. 自动化脚本

### 9.1 一键部署脚本

```bash
#!/bin/bash
# deploy.sh - 一键部署脚本

set -e

PROJECT_NAME="myapp"
PROJECT_DIR="/home/$(whoami)/${PROJECT_NAME}"
GIT_REPO="https://gitee.com/xxx/myapp.git"
GIT_BRANCH="main"

echo "==> 开始部署 ${PROJECT_NAME}..."

# 创建目录
mkdir -p ${PROJECT_DIR}
cd ${PROJECT_DIR}

# 拉取代码
if [ -d ".git" ]; then
    echo "==> 更新代码..."
    git pull
else
    echo "==> 克隆代码..."
    git clone --depth=1 --single-branch -b ${GIT_BRANCH} ${GIT_REPO} .
fi

# 创建必要目录
mkdir -p deploy/logs/nginx deploy/data/mssql

# 设置权限
chmod -R u+rwX deploy
sudo chown -R 10001:0 deploy/data/mssql
sudo chmod -R 770 deploy/data/mssql

# 构建并启动
echo "==> 构建镜像..."
docker compose build

echo "==> 启动服务..."
docker compose -p ${PROJECT_NAME} up -d

echo "==> 查看状态..."
docker compose ps

echo "==> 部署完成！"
echo "访问地址: http://127.0.0.1:18080/"
```

### 9.2 一键更新脚本

```bash
#!/bin/bash
# update.sh - 一键更新脚本

set -e

PROJECT_NAME="myapp"
PROJECT_DIR="/home/$(whoami)/${PROJECT_NAME}"

echo "==> 开始更新 ${PROJECT_NAME}..."

cd ${PROJECT_DIR}

# 拉取最新代码
echo "==> 拉取代码..."
git pull

# 重新构建
echo "==> 重新构建..."
docker compose build app-api

# 重启服务
echo "==> 重启服务..."
docker compose up -d app-api

# 查看日志
echo "==> 查看日志..."
docker compose logs --tail=50 app-api

echo "==> 更新完成！"
```

**使用方式**：

```bash
# 赋予执行权限
chmod +x deploy.sh update.sh

# 执行部署
./deploy.sh

# 执行更新
./update.sh
```

---

### *最后更新：2025-12-21*
