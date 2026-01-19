---
title: 项目容器镜像与部署管理规范
---

# 项目容器镜像与部署管理规范

> **适用范围**: 开发团队、运维人员
> **版本**: V1.0 (Draft)
> **最后更新**: 2026-01-10

## 1. 简介 (Introduction)

本规范旨在帮助团队（尤其是 Docker 初学者）标准化容器镜像的**构建**、**命名**、**发布**与**部署**流程。

> ℹ️ **说明**: 
> 本项目当前使用的是 **基础镜像仓库能力 (ACR 个人版)**，不涉及阿里云 ACR 企业版、高并发拉取、K8s 集群等高级功能。
> 后续如项目规模扩大，再评估升级企业版的必要性。

### 核心概念速记
*   **镜像 (Image)**: 相当于“安装包”。（例如：`neat-api:v1.0.0`）
*   **容器 (Container)**: 镜像运行起来就是容器，相当于“运行中的程序”。
*   **仓库 (Registry)**: 存放镜像的地方，类似于“应用商店”或 GitHub。（本项目使用阿里云 ACR）
*   **标签 (Tag)**: 镜像的版本号。（例如：`v1.0.0`, `latest`）

---

## 2. 命名规范 (Naming Conventions)

### 2.1 镜像仓库地址
> ⚠️ **注意**: 以下为示例地址，实际使用请替换为项目真实的阿里云仓库地址。

*   **Registry 域名**: `registry.cn-hangzhou.aliyuncs.com`
*   **Namespace (命名空间)**: `neat-team`

### 2.2 镜像名称 (Repository Name)

| 服务名称 | 镜像名 | 对应代码路径 | 说明 |
| :--- | :--- | :--- | :--- |
| **后端 API** | `neat-api` | `server/API/Dockerfile` | .NET 8 后端服务 |
| **前端网关** | `neat-gateway` | `deploy/nginx/Dockerfile` | 包含 Web 端(Nuxt3) + Admin 端(Vue3) + Nginx |

### 2.3 版本标签 (Tag) 策略

我们放弃复杂的 Hash 值命名，推荐使用 **语义化版本** 和 **日期版本**，简单直观。

| 环境 | Tag 格式 | 示例 | 说明 |
| :--- | :--- | :--- | :--- |
| **生产环境 (Prod)** | `v<主版本>.<次版本>.<修订号>` | `v1.0.0` | **必须不可变**。发布后严禁覆盖。 |
| **开发环境 (Dev)** | `dev-<YYYYMMDD>` | `dev-20260110` | 用于开发测试，同一天可多次覆盖推送。 |
| **最后版本** | `latest` | `latest` | **仅用于开发方便**，严禁生产环境使用 `latest`。 |

---

## 3. 常用命令速查 (Cheat Sheet)

### 3.1 登录仓库
在进行推送/拉取之前，必须先登录。
```bash
# 示例：docker login registry.cn-hangzhou.aliyuncs.com
docker login <Registry域名>
# 输入用户名和密码
```

### 3.2 简易构建命令 (推荐)
如果你在项目根目录，可以直接使用 `docker-compose` 进行本地构建测试：
```bash
# 构建所有服务
docker-compose build

# 单独构建后端
docker-compose build neat-api
```

---

## 4. 发布流程详解 (Step-by-Step)

本节以 **发布 v1.0.0 版本** 为例，手把手教你如何操作。

### 第一步：构建镜像 (Build)

在项目根目录下执行：

```bash
# 1. 构建 API 镜像
docker build -f server/API/Dockerfile -t neat-api .

# 2. 构建前端网关镜像
docker build -f deploy/nginx/Dockerfile -t neat-gateway .
```
> **注意**: 最后的 `.` 代表上下文路径，千万别漏了！

### 第二步：打标签 (Tag)

将本地镜像标记为远程仓库格式：

```bash
# 格式: docker tag <本地名> <远程地址>/<命名空间>/<镜像名>:<版本>

# 1. 标记 API
docker tag neat-api registry.cn-hangzhou.aliyuncs.com/neat-team/neat-api:v1.0.0

# 2. 标记 Gateway
docker tag neat-gateway registry.cn-hangzhou.aliyuncs.com/neat-team/neat-gateway:v1.0.0
```

### 第三步：推送到仓库 (Push)

```bash
# 1. 推送 API
docker push registry.cn-hangzhou.aliyuncs.com/neat-team/neat-api:v1.0.0

# 2. 推送 Gateway
docker push registry.cn-hangzhou.aliyuncs.com/neat-team/neat-gateway:v1.0.0
```

---

## 5. 服务器部署 (Deployment)

在服务器上，我们主要操作 `docker-compose.yml` 文件。

### 5.1 修改版本号
打开服务器上的 `docker-compose.yml`，修改对应的 `image` 字段：

```yaml
services:
  neat-api:
    # 修改为具体的版本号
    image: registry.cn-hangzhou.aliyuncs.com/neat-team/neat-api:v1.0.0
    
  neat-gateway:
    image: registry.cn-hangzhou.aliyuncs.com/neat-team/neat-gateway:v1.0.0
```

### 5.2 更新并重启
在 `docker-compose.yml` 所在目录执行：

```bash
# 拉取最新镜像
docker-compose pull

# 重新创建并启动容器（仅重建有变动的容器）
docker-compose up -d
```

### 5.3 验证状态
```bash
docker-compose ps
```
如果状态都是 `Up`，说明部署成功！

---

## 6. 常见问题 (FAQ)

### Q1: 为什么生产环境不能用 latest？
**A**: `latest` 是一个移动的标签。如果你今天部署了 `latest`，下周重启服务器时，它可能会自动拉取新的 `latest`，导致你的生产环境代码在不知情的情况下被更新（可能包含 Bug）。**生产环境必须锁定具体版本号（如 v1.0.0）。**

### Q2: 构建速度太慢怎么办？
**A**: 
1. 确保 `.dockerignore` 文件存在，排除了 `bin`, `obj`, `node_modules` 等不需要的大文件。
2. 我们使用了多阶段构建 (Multi-stage Build)，利用了 Docker 缓存。只要 `package.json` 或 `.csproj` 没变，依赖安装步骤会被缓存跳过。

### Q3: 只有后端代码改了，需要重新发布前端吗？
**A**: 不需要。Docker 镜像是独立的。你只需要构建、推送、更新 `neat-api` 的版本，然后执行 `docker-compose up -d`，Docker 只会重启 API 容器，前端容器会保持运行。
