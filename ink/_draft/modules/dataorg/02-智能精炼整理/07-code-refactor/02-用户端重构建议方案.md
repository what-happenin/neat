---
title: 智能精炼（Smart Refine）用户端重构建议方案
---

# 智能精炼（Smart Refine）用户端重构建议方案

> **依据文档**: [项目核心开发原则](file:///c:\Users\hongj\source\my-projects\edua\docs\开发规范\01_项目核心开发原则.md)
> **涉及模块**: `web/components/data-org`, `web/composables/data-org`, `web/assets/scss`

## 1. 现状分析 (Current State Analysis)

经过对 `StepCheck.vue`, `StepConfirm.vue`, `StepResult.vue` 等核心组件及 `useSmartImport.js` 的代码审查，发现以下主要问题，违反了 **单一职责原则 (SRP)** 和 **DRY (Don't Repeat Yourself)** 原则。

### 1.1 样式冗余与分散 (Style Redundancy)
*   **问题**: 每个 `Step` 组件（如 `StepCheck`, `StepConfirm`）都包含大量重复的布局样式（如 `.step-layout-container`, `.step-footer`）。
*   **现状**: 虽然引入了 `_smart-import.scss`，但组件内部仍保留了大量 Scoped CSS 用于微调布局，导致样式定义分散，修改通用布局需要逐个文件调整。
*   **违背原则**: **KISS**（不够简单，存在重复劳动）、**DRY**。

### 1.2 模板结构重复 (Template Repetition)
*   **问题**: 每个步骤组件都手动编写了类似的 HTML 骨架：
    ```html
    <div class="step-layout-container">
        <div class="step-content">...</div>
        <div class="step-footer">...</div>
    </div>
    ```
*   **违背原则**: **DRY**。

### 1.3 逻辑上帝对象 (God Composable)
*   **问题**: `useSmartImport.js` 承担了过多职责：
    1.  **状态管理**: `currentStep`, `fileList`, `taskId` 等。
    2.  **API 调用**: `uploadSingleFile`, `createRefineTask` 等。
    3.  **流程控制**: `validateAndProceedToCheck`, `goBack`。
    4.  **实时通信**: SignalR 连接管理与日志处理。
    5.  **UI 辅助**: `loadingText`, `errorMsg`。
*   **违背原则**: **单一职责原则 (SRP)**。一个文件修改的原因太多（UI 变了要改，API 变了要改，流程变了也要改）。

---

## 2. 重构目标 (Refactoring Goals)

1.  **样式统一化**: 提取 90% 的布局样式到全局 SCSS，组件内仅保留“特性”样式。
2.  **组件模板化**: 引入“布局组件”消除重复 HTML 结构。
3.  **逻辑模块化**: 将 `useSmartImport` 拆分为职责单一的小 Hooks。

---

## 3. 详细重构方案 (Detailed Plan)

### 3.1 阶段一：样式与组件结构重构 (Style & Component Structure)

**目标**: 解决“看着文件里面样式代码有点多”的问题，让组件代码更清爽。

#### Action 1: 创建 `StepBaseLayout` 组件
创建 `web/components/data-org/step/StepBaseLayout.vue`，封装通用骨架：

```vue
<template>
  <div class="step-base-layout">
    <!-- 主内容区：自动处理滚动和内边距 -->
    <div class="step-base-layout__content">
      <slot />
    </div>

    <!-- 底部操作栏：固定在底部 -->
    <div v-if="$slots.footer" class="step-base-layout__footer">
      <slot name="footer" />
    </div>
  </div>
</template>
```

#### Action 2: 深度提取样式至 `_smart-import.scss`
在 `web/assets/scss/_smart-import.scss` 中完善 BEM 命名规范的样式体系，移除组件内的 Scoped 布局样式：

*   `.step-base-layout`: Flex 容器，全高。
*   `.step-base-layout__content`: `flex: 1`, `overflow-y: auto`, 统一 padding。
*   `.step-base-layout__footer`: 统一的高度、背景色、border-top 和 flex-end 对齐。
*   **通用原子类**:
    *   `.smart-card`: 统一的卡片圆角、阴影样式（替代各组件里的 card 样式）。
    *   `.smart-section-title`: 统一的标题样式。
    *   `.smart-tag`: 统一的标签样式。

#### Action 3: 改造现有 Step 组件
将 `StepCheck.vue` 等组件改造为：

```vue
<template>
  <StepBaseLayout v-loading="loading">
    <!-- 内容直接写，无需 wrapper -->
    <div class="smart-card">
      <div class="smart-section-title">
        校验结果
      </div>
      ...
    </div>

    <template #footer>
      <el-button @click="$emit('back')">
        上一步
      </el-button>
      <el-button type="primary" @click="$emit('next')">
        下一步
      </el-button>
    </template>
  </StepBaseLayout>
</template>

<style scoped lang="scss">
// 仅保留业务特定样式，如表格的特殊列宽调整
</style>
```

---

### 3.2 阶段二：逻辑拆分 (Logic Decomposition)

**目标**: 解决 `useSmartImport.js` 臃肿问题。

#### Action 1: 拆分 Composables
建议在 `web/composables/data-org/` 下拆分以下文件：

1.  **`useImportState.js`**:
    *   职责：仅管理核心状态数据（Ref）。
    *   内容：`taskId`, `currentStep`, `fileList`, `resultData`.
2.  **`useImportApi.js`**:
    *   职责：纯 API 交互。
    *   内容：`uploadFiles`, `fetchTaskResult`, `submitTask`.
3.  **`useImportFlow.js`**:
    *   职责：页面跳转逻辑与步骤守卫。
    *   内容：`goToStep`, `handleNext`, `handleBack`.
4.  **`useImportSocket.js`**:
    *   职责：SignalR 连接与消息监听。
    *   内容：`connect`, `onProgress`, `onLog`.

#### Action 2: 组合模式 (Composition)
在 `index.vue` 或顶层组件中组合使用这些 Hooks，或者保留 `useSmartImport.js` 作为 **Facade (门面)**，内部调用上述小 Hooks，对外暴露统一接口（保持向后兼容）。

---

## 4. 实施路线图 (Roadmap)

1.  **Step 1 (高优先级)**: 执行 **样式提取** 和 **StepBaseLayout** 开发。这能立竿见影地减少代码量，提升可读性。
2.  **Step 2 (中优先级)**: 改造 `StepUpload`, `StepCheck`, `StepConfirm`, `StepResult` 适配新 Layout。
3.  **Step 3 (低优先级)**: 拆分 `useSmartImport.js`。目前逻辑虽乱但能跑，可稍后处理。

## 5. 结论
您提到的“提取样式”是非常正确的直觉。当前的组件中混合了大量布局代码，不仅让文件变得很长，也导致了视觉一致性难以维护。通过引入 Layout 组件和全局样式类，我们可以将每个组件的代码量减少 **30%-50%**，并确保所有步骤看起来风格高度统一。
