# EDUA-Docker-构建与部署指南（两步走：内网运行 → 接入 Hub）

目标：在 Ubuntu 20.04 上以独立 compose 启动 EDUA（含自身 nginx 统一入口），先在内网可用，再接入现有 Hub（统一域名/TLS）对外提供访问。

---

## 0. 环境与版本要求

- 操作系统：Ubuntu 20.04 LTS（x64）
- 运行时/工具：
  - Docker Engine ≥ 24.x（`docker --version`）
  - Docker Compose v2（`docker compose version`）
  - Git、curl、vim（任选）
- 资源建议：2 vCPU / 4GB RAM / 30GB+ 磁盘
- 端口占用：在宿主机仅开放 18080（HTTP，供 Hub 反代）
- 数据库：SQL Server 2019 Developer（按你的确认作为生产使用）

> 若未安装 Docker（示例）：
> ```bash
> curl -fsSL https://get.docker.com | bash
> sudo usermod -aG docker $USER
> newgrp docker
> sudo apt-get install -y docker-compose-plugin
> ```

---

## 1. 目录结构与准备

在项目根目录（示例）创建部署所需目录：

```bash
mkdir -p deploy/nginx/conf.d deploy/logs/nginx deploy/data/mssql web/admin/dist
```

- `deploy/nginx/conf.d/edua.conf`：EDUA 内部 nginx 站点配置
- `deploy/logs/nginx`：nginx 日志目录
- `deploy/data/mssql`：SQL Server 数据目录
- `web/admin/dist`：前端构建产物（若尚未构建，请先在前端项目执行 `npm ci && npm run build`，并将 dist 放到此处）

> API 配置使用仓库中的 `Server/API/appsettings.json`（按你的要求，当前阶段不采用环境变量注入）。

---

## 2. 内部 nginx 站点配置（edua-nginx）

创建文件：

```nginx:deploy/nginx/conf.d/edua.conf
server {
    listen 80;
    server_name _;

    # 上传大小与压缩
    client_max_body_size 50m;
    gzip on;
    gzip_types text/plain application/json text/css application/javascript application/xml image/svg+xml;

    # 前端静态（Vue SPA）
    root /usr/share/nginx/html;
    index index.html;
    location / {
        try_files $uri $uri/ /index.html;
    }

    # 反代 API（注意末尾斜杠，确保路径拼接正确）
    location /api/ {
        proxy_pass http://edua-api:5000/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_read_timeout 60s;
    }
}
```

> 如未来改为“子路径挂载”（例如 `/edua/`），需在前端构建时设置 base，并在 API 设置 `ASPNETCORE_PATHBASE=/edua`，同时在此处调整 `location /edua/` 的匹配与反代；本指南默认使用根路径。

---

## 3. API Dockerfile（如仓库已有可跳过）

若 `Server/API` 下无 Dockerfile，请新建：

```dockerfile:Server/API/Dockerfile
# 构建阶段
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish --no-restore

# 运行阶段
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:5000 \
    ASPNETCORE_ENVIRONMENT=Production \
    TZ=Asia/Shanghai
EXPOSE 5000
# 将 <YourApiProject>.dll 替换为实际 API 项目的 DLL 名称
ENTRYPOINT ["dotnet", "<YourApiProject>.dll"]
```

> 请将 `<YourApiProject>.dll` 替换为发布后生成的实际 DLL 名（在 `Server/API/bin/Release/net8.0/publish/` 可确认）。

---

## 4. docker-compose.yml（独立 compose，内网可用）

在项目根目录创建：

```yaml:docker-compose.yml
version: "3.8"

networks:
  edua-net:
    driver: bridge

services:
  sqlserver:
    image: mcr.microsoft.com/mssql/server:2019-latest
    container_name: edua-sqlserver
    environment:
      - ACCEPT_EULA=Y
      - MSSQL_SA_PASSWORD=YourStrong!Passw0rd
      - MSSQL_PID=Developer
      - TZ=Asia/Shanghai
    volumes:
      - ./deploy/data/mssql:/var/opt/mssql
    networks:
      - edua-net
    healthcheck:
      test: ["CMD", "/opt/mssql-tools/bin/sqlcmd", "-S", "localhost", "-U", "sa", "-P", "YourStrong!Passw0rd", "-Q", "SELECT 1"]
      interval: 10s
      timeout: 5s
      retries: 10
      start_period: 30s
    restart: unless-stopped

  edua-api:
    build:
      context: ./Server/API
      dockerfile: Dockerfile
    container_name: edua-api
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - TZ=Asia/Shanghai
    depends_on:
      - sqlserver
    networks:
      - edua-net
    restart: unless-stopped

  edua-nginx:
    image: nginx:1.25
    container_name: edua-nginx
    ports:
      - "18080:80"   # 仅内网/宿主机访问；对外通过 Hub 反代
    volumes:
      - ./deploy/nginx/conf.d/edua.conf:/etc/nginx/conf.d/default.conf:ro
      - ./web/admin/dist:/usr/share/nginx/html:ro
      - ./deploy/logs/nginx:/var/log/nginx
    depends_on:
      - edua-api
    networks:
      - edua-net
    restart: unless-stopped
```

说明：
- 若使用“容器内 SQL Server”，请将 API 的连接串指向容器名 `edua-sqlserver`（例如 `Server=edua-sqlserver,1433;...`）。
- 若使用“外部 SQL Server”，可注释掉 `sqlserver` 服务，并在 `Server/API/appsettings.json` 中保留外部地址配置。

---

## 5. 构建与启动（内网验证）

```bash
# 1) 构建镜像
docker compose build

# 2) 启动服务
docker compose up -d

# 3) 查看状态
docker compose ps

# 4) 查看日志（按需）
docker compose logs -f edua-api
```

验证：
- 前端（Vue SPA）：`http://127.0.0.1:18080/`
- API 反代：`http://127.0.0.1:18080/api/`（或你的健康检查如 `/api/healthz`）

---

## 6. 接入现有 Hub（对外访问）

在 Hub 的 Nginx 上新增站点或片段（任选一种）：

- 子域（推荐，edua.hongjy.cn）：

```nginx
server {
    listen 80;
    server_name edua.hongjy.cn;
    # TLS 由 Hub 统一终止（略去 443 示例），此处仅示意反代到 EDUA 内部入口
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

- 子路径（可选，主站挂载到 /edua/）：

```nginx
location /edua/ {
    proxy_pass http://127.0.0.1:18080/;
    proxy_http_version 1.1;
    proxy_set_header Host $host;
    proxy_set_header X-Real-IP $remote_addr;
    proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    proxy_set_header X-Forwarded-Proto $scheme;
}
```

> 子路径模式请确保：前端构建 base 为 `/edua/`，API 设置 `ASPNETCORE_PATHBASE=/edua`，反代路径一致。

---

## 7. 常用运维命令

```bash
# 启停
docker compose up -d
docker compose down

# 重启某个服务
docker compose restart edua-api

# 查看日志
docker compose logs -f edua-nginx

# 重新构建并上线
docker compose build edua-api && docker compose up -d edua-api

# 备份还原镜像（无镜像仓库场景）
docker save -o edua-api.tar $(docker images -q <api-image-name>:<tag>)
docker load -i edua-api.tar
```

---

## 8. 快速排障

- `502/404`：检查 Hub 反代是否指向 `127.0.0.1:18080/`；检查 EDUA 内部 nginx 是否加载了 `edua.conf`
- 前端空白或路由 404：确认前端 `dist` 已挂载；Vue SPA 配置 `try_files ... /index.html`
- API 连接数据库失败：
  - 容器内 SQL：连接串应指向 `edua-sqlserver,1433`
  - 外部 SQL：确保宿主网络可达目标 IP/端口，且 `appsettings.json` 连接串正确
- 上传失败：适当放宽 `client_max_body_size`；检查后端上传限制

---

完成以上步骤后，EDUA 在内网可直接访问；配合 Hub 反代（子域/子路径），即可对外提供服务。后续如需上云或迁移，仅需在新宿主机复现本 compose 并调整 Hub 转发目标即可。
