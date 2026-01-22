---
title: API 契约自动化概述
order: 10
lastUpdated: true
---

# API 契约自动化概述

> **适用范围**: 前后端开发人员

## 1. 核心理念

本项目引入 **OpenAPI Generator** 实现 API 契约自动化，旨在解决前后端协作中的“信息孤岛”与“重复劳动”问题。

*   **传统模式**: 后端写代码 -> 后端写文档 -> 前端看文档 -> 前端手写 API 调用代码 -> 联调报错（拼写错误/参数不对） -> 返工。
*   **自动化模式**: 后端写代码 -> 生成 Swagger JSON -> 前端一键生成 TypeScript 代码 -> 零错误联调。

## 2. 自动化工作流

### 阶段一：后端定义 (C#)
后端开发者在 Controller 中通过 Attributes (`[ProducesResponseType]`) 定义清晰的 API 契约。

### 阶段二：契约生成 (OpenAPI/Swagger)
ASP.NET Core 启动时，`Swashbuckle` 中间件自动扫描代码，生成符合 OpenAPI 标准的描述文件 (`swagger.json`)。

### 阶段三：客户端生成 (TypeScript)
前端运行生成脚本 (`npm run gen:system`)，调用 `openapi-generator-cli` 读取 Swagger JSON，自动生成强类型的 TypeScript API 客户端代码。

### 阶段四：前端调用 (Vue)
前端开发者在 Vue 组件中直接调用生成的 API 类，享受 IDE 的智能提示与类型检查。

## 3. 核心优势

1.  **类型安全**: 生成的代码包含完整的 TypeScript 类型定义 (DTO/Interface)，即便在 JavaScript 文件中也能获得智能提示。
2.  **零低级错误**: 彻底消灭 URL 拼写错误、参数顺序错误、字段名大小写不一致等问题。
3.  **实时同步**: 后端变更 DTO，前端重新生成即报错（编译期检查），倒逼前端同步修改，避免运行时崩溃。

## 4. 文档导航

*   [后端开发规范](./backend-spec.md): 指导后端如何编写 Controller 以生成完美的契约。
*   [前端调用指南](./frontend-guide.md): 指导前端如何生成代码、调用 API 以及目录结构规范。
*   [常见问题与排查](./faq.md): 汇总 Swagger 警告、TS 报错等常见问题的解决方案。
