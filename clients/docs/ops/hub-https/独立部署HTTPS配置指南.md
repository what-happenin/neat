---
title: 独立部署 HTTPS 配置指南
order: 2
lastUpdated: true
---

# 独立部署 HTTPS 配置指南

本文档适用于 **Neat 项目脱离 Hub 网关，在独立服务器上直接部署** 时，如何配置 HTTPS 证书及自动续期。

## 1. 架构说明

独立部署时，HTTPS 由 Neat 自带的 Nginx 容器（`neat-gateway`）直接终结。

* **工具**：`acme.sh` (运行在宿主机)
* **Web 服务器**：Neat 项目中的 `neat-gateway` 容器（容器内监听 80，按 `server_name` 区分 web/admin/api；81 仅供 admin IP 直连）
* **证书挂载**：宿主机目录 -> 容器 `/etc/nginx/ssl`
* **端口**：主 compose 里 `neat-gateway` 的宿主端口映射默认注释（`18080->80`、`18081->81`），独立部署需取消注释并改为 `80:80`、`443:443`（见 §2.3）

## 2. 环境准备

### 2.1 安装 acme.sh (宿主机)

如果服务器未安装 `acme.sh`：

```bash
curl https://get.acme.sh | sh -s email=my@example.com
source ~/.bashrc
```

### 2.2 准备证书目录

在 Neat 项目部署目录下创建 SSL 存放目录：

```bash
cd ~/<your-project>/deploy/nginx
mkdir -p ssl
chmod 755 ssl
```

### 2.3 修改 docker-compose.yml

取消 `neat-gateway` 服务的端口映射注释（并改为 `80:80`、`443:443`），补挂 SSL 与 ACME 验证目录。

```yaml
services:
  neat-gateway:
    image: ...
    ports:
      - '80:80'
      - '443:443'
    volumes:
      # 挂载配置（主 compose 已有，保持 :ro）
      - ./deploy/nginx/nginx.conf:/etc/nginx/nginx.conf:ro
      - ./deploy/nginx/conf.d:/etc/nginx/conf.d:ro
      # 挂载日志（主 compose 已有）
      - ./deploy/logs/nginx:/var/log/nginx
      # 挂载 SSL 证书目录 (独立部署需新增，用于 HTTPS 终结)
      - ./deploy/nginx/ssl:/etc/nginx/ssl
      # 挂载 ACME 验证目录 (独立部署需新增，用于验证所有权)
      - ./deploy/nginx/acme:/usr/share/nginx/html/.well-known/acme-challenge
```

*注：需要在 `deploy/nginx` 下新建 `acme` 文件夹用于验证；主 compose 里 `neat-gateway` 的 `ports` 默认是注释状态（`18080->80`、`18081->81`），独立部署直接改映射为 `80:80`、`443:443` 即可。*

## 3. Nginx 配置 (第一阶段：仅 HTTP)

为了通过 ACME 验证，首先需要配置 Nginx 响应 80 端口的验证请求。

*注：`deploy/nginx/conf.d/` 已按站点拆分为 `web.conf`、`admin.conf`、`api.conf` 三个文件，各自带 80 端口 `server` 块（按 `server_name` 区分）。ACME 验证用的 `location` 需加进每个要验证域名的 `server` 块中。*

修改 `deploy/nginx/conf.d/web.conf` (或新建 `ssl_init.conf`)：

```ini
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

* `--webroot` 指向宿主机上挂载给 Nginx 的 `acme` 目录。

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

**示例 `web.conf`（Web 端 → 文档中心）**：

```ini
# HTTP 跳转 HTTPS
server {
    listen 80;
    server_name <web_domain>;

    # 保持 ACME 验证路径畅通
    location ^~ /.well-known/acme-challenge/ {
        alias /usr/share/nginx/html/.well-known/acme-challenge/;
    }

    location = / {
        return 301 /docs/;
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

    # Web 端已废弃，现为 VitePress 文档中心（产物在 /docs/，root 必须指 html 层）
    root /usr/share/nginx/html;
    index index.html;

    location / {
        try_files $uri $uri/ /docs/index.html;
    }
}
```

**示例 `admin.conf`（Admin 端）**：

```ini
server {
    listen 443 ssl;
    server_name <admin_domain>;

    ssl_certificate /etc/nginx/ssl/<project>.crt;
    ssl_certificate_key /etc/nginx/ssl/<project>.key;

    root /usr/share/nginx/html/admin;
    index index.html;

    # API 代理：带末尾 '/'（剥掉一层 /api 前缀）+ ^~（避开静态资源缓存正则拦截）
    location ^~ /api/ {
        proxy_pass http://neat-api:5000/;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
    }

    # SPA 路由回退
    location / {
        try_files $uri $uri/ /index.html;
    }
}
```

*注意把 `<web_domain>` / `<admin_domain>` 对应到实际域名；启用 HTTPS 后，§3 里 80 端口的 ACME 验证 `location` 必须保留（证书续期还要用）。*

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

* **验证**：访问 `https://...` 检查证书有效性。
* **续期**：`acme.sh` 会自动维护，只要宿主机的 Cron 服务正常，且 Nginx 的 80 端口验证路径保持畅通即可。

## 9. 常见问题 (FAQ)

### Q: ACME 验证一直超时/404，证书申请失败？

**症状**：`acme.sh --issue` 报 `Verify error` 或长时间无响应。

**排查**：先手动创建测试文件确认验证路径可达：

```bash
echo ok > ~/<your-project>/deploy/nginx/acme/test
curl -i http://<web_domain>/.well-known/acme-challenge/test
```

**解决**：① DNS 是否解析到本机公网 IP；② §2.3 的 `acme` 目录挂载是否生效（容器内 `/usr/share/nginx/html/.well-known/acme-challenge/` 和宿主机目录是同一份）；③ `.well-known` 的 `alias` 末尾必须带 `/`；④ 加 `--debug` 重跑定位具体失败阶段。

### Q: `nginx -s reload` 报 443 端口已被占用

**症状**：`[emerg] bind() to 0.0.0.0:443 failed`。

**解决**：宿主机已有其他服务（如 Hub 网关、其他 Web 服务）占用 443。独立部署需先停掉占用方，或改由上层 Nginx 做 4 层转发把 443 流量导进 `neat-gateway`。

### Q: 证书续期后浏览器仍提示证书过期/不信任？

**症状**：`acme.sh --cron` 已续期但线上证书不变。

**解决**：证书文件以 `--install-cert` 的 `--reloadcmd` 为准——确认它已执行（`docker compose -f ~/<your-project>/docker-compose.yml exec neat-gateway nginx -s reload`）；手动触发一次并观察输出：

```bash
acme.sh --renew -d <web_domain> --force
```

### Q: 纯 HTTP 部署时浏览器报 HSTS 相关警告？

**解决**：`nginx.conf` 的 HSTS 已用 `map $scheme` 控制，仅 HTTPS 请求输出 `Strict-Transport-Security` 头，纯 HTTP 部署不会误加；若日志见 `add_header` 语法告警，检查是否在 `map` 定义前引用了 `$hsts_header`。
