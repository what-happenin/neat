---
title: 手写 API 收口到生成式 API
order: 20
lastUpdated: true
tags: [frontend, api, 生成式, openapi, 收口]
summary: "结束 Admin 前端 API 双轨：页面 / store / 公共逻辑统一收敛到 generated/system 生成式 TS API，手写 API 退出主线，仅保留必要的薄 TS 包装。"
---

# 手写 API 收口到生成式 API

`clients/admin` 同时存在两套 API 体系：手写 JS API（`src/api/manager/*`、`src/api/setting/*`、`src/api/dev/*` 等）与生成式 TS API（`src/api/generated/system/**`，配合 `src/api/client-factory.ts`）。生成式主线已具备，但**页面层尚未完成收口**，代码里仍是真双轨。

> **一句话结论**：让 Admin 前端不再把手写 JS API 当作主调用入口，而是统一收口到 `generated/system` 生成式 TS API；手写层只在确有必要时保留为极薄的 TS 包装。

---

## 1. 现状与目标

问题不是「文档上双轨」，而是代码里真在双轨：`stores/permission`、`pages/manager/**`、`pages/setting/config`、`pages/setting/file`、`pages/devtool/codegen` 等仍直接依赖手写 API。

目标是让接口调用的主线明确为：**直接调用 `generated/system`，或调用基于它的薄 TS 包装层**；旧手写 JS API 逐步退出主线。

---

## 2. 强制规范

- **生成式 API 是唯一主线**：页面、store、公共逻辑优先调用生成式 API 或其薄 TS 包装层，不再把手写 JS API 当成主入口。
- **手写 API 仅允许薄包装**：确需保留时必须为 `.ts`、只做极薄封装、不重复实现请求逻辑、不重造 DTO 映射、不与生成式 API 形成双重语义。可接受的场景：统一实例化生成客户端、统一追加项目级前端参数、统一收口分页 / 文件上传使用方式。
- **不允许「旧 JS 改名继续活」**：把 `manager/menu.js` 改名成 `.ts` 却保留旧手写请求、页面继续只依赖它，不算完成任务。
- **页面层直接面向类型化 API**：直接 import 生成式 API 类或薄 TS 包装层，参数与返回值尽量使用生成的类型或本地 TS 类型，不再依赖无类型旧 JS API。
- **收口优先于完美抽象**：目标是统一主线，不是设计最优前端 SDK；可接受少量薄包装重复，不为优雅再套一层更重的抽象。

---

## 3. 迁移顺序

1. **先稳定统一客户端工厂** `src/api/client-factory.ts`：把生成式 API 的实例化方式统一好（`Configuration`、basePath、token 注入、请求实例），让页面迁移时不必每页重拼。
2. **先迁 `manager` 整条链路**：`stores/permission`、`pages/manager/**`——引用最集中、与底座公开范围强相关。目标替代物优先参考 `generated/system/api/manager-api.ts`、`manager-menu-api.ts`、`manager-role-api.ts`、`sys-org-api.ts`。
3. **再迁 `setting/config` 与 `setting/file`**：目标替代物优先参考 `config-api.ts`、`file-asset-api.ts`。
4. **再迁 `devtool/codegen`**：目标替代物优先参考 `code-gen-api.ts`。
5. **最后处理旧手写 API 文件**：已无引用直接删除；仍需少量适配的改造成薄 TS 包装层；不属于本轮主线的保持不动，留待对应业务重构。

---

## 4. 验收口径

- 核心主线页面与 store（`manager`、`stores/permission`、`setting/config`、`setting/file`、`devtool/codegen`）已不再直接依赖手写 JS API。
- 页面调用路径已基本统一到 `generated/system` 或其薄 TS 包装层，不再长期维持双轨。
- 纳入范围的旧手写 API 已出现明确结果：被删除、被替换，或被收口为薄 TS 包装层。
- 未顺手卷入 `testing`、`learning`、站点 CMS、支付绑定等非底座主线代码。
- `pnpm build` 与 `pnpm lint` 通过（或仅剩与本轮无关的已知问题）。

---

**结论**：正确做法不是把旧手写 API 全量翻译成 TS，而是把底座主线页面直接切到生成式 API、只保留必要的薄 TS 包装层，让手写 JS API 逐步退出主线，前端接口调用才能真正进入统一口径。

> **关联文档**：[Admin 端 JS 转 TS 规范](admin-js-to-ts.md)、[前端调用指南](../api-contract/frontend-guide.md)、[API 设计规范](../../../architecture/standards/api-design-specs.md)。
