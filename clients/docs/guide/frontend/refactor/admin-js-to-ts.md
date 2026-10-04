---
title: Admin 端 JS 转 TS 规范
order: 10
lastUpdated: true
tags: [frontend, typescript, 迁移, admin, 底座]
summary: "只针对底座剪裁后仍会保留的 Admin 前端代码做 JS→TS 收敛：先公共运行层、再 API 接入层、最后页面辅助数据，统一 TS 口径并避免 TS/JS 双轨。"
---

# Admin 端 JS 转 TS 规范

`clients/admin` 已具备 TypeScript 运行基础（`tsconfig.json` / `tsconfig.node.json` / `typescript` 依赖），但 `src` 下的**底座保留层**仍残留大量 `.js`（`main` / `request` / `router` / `stores` / `utils` / `composables` 等），增加了模板剪裁、AI 批量改造与长期维护的摩擦。

> **一句话结论**：本次不是把 `admin` 全量 TS 化，而是**把模板会带走的底座代码先收敛到 `.ts`**；业务页面与会被剪掉的代码不在范围内。

---

## 1. 范围与边界

### 1.1 纳入范围

- **底座公共运行层**：`src/main.js`、`src/request/*`、`src/router/*`、`src/stores/*`、`src/utils/*`、`src/composables/*`。
- **底座 API 接入层**：`src/api/generated/system/**`、`src/api/client-factory.ts`，以及仍被页面直接引用、短期无法立即替换的手写 API 文件（优先切换调用方，而非原样翻译）。
- **与保留域强相关的前端常量 / 数据文件**：如 `src/pages/setting/jobs/data.js`。
- **必要配置文件**：如改造需要可同步调整 `vite.config.js` / `eslint.config.js`，但目的必须是支撑 TS 迁移。

### 1.2 不纳入范围

`clients/admin/dist/**`、`node_modules/**`、业务模块页面的 `data.js`、非底座保留域对应的页面与 API、会被剪裁掉的业务页面、`src/locales/**/*.js`、纯静态第三方脚本（如 `iconfont.js`）。

> **要点**：只处理底座保留范围内的前端代码，不顺手把所有业务页面一起 TS 化。

---

## 2. 迁移顺序

1. **先公共运行层**：`request / router / stores / utils / composables / main`——这一层完成后，Admin 底座运行骨架才真正稳定。
2. **再底座 API 接入层**：以生成式 TS API 为主线，页面尽量转向生成式 API 或其 TS 包装层。
3. **最后按需处理保留页辅助数据**：如 `src/pages/setting/jobs/data.js`。

不要反过来先扫页面级碎文件。

---

## 3. 强制规范

- **改造目标是统一 TS 口径，不是补类型体操**：优先保证可读可维护，优先补关键接口、请求响应与状态类型，不追求极致泛型抽象。
- **API 层以生成式代码为主线**：能直接被 `generated/system` 替代的手写 JS API，优先删除或下沉为薄 TS 包装层，而不是一比一迁移（详见 [手写 API 收口到生成式 API](generated-api-migration.md)）。
- **保留模块与业务模块区别对待**：`manager`、`system/config`、`system/file`、`dev/codegen` 可纳入；`testing`、`learning`、站点 CMS、支付绑定等不纳入。
- **迁移是替换，不是双轨共存**：直接迁移、直接替换引用，不保留 `foo.js` 与 `foo.ts` 长期并存。

---

## 4. 验收口径

- 底座核心层（`request / router / stores / utils / composables / main`）不再使用 `.js`。
- 底座 API 接入层已完成收口：页面直接使用 `generated/system` 的 TS API，或保留少量手写 TS 包装层且 JS API 已退出主线。
- 未顺手卷入 `testing`、`learning`、站点 CMS、支付绑定等非底座代码。
- `pnpm build` 与 `pnpm lint` 通过（或仅剩与本轮无关的已知问题）。
- 迁移后的 `.ts` 已替换旧引用，无同名双轨并存。

---

**结论**：Admin 前端应只处理底座保留范围内的代码——先改公共层，再把 API 接入层收口到生成式 TS 主线，不碰会被剪裁掉的业务模块。这样收益高、边界清楚，也更符合底座模板化的目标。

> **关联文档**：[手写 API 收口到生成式 API](generated-api-migration.md)、[前端调用指南](../api-contract/frontend-guide.md)。
