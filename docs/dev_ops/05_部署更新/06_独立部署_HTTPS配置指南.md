# <ProjectName> 独立部署 HTTPS 配置指南

本文档适用于 **<ProjectName> 项目脱离 Hub 网关，在独立服务器上直接部署** 时，如何配置 HTTPS 证书及自动续期。

## 1. 架构说明

独立部署时，通常由 <ProjectName> 自带的 Nginx 容器直接监听宿主机的 80/443 端口（或通过 FRP 映射）。

*   **工具**：`acme.sh` (运行在宿主机)
*   **Web 服务器**：<ProjectName> 项目中的 `neat-gateway` 容器
*   **证书挂载**：宿主机目录 -> 容器 `/etc/nginx/ssl`

## 2. 环境准备

### 2.1 安装 acme.sh (宿主机)
如果服务器未安装 `acme.sh`：
```bash
curl https://get.acme.sh | sh -s email=my@example.com
source ~/.bashrc
```

### 2.2 准备证书目录
在 <ProjectName> 项目部署目录下创建 SSL 存放目录：
```bash
cd ~/<your-project>/deploy/nginx
mkdir -p ssl
chmod 755 ssl
```

### 2.3 修改 docker-compose.yml
确保 `neat-gateway` 服务挂载了 SSL 目录，并对外暴露 80 和 443 端口。

```yaml
services:
  neat-gateway:
    image: ...
    ports:
      - "80:80"
      - "443:443"
    volumes:
      # 挂载配置
      - ./deploy/nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./deploy/nginx/conf.d:/etc/nginx/conf.d:ro
      # 挂载 SSL 证书目录 (关键)
      - ./deploy/nginx/ssl:/etc/nginx/ssl
      # 挂载 ACME 验证目录 (关键，用于验证所有权)
      - ./deploy/nginx/acme:/usr/share/nginx/html/.well-known/acme-challenge
```
*注：需要在 `deploy/nginx` 下新建 `acme` 文件夹用于验证。*

## 3. Nginx 配置 (第一阶段：仅 HTTP)

为了通过 ACME 验证，首先需要配置 Nginx 响应 80 端口的验证请求。

修改 `deploy/nginx/conf.d/web.conf` (或新建 `ssl_init.conf`)：

```nginx
server {
    listen 80;
    server_name <web_domain> <admin_domain>;

    # ACME 验证路径
    location ^~ /.well-known/acme-challenge/ {
        alias /usr/share/nginx/html/.well-known/acme-challenge/;
        try_files $uri =404;
    }

    # 其他请求暂不处理或正常代理
    location / {
        proxy_pass http://neat-api:5000; # 或其他逻辑
    }
}
```

启动 Nginx：
```bash
docker compose up -d neat-gateway
```

## 4. 申请并安装证书

### 4.1 申请证书
在宿主机执行（假设项目在 `~/<your-project>`）：

```bash
acme.sh --issue \
  -d <web_domain> \
  -d <admin_domain> \
  --webroot ~/<your-project>/deploy/nginx/acme \
  --server letsencrypt
```
*   `--webroot` 指向宿主机上挂载给 Nginx 的 `acme` 目录。

### 4.2 安装证书
```bash
acme.sh --install-cert \
  -d <web_domain> \
  -d <admin_domain> \
  --key-file       ~/<your-project>/deploy/nginx/ssl/<project>.key  \
  --fullchain-file ~/<your-project>/deploy/nginx/ssl/<project>.crt  \
  --reloadcmd     "docker compose -f ~/<your-project>/docker-compose.yml exec neat-gateway nginx -s reload"
```

## 5. Nginx 配置 (第二阶段：开启 HTTPS)

证书就位后，修改 `deploy/nginx/conf.d/` 下的配置文件，启用 HTTPS。

**示例 `web.conf`**：

```nginx
# HTTP 跳转 HTTPS
server {
    listen 80;
    server_name <web_domain>;
    
    # 保持 ACME 验证路径畅通
    location ^~ /.well-known/acme-challenge/ {
        alias /usr/share/nginx/html/.well-known/acme-challenge/;
    }
    
    location / {
        return 301 https://$host$request_uri;
    }
}

# HTTPS 主服务
server {
    listen 443 ssl;
    server_name <web_domain>;

    ssl_certificate /etc/nginx/ssl/<project>.crt;
    ssl_certificate_key /etc/nginx/ssl/<project>.key;
    
    # ... SSL 优化参数 ...

    location / {
        root /usr/share/nginx/html/web;
        index index.html;
        try_files $uri $uri/ /index.html;
    }
    
    location /api/ {
        proxy_pass http://neat-api:5000/;
        # ... 代理头部设置 ...
    }
}
```

*Admin 端同理配置，注意修改 server_name 和 root 路径。*

## 6. 重启服务

```bash
docker compose restart neat-gateway
```

## 7. 内网穿透场景 (FRP)

如果独立部署在内网（无公网 IP），需要通过 FRP 穿透到公网服务器。

**FRP 客户端配置 (`frpc.ini`)**：

```ini
[<project>-https]
type = https
local_ip = neat-gateway
local_port = 443
custom_domains = <web_domain>,<admin_domain>

# 注意：使用 type = https 需要公网 FRP 服务端支持并配置证书，
# 或者使用 type = tcp (remote_port = 443) 让本地 Nginx 处理证书（推荐）。
```

**推荐方案（本地 Nginx 处理证书）：**
使用 `type = tcp` 将公网 443 流量透传给本地 Nginx。

```ini
[<project>-tcp-443]
type = tcp
local_ip = neat-gateway
local_port = 443
remote_port = 443 
# 注意：这要求公网服务器的 443 端口未被占用，或公网服务器也使用 Nginx 进行 4 层转发。
```

## 8. 验证与维护

*   **验证**：访问 `https://...` 检查证书有效性。
*   **续期**：`acme.sh` 会自动维护，只要宿主机的 Cron 服务正常，且 Nginx 的 80 端口验证路径保持畅通即可。
