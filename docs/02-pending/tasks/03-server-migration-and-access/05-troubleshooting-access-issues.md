# 服务器迁移与访问故障排查指南

## 1. 问题描述

在将服务从 `dataorg` 迁移到 `neat` 并接入 Hub 服务网关时，遇到以下问题：
1.  **直接访问异常**：访问 `http://192.168.233.129:18080` (Web端) 跳转到旧的博客界面，但 `18081` (Admin端) 正常。
2.  **域名访问 404**：访问 `http://neat.hongjy.cn/` 提示 `The page you requested was not found... powered by frp`。

## 2. 原因分析

### 2.1 域名访问 404 (FRP 错误)
*   **现象**：FRP 服务端返回 404 错误页面。
*   **原因**：FRP 客户端（Hub端）未加载最新的配置文件，或者配置未生效。虽然 `frpc.ini` 中已添加 `[neat]` 节点，但服务未重启。

### 2.2 Admin 域名可能误入 Web 端
*   **现象**：Nginx 配置中 `server_name` 写法可能导致路由冲突。
*   **原因**：在 `neat.conf` 中，如果将 `neat.hongjy.cn` 和 `admin.neat.hongjy.cn` 写在同一个 `server` 块中并代理到端口 80，会导致 Admin 域名也访问到 Web 端页面。需要拆分配置。

### 2.3 端口 18080 跳转博客 (旧缓存/镜像)
*   **现象**：访问新部署的 `neat-gateway` 端口显示旧博客内容。
*   **原因**：`neat-gateway` 镜像构建时可能使用了旧的构建产物，或者浏览器缓存了旧的 301 重定向。由于 `neat-gateway` 的 Dockerfile 会将 `admin/` 和 `web/` 目录复制进去，如果构建时这两个目录里有旧数据（或者根本没有重新构建镜像），就会显示旧内容。

---

## 3. 解决方案

请按顺序执行以下步骤。

### 步骤 1: 修正 Hub Nginx 配置

修改文件：`c:\Users\hongj\source\my-projects\hub\nginx\conf\neat.conf`

**修改前 (问题配置)**：
```nginx
server {
    listen 443 ssl;
    server_name neat.hongjy.cn admin.neat.hongjy.cn; # 错误：混合了两个域名
    location / { proxy_pass http://neat-gateway:80; }  # 导致 Admin 也走 80 端口
}
```

**修改后 (正确配置)**：
请将文件内容完全替换为以下内容，确保 Web 和 Admin 分离：

```nginx
# /home/hongjy/hub/nginx/conf/neat.conf

# ==========================================
# 1. Web 端 (neat.hongjy.cn)
# ==========================================
server {
    listen 80;
    server_name neat.hongjy.cn admin.neat.hongjy.cn;

    # 强制跳转 HTTPS
    location / {
        return 301 https://$host$request_uri;
    }
}

server {
    listen 443 ssl;
    server_name neat.hongjy.cn;

    # 复用 Hub 的泛域名证书
    ssl_certificate /etc/nginx/ssl/neat.hongjy.cn.crt;
    ssl_certificate_key /etc/nginx/ssl/neat.hongjy.cn.key;

    # 代理到 Neat 的 Gateway 容器 (Web端 端口 80)
    location / {
        proxy_pass http://neat-gateway:80;
        
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto https;
    }
}

# ==========================================
# 2. Admin 端 (admin.neat.hongjy.cn)
# ==========================================
server {
    listen 443 ssl;
    server_name admin.neat.hongjy.cn;

    ssl_certificate /etc/nginx/ssl/neat.hongjy.cn.crt;
    ssl_certificate_key /etc/nginx/ssl/neat.hongjy.cn.key;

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

### 步骤 2: 重启 Hub 服务

在 Hub 项目目录下执行重启，使 Nginx 配置和 FRP 配置生效。

```bash
# 进入 Hub 目录
cd c:\Users\hongj\source\my-projects\hub

# 重启 Nginx (加载 neat.conf) 和 FRP 客户端 (加载 [neat] 配置)
docker compose restart nginx frp-client
```

### 步骤 3: 强制重新构建 Neat Gateway

解决 18080 端口显示旧博客的问题。

```bash
# 进入 Neat 目录
cd c:\Users\hongj\source\my-projects\neat

# 强制重新构建 gateway 镜像
docker compose up -d --build neat-gateway
```

### 步骤 4: 验证

1.  **验证 Web 端**：访问 `https://neat.hongjy.cn` (应该显示 Neat 首页，不再是 404)。
2.  **验证 Admin 端**：访问 `https://admin.neat.hongjy.cn` (应该显示 Neat 管理后台)。
3.  **验证 IP 访问**：访问 `http://192.168.233.129:18080` (应该显示 Neat 首页，建议使用无痕模式测试以排除缓存干扰)。
