---
title: 目录结构说明
order: 999
lastUpdated: true
---

# 目录结构说明

Neat Template 采用标准的 Monorepo 结构，各目录职责如下：

```text
neat-template/
├── admin/                  # [前端] 管理后台 (Vue 3 + Vite)
│   ├── src/
│   │   ├── api/            # API 接口定义
│   │   ├── views/          # 页面组件
│   │   └── components/     # 通用组件
│   └── .env                # 环境变量
│
├── server/                 # [后端] API 服务 (.NET 8)
│   ├── Neat.API/           # Web API 入口
│   ├── Neat.Core/          # 核心业务逻辑 (Domain)
│   └── Neat.Infrastructure/# 基础设施实现 (EF Core, Redis)
│
├── site/                   # [文档] 文档中心 (VitePress)
│   ├── .vitepress/         # 配置文件
│   ├── guide/              # 指南文档
│   └── api/                # API 文档
│
├── database/               # [数据] 数据库相关
│   ├── scripts/            # 迁移脚本
│   └── seeds/              # 种子数据
│
└── deploy/                 # [部署] Docker & CI/CD
```
