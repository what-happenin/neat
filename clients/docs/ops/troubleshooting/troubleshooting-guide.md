---
title: 故障排查与运维常见问题 (FAQ)
order: 1
lastUpdated: true
---

# 故障排查与运维常见问题 (FAQ)

> **文档说明**：本文档汇总了项目在 Docker 部署、.NET/前端构建、运行时配置及 Git 协作中遇到的常见问题。旨在作为技术资产沉淀，帮助团队快速定位故障，减少重复排查时间。
> **最后更新**：2026-01-10

---

## 📋 目录索引

1.  [🛠️ 常用运维命令速查](#1-常用运维命令速查)
2.  [🐳 Docker 部署与环境](#2-docker-部署与环境)
3.  [🏗️ 代码构建与编译](#3-代码构建与编译)
4.  [⚙️ 运行时与配置](#4-运行时与配置)
5.  [📦 数据库与存储](#5-数据库与存储)
6.  [🔧 Git 版本控制与权限](#6-git-版本控制与权限)

---

## 1. 常用运维命令速查
以下仅列出**故障排查**中最核心的高频命令：

### 1.1 核心排查命令
```bash
# 1. 查看容器状态 (检查是否有 Exited)
docker compose ps

# 2. 查看实时日志 (排查问题的首选方法)
docker compose logs -f --tail=100

# 3. 查看特定服务日志
docker compose logs -f --tail=100 neat-api       # 后端
docker compose logs -f --tail=100 neat-gateway   # 网关
```

### 1.2 快速恢复
```bash
# 重启所有服务
docker compose restart

# 重建并重启特定服务 (修改配置或代码后)
docker compose up -d --build neat-api
```

---

## 2. Docker 部署与环境

### 2.1 镜像拉取慢/超时
**现象**：`docker pull` 速度极慢或失败。
**解决方案**：配置国内镜像加速器。
编辑 `/etc/docker/daemon.json`：
```json
{
  "registry-mirrors": [
    "https://docker.m.daocloud.io",
    "https://dockerproxy.com"
  ]
}
```
重启 Docker：`sudo systemctl restart docker`

### 2.2 apt-get 更新失败
**现象**：Dockerfile 中 `apt-get update` 卡住或报错。
**原因**：官方源在国外，连接不稳定。
**解决方案**：在 Dockerfile 中替换为阿里云源。
```dockerfile
RUN sed -i 's|deb.debian.org|mirrors.aliyun.com|g;s|security.debian.org|mirrors.aliyun.com|g' \
       /etc/apt/sources.list.d/debian.sources \
    && apt-get update ...
```

### 2.3 容器启动后立即退出
**现象**：`docker compose ps` 显示状态为 `Exited (1)`。
**常见原因与排查**：
1.  **缺少环境变量**：检查 `.env` 文件或 `docker-compose.yml`。
2.  **启动脚本权限**：Entrypoint 脚本需有执行权限 (`chmod +x`).
3.  **端口冲突**：宿主机端口被占用。
4.  **配置errors**：通过 `docker compose logs <service>` 查看具体报错。

---

## 3. 代码构建与编译

### 3.1 .NET 编译报错：找不到类型/命名空间
**现象**：Windows 下编译正常，Linux/Docker 下报错 `The type or namespace name 'XXX' could not be found`。
**原因**：**Linux 文件系统大小写敏感**。
*   代码中 `using Common.Enums;`
*   实际目录 `Common/enums` (小写 e)
*   Windows 不区分大小写，Linux 区分，导致找不到。
**解决方案**：
*   **严格规范命名**：确保 目录名 = 文件名 = 命名空间 (大小写完全一致)。
*   **重命名修复**：
    ```bash
    git mv Common/enums Common/Enums
    ```

### 3.2 前端构建失败 (npm ci / install)
**现象**：构建阶段卡在安装依赖或报错。
**原因**：npm 源连接超时或 `package-lock.json` 版本不一致。
**解决方案**：
*   使用淘宝源：`npm ci --registry=https://registry.npmmirror.com`
*   确保 `package-lock.json` 已提交且与 `package.json` 匹配。

### 3.3 API 项目首次编译慢
**原因**：每次构建都重新下载 NuGet 包。
**解决方案**：优化 Dockerfile 分层缓存。
```dockerfile
# 1. 先复制 csproj 并还原 (利用缓存)
COPY Server/API/API.csproj Server/API/
RUN dotnet restore Server/API/API.csproj

# 2. 再复制其余代码并发布
COPY . .
RUN dotnet publish ...
```

---

## 4. 运行时与配置

### 4.1 中文乱码问题
**现象**：API 返回 JSON 乱码、日志显示 `\x...`。
**解决方案**：
1.  **源码编码**：确保所有 `.cs` 文件为 UTF-8 编码。
2.  **容器环境**：Dockerfile 设置 `ENV LANG=C.UTF-8`。
3.  **Nginx**：配置 `charset utf-8;`。

### 4.2 验证码/图片生成失败 (GDI+)
**现象**：报错 `System.Drawing.Common is not supported on non-Windows platforms`。
**原因**：.NET 6+ 在 Linux 上不再支持 System.Drawing (GDI+)。
**解决方案**：
*   **推荐**：改用 `SkiaSharp` 或 `ImageSharp` 库。
*   **字体依赖**：不要依赖系统字体，将字体文件 (`.ttf`) 随项目打包，代码中指定路径加载。

### 4.3 前后端环境配置分离
**问题**：前端 API 地址写死，无法灵活切换环境。
**最佳实践**：
*   **前端**：使用 `public/config.js` 挂载 `window.g.API_URL`，运行时加载，无需重新构建。
*   **后端**：利用 `appsettings.Production.json` 覆盖默认配置。

---

## 5. 数据库与存储

### 5.1 数据库挂载目录权限 (Permission denied)
**现象**：SQL Server 容器无法启动，日志报文件权限errors。
**原因**：容器内用户 (UID 10001) 无权写入宿主机挂载目录。
**解决方案**：
```bash
# 修改宿主机目录所有者
sudo chown -R 10001:0 ./deploy/data/mssql
sudo chmod -R 770 ./deploy/data/mssql
```

### 5.2 连接报错：SSL/TLS Handshake Failed
**现象**：`Encryption(ssl/tls) handshake failed`。
**原因**：客户端默认开启加密，而 SQL Server 容器默认使用自签名证书或未配置证书。
**解决方案**：
修改连接字符串，添加 `TrustServerCertificate=True` 或 `Encrypt=False`。
```json
"ConnectionStrings": {
  "WriteConnection": "Server=sqlserver;...;TrustServerCertificate=True;"
}
```

### 5.3 连接报错：Network-related error
**现象**：`The server was not found or was not accessible`。
**原因**：Docker 容器间通信必须使用 **服务名** (Service Name)，不能用 `localhost`。
**检查**：
*   `docker-compose.yml` 中数据库服务名是否为 `sqlserver` (或 `neat-sqlserver`)。
*   连接字符串是否匹配：`Server=neat-sqlserver,1433;...`。

---

## 6. Git 版本控制与权限

### 6.1 权限报错：Dubious ownership
**现象**：`fatal: detected dubious ownership in repository...`
**原因**：文件所有者 (如 root) 与当前 Git 操作用户不一致。
**解决方案**：
1.  **修复权限**：`sudo chown -R <user>:<user> .`
2.  **添加信任**：`git config --global --add safe.directory <path>`

### 6.2 文件被意外忽略 (Logs/Bin/Obj)
**现象**：本地有文件，服务器拉取不到。
**原因**：`.gitignore` 默认忽略了 `log/`, `bin/` 等目录。
**解决方案**：
*   避免在源码中使用 `log` 作为文件夹名。
*   或者在 `.gitignore` 添加例外：`!src/MyModule/log/`。

### 6.3 数据目录管理
**建议**：在 `.gitignore` 中忽略部署产生的数据目录，防止敏感数据入库。
```gitignore
deploy/data/
deploy/logs/
```
