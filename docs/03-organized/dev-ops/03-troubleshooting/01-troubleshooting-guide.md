# 项目故障排查指南

本指南旨在帮助开发人员和运维人员快速定位和解决生产环境中的常见问题。

## 1. 常用 Docker 命令速查

在服务器终端（如 Ubuntu）中执行以下命令。请确保已进入项目目录（例如 `~/<your-project>`）。

### 1.1 查看容器状态
查看所有容器的运行状态，确认是否有容器退出（Exited）或重启中（Restarting）。

```bash
docker compose ps
```

**正常状态示例：**
```
NAME             IMAGE          COMMAND                  STATUS          PORTS
neat-gateway     nginx:1.25...  "/docker-entrypoint.…"   Up 2 hours      0.0.0.0:80->80/tcp...
neat-api         ...            "dotnet Edua.Web.dll"    Up 2 hours      5000/tcp
neat-sqlserver   mssql...       "docker-entrypoint.…"    Up 2 hours      1433/tcp
neat-redis       redis:latest   "docker-entrypoint.…"    Up 2 hours      6379/tcp
```

### 1.2 查看容器日志 (关键)
这是排查问题最直接的方法。

**查看所有日志（实时刷新）：**
```bash
docker compose logs -f --tail=100
```
*按 `Ctrl + C` 退出日志查看。*

**查看特定服务日志：**
*   **前端/Nginx** (页面无法访问、502 错误):
    ```bash
    docker compose logs -f --tail=100 neat-gateway
    ```
*   **后端 API** (接口报错、数据库连接失败):
    ```bash
    docker compose logs -f --tail=100 neat-api
    ```
*   **数据库 SQL Server**:
    ```bash
    docker compose logs -f --tail=100 neat-sqlserver
    ```

### 1.3 重启服务
如果修改了配置或代码，需要重启服务。

**重启所有服务：**
```bash
docker compose restart
```

**重建并重启特定服务（代码更新后推荐）：**
```bash
# 例如重建前端
docker compose up -d --build --no-deps neat-gateway

# 例如重建后端
docker compose up -d --build --no-deps neat-api
```

---

## 2. 常见问题与解决方案

### 2.1 容器无法启动 (Status: Exited)
**现象**：执行 `docker compose ps` 看到状态为 `Exited (1)` 或 `Restarting`。
**排查**：查看该容器日志。
```bash
docker compose logs --tail=50 <service_name>
```
**常见原因**：
*   **SQL Server**: 密码强度不够（需大小写+数字+符号）、内存不足（需2GB+）、权限问题。
*   **API**: 数据库连接失败（检查连接字符串）、缺少依赖、配置文件 `appsettings.json` 错误。
*   **Nginx**: 配置文件 `nginx.conf` 语法错误、SSL 证书缺失。

### 2.2 前端构建失败 (npm run generate 报错)
**现象**：`docker compose build` 或 `up --build` 时卡住或报错退出。
**常见原因**：
1.  **SSR 兼容性问题**：使用了仅限浏览器的库（如 `vue-cropper`, `window` 对象）但未做 SSR 处理。
    *   *解决*：使用 `<ClientOnly>` 包裹组件，或使用 `defineAsyncComponent`。
2.  **网络超时**：`npm install` 拉取依赖失败。
    *   *解决*：检查 Dockerfile 中是否使用了国内镜像源（如 `registry.npmmirror.com`）。
3.  **文件缺失**：Git 大小写敏感导致文件未提交（如 `List.vue` vs `list.vue`）。
    *   *解决*：检查 `.gitignore` 规则，确保文件已被 git 跟踪。

### 2.3 页面访问 502 Bad Gateway
**现象**：访问网站显示 Nginx 502 错误页。
**原因**：Nginx 运行正常，但后端 API 服务挂了或无法连接。
**排查**：
1.  检查 API 容器状态：`docker compose ps`
2.  检查 API 日志：`docker compose logs neat-api`
3.  检查 Nginx 配置中 `proxy_pass` 地址是否正确（通常是 `http://neat-api:5000`）。

### 2.4 数据库连接失败
**现象**：API 日志显示 `Connection refused` 或 `Authentication failed`。
**排查**：
1.  确认 SQL Server 容器已启动。
2.  确认连接字符串中的 `Server` 是 Docker 服务名（如 `neat-sqlserver`），而不是 `localhost`。
3.  确认密码与 `docker-compose.yml` 中设置的一致。

---

## 3. 维护命令

### 清理未使用的镜像（释放磁盘空间）
```bash
docker image prune -f
```

### 进入容器内部（调试用）
```bash
docker exec -it neat-gateway /bin/sh
# 或
docker exec -it neat-api /bin/bash
```
