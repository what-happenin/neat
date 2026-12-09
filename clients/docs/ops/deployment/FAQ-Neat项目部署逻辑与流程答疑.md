---
title: Neat 项目部署逻辑与流程答疑
order: 30
lastUpdated: true
category: ops/deployment
tags: ["deployment", "docker", "workflow", "faq"]
summary: "针对 Neat 项目自动化部署脚本与手动部署流程的逻辑梳理，解决目录结构映射与更新机制的困惑。"
---

# Neat 项目部署逻辑与流程答疑

> **背景**: Neat 项目采用 Docker 容器化方案，支持“Git 自动化同步”与“手动打包上传”两种模式。本指南旨在理清两者的目录映射与操作细节。

---

## 1. 三种部署模式深度对比

部署方式可归为三种主流做法：Neat 当前采用的是**模式 A（源码构建）**，VS 发布属于**模式 B（发布包构建）**，模式 C 为镜像直接部署。下表对比三者：

| 特性 | 模式 A：源码构建 (当前脚本) | 模式 B：发布包构建 (VS 发布) | 模式 C：镜像直接部署 |
| :--- | :--- | :--- | :--- |
| **核心逻辑** | 服务器 `git pull` 源码，在容器内编译 | 本地 VS `Publish` 产物，上传服务器构建 | 本地构建镜像并 Push，服务器拉取 |
| **Dockerfile** | 多阶段构建 (含 SDK) | 仅运行时镜像 (直接 COPY) | 服务器不需要 Dockerfile |
| **优点** | 全自动，环境一致性极高 | 节省服务器资源，无需 SDK | 部署极快，服务器零构建压力 |
| **缺点** | 首次拉取镜像慢 (SDK 体积大) | 依赖本地环境，上传碎文件多 | 需要私有镜像仓库 (ACR/Hub) |

---

## 2. 核心文件与目录映射

### 2.1 关键文件：Dockerfile

你在 `Dockerfile` 中看到的采用了**多阶段构建**：

- **阶段 1 (build)**: 使用 `sdk:10.0` 镜像在容器内执行 `dotnet publish`。
- **阶段 2 (final)**: 将阶段 1 编译好的文件拷贝到 `aspnet:10.0` 运行镜像中。

**VS 发布区别**: 本地 Visual Studio 把代码编译成二进制文件（`.dll` 等）后上传。此时的 `Dockerfile` 非常简单，直接 `COPY . .` 即可，不需要在服务器执行 `dotnet publish`。

### 2.2 服务器部署目录 (/srv/app/neat)

服务器必须具备以下基础结构，确保 Docker 挂载生效：

```text
/srv/app/neat/
├── server/                    # 后端源码（.NET 10），构建入口 server/build/docker/Web.Dockerfile
├── clients/                   # 前端源码（admin 管理端 + docs 文档站）
├── deploy/                    # 💡 部署核心目录 (必须有)
│   ├── nginx/                 # 网关 Dockerfile 与 Nginx 配置
│   ├── scripts/               # deploy-neat.ps1 / update_app.sh
│   ├── compose/               # 测试环境差异覆盖
│   ├── logs/                  # 日志挂载 (自动生成)
│   └── data/                  # 数据库挂载 (自动生成)
├── deploy/example.env → .env  # 环境变量模板与配置
├── docker-compose.yml         # 编排核心
└── ...
```

> 部署采用「git 拉取源码 + 服务器 `docker compose up -d --build`」模式，Dockerfile 在镜像内执行 `dotnet publish`，**不需要**本地 VS 发布产物。

---

## 3. 手动更新的具体操作 (SOP)

如果不走自动化脚本，请遵循以下手动更新步骤：

### 3.1 更新后端 (.NET)

1. **本地构建 (可选)**: 在 VS 中点击"发布 (Publish)"，得到包含 `Web.dll` 的文件夹——但此步仅适用于"发布包"模式。Neat 走源码构建，通常直接改完代码提交即可。
2. **服务器更新**: 拉取最新代码后重建 API 容器。

    ```bash
    cd /srv/app/neat
    git pull
    docker compose up -d --build neat-api
    ```

### 3.2 更新前端 (Vue3 / VitePress)

1. **源码提交**: 前端改动提交并入仓库（`clients/admin` / `clients/docs`）。
2. **重建网关**（网关镜像构建阶段会同时编译 Admin 和 Docs）：

    ```bash
    cd /srv/app/neat
    git pull
    docker compose up -d --build neat-gateway
    ```

---

## 4. Docker 底层概念进阶

### 4.1 容器 vs 虚拟机

- **虚拟机**: 在宿主机上模拟硬件，运行完整 OS，非常重。
- **容器 (Docker)**: 极其高级的“沙盒进程”。共用宿主机内核，通过 Namespace/Cgroups 隔离。
- **比喻**: 虚拟机是独立的“别墅”，自带地基；容器是“集装箱公寓”，共用地基但空间独立。

### 4.2 镜像 (Image) 迁移

- **存储位置**: 默认存储在 `/var/lib/docker/`（Docker 私有领地，请勿手动修改）。
- **离线迁移**:
    1. **导出**: `docker save -o my-image.tar my-image:latest`
    2. **导入**: `docker load -i my-image.tar`

---

## 5. 运维架构评估与实战意义

### 5.1 架构能力评估

Neat 项目的运维体系已达到**“标准化准生产级”**，覆盖了中小公司 80% 以上的业务需求：

- **全栈闭环**: 数据库持久化、API 隔离、Nginx 反代、SSL 配置、内网穿透。
- **自动化能力**: GitHub Actions 做构建/测试门禁（`.github/workflows/ci.yml`），发布走一键脚本 `deploy-neat.ps1`，比多数中小项目的手动流程更规整。

### 5.2 “半个运维”的实战边界

你掌握的 Docker 编排、网络转发原理、自动化脚本和故障排查是**运维的灵魂**。这套体系可作为“脚手架”快速移植到任何中小项目，实战价值极高。
