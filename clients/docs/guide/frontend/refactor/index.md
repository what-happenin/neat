---
title: 前端重构
order: 50
lastUpdated: true
---

# 前端重构

本区收纳 **Admin 前端** 的收口约定。业务模块（模板裁剪时会去掉的页面与 API）不在本区范围内。

> **说明**：Admin 底座层的前端收口均已完成——JS→TS 化已完成（`clients/admin/src` 下已无 `.js`），接口调用也已收口到生成式 API 主线（`clients/admin/src/api/` 现仅剩 `generated/{system,auth}/**` + `client-factory.ts`，无手写 JS API）。原《Admin 端 JS 转 TS 规范》《手写 API 收口到生成式 API》两篇已归档至 `inbox/archive/`。当前接口调用主线见 [前端调用指南](../api-contract/前端调用指南.md)。
