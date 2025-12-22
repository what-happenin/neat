# ASP.NET Docker 部署运维常见问题（FAQ）

> **策略**：问题标准化、方案模板化、持续更新

---

## 📋 问题索引

### 部署环境

1. [Docker 镜像拉取慢/超时](#1-docker-镜像拉取慢超时)
2. [apt-get 更新慢/失败](#2-apt-get-更新慢失败)
3. [数据库挂载目录权限问题](#3-数据库挂载目录权限问题)

### 构建过程

4. [API 项目首次编译慢](#4-api-项目首次编译慢)

### 运行问题

5. [接口/日志中文乱码](#5-接口日志中文乱码)
6. [验证码组件无法加载](#6-验证码组件无法加载)
7. [数据库连接 SSL/TLS 握手失败](#7-数据库连接-ssltls-握手失败)
8. [前后端环境配置未区分](#8-前后端环境配置未区分)

### 版本管理

9. [Git 数据目录管理](#9-git-数据目录管理)

---

## 1. Docker 镜像拉取慢/超时

### 问题描述

在国内服务器上，从 Docker Hub 拉取官方镜像（如 `nginx`, `mcr.microsoft.com/...`）速度极慢，甚至超时失败。

### 解决方案：配置镜像加速器

**1. 编辑 Docker 配置文件**

```bash
sudo nano /etc/docker/daemon.json
```

**2. 添加加速器地址**

```json
{
  "registry-mirrors": [
    "https://docker.m.daocloud.io",
    "https://dockerproxy.com",
    "https://hub-mirror.c.163.com"
  ],
  "dns": ["223.5.5.5", "8.8.8.8"]
}
```

**3. 重启 Docker 服务**

```bash
sudo systemctl daemon-reload
sudo systemctl restart docker
```

**4. 验证**

```bash
docker info | grep -i "Registry Mirrors" -A2
```

**推荐方案**：

- **毫秒镜像加速**：[https://1ms.run/user?menu=1](https://1ms.run/user?menu=1)
- **DaoCloud**：`https://docker.m.daocloud.io`

---

## 2. apt-get 更新慢/失败

### 问题描述

在 Dockerfile 中执行 `apt-get update` 或 `apt-get install` 时，由于 Debian/Ubuntu 官方源在国外，导致速度慢或失败。

### 解决方案：替换为国内源

在 Dockerfile 的 `RUN` 指令中，使用 `sed` 命令替换源地址：

```dockerfile
# 适用于 Debian/Ubuntu 基础镜像
RUN sed -i 's|deb.debian.org|mirrors.aliyun.com|g;s|security.debian.org|mirrors.aliyun.com|g' \
       /etc/apt/sources.list.d/debian.sources \
    && apt-get update \
    && apt-get install -y --no-install-recommends <your-package> \
    && rm -rf /var/lib/apt/lists/*
```

**优点**：

- 无需修改基础镜像
- 适用于任何 Debian/Ubuntu 系镜像
- 自动清理缓存，减小镜像体积

---

## 3. 数据库挂载目录权限问题

### 问题描述

SQL Server 容器启动失败，日志显示 `Permission denied` 或无法写入数据目录。

### 原因分析

SQL Server 容器内的运行用户（UID 10001）对宿主机挂载的目录没有写入权限。

### 解决方案：修改目录所有者

在宿主机上，将挂载目录的所有者改为 SQL Server 容器的用户：

```bash
# 1. 创建数据目录
mkdir -p deploy/data/mssql

# 2. 修改所有者和权限
sudo chown -R 10001:0 deploy/data/mssql
sudo chmod -R 770 deploy/data/mssql
```

**说明**：

- `10001` 是 SQL Server 容器内 `mssql` 用户的 UID
- `0` 是 root 组的 GID
- `770` 权限允许所有者和同组用户读写执行

---

## 4. API 项目首次编译慢

### 问题描述

首次构建 API 镜像时，`dotnet restore` 和 `dotnet publish` 耗时较长（2分钟以上），后续构建也需要1分钟以上。

### 原因分析

- **首次构建**：需要下载所有 NuGet 包，耗时较长
- **后续构建**：Docker 镜像层缓存未充分利用

### 解决方案：优化 Dockerfile 缓存

将 `COPY` 指令分层，优先复制项目文件并执行 `restore`，再复制完整代码：

```dockerfile
# 优化后的 Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. 仅复制项目文件
COPY Server/API/API.csproj Server/API/

# 2. 执行 restore（利用缓存）
RUN dotnet restore Server/API/API.csproj

# 3. 复制所有代码
COPY . .

# 4. 执行 publish
RUN dotnet publish Server/API/API.csproj -c Release -o /app/publish --no-restore

# ... 运行阶段 ...
```

**效果**：

- 只要项目文件（`.csproj`）不变，`dotnet restore` 步骤会直接使用缓存，跳过下载，大幅提升后续构建速度。

---

## 5. 接口/日志中文乱码

### 问题描述

- API 返回的 JSON 中文乱码
- Nginx 日志中文显示为 `\x...`
- 容器内文件中文乱码

### 原因分析

- **源文件编码**：部分 `.cs` 文件为 GB2312 编码
- **Nginx 配置**：未指定 `charset`
- **容器环境**：缺少中文字符集

### 解决方案：统一 UTF-8

**1. 批量转换源文件编码**

- 使用 `convert_to_utf8_lf.py` 脚本将所有 GB2312 文件转为 UTF-8 LF

**2. Nginx 配置添加 charset**

```nginx
# deploy/nginx/nginx.conf
http {
    # ...
    charset utf-8;
    charset_types text/plain text/css text/xml application/json;
    # ...
}
```

**3. Dockerfile 设置时区和 locale**

```dockerfile
# Server/API/Dockerfile
ENV TZ=Asia/Shanghai \
    LANG=C.UTF-8
```

---

## 6. 验证码组件无法加载

### 问题描述

验证码图片无法生成，日志报错 `System.Drawing.Common is not supported on non-Windows platforms`。

### 原因分析

`.NET 6+` 不再支持 `System.Drawing.Common` 在 Linux 上的使用，因为它依赖于 GDI+，这是一个 Windows 组件。

### 解决方案：使用跨平台图像库

**1. 替换图像库**

- **推荐**：`SkiaSharp` 或 `ImageSharp`
- **优点**：纯托管代码，不依赖系统级库，跨平台兼容

**2. 移除系统字体依赖**

- **问题**：如果代码中使用了特定字体（如宋体），在 Linux 容器中会因缺少字体而失败。
- **解决方案**：
  - 将字体文件（如 `simsun.ttc`）随项目发布
  - 在代码中从文件加载字体，而不是依赖系统安装

**示例代码（ImageSharp）**：

```csharp
// 加载字体
var fonts = new FontCollection();
var fontFamily = fonts.Add("path/to/your/font.ttf");
var font = new Font(fontFamily, 12);

// 绘制文本
image.Mutate(x => x.DrawText("验证码", font, Color.Black, new PointF(10, 10)));
```

**优点**：

- **环境无关**：不需在 Dockerfile 中安装任何字体或系统库
- **可移植性**：换任何 Linux 基础镜像都能正常工作
- **部署简单**：只需确保字体文件随项目一起发布

---

## 7. 数据库连接 SSL/TLS 握手失败

### 问题描述

API 连接 SQL Server 失败，报错：`provider: SSL Provider, error: 31 – Encryption(ssl/tls) handshake failed`

### 原因分析

- **.NET 6+**：`SqlClient` 默认 `Encrypt=True`
- **SQL Server 容器**：默认未启用加密，没有证书
- **结果**：客户端要求加密，服务器不支持，握手失败

### 解决方案：禁用加密或信任证书

**1. 禁用加密（推荐，内网环境）**
在 `appsettings.json` 的连接字符串中添加 `Encrypt=False`：

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=app-sqlserver,1433;Database=YourDB;User Id=sa;Password=YourPassword;Encrypt=False;"
}
```

**2. 信任服务器证书（可选）**
如果服务器启用了自签名证书，可以添加 `TrustServerCertificate=True`：

```json
"ConnectionStrings": {
  "DefaultConnection": "...;Encrypt=True;TrustServerCertificate=True;"
}
```

---

## 8. 前后端环境配置未区分

### 问题描述

- 前端 API 地址写死，切换环境需要重新构建
- 后端配置混用，开发环境连接生产数据库

### 解决方案：环境分离

**1. 前端配置**

- 在 `public/config.js` 中定义 API 地址：

  ```javascript
  window.g = {
    API_URL: 'http://localhost:18080/api'
  };
  ```

- 在 `index.html` 中引入：

  ```html
  <script src="/config.js"></script>
  ```

- 在代码中使用 `window.g.API_URL`
- **优点**：部署后可直接修改 `config.js`，无需重新构建

**2. 后端配置**

- 使用 `appsettings.json` (通用), `appsettings.Development.json` (开发), `appsettings.Production.json` (生产)
- Dockerfile 中设置 `ASPNETCORE_ENVIRONMENT=Production`
- **优点**：自动加载对应环境配置，安全可靠

---

## 9. Git 数据目录管理

### 问题描述

`deploy/data/mssql` 等数据目录被误提交到 Git 仓库。

### 原因分析

- 未配置 `.gitignore`
- 目录大，包含敏感数据，不应入库

### 解决方案：使用 .gitignore

在项目根目录的 `.gitignore` 文件中添加：

```gitignore
# 部署数据
deploy/data/

# 日志文件
deploy/logs/

# 保留空目录结构
!.gitkeep
```

**说明**：

- `deploy/data/` 忽略所有数据文件
- `!.gitkeep` 是例外规则，允许提交 `.gitkeep` 文件
- 在 `deploy/data/mssql` 等目录下创建一个空的 `.gitkeep` 文件，即可保留目录结构而不提交内容。

---

*最后更新：2025-12-21*
