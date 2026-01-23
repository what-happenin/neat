---
title: 智能精炼服务 (Smart Refine) 用户端架构设计与开发指南
---

# 智能精炼服务 (Smart Refine) 用户端架构设计与开发指南

## 1. 架构概览

智能精炼服务用户端 (`Smart Refine Frontend`) 是一个基于 Vue 3 + Nuxt 3 的单页应用模块，旨在为用户提供流畅的数据清洗、结构化和导出体验。

本次重构采用了 **组合式 API (Composition API)** 和 **原子化组件设计**，将复杂的业务流程拆分为独立、可复用的单元。

### 核心分层

1.  **页面入口 (Page)**: `pages/data-org/import/index.vue`
    *   作为流程的总控中心。
    *   负责步骤状态 (`currentStep`) 的管理与 URL 同步。
    *   根据当前步骤动态渲染对应的子组件。
2.  **业务逻辑层 (Composables)**: `useSmartRefine.js`
    *   封装了核心业务状态（文件列表、校验结果、任务 ID 等）。
    *   提供统一的操作方法 (`startFlow`, `validateAndProceedToCheck`, `startProcessing` 等)。
    *   **监控逻辑抽离**: 任务进度监控逻辑被独立拆分到 `useRefineTaskMonitor.js`，实现关注点分离。
3.  **UI 组件层 (Components)**: `components/smart-refine/step/`
    *   **基础布局**: `StepBaseLayout.vue` 提供统一的 Header/Body/Footer 结构，消除重复代码。
    *   **原子步骤**: `StepUpload`, `StepCheck`, `StepConfirm`, `StepProgress`, `StepResult` 分别对应业务流程的五个阶段。
4.  **样式层 (Styles)**: `assets/scss/_smart-refine.scss`
    *   采用 **BEM (Block Element Modifier)** 命名规范。
    *   集中管理所有步骤的样式，避免 Scoped Styles 带来的冗余和维护困难。

---

## 2. 目录结构说明

代码位于 `web/` 目录下，关键路径如下：

```text
web/
├── assets/scss/
│   └── _smart-refine.scss       # [样式] 核心样式表，被 style.scss 引用
├── components/smart-refine/step/# [组件] 步骤组件
│   ├── StepBaseLayout.vue       # 基础布局组件 (Header/Content/Footer)
│   ├── StepUpload.vue           # 上传步骤
│   ├── StepCheck.vue            # 校验与预览步骤
│   ├── StepConfirm.vue          # 确认步骤
│   ├── StepProgress.vue         # 处理进度步骤
│   └── StepResult.vue           # 结果展示与下载步骤
├── composables/smart-refine/    # [逻辑] 组合式函数
│   ├── useRefineTaskMonitor.js  # 任务监控逻辑 (SignalR + Polling)
│   └── useSmartRefine.js        # 主流程业务逻辑
└── pages/data-org/import/
    └── index.vue                # [页面] 主入口页面
```

---

## 3. 核心逻辑流程

### 3.1 状态管理与路由同步

`index.vue` 使用 `watch` 监听 `currentStep` 和 `taskId` 的变化，并将其同步到 URL Query 参数中。这确保了用户刷新页面或分享链接时，能够尽可能恢复到当前状态（部分内存状态如未保存的文件可能会丢失，此时会回退到 Upload 步骤）。

```javascript
// index.vue 示例
watch([currentStep, taskId], ([newStep, newTaskId]) => {
  // ...
  router.replace({ query: { step: newStep, taskId: newTaskId } })
})
```

### 3.2 任务监控机制

任务监控采用了 **混合模式 (Hybrid Mode)**，确保在 WebSocket 连接不稳定的情况下也能正常工作：

1.  **SignalR 实时推送**: 优先尝试连接 SignalR Hub，接收实时的 `Progress` 和 `Log` 事件。
2.  **轮询降级 (Polling Fallback)**: 如果 SignalR 连接失败或断开，自动切换到每 2 秒轮询一次 API (`GetTaskStatus`)。
3.  **伪进度条 (Fake Progress)**: 为了提升用户体验，在进度停滞时（如后端正在处理耗时操作），前端会通过 `StepProgress.vue` 中的逻辑展示缓慢增长的“伪进度”，避免用户以为界面卡死。

### 3.3 组件复用模式

所有具体步骤组件都通过插槽 (Slots) 嵌入到 `StepBaseLayout` 中：

```vue
<!-- StepCheck.vue -->
<template>
  <StepBaseLayout>
    <div class="step-check">
      <!-- 具体内容 -->
    </div>
    <template #footer>
      <!-- 底部按钮 -->
    </template>
  </StepBaseLayout>
</template>
```

这种模式确保了所有步骤具有一致的内边距、背景色和布局结构。

---

## 4. 扩展与维护指南

### 如何添加新的步骤？

1.  在 `components/smart-refine/step/` 下创建新组件 `StepNewName.vue`。
2.  使用 `StepBaseLayout` 作为根元素。
3.  在 `useSmartRefine.js` 中添加新的状态枚举值（如 `'new-step'`）。
4.  在 `index.vue` 的 `watch(currentStep)` 中添加对应的索引映射。
5.  在 `index.vue` 模板中添加 `v-if="currentStep === 'new-step'"` 的渲染逻辑。

### 如何修改样式？

**不要** 在组件的 `<style scoped>` 中编写大量样式。
请直接修改 `assets/scss/_smart-refine.scss`，并遵循 BEM 命名规范（如 `.step-new-name__header`）。

### 如何处理 API 变更？

所有 API 调用封装在 `useSmartRefine.js` 和 `useRefineTaskMonitor.js` 中。如果后端接口变更，只需修改这两个文件，UI 组件层通常无需变动。

---

## 5. 常见问题 (FAQ)

*   **Q: 为什么刷新页面后回到了上传页？**
    *   A: 处于安全和体验考虑，待上传的文件对象 (`File` Object) 保存在内存中，刷新页面会丢失。只有当任务创建成功并生成 `taskId` 后，刷新页面才能通过 ID 恢复到处理中或结果页。
*   **Q: SignalR 连接失败怎么办？**
    *   A: 系统会自动降级为轮询模式，用户通常无感知，除了进度更新可能会有 1-2 秒的延迟。
*   **Q: 404 页面找不到？**
    *   A: 请检查 `nuxt.config.ts` 中的路由重定向规则，确保访问的 URL 与文件路径匹配（例如 `/data-org/import` 对应 `pages/data-org/import/index.vue`）。
