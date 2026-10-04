---
title: 前端底座改造
order: 40
lastUpdated: true
---

# 前端底座改造

本区收纳**底座 Admin 前端**的收口约定：把剪裁后仍会保留的前端代码统一到 TypeScript 口径，并把接口调用收口到生成式 API 主线。业务模块（会被剪裁掉的页面与 API）不在本区范围内。

## 目录

- [Admin 端 JS 转 TS 规范](admin-js-to-ts.md) —— 底座公共层与 API 接入层的 TypeScript 化范围与顺序
- [手写 API 收口到生成式 API](generated-api-migration.md) —— 结束前端 API 双轨，统一到 `generated/system`
