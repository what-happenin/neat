---
title: Docker 构建指南
order: 10
lastUpdated: true
---

# ASP.NET Web 项目 Docker 构建指南

> **目标**：30分钟内完成任意 ASP.NET Web 项目的 Docker 化部署
> **策略**：流程固定化、配置模板化、快速复用
>
> **定位声明**：本文是**通用的 Docker 化部署模板**（路径/服务名均为泛化示例，如 `server/src/Web/`、`app-api`），并非 Neat 仓库当下的实际结构。
> **Neat 实际**：后端构建入口为 `server/build/docker/Web.Dockerfile`，网关为 `deploy/nginx/Dockerfile`，编排为根目录 `docker-compose.yml`，服务名为 `neat-api`/`neat-gateway`/`neat-sqlserver`/`neat-redis`/`seq`，命令行用 `docker compose`（v2）。
> 需要 Neat 专属部署看 [Neat 项目部署指南](./Neat项目部署指南.md)。

---

## 📋 部署检查清单

- [ ] Docker Engine ≥ 24.x + Compose v2
- [ ] 项目代码（后端 + 前端构建产物）
- [ ] 数据库连接串（容器内 SQL Server 或外部数据库）
- [ ] 端口规划（避免冲突）
- [ ] 域名/反向代理配置（可选）

---

## 1. 目录结构（标准模板）

```bash
项目根目录/
├── server/                    # 后端代码
│   └── API/
│       ├── Dockerfile         # ✅ 后端镜像构建
│       └── appsettings.json   # 配置文件
├── admin/                     # 前端代码
│   └── dist/                  # ✅ 前端构建产物
├── deploy/                    # ✅ 部署配置
│   ├── nginx/
│   │   ├── nginx.conf         # Nginx 全局配置
│   │   └── conf.d/
│   │       └── app.conf       # 站点配置
│   ├── logs/nginx/            # 日志目录
│   └── data/mssql/            # 数据库数据（可选）
└── docker-compose.yml         # ✅ 编排文件
```

**快速创建**：

```bash
mkdir -p deploy/nginx/conf.d deploy/logs/nginx deploy/data/mssql
```

---

## 2. 后端 Dockerfile

```dockerfile
# ========================================
# ASP.NET Web API 镜像构建（多阶段）
# 适用于：.NET 6/7/8 项目
# ========================================

# 构建阶段
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore server/src/Web/Web.csproj \
 && dotnet publish server/src/Web/Web.csproj -c Release -o /app/publish --no-restore

# 运行阶段
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# 阿里云源 + 字体（可选，按需保留）
RUN sed -i 's|deb.debian.org|mirrors.aliyun.com|g;s|security.debian.org|mirrors.aliyun.com|g' \
       /etc/apt/sources.list.d/debian.sources \
    && apt-get update \
    && apt-get install -y --no-install-recommends fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:5000 \
    ASPNETCORE_ENVIRONMENT=Production \
    TZ=Asia/Shanghai

EXPOSE 5000
ENTRYPOINT ["dotnet", "Web.dll"]
```

**修改要点**：

- 替换 `server/src/Web/Web.csproj` 为实际项目路径
- 替换 `Web.dll` 为实际输出 DLL 名称
- 调整 SDK/Runtime 版本（6.0/7.0/8.0）

---

## 3. Nginx 配置

### 3.1 全局配置 `deploy/nginx/nginx.conf`

```bash
user nginx;
worker_processes auto;
error_log /var/log/nginx/error.log warn;
pid /var/run/nginx.pid;

events {
    worker_connections 1024;
}

http {
    include /etc/nginx/mime.types;
    default_type application/octet-stream;

    # 全局 UTF-8（解决中文乱码）
    charset utf-8;
    charset_types text/plain text/css text/xml application/json;

    log_format main '$remote_addr - $remote_user [$time_local] "$request" '
                    '$status $body_bytes_sent "$http_referer" '
                    '"$http_user_agent" "$http_x_forwarded_for"';
    access_log /var/log/nginx/access.log main;

    sendfile on;
    keepalive_timeout 65;
    client_max_body_size 50m;

    # Gzip 压缩
    gzip on;
    gzip_types text/plain application/json text/css application/javascript;

    include /etc/nginx/conf.d/*.conf;
}
```

### 3.2 站点配置 `deploy/nginx/conf.d/app.conf`

```bash
server {
    listen 80;
    server_name _;

    # 上传限制与压缩
    client_max_body_size 50m;
    gzip on;
    gzip_types text/plain application/json text/css application/javascript;

    # 前端静态（Vue SPA）
    root /usr/share/nginx/html;
    index index.html;
    location / {
        try_files $uri $uri/ /index.html;
    }

    # API 反向代理
    location /api/ {
        proxy_pass http://app-api:5000/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_read_timeout 60s;
    }
}
```

**修改要点**：

- `app-api:5000` 改为实际后端服务名和端口
- 调整 `client_max_body_size` 根据上传requirements
- 子路径部署需修改 `location` 和 `proxy_pass`

---

## 4. Docker Compose

```yaml
networks:
  app-net:
    driver: bridge

services:
  # 可选：容器内 SQL Server
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2019-latest
    container_name: app-sqlserver
    environment:
      - ACCEPT_EULA=Y
      - MSSQL_SA_PASSWORD=YourStrong!Pass123
      - MSSQL_PID=Developer
      - TZ=Asia/Shanghai
    volumes:
      - ./deploy/data/mssql:/var/opt/mssql
    ports:
      - '14333:1433' # 外部连接端口（可选）
    networks:
      - app-net
    healthcheck:
      test: [CMD-SHELL, "bash -c 'echo > /dev/tcp/127.0.0.1/1433' || exit 1"]
      interval: 10s
      timeout: 5s
      retries: 10
      start_period: 30s
    restart: unless-stopped

  # 后端 API
  app-api:
    build:
      context: .
      dockerfile: server/src/Web/Dockerfile
    container_name: app-api
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - TZ=Asia/Shanghai
    depends_on:
      - sqlserver
    networks:
      - app-net
    restart: unless-stopped

  # 前端 + 反向代理
  app-nginx:
    image: nginx:1.25
    container_name: app-nginx
    ports:
      - '18080:80' # 内网端口，Hub 反代到此
    volumes:
      - ./deploy/nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./deploy/nginx/conf.d:/etc/nginx/conf.d:ro
      - ./Admin/dist:/usr/share/nginx/html:ro
      - ./deploy/logs/nginx:/var/log/nginx
    depends_on:
      - app-api
    networks:
      - app-net
    restart: unless-stopped
```

**修改要点**：

- 替换所有 `app-*` 为实际项目名（如 `neat-api`）
- 修改端口 `18080` 避免冲突
- 外部数据库：注释 `sqlserver` 服务，修改连接串
- 前端路径：`./admin/dist` 改为实际构建产物路径

---

## 5. 快速部署流程（30分钟）

### 5.1 准备工作（5分钟）

```bash
# 1. 克隆项目
git clone <项目地址>
cd <项目目录>

# 2. 前端构建（如未构建）
cd admin && npm ci && npm run build && cd ..

# 3. 创建部署目录
mkdir -p deploy/nginx/conf.d deploy/logs/nginx deploy/data/mssql
```

### 5.2 配置修改（10分钟）

```bash
# 1. 修改 Dockerfile
#    - 项目路径、DLL 名称、.NET 版本

# 2. 修改 docker-compose.yml
#    - 服务名、端口、数据库密码

# 3. 修改 nginx 配置
#    - 后端服务名、端口、上传限制

# 4. 修改后端配置
#    - appsettings.json 数据库连接串
#    - 容器内 SQL: Server=app-sqlserver,1433
#    - 外部 SQL: Server=<IP>,<端口>
```

### 5.3 构建启动（5分钟）

```bash
# 构建镜像
docker compose build

# 启动服务
docker compose up -d

# 查看状态
docker compose ps
docker compose logs -f app-api
```

### 5.4 验证测试（5分钟）

```bash
# 前端访问
curl http://127.0.0.1:18080/

# API 访问
curl http://127.0.0.1:18080/api/health

# 查看日志
tail -f deploy/logs/nginx/access.log
```

### 5.5 接入 Hub（5分钟）

在 Hub 的 Nginx 添加反向代理配置：

```ini
# 子域名方式（推荐）
server {
    listen 80;
    server_name app.example.com;

    location / {
        proxy_pass http://127.0.0.1:18080/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}

# HTTPS 配置（可选）
server {
    listen 443 ssl;
    server_name app.example.com;

    ssl_certificate /etc/nginx/ssl/app.example.com.crt;
    ssl_certificate_key /etc/nginx/ssl/app.example.com.key;

    location / {
        proxy_pass http://127.0.0.1:18080/;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto https;
    }
}
```

**修改要点**：

- `app.example.com` 改为实际域名
- `18080` 改为实际内网端口
- SSL 证书路径根据实际情况调整

---

## 6. 常用运维命令

```bash
# 启停服务
docker compose up -d              # 启动
docker compose down               # 停止并删除容器
docker compose restart app-api    # 重启单个服务

# 查看日志
docker compose logs -f app-api    # 实时日志
docker compose logs --tail=100    # 最近100行

# 重新构建
docker compose build app-api      # 构建单个服务
docker compose up -d app-api      # 应用更新

# 进入容器
docker exec -it app-api bash      # 进入后端容器
docker exec -it app-nginx sh      # 进入 Nginx 容器

# 数据库连接（容器内 SQL Server）
docker exec -it app-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P 'YourStrong!Pass123'
```

---

## 7. 快速排障

| 问题 | 排查步骤 | 解决方案 |
| ------ | --------- | --------- |
| 502/404 | 检查 Hub 反代配置 | 确认端口、服务名正确 |
| 前端空白 | 检查 dist 挂载 | 确认路径、try_files 配置 |
| API 连接失败 | 检查网络、端口 | docker compose ps 查看状态 |
| 数据库连接失败 | 检查连接串 | 容器内用服务名，外部用 IP |
| 中文乱码 | 检查 charset | nginx.conf 添加 charset utf-8 |
| 上传失败 | 检查大小限制 | 调整 client_max_body_size |

---

## 9. Hub 统一反向代理配置

### 9.1 Hub docker-compose.yml 片段

```yaml
services:
  nginx:
    image: nginx:1.25
    container_name: hub-nginx
    ports:
      - '80:80'
      - '443:443'
    volumes:
      - ./nginx/nginx.conf:/etc/nginx/nginx.conf
      - ./nginx/conf:/etc/nginx/conf.d
      - ./nginx/ssl:/etc/nginx/ssl:ro
      - ./nginx/logs:/var/log/nginx
    networks:
      - hub_network
    restart: unless-stopped

networks:
  hub_network:
    driver: bridge
```

### 9.2 Hub 站点配置模板

```bash
# HTTP
server {
    listen 80;
    server_name app.example.com;

    # ACME 验证（Let's Encrypt）
    location ^~ /.well-known/acme-challenge/ {
        alias /usr/share/nginx/html/.well-known/acme-challenge/;
        try_files $uri =404;
    }

    # 反向代理到应用
    location / {
        proxy_pass http://127.0.0.1:18080/;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}

# HTTPS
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

---

### *最后更新：2025-12-21*

