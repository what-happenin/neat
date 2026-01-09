# 简序 · Neat

> **让数据，回到它该有的顺序。**

**简序（Neat）** 是一个将杂乱数据与非结构化内容，轻松整理为清晰、有序、可复用结构的轻量整理系统。

---

## 核心特性 (Features)

- 🧩 **智能整理 (Smart Refine)**  
  基于预设模板，快速将非结构化文件（文档、表格等）清洗为标准数据结构。
  
- 📂 **结构化管理**  
  提供灵活的分类、标签与元数据管理，建立清晰的数据资产目录。

- 📱 **多端协同**  
  - **PC 端**: 强大的数据管理与配置看板。
  - **移动端**: 随时随地查看与录入，完美适配手机操作。

- 🛡️ **企业级架构**  
  基于 .NET 8 + Vue 3/Nuxt 3 构建，提供完善的权限控制、日志审计与高性能服务。

---

## 项目结构 (Structure)

```text
.
├─ admin/                 # 管理后台 (Vue 3 + Element Plus)
├─ server/                # 后端服务 (.NET 8.0 API)
│  ├─ API/                # 核心 Web API 接口
│  ├─ Model/              # 数据实体与 DTO 定义
│  ├─ Services/           # 业务逻辑实现
│  └─ Neat.sln         # 后端解决方案文件
└─ web/                   # 用户端/应用端 (Nuxt 3 SSR)
```

---

## 技术栈 (Tech Stack)

| 领域 | 技术 | 说明 |
| :--- | :--- | :--- |
| **后端** | .NET 8.0 | ASP.NET Core Web API, EF Core |
| **管理端** | Vue 3 | Vite, Pinia, Element Plus |
| **用户端** | Nuxt 3 | SSR, TailwindCSS/Element Plus |
| **数据库** | SQL Server / MySQL | 支持多数据库切换 |
| **缓存** | Redis | 分布式缓存与消息队列 |

---

## 快速开始 (Quick Start)

### 1. 后端启动 (Server)

1.  打开 `server/DataOrg.sln` (推荐使用 Visual Studio 2022)。
2.  配置 `server/API/appsettings.json` 中的数据库连接字符串。
3.  在**程序包管理器控制台**执行迁移：
    ```powershell
    Update-Database
    ```
4.  启动 `API` 项目 (默认端口: 5000/5001)。

### 2. 管理后台启动 (Admin)

```bash
cd admin
npm install
npm run dev
```

### 3. 用户端启动 (Web)

```bash
cd web
npm install
npm run dev
```

---

## 部署指南 (Deployment)

项目支持 Docker 容器化部署，详细配置请参考 `deploy/` 目录。

- **Nginx 配置**: `deploy/nginx/conf.d`
- **构建脚本**: `deploy/scripts`

---

## 许可证 (License)

MIT License

Copyright © 2024-2026 **简序 · Neat**
