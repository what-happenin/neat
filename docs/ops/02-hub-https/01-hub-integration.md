---
title: Neat 服务接入 Hub 统一网关完整指南 (Docker Compose版)
---

# Neat 服务接入 Hub 统一网关完整指南 (Docker Compose版)

> **版本**: 1.0.0
> **更新时间**: 2026-01-10
> **适用场景**: Neat 与 Hub 部署在同一台服务器，希望利用 Hub 的 Nginx 进行域名转发和 HTTPS 管理。

---

## 1. 为什么选择接入 Hub？

对于单台服务器部署，**接入 Hub (方案 A)** 是最优解。

*   **极简架构**: 不需要为 Neat 单独运行 FRP 客户端。
*   **证书复用**: 直接使用 Hub 已有的 `*.hongjy.cn` 泛域名证书，Neat 无需单独申请。
*   **内网高速**: 服务间通过 Docker 网络 (`hub_network`) 直接通信，延迟最低。

---

## 2. 核心配置步骤

请严格按照以下步骤操作，注意区分 **Neat 项目** 和 **Hub 项目** 的操作上下文。

### 步骤 1: 检查 Neat 网络配置 (在 Neat 项目中)

**目标**: 确保 Neat 的网关容器 (`neat-gateway`) 加入了 Hub 的网络。

1.  打开 `neat/docker-compose.yml`。
2.  检查底部的 `networks` 定义：
    ```yaml
    networks:
      app-net:
        driver: bridge
      hub_network:       # 必须有这个
        external: true   # 必须声明为外部网络
    ```
3.  检查 `neat-gateway` 服务的 `networks`：
    ```yaml
    services:
      neat-gateway:
        container_name: neat-gateway  # 记下这个名字，后面要用
        networks:
          - app-net
          - hub_network  # 必须加入这个网络
    ```

### 步骤 2: 添加 Nginx 代理配置 (在 Hub 项目中)

**目标**: 告诉 Hub 的 Nginx 如何转发流量给 Neat。

1.  登录服务器，进入 **Hub 项目目录** (通常是 `~/hub`)。
2.  在 `nginx/conf/` 目录下创建 `neat.conf` (如果存在则覆盖)。

**参考配置内容**:

```ini
# 文件位置: ~/hub/nginx/conf/neat.conf

# 反向代理配置
# 包含 Web 端与 Admin 端的域名
# 上游服务：gateway 容器 (已加入 hub_network)

server {
    listen 80;
    # 🔴 注意：请仔细检查域名拼写
    server_name neat.hongjy.cn admin.neat.hongjy.cn;

    # 🔴 ACME 验证专用路径
    location ^~ /.well-known/acme-challenge/ {
        # 对应 Hub docker-compose 挂载的 static 目录
        alias /usr/share/nginx/html/.well-known/acme-challenge/;
        try_files $uri =404;
    }

    # 日志配置
    access_log /var/log/nginx/neat_access.log;
    error_log /var/log/nginx/neat_error.log;

    # 上传体积限制
    client_max_body_size 50m;

    # 全局 UTF-8 编码
    charset utf-8;

    # 运行时DNS解析，避免容器IP变化导致502
    # 🔴 关键：设置上游服务
    # 必须与 Neat docker-compose.yml 中的 container_name 一致
    resolver 127.0.0.11 ipv6=off valid=30s;
    set $app_up neat-gateway;

    # 反向代理到 gateway 容器
    location / {
        proxy_pass http://$app_up:80;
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

### 步骤 3: 配置 FRP 穿透 (Hub 项目)

**目标**: 将公网请求转发到 Hub 服务器。

1.  进入 **Hub 项目目录**。
2.  编辑 `services/frp-client/frpc.ini`，添加 Neat 的 HTTP 穿透配置：

```ini
# ... 其他配置 ...

[neat]
type = http
local_ip = hub-nginx
local_port = 80
custom_domains = neat.hongjy.cn,admin.neat.hongjy.cn
```

*注意：HTTPS (443端口) 通常由 Hub 的通用 TCP 转发规则处理，无需单独配置。*

3.  **重启 FRP 客户端**以生效：

```bash
docker compose restart frp-client
```

### 步骤 4: 重载配置 (在 Hub 项目中)

修改配置后，必须重载 Nginx 才能生效。

```bash
# 进入 Hub 目录
cd ~/hub

# 检查配置语法是否正确 (非常推荐先运行这句)
docker compose exec nginx nginx -t

# 如果显示 successful，则重载配置
docker compose exec nginx nginx -s reload

# *   **重启 Nginx**: 
    `docker compose restart nginx`
# *   **查看实时日志**: 
    `docker compose logs -f --tail=100 nginx`
# *   **只查看最新的100条日志**: 
    `docker compose logs --tail=100 nginx`

### FRP 管理
# *   **重启 FRP**: 
    `docker compose restart frp-client`
# *   **查看 FRP 日志**: 
    `docker compose logs -f --tail=100 frp-client`
```

### 步骤 5:. 下一步

现在你应该可以通过 `http://neat.hongjy.cn` 访问服务了。

---

## 3. 故障排查与日志检查

接入过程中最容易卡住，这里提供详细的排查命令。

### 3.1 怎么看日志？

Hub 的 Nginx 服务名为 `nginx` (容器名为 `hub-nginx`)。
Neat 的网关服务名为 `neat-gateway` (容器名也是 `neat-gateway`)。

#### 场景 A: 访问报 502 Bad Gateway

这通常意味着 Nginx 找不到后端的 Neat 容器。

**检查 Hub Nginx errors日志**:

```bash
# 方式 1: 使用 docker compose (需在 ~/hub 目录下)
# --tail=50: 只看最后 50 行，避免刷屏
docker compose logs --tail=50 nginx

# 方式 2: 直接使用 docker (任意目录皆可)
docker logs --tail=50 hub-nginx
```

**常见报错关键词**:
*   `host not found in upstream "neat-gateway"`: 说明 Nginx 解析不到 `neat-gateway` 这个域名。
    *   **解决**: 检查 Neat 容器是否运行？是否加入了 `hub_network`？
*   `Connection refused`: 说明解析到了 IP，但端口不通。
    *   **解决**: 检查 Neat 容器是否暴露了 80 端口？

#### 场景 B: 访问域名跳到了博客 (Default Server)

这通常意味着 Nginx 没有匹配到你的域名配置。

**检查**:
1.  确认 `neat.conf` 文件是否在 `hub/nginx/conf/` 目录下。
2.  检查 `neat.conf` 里的 `server_name` 是否拼写正确 (例如把 `admin.neat` 写成了 `neat.admin`)。
3.  确认是否执行了 `nginx -s reload`。

### 3.2 网络连通性测试 (高级)

如果日志看不出问题，可以手动进入容器测试网络。

```bash
# 1. 进入 hub-nginx 容器
docker exec -it hub-nginx sh

# 2. 在容器内 ping neat-gateway
# 如果能 ping 通，说明网络没问题
ping -c 2 neat-gateway

# 3. 退出容器
exit
```

---

## 4. 常见问题 (FAQ)

**Q1: 修改了 `neat.conf` 为什么不生效？**
A: 必须执行 `docker compose exec nginx nginx -s reload`。如果配置有语法errors，Reload 会失败，建议先用 `nginx -t` 检查。

**Q2: 为什么我看不到最新的日志？**
A: 使用 `docker logs --tail=20 hub-nginx` 可以看静态的最后 20 行。如果想看实时的（会滚动），加 `-f` 参数：`docker logs -f --tail=20 hub-nginx` (按 Ctrl+C 退出)。

**Q3: 证书报错 / 浏览器提示不安全？**
A: 确保 `neat.conf` 中引用的证书文件 (`.crt` 和 `.key`) 真实存在于 Hub 容器的 `/etc/nginx/ssl/` 目录下。你可以通过 `docker exec hub-nginx ls -l /etc/nginx/ssl/` 查看。
