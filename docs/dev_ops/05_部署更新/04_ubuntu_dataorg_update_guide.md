# DataORG Ubuntu 部署与更新指南

> **目标**：实现 DataORG 项目（含用户端、管理端、API）在 Ubuntu 上的标准化部署与一键更新。
> **适用版本**：v2.0 (DataORG 重构版)
> **最后更新**：2026-01-03

---

## 1. 架构与目录规划

为了支持 DataORG 的全栈部署，我们采用以下架构：

### 1.1 域名规划 (基于 Hub 分发)

| 服务 | 子域名 | 容器内部指向 | 说明 |
| :--- | :--- | :--- | :--- |
| **用户端** | `dataorg.hongjy.cn` | `dataorg-nginx` (静态) | 新增，Nuxt 3 静态生成 |
| **管理端** | `admin.dataorg.hongjy.cn` | `dataorg-nginx` (静态) | 现有，Vue 3 |
| **API 端** | `api.dataorg.hongjy.cn` | `dataorg-api:5000` | 现有，.NET 8 |

### 1.2 目录结构 (Server)

```bash
/home/{user}/dataorg/
├── server/                 # 后端源码
├── admin/                  # 管理端源码 (Vue)
├── web/                    # 用户端源码 (Nuxt)
├── deploy/
│   ├── nginx/
│   │   ├── Dockerfile      # ✅ 核心：前端统一构建镜像
│   │   ├── nginx.conf      # 全局配置
│   │   └── conf.d/
│   │       ├── web.conf    # 用户端配置
│   │       ├── admin.conf  # 管理端配置
│   │       └── api.conf    # API配置
│   ├── scripts/            # 运维脚本
│   │   └── update_app.sh   # ✅ 核心：一键更新脚本
│   └── data/               # 持久化数据
└── docker-compose.yml      # ✅ 核心：服务编排
```

---

## 2. 核心配置文件说明

我们在项目中已经准备好了以下关键文件，部署时只需确保它们存在即可。

### 2.1 `docker-compose.yml`

位于项目根目录，定义了三个服务：
- **dataorg-sqlserver**: 数据库服务 (复用 mssql 2019 镜像)
- **dataorg-api**: 后端 API 服务
- **dataorg-nginx**: 前端网关，包含 Vue 和 Nuxt 的静态资源

### 2.2 `deploy/nginx/Dockerfile`

这是一个多阶段构建文件，它会：
1.  编译 `admin/` (Vue) 代码
2.  编译 `web/` (Nuxt) 代码
3.  将生成的文件复制到 Nginx 镜像中

这意味着你**不需要**在本地编译代码再上传，服务器会自动处理所有构建工作。

---

## 3. 首次部署流程

### 3.1 环境准备

确保服务器已安装 Docker 和 Git (参考 `01_基础环境与通用部署指南.md`)。

### 3.2 拉取代码

```bash
# 1. 创建并进入目录
mkdir -p /home/hongj/dataorg
cd /home/hongj/dataorg

# 2. 克隆代码 (请替换为实际仓库地址)
git clone <你的仓库地址> .
```

### 3.3 启动服务

```bash
# 1. 赋予脚本执行权限
chmod +x deploy/scripts/update_app.sh

# 2. 执行首次启动 (脚本会自动构建镜像并启动)
./deploy/scripts/update_app.sh
```

首次构建可能需要几分钟（需要拉取基础镜像和 npm 依赖），请耐心等待。

### 3.4 验证部署

```bash
# 查看容器状态
docker compose ps

# 应该看到三个服务都在 Up 状态：
# - dataorg-nginx
# - dataorg-api
# - dataorg-sqlserver
```

### 3.5 验证访问地址

- **用户端**：[https://dataorg.hongjy.cn](https://dataorg.hongjy.cn)
- **管理端**：[https://admin.dataorg.hongjy.cn](https://admin.dataorg.hongjy.cn)
- **API 端**：[https://api.dataorg.hongjy.cn](https://api.dataorg.hongjy.cn)

http://192.168.233.129:18080
http://192.168.233.129:5000

---

## 4. 日常更新流程 (Code Update)

当你提交了新代码（无论是前端还是后端），只需在服务器执行以下命令：

```bash
cd /home/hongj/dataorg
./deploy/scripts/update_app.sh
```

**脚本内部逻辑：**
1.  `git pull` 拉取最新代码。
2.  `docker compose up -d --build` 强制重新构建镜像（包含 npm install 和 build 过程）。
3.  重启服务并应用新代码。
4.  清理旧的 Docker 镜像以释放空间。

---

## 5. 数据库更新 (DB Update)

> **原则**：生产环境数据库**严禁**自动迁移。必须手动生成脚本，人工审核后执行。

### 5.1 开发环境：生成脚本

在本地开发机执行：

```powershell
dotnet ef migrations script -i -o update.sql -p Server/API/API.csproj -s Server/API/API.csproj
```

### 5.2 生产环境：执行更新

1.  **上传**：将 `update.sql` 上传到服务器 `deploy/data/mssql/` 目录。
2.  **执行**：

```bash
# 进入数据库容器执行 sqlcmd
docker exec -it dataorg-sqlserver /opt/mssql-tools/bin/sqlcmd \
    -S localhost -U sa -P 'YourStrong!Pass123' \
    -i /var/opt/mssql/update.sql
```

---

## 6. 文档整理建议

随着项目发展，建议定期整理 `docs/` 目录：
1.  **归档旧文档**：建立 `docs/archive` 目录，将不再适用的旧部署文档移入。
2.  **编号规范**：
    - `0x` 系列：基础架构与部署 (如 01_基础环境, 04_DataORG部署)
    - `1x` 系列：开发规范 (如 14_AI模型调用)
    - `2x` 系列：业务需求 (如 20_智能精炼)
3.  **索引页**：维护一个 `docs/README.md`，列出当前生效的“权威文档”列表，方便团队查阅。
