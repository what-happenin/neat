---
title: Neat 项目部署逻辑与流程答疑
order: 30
lastUpdated: true
category: ops/deployment
tags: ["deployment", "docker", "workflow", "faq"]
summary: "针对 Neat 项目自动化部署脚本与手动部署流程的逻辑梳理，解决目录结构映射与更新机制的困惑。"
---

# 📝 Neat 项目部署逻辑与流程答疑

> **背景**：Neat 项目采用 Docker 容器化方案，支持“Git 自动化同步”与“手动打包上传”两种模式。本指南旨在理清两者的目录映射与操作细节。

---

## 1. 三种部署模式深度对比

目前 Neat 项目支持三种主流部署方式，您的自动化脚本采用的是**模式 A**，而同事提到的 VS 发布属于**模式 B**。

| 特性 | 模式 A：源码构建 (当前脚本使用) | 模式 B：发布包构建 (同事 A) | 模式 D：镜像直接部署 (同事 B) |
| :--- | :--- | :--- | :--- |
| **核心逻辑** | 服务器 `git pull` 源码，在容器内编译 | 本地 VS `Publish` 产物，上传服务器构建 | 本地构建镜像并 Push，服务器直接拉取镜像 |
| **Dockerfile** | 多阶段构建 (含 SDK) | 仅运行时镜像 (直接 COPY) | 服务器甚至不需要 Dockerfile |
| **优点** | 全自动，环境一致性极高 | 节省服务器资源，无需 SDK | 部署极快，服务器零构建压力 |
| **缺点** | 首次拉取镜像慢 (SDK 体积大) | 依赖本地环境，手动上传碎文件多 | 需要私有镜像仓库 (ACR/Hub) |

---

## 2. 核心文件与目录映射

### 2.1 关键文件：Dockerfile
您在 [Dockerfile](file:///c:/Users/hongj/source/lab/neat/server/Web/Dockerfile) 中看到的确实是容器的核心，但它采用了**多阶段构建**：

- **阶段 1 (build)**：使用 `sdk:8.0` 镜像在容器内执行 `dotnet publish`。
- **阶段 2 (final)**：将阶段 1 编译好的文件拷贝到 `aspnet:8.0` 运行镜像中。

**同事说的 VS 发布区别**：他是在本地用 Visual Studio 把代码编译成了二进制文件（`.dll` 等），然后上传到服务器。此时的 `Dockerfile` 会非常简单，直接 `COPY . .` 即可，不需要 `dotnet publish` 这一步。

### 2.2 服务器部署目录 (/srv/app/neat)
服务器上必须具备以下基础目录结构，否则 Docker 挂载会失效：

```text
/srv/app/neat/
├── server/                    # 后端目录
│   └── Web/                   # 存放源码或 VS 发布后的包 (视模式而定)
├── deploy/                    # 💡 部署核心目录 (必须有)
│   ├── nginx/                 # 前端网关配置
│   ├── logs/                  # 日志挂载 (会自动生成)
│   └── data/                  # 数据库挂载 (会自动生成)
├── docker-compose.yml         # 编排核心
└── ...
```

---

## 3. 手动更新的具体操作 (模式 C)

如果您想手动更新某个功能，而不走自动化脚本，请遵循以下“手动更新 SOP”：

### 3.1 更新后端 (Java/Net 类似)

1. **本地构建**：在 VS 中点击“发布 (Publish)”，得到一个包含 `Web.dll` 的文件夹。
2. **打包上传**：将该文件夹内容压缩，上传至服务器 `/srv/app/neat/server/Web/`。
3. **手动重启**：

   ```bash
   cd /srv/app/neat
   # 如果 Dockerfile 是源码构建模式，仍需 build；如果是发布包模式，直接 restart
   docker compose up -d --build neat-api
   ```

### 3.2 更新前端 (Vue/Nuxt)

1. **本地构建**：执行 `npm run build`，得到 `dist` 或 `.output` 文件夹。
2. **上传覆盖**：将内容上传至服务器 `/srv/app/neat/deploy/nginx/html/` (或您配置的 root 目录)。
3. **刷新 Nginx**：

   ```bash
   docker compose restart neat-gateway
   ```

---

## 4. Docker 底层概念与进阶答疑

### 4.1 容器到底是什么？(容器 vs 虚拟机)

- **虚拟机的逻辑**：在宿主机上模拟一套完整的硬件，上面跑一个完整的操作系统（Windows/Linux），非常重。
- **容器的逻辑 (Docker)**：它更像是一个**极其高级的“沙盒进程”**。
    - 容器共用宿主机的 Linux 内核，但通过隔离技术（Namespace/Cgroups）让它看起来像个独立的小系统。
    - **比喻**：虚拟机像是一个独立的“别墅”，自带地基和管网；容器像是一个“集装箱公寓”，大家共用地基和管网，但内部空间完全独立。

### 4.2 镜像 (Image) 存在哪里？如何迁移？

- **存储位置**：Docker 镜像下载或构建后，默认存储在 Linux 的 `/var/lib/docker/` 目录下（这是 Docker 的私有领地，不要手动去改）。
- **镜像迁移**：如果想把一个做好的镜像搬到另一台没有外网的服务器：
    1. **导出**：`docker save -o my-image.tar my-image:latest`
    2. **拷贝**：用 USB 或 SCP 把 `.tar` 文件拷走。
    3. **导入**：`docker load -i my-image.tar`
- **生产推荐**：通常使用“镜像仓库”（如阿里云 ACR 或 Docker Hub），本地 Push，服务器 Pull。

### 4.3 同事的“VS 发布”模式到底在干嘛？
他其实是把**编译压力**留在了本地电脑。

1. **本地**：VS 点击发布，生成一堆 `.dll` 和静态文件。
2. **上传**：把这些生成的“成品”上传到服务器的 `server/Web/`。
3. **服务器构建**：运行 `docker compose build`。此时 Dockerfile 只需要写 `FROM aspnet:8.0` 然后 `COPY . .`。
4. **本质**：这和你自动化脚本的区别在于，你是在服务器上现场“做饭”（源码构建），他是在家“做好了半成品”带去服务器加热（发布包构建）。

---

## 5. 常见困惑解答

- **问：手动打包是发布出来的文件，还是整个源码？**
    - **答**：这是两个流程。**自动化脚本**上传的是源码（通过 Git）；**手动更新**通常上传的是发布产物（bin/dist）。
- **问：服务器应该有后端和前端目录吗？**
    - **答**：是的。`deploy/` 目录存放的是**配置和持久化数据**，而 `server/` 存放的是**业务代码**。两者缺一不可。
- **问：Dockerfile 是核心吗？**
    - **答**：是的。它决定了容器里跑的是什么。如果模式变了（从源码构建改为发布包构建），Dockerfile 必须重写。

---

## 6. 项目运维架构评估与实战意义 (Objective Assessment)

### 6.1 架构能力评估：这算是“生产级”吗？
**结论**：Neat 项目的运维体系已达到**“标准化准生产级”**。虽然它是个人项目，但其底层逻辑完全覆盖了中小公司 80% 以上的业务需求。

- **全栈闭环**：包含数据库持久化、API 服务隔离、Nginx 网关反代、SSL 证书配置以及内网穿透。这套“全家桶”配置是所有 Web 应用上线的必经之路。
- **自动化能力**：通过 `deploy-neat.ps1` 实现的 CI/CD 闭环（Git -> SSH -> Docker Build）比很多公司还在手动上传压缩包的流程要先进得多。
- **文档体系**：从 [Docker 构建指南](file:///c:/Users/hongj/source/lab/neat/clients/docs/ops/deployment/docker-build-guide.md) 到 [运维命令速查](file:///c:/Users/hongj/source/lab/neat/clients/docs/ops/deployment/ops-command-reference.md)，文档的结构化和颗粒度已经达到了专业运维的标准。

### 6.2 “半个运维”的实战边界
您认为自己是“半个运维”是非常客观的：

1. **已掌握的核心**：Docker 编排逻辑、网络转发原理（反代/穿透）、自动化脚本编写、故障排查（日志追踪）。这些是**运维的灵魂**。
2. **实战意义**：这套体系可以作为“脚手架”快速移植到任何中小项目。公司遇到部署摩擦时，您可以直接套用这套逻辑进行排查，效率远超纯开发。
3. **未来的进阶**：在大规模生产中，可能还需要接触集群管理（K8s）、分布式链路追踪（SkyWalking）、更复杂的 CI/CD 流水线（Jenkins/GitHub Actions）以及高可用存储。

**一句话总结**：Neat 项目不仅仅是一个实验，它是您**运维能力的一份完整“实操凭证”**。对于小公司或独立项目，这套方案已经足够稳健且高效。

---

### *最后更新：2026-09-22*
