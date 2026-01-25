---
title: 快速开始 (Getting Started)
order: 999
lastUpdated: true
---

# 快速开始 (Getting Started)

欢迎使用 **Neat Template**！本文档将帮助你快速搭建本地开发环境。

## 环境要求

在开始之前，请确保你的环境满足以下要求：

*   **OS**: Windows 10+ / macOS / Linux
*   **Node.js**: v18.0.0+
*   **Go**: v1.20+ (如果使用 Go 模块)
*   **.NET SDK**: 8.0+
*   **Database**: SQL Server 2019+ / PostgreSQL 15+

## 启动项目

### 1. 克隆仓库

```bash
git clone https://github.com/your-repo/neat-template.git
cd neat-template
```

### 2. 安装依赖

本项目采用 Monorepo 结构，你需要分别安装前端和后端的依赖。

```bash
# 安装根目录工具依赖
npm install

# 安装前端依赖 (Admin)
cd admin
npm install
```

### 3. 启动开发服务器

在根目录下运行以下命令，将同时启动前端和后端服务：

```bash
npm run dev
```

此时你可以访问：
*   Admin 面板: `http://localhost:5173`
*   API 文档: `http://localhost:5000/swagger`

## 目录结构

```text
neat-template/
├── admin/              # 前端管理后台 (Vue 3)
├── server/             # 后端 API 服务 (.NET 8)
├── database/           # 数据库脚本与种子数据
├── deploy/             # Docker 部署配置
├── docs/               # 旧版文档归档
└── site/               # 文档中心 (VitePress)
```
