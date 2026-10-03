---
title: 架构设计总览
order: 0
lastUpdated: true
category: architecture
---

# 架构设计总览 (Architecture Overview)

> **核心哲学**: System > Willpower (系统胜于意志)。我们通过明确的规范与工具约束，而非依赖开发人员的自律，来保证代码的长期可维护性。

## 1. 架构设计哲学

NEAT 架构致力于构建一个“低摩擦 (Low Friction)”且“高度确定”的开发环境。

- **实用主义大平层**: 拒绝为分层而分层。对于 80% 的业务，逻辑应直接在 `Application` 层处理，仅在遇到高复杂度业务规则时才引入 `Domain` 充血模型。
- **显式优于隐式**: 拒绝 SQL 黑盒拦截器。所有数据权限、审计过滤应在业务层显式调用，赋予开发者极大的透明度与排障自由。
- **模块化边界**: 核心底座 (Starters) 与业务应用 (Apps) 物理隔离。底座对外行为一致，业务项目升级成本可控。

---

## 2. 核心分层架构

系统采用精简的四层模型，确保代码结构“先模块、后分层”：

```mermaid
graph TD
    A[Controller - 接口层] --> B[Application - 应用服务层]
    B --> C[Domain - 领域模型层]
    B --> D[Infrastructure - 基础设施层]
    D --> E[(Database / OSS / MQ)]
```

- **Controller**: 只负责参数校验与流程触发。
- **Application (核心)**: 编排业务流程、处理事务边界、数据权限注入。
- **Domain**: 存放核心业务规则与实体定义（按需启用）。
- **Infrastructure**: 持久化实现、Mapper 映射及外部中间件集成。

---

## 3. 文档目录指南

本模块包含以下核心维度的详细规范：

- [开发规范](./standards/) —— 命名、Git 工作流与代码风格。
- [数据访问](./data-access/) —— 权限隔离、多数据库与读写分离方案。
- [项目模板](./template/) —— 快速起步的脚手架与 SOP。

---
*最后更新：2026-10-03*
