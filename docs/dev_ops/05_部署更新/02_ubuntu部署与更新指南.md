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

## 4. 单容器手动管理 (进阶)

当遇到构建失败需要排查，或只需要更新特定服务（如仅前端代码变动）时，无需运行全量更新脚本。可使用以下 Docker Compose 命令精确控制单个容器。

### 4.1 常用服务名速查
*   **前端/网关**: `dataorg-nginx` (包含 Vue 管理端和 Nuxt 用户端)
*   **后端 API**: `dataorg-api`
*   **数据库**: `dataorg-sqlserver`

### 4.2 单独构建与更新 (最常用)
当你修改了代码，需要重新编译并应用到特定容器时：

```bash
# 语法：docker compose up -d --build --no-deps [服务名]
# 参数说明：
#   --build: 强制根据最新代码重新构建镜像
#   --no-deps: 不重启依赖它的其他服务 (避免牵一发而动全身)

# 场景 1：前端代码更新 (Nuxt/Vue)
# 解决 "Nuxt项目构建问题" 后，仅需重跑这一步
docker compose up -d --build --no-deps dataorg-nginx

# 场景 2：后端代码更新 (.NET API)
docker compose up -d --build --no-deps dataorg-api
```

### 4.3 单独停止与启动
仅控制容器运行状态，不涉及代码构建。

```bash
# 停止特定服务
docker compose stop [服务名]
# 示例：docker compose stop dataorg-api

# 启动特定服务
docker compose start [服务名]

# 重启特定服务
docker compose restart [服务名]
```

### 4.4 查看实时日志
排查特定服务报错时使用。

```bash
# 实时跟踪最后 100 行日志 (Ctrl+C 退出)
docker compose logs -f --tail=100 [服务名]

# 示例：查看前端构建/运行日志
docker compose logs -f --tail=100 dataorg-nginx


docker compose logs -f --tail=100 dataorg-api
docker compose logs -f --tail=100 dataorg-sqlserver
```

## 5. 故障排查

### 5.1 容器无法启动
查看日志：
```bash
docker compose logs -f [service_name]
# 例如：
docker compose logs -f dataorg-api
```

### 5.2 数据库连接失败
*   检查 `dataorg-sqlserver` 容器是否健康 (`docker ps`)。
*   检查 `appsettings.json` 中的连接字符串是否指向 `dataorg-sqlserver` (容器名) 或正确 IP。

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

## 7. 接入 Hub 统一服务网关 (可选)

如果你已经部署了 Hub 服务（基于 Nginx + FRP 的统一网关），可以通过以下步骤将 DataOrg 接入 Hub，实现统一域名访问和外网穿透。

### 7.1 前置条件
1.  Hub 服务已正常运行。
2.  已创建外部网络 `hub_network`。
3.  DataOrg 项目已配置加入 `hub_network`（已在 docker-compose.yml 中默认配置）。

### 7.2 Hub 端配置 (需在 Hub 项目中操作)

**步骤 1：添加 Nginx 反向代理配置**

在 Hub 项目的 `nginx/conf/` 目录下创建 `dataorg.conf`，内容如下：

```nginx
# DataOrg 教育管理系统反向代理配置
# 包含 Web端 (dataorg.hongjy.cn) 和 Admin端 (admin.dataorg.hongjy.cn)
# 上游服务：dataorg-nginx 容器 (已加入 hub_network)

server {
    listen 80;
    server_name dataorg.hongjy.cn admin.dataorg.hongjy.cn;

    # 日志配置
    access_log /var/log/nginx/dataorg_access.log;
    error_log /var/log/nginx/dataorg_error.log;

    # 上传体积限制
    client_max_body_size 50m;

    # 全局 UTF-8 编码
    charset utf-8;

    # 运行时DNS解析，避免容器IP变化导致502
    resolver 127.0.0.11 ipv6=off valid=30s;
    set $dataorg_up dataorg-nginx;

    # 反向代理到 dataorg-nginx 容器
    location / {
        proxy_pass http://$dataorg_up:80;
        proxy_http_version 1.1;
        
        # 传递真实客户端信息
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_set_header X-Forwarded-Host $host;
        
        # 超时设置
        proxy_connect_timeout 60s;
        proxy_send_timeout 60s;
        proxy_read_timeout 60s;
        
        # 缓冲设置
        proxy_buffering off;
        proxy_request_buffering off;
    }
}
```

**步骤 2：移除旧的 Edua 配置 (如有)**
删除 `hub/nginx/conf/edua.conf`。

**步骤 3：配置 FRP 穿透 (如有)**

修改 Hub 项目的 `services/frp-client/frpc.ini`，移除 `[edua]` 节点，添加 `[dataorg]` 节点：

```ini
[dataorg]
type = http
local_ip = hub-nginx
local_port = 80
custom_domains = dataorg.hongjy.cn,admin.dataorg.hongjy.cn
```

### 7.3 重启服务

1.  **重启 Hub Nginx**:
    ```bash
    cd ~/hub
    docker compose exec nginx nginx -s reload
    # 或者
    docker compose restart nginx
    ```

2.  **重启 FRP Client**:
    ```bash
    docker compose restart frp-client
    ```

3.  **验证**:
    访问 `http://dataorg.hongjy.cn` 和 `http://admin.dataorg.hongjy.cn`。
