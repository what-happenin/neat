---
title: Neat 项目部署指南
order: 20
lastUpdated: true
category: devops/deployment
tags: [neat, dotnet, vue3, sql-server, deployment]
---

# Neat 项目部署指南

> **目标**: 部署 Neat (Clean Architecture .NET 8 + Vue 3) 全栈项目。
> **路径**: `/srv/app/neat`

## 1. 项目架构

*   **Frontend**: Vue 3 + Nuxt 3 (Admin / Web)
*   **Backend**: .NET 8 Web API
*   **Database**: SQL Server 2022 (Docker)
*   **Cache**: Redis

## 2. 部署准备

### 2.1 目录准备
```bash
mkdir -p /srv/app/neat
cd /srv/app/neat
```

### 2.2 获取代码/配置
通常我们只部署编译后的制品 (Artifacts) 或 Docker 镜像，但在开发/测试阶段，可能会映射源码。这里假设使用 **Docker 镜像** 或 **本地构建映射** 方式。

假设结构：
```text
/srv/app/neat/
├── docker-compose.yml
├── deploy/
│   ├── nginx/          # 前端代理
│   └── data/           # 数据库挂载
```

## 3. Docker Compose 配置

```yaml
version: '3.8'

services:
  # --- 数据库 ---
  mssql:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: neat-mssql
    restart: always
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=${DB_PASSWORD}
    volumes:
      - /srv/data/neat/mssql:/var/opt/mssql
    ports:
      - "1433:1433"
    networks:
      - neat_net

  redis:
    image: redis:alpine
    container_name: neat-redis
    restart: always
    networks:
      - neat_net

  # --- 后端 API ---
  api:
    image: neat-api:latest
    container_name: neat-api
    restart: always
    environment:
      - ConnectionStrings__DefaultConnection=Server=mssql;Database=NeatDB;User Id=sa;Password=${DB_PASSWORD};TrustServerCertificate=True;
      - Redis__ConnectionString=redis
    depends_on:
      - mssql
      - redis
    networks:
      - neat_net

  # --- 前端 (Nginx 托管静态文件) ---
  web:
    image: nginx:alpine
    container_name: neat-web
    restart: always
    volumes:
      - ./deploy/nginx/conf.d:/etc/nginx/conf.d
      - ./client/dist:/usr/share/nginx/html  # 挂载构建好的前端文件
    ports:
      - "8080:80"  # 外部访问端口
    networks:
      - neat_net

networks:
  neat_net:
    driver: bridge
```

## 4. 数据库初始化

首次部署需要初始化数据库。

1.  **进入容器**:
    ```bash
    docker exec -it neat-mssql /bin/bash
    ```
2.  **执行 SQL**:
    ```bash
    /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P $SA_PASSWORD -i /init/seed.sql
    ```

## 5. 接入网关

如果需要通过 `neat.hongjy.cn` 访问，需在 **Hub Nginx** (`/srv/hub/nginx/conf.d/neat.conf`) 中添加反向代理配置，指向 Neat Web 容器的端口 (或加入同一 Docker Network)。

```nginx
# Hub Nginx Config
server {
    server_name neat.hongjy.cn;
    location / {
        proxy_pass http://192.168.31.200:8080; # 指向 Neat Web 端口
    }
}
```
