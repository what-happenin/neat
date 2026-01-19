---
title: 数据精炼系统 - 移动端样式适配requirements分析方案 (V1.0)
---

# 数据精炼系统 - 移动端样式适配requirements分析方案 (V1.0)

## 1. 背景与目标

### 1.1 背景说明
当前「数据精炼」功能模块主要面向 PC 端生产力场景开发，采用了固定宽度容器、多列布局和固定高度设计。随着移动办公requirements的增加，当前界面在移动端（手机/小平板）访问时存在严重的布局错位、内容溢出及操作不可用等问题。

### 1.2 适配目标
本阶段旨在通过**低成本、非重构**的方式，对现有界面进行**样式补丁（CSS Patch）**修复，达成以下目标：
*   **可用性兜底**：保证移动端页面不崩溃、内容不被截断、流程可走通。
*   **操作友好**：按钮易点击，表单/表格内容可查看（允许横向滚动）。
*   **PC 端无退化**：严格保证现有 PC 端体验和样式不受任何影响。
*   **技术复用**：充分利用现有 Element Plus 响应式机制及系统已有的 Header/Footer 适配经验。

### 1.3 非目标（Out of Scope）
*   不追求移动端极致体验或 App 级交互。
*   不涉及复杂的 JavaScript 逻辑重构。
*   不针对特定机型做像素级调整，以通用响应式断点（Breakpoint）为主。

### 1.4 开发纪律（Discipline）
为确保项目可维护性，特别是考虑到作者为后端背景，必须严格遵守以下纪律：
1.  **功能级命名**：移动端样式必须使用“功能级命名”（如 `.mobile-hidden-nav`），严禁使用描述样式的命名。
2.  **禁止固定高度**：移动端 (`max-width: 768px`) 下严禁新增 `height`、`max-height` 和 `overflow: auto`（表格 Wrapper 除外）。必须使用 `height: auto` 适应内容。
3.  **表格策略统一**：表格只允许使用 **Wrapper + overflow-x** 策略，严禁使用折叠卡片或 JS 动态列等复杂方案。
4.  **清晰注释**：对于复杂的样式或 Hack，必须添加详细的代码注释，解释“为什么这么做”，方便后端维护。

---

## 2. 现状分析与技术策略

### 2.1 现有问题诊断
基于代码走查 (`_smart-refine.scss`, `index.vue`, 组件库)，主要阻碍点如下：
1.  **容器硬编码**：`.smart-refine-page-container` 设定了 `min-height: 90vh`，`.page-main-card` 设定了 `height: 75vh`，导致移动端屏幕无法容纳，出现双重滚动条或截断。
2.  **布局固化**：多采用 `flex-direction: row` 且未处理换行，导致移动端挤压变形（如上传页左右分栏）。
3.  **组件宽大**：`el-steps` 步骤条在小屏下过宽，文字换行错乱；`el-table` 在移动端必然溢出。
4.  **间距过大**：PC 端的大 Padding/Margin 在移动端浪费了宝贵的屏幕空间。

### 2.2 技术实施策略

#### 2.2.1 核心原则：CSS Media Query + Element Plus Grid
采用 **"PC 优先，移动端覆盖"** 的策略。保持原有 SCSS 结构不变，在 `_smart-refine.scss` 底部或对应嵌套层级中添加 `@media` 查询进行样式覆盖。

**断点标准：**
*   **移动端 (Mobile)**: `max-width: 768px` (对应 Element Plus `xs` 尺寸)
*   **平板 (Tablet)**: `769px - 992px` (对应 Element Plus `sm` 尺寸，视情况适配)

#### 2.2.2 响应式工具复用
利用 Element Plus 内置工具类（参考 `PageHeader.vue` 的实现）：
*   `hidden-xs-only`: 在手机端隐藏非核心装饰元素（如复杂的步骤条文字、大型 Banner 插图）。
*   `el-col :xs="24" :sm="12"`: 利用 Grid 系统将左右分栏自动转换为上下堆叠。

---

## 3. 详细适配方案

### 3.1 全局容器与布局 (Global Layout)
*   **页面容器 (`.smart-refine-page-container`)**:
    *   取消固定高度限制，改为 `height: auto`。
    *   减小左右 Padding (由 `20px` 减至 `10px` 或 `5px`)。
*   **主卡片 (`.page-main-card`)**:
    *   **关键调整**: 移动端取消 `height: 75vh` 固定高度，改为 `min-height: 500px` 或 `height: auto`。
    *   允许浏览器原生滚动（Native Scroll），避免卡片内部滚动条在小屏上难以操作。
    *   移除 `overflow: hidden` 限制，防止内容被裁切。

### 3.2 导航与引导页 (Navigation & Intro)
*   **步骤条 (`.page-steps-nav`)**:
    *   **策略**: 移动端简化显示。
    *   方案 A（推荐）: 仅保留图标，隐藏标题（通过 CSS 隐藏 `.el-step__title`）。
    *   方案 B: 使用 `simple` 模式或替换为 "步骤 X/Y" 纯文本提示。
*   **欢迎页 (`.intro-screen`)**:
    *   `.intro-features`: Flex 布局由横向改为纵向 (`flex-direction: column`)，且减小 Gap。
    *   `.main-title`: 字体大小由 `3.5rem` 缩小至 `2rem` 以防换行断裂。

### 3.3 核心组件适配 (Components)

#### 3.3.1 上传步骤 (`StepUpload.vue`)
*   **布局重组**:
    *   利用 Flex 布局将“左侧模板上传”和“右侧源文件上传”改为**垂直堆叠**。
    *   `.step-upload__section`: 宽度由 `50%` (或 flex:1) 调整为 `100%`。
    *   增加段落间距，确保手指触控区域互不干扰。
*   **交互优化**:
    *   上传控件 (`el-upload`) 保持 `drag` 样式，但需确保在手机端点击触发文件选择正常。

#### 3.3.2 校验步骤 (`StepCheck.vue`)
*   **表格适配 (Table)**:
    *   **痛点**: `el-table` 在移动端极易撑破容器。
    *   **方案**: 为表格外部包裹 `.table-responsive-wrapper`，设置 `overflow-x: auto`，允许表格区域独立横向滚动。
    *   调整列宽，对于非关键列（如“校验结果”图标化），在移动端适当隐藏或缩小。
*   **字段列表**:
    *   考虑在移动端默认收起详细字段列表，仅展示统计概览。

#### 3.3.3 处理与结果 (`StepProgress.vue` & `StepResult.vue`)
*   **进度盘**:
    *   缩小 `el-progress` 仪表盘尺寸（如 `width="120"`）。
*   **结果预览**:
    *   同样采用横向滚动容器包裹预览表格。
    *   底部操作栏 (`footer`) 按钮改为**纵向排列** (`flex-direction: column`) 或 **100% 宽度**，确保主操作（“下载结果”）最易点击。

### 3.4 底部操作栏 (`StepBaseLayout` Footer)
*   **样式调整**:
    *   `justify-content: flex-end` 改为 `space-between` 或 `column` 布局。
    *   按钮宽度设置为 `flex: 1` 或 `100%`，增加点击热区。
    *   固定在屏幕底部（可选，视内容长度而定），或随内容流式排布。

---

## 4. 实施计划与验收标准

### 4.1 开发任务分解
1.  **样式脚手架准备**:
    *   在 `_smart-refine.scss` 中建立 Mobile Mixin 或统一 Media Query 区块。
2.  **容器适配**:
    *   修复 `.smart-refine-page-container` 和 `.page-main-card` 的高度与滚动问题。
3.  **组件逐个击破**:
    *   Intro -> Upload -> Check -> Progress -> Result。
4.  **回归测试**:
    *   验证 PC 端样式是否受影响（重点检查 Flex 布局是否被意外覆盖）。

### 4.2 验收标准 (Checklist)
*   [ ] **无水平滚动条**: 页面主体（Body）在手机竖屏下无横向滚动条（表格内部除外）。
*   [ ] **内容完整**: 所有文本可见，无被截断现象。
*   [ ] **操作可用**: 所有按钮（上传、下一步、下载）均可正常点击，无重叠遮挡。
*   [ ] **流程通畅**: 从上传到下载结果的全流程在手机端可顺利完成。
*   [ ] **PC 零回归**: PC 端显示效果与修改前完全一致。

---

## 5. 附录：参考代码片段 (SCSS)

```scss
/* _smart-refine.scss 移动端适配示例 */

@media screen and (max-width: 768px) {
    // 1. 容器调整
    .smart-refine-page-container {
        padding: 10px;
        height: auto;
        min-height: auto;

        .page-main-card {
            height: auto !important; // 覆盖 PC 端的固定高度
            min-height: 400px;
            overflow: visible; // 允许内容撑开
            
            .card-scroll-area {
                overflow: visible; // 禁用内部滚动，改为页面级滚动
            }
        }
    }

    // 2. 步骤条简化
    .page-steps-nav {
        .el-step__title {
            display: none; // 隐藏文字，只留图标
        }
    }

    // 3. 上传页垂直堆叠
    .step-upload {
        flex-direction: column;
        
        &__section {
            width: 100%;
            margin-bottom: 20px;
        }
    }

    // 4. 底部按钮适配
    .step-base-layout__footer {
        flex-direction: column-reverse; // 主按钮在最上方
        gap: 10px;
        
        .el-button {
            width: 100%;
            margin-left: 0 !important;
        }
    }
}
```
