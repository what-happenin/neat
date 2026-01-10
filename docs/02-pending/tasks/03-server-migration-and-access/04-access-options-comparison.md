# 独立部署 FRP 穿透与 Hub 接入对比指南

> **背景**: 你的服务器上已经部署了 `Hub` 服务（包含 Nginx 网关 + FRP 服务端），并且 `Hub` 已经配置好了通用的 HTTPS 泛域名证书（*.hongjy.cn）。
> **目标**: 决定 `Neat` 项目如何对外提供服务。

---

## 方案对比

| 特性 | 方案 A: 接入 Hub (推荐) | 方案 B: 独立部署 FRP 客户端 |
| :--- | :--- | :--- |
| **架构复杂度** | ⭐ (极简) | ⭐⭐⭐ (复杂) |
| **资源消耗** | 低 (复用 Hub 的 Nginx/FRP) | 中 (多跑一个 FRP 容器) |
| **维护成本** | 低 (证书自动续期，配置少) | 高 (需维护两套 FRP 配置) |
| **HTTPS 支持** | **完美** (直接复用 Hub 的泛域名证书) | **麻烦** (需单独申请或手动挂载证书) |
| **依赖性** | 依赖 Hub 运行 | 相对独立，但仍依赖 FRP 服务端 |
| **适用场景** | 同一台服务器上的子项目 | 跨服务器部署，或需要完全隔离的环境 |

### 为什么强烈推荐方案 A (接入 Hub)？

1.  **证书复用**: Hub 已经搞定了 `*.hongjy.cn` 的 HTTPS 证书。如果独立部署 FRP，你得给 Neat 再搞一套证书，或者把 Hub 的证书文件复制过去，非常麻烦。
2.  **端口复用**: Hub 已经占用了 80/443 端口。方案 B 如果想用 80/443，必须经过 Hub 的 Nginx 转发，或者走复杂的 FRP 端口映射。
3.  **内网互通**: Neat 和 Hub 都在同一台机器的 Docker 网络里 (`hub_network`)，直接走内网通信最快、最稳。

---

## 推荐实施方案 (方案 A: 接入 Hub)

我们不需要修改 Neat 的任何代码，只需要在 Hub 项目里加一个 Nginx 配置文件即可。

### 1. 确认网络连接
在 `docker-compose.yml` 中，`neat-gateway` 已经加入了 `hub_network`，这非常好：

```yaml
networks:
  hub_network:
    external: true
```

### 2. 在 Hub 中添加配置 (只需一步)

登录服务器，进入 **Hub 项目目录** (通常是 `~/hub`)。

在 `nginx/conf/` 目录下创建 `neat.conf`：

```nginx
# /home/hongjy/hub/nginx/conf/neat.conf

# ==========================================
# 1. Web 端 (neatu.com / www.neatu.com)
# ==========================================
server {
    listen 80;
    server_name neatu.com www.neatu.com;

    # 强制跳转 HTTPS
    location / {
        return 301 https://$host$request_uri;
    }
}

server {
    listen 443 ssl;
    server_name neatu.com www.neatu.com;

    # 复用 Hub 的泛域名证书 (假设 Hub 申请的是 *.hongjy.cn 或 neatu.com)
    # 如果域名不同，需要单独申请证书 (参考 Hub 文档)
    ssl_certificate /etc/nginx/ssl/neatu.com.crt;
    ssl_certificate_key /etc/nginx/ssl/neatu.com.key;

    # 代理到 Neat 的 Gateway 容器
    location / {
        # 直接通过 Docker 网络访问容器名 (端口 80)
        proxy_pass http://neat-gateway:80;
        
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto https;
    }
}

# ==========================================
# 2. Admin 端 (admin.neatu.com)
# ==========================================
server {
    listen 443 ssl;
    server_name admin.neatu.com;

    ssl_certificate /etc/nginx/ssl/neatu.com.crt;
    ssl_certificate_key /etc/nginx/ssl/neatu.com.key;

    location / {
        # Admin 端在 Gateway 容器的 81 端口
        proxy_pass http://neat-gateway:81;
        
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto https;
    }
}
```

### 3. 重载 Hub Nginx

```bash
cd ~/hub
docker compose exec nginx nginx -s reload
```

### 4. 搞定！
现在访问 `https://neatu.com` 就会自动转发到 `neat-gateway` 容器，无需额外的 FRP 客户端。

---

## 备选方案 (方案 B: 独立 FRP 客户端)

如果你坚持要用独立 FRP 客户端（例如为了以后迁移到其他机器方便），请按照以下步骤操作。

### 1. 修改 docker-compose.yml
在 `neat` 项目的 `docker-compose.yml` 中添加 `frp-client` 服务：

```yaml
  frp-client:
    image: snowdreamtech/frpc:latest
    container_name: neat-frp
    restart: unless-stopped
    volumes:
      - ./deploy/frp/frpc.ini:/etc/frp/frpc.ini
    networks:
      - app-net
```

### 2. 创建配置文件
创建 `deploy/frp/frpc.ini`：

```ini
[common]
server_addr = <FRP_SERVER_IP>
server_port = 7000
token = <YOUR_TOKEN>

[neat-web]
type = http
local_ip = neat-gateway
local_port = 80
custom_domains = neatu.com,www.neatu.com

[neat-admin]
type = http
local_ip = neat-gateway
local_port = 81
custom_domains = admin.neatu.com
```

### 3. 缺点
*   这种方式只能走 HTTP (80端口)。
*   如果要 HTTPS，你还是得在 FRP 服务端（Hub Nginx）那边配置反向代理和证书，绕了一圈回到了方案 A。

---

## 结论

**强烈建议使用方案 A**。

既然 Neat 和 Hub 在同一台机器上，利用 Docker 网络直接通信是最优雅、性能最好的方式。不要引入多余的 FRP 客户端，那只会增加延迟和维护负担。
