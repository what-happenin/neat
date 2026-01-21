# 多版本共存下的渐进式重构方案

**日期**: 2026-04
**状态**: 提案 (Draft)
**目标**: 建立统一的后台界面开发标准，解决新旧样式冲突，实现低成本平滑迁移。

---

## 1. 现状分析 (Current Situation)

目前项目中存在三套截然不同的界面实现模式，导致维护成本高，样式互相污染。

| 模式 | 代表页面 | 特征 | 存在问题 |
| :--- | :--- | :--- | :--- |
| **Type A (Legacy)** | `article/category` (DTCMS原生) | `.list-box` + `.l-list` / `.r-list` 手动布局 | 样式深度耦合 `_toolbar.scss`，类名语义不清，难以响应式。 |
| **Type B (Custom)** | `manager/role` (自研旧版) | `ToolbarBox` + `.lc-toolbar` + `Pager` | 过渡期方案，虽然使用了组件，但内部布局仍依赖全局 CSS hack。 |
| **Type C (Pilot)** | `setting/app` (新版试点) | `.lc-toolbar-container` + `SearchForm` + `ProTable` | 组件化程度高，但容器样式仍未封装进组件，依赖全局类名。 |

## 2. 重构核心原则 (Core Principles)

针对用户“重构规范但不影响原有界面”的核心诉求，我们制定以下原则：

1.  **隔离策略 (Isolation)**: 新规范**完全不修改** `assets/scss` 中的旧有文件（如 `_content.scss`, `_toolbar.scss`）。所有新样式封装在组件内部 (`scoped`) 或使用全新的命名空间。
2.  **组件优先 (Component-First)**: 废弃“写 HTML + 加 class”的开发模式。所有布局元素（容器、工具栏、表格区）必须封装为 Vue 组件。
3.  **去前缀 (Clean Naming)**: 组件命名保持简洁，不使用项目前缀（如 `NeatToolbar` -> `Toolbar`）。
4.  **渐进式迁移 (Progressive)**: 
    *   **旧页面 (Type A)**: 保持不动，仅修复 Bug。
    *   **自研页面 (Type B)**: 建议在迭代时迁移到新规范。
    *   **新页面**: 强制使用新规范。

## 3. 样式依赖与隔离策略 (Style Dependency & Isolation)

新版重构的一大难点在于 SCSS 文件的深度耦合。我们需要明确区分**"公用资产"**、**"旧版遗产"**和**"新版禁区"**。

### 3.1 样式文件红黑榜

| 文件路径 | 状态 | 说明 | 处理策略 |
| :--- | :--- | :--- | :--- |
| `utils/_tokens.scss` | 🟢 **公用** | 布局基础变量 (Padding, Margin, Z-Index) | 新组件**必须**引用，保持统一设计语言。 |
| `utils/_variables.scss` | 🟢 **公用** | 主题颜色变量 (Primary Color, Dark Mode) | 新组件**必须**引用，支持动态换肤。 |
| `base/_reset.scss` | 🟢 **公用** | 全局 Reset | 保持现状，对所有页面生效。 |
| `components/_element.scss` | 🟡 **慎用** | 全局 Element Plus 覆盖 | 包含一些对 Dialog/Scrollbar 的全局侵入，新版暂时继承，后续考虑逐步剥离。 |
| `layout/_content.scss` | 🔴 **禁区** | `.content-box` (旧) + `.main-body` (中间态) | **新组件严禁引用**。新版容器组件应自己实现布局。 |
| `layout/_toolbar.scss` | 🔴 **禁区** | `.toolbar-box`, `.lc-toolbar` | **新组件严禁引用**。完全由 `<Toolbar>` 组件内部样式替代。 |
| `components/_business.scss` | 🔴 **禁区** | `.card-form`, `.img-list` 等旧版业务样式 | 仅供 DTCMS 旧页面使用。 |
| `pages/*.scss` | 🔴 **禁区** | 特定页面样式 | 违反组件化原则，新功能严禁在此添加样式。 |

### 3.2 新版组件样式封装策略

新版组件 (Type C+) 必须遵循 **"零依赖原则"** (Zero External Class Dependency)。

1.  **Scoped Style**: 所有样式必须写在 Vue 组件的 `<style scoped>` 中。
2.  **Variables Only**: 只能导入 `_tokens.scss` 和 `_variables.scss`。
3.  **No Global Classes**: 不要在组件内使用 `.main-body`、`.content-box` 或 `.toolbar-box` 等全局类名。

#### 示例：新版 Toolbar 组件实现

```vue
<!-- components/layout/Toolbar.vue -->
<script setup>
// 只引入必要的逻辑，不引入任何全局 scss 文件
</script>

<template>
  <div class="neat-toolbar">
    <!-- 1. 搜索区插槽 -->
    <div class="toolbar-search" v-if="$slots.search">
      <slot name="search" />
    </div>
    
    <!-- 2. 操作区插槽 (自动推向右侧) -->
    <div class="toolbar-actions" v-if="$slots.actions">
      <slot name="actions" />
    </div>
  </div>
</template>

<style scoped lang="scss">
/* 只引入变量，不引入具体样式 */
@use "@/assets/scss/utils/tokens" as *;

.neat-toolbar {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  flex-wrap: wrap;
  gap: var(--app-margin); /* 使用 Token */
  margin-bottom: var(--app-margin);
  
  .toolbar-search {
    flex: 1;
    min-width: 200px;
    /* 内部元素样式隔离 */
    :deep(.el-form-item) {
      margin-bottom: 0;
    }
  }

  .toolbar-actions {
    display: flex;
    gap: 10px;
    flex-shrink: 0;
  }
}
</style>
```

## 4. 组件演进策略 (Component Strategy)

针对现有布局组件的去留问题，我们采取 **"彻底解耦，全新开发"** 的策略。

### 4.1 旧组件处理表

| 旧组件 | 状态 | 问题分析 | 新版替代方案 |
| :--- | :--- | :--- | :--- |
| `ToolbarBox.vue` | ❌ **弃用** | 依赖全局 `.toolbar-box` 样式，逻辑与 DOM 结构耦合过重。 | 使用 **`<Toolbar>`** (纯 Flex 布局，无样式依赖)。 |
| `FormBox.vue` | ❌ **弃用** | 包含了 Tabs 和 Resize 逻辑，职责不单一，样式不隔离。 | 使用 **`<PageForm>`** (专注表单布局与底部操作栏)。 |
| `LocationBar.vue` | ❌ **弃用** | 依赖 `.location` 全局样式，Margin 写死，不够灵活。 | 集成到 **`<PageContainer>`** 中，或作为子组件 `<PageHeader>`。 |

### 4.2 现有组件改造

*   **`SearchForm.vue`** (现有):
    *   **现状**: 仅新页面使用，但样式仍不够封闭。
    *   **改造**: 移除对外部 `.search-form-container` 的依赖，使用 Scoped CSS 完善内部间距。
*   **`ProTable.vue`** (现有):
    *   **现状**: 仅新页面使用，功能较完善。
    *   **改造**: 增强插槽灵活性，确保样式不泄露。

## 5. 新版布局架构 (New Architecture)

我们将构建一套轻量级、无依赖的布局组件库。

### 5.1 目录结构

```text
src/
  components/
    layout/           # 核心布局组件
      PageContainer.vue # 页面顶级容器 (处理 Padding, 背景, 面包屑)
      Toolbar.vue       # 列表页工具栏 (搜索区 + 按钮区)
      PageForm.vue      # 编辑页表单容器 (表单区 + 底部按钮区)
    search/
      SearchForm.vue    # (已存在，需微调)
    table/
      ProTable.vue      # (已存在，需微调)
```

### 5.2 试点实施计划 (Pilot: Setting/App)

我们将以 **应用管理 (Setting/App)** 为试点，验证这套架构。

1.  **List Page (`list.vue`)**:
    *   使用 `<PageContainer>` 包裹。
    *   使用 `<Toolbar>` 替代 `.lc-toolbar-container`。
    *   保留 `SearchForm` 和 `ProTable`。
2.  **Edit Page (`edit.vue`)**:
    *   使用 `<PageForm>` 替代原有的 `el-dialog` 或 `FormBox`。
    *   实现表单内容的标准化布局。

---

## 6. 开发规范 (Development Standards)
    layout/
      PageContainer.vue   (新版页面容器，替代 .mainbody + .content-box)
      Toolbar.vue         (新版工具栏，替代 .lc-toolbar-container)
    search/
      SearchForm.vue      (已存在，需微调样式隔离)
    table/
      ProTable.vue        (已存在，需增强)
```

### 3.2 核心组件定义

#### 1. `<PageContainer>` (New)
*   **作用**: 统一页面的 Padding、背景色和滚动条行为。
*   **特性**: 
    *   移除对 `.mainbody` 全局样式的依赖。
    *   内置 `LocationBar` (可选)。
    *   使用 `flex` 布局确保 footer 沉底或表格自适应高度。

#### 2. `<Toolbar>` (Refactor)
*   **作用**: 接管工具栏布局，不再让开发者手写 `.filters-row` 和 `.actions-row`。
*   **API**:
    ```html
    <Toolbar>
      <template #search> <SearchForm ... /> </template>
      <template #actions> <el-button ... /> </template>
    </Toolbar>
    ```
*   **样式**: 内部封装 Flex 布局，自动处理移动端换行和间距。**完全脱离 `_toolbar.scss`**。

#### 3. `<ProTable>` (Enhance)
*   **现状**: `setting/app` 中使用的 `ProTable` 已经包含分页和表格，是个很好的起点。
*   **改进**: 
    *   将 `.table-card` 的样式（如 padding, border）内收到组件中。
    *   支持“自适应高度”模式，自动计算表格高度以填充剩余屏幕空间（Sticky Header）。

## 4. 迁移路径与成本 (Migration Path)

### 场景一：开发新功能页面
*   **成本**: **低** (比旧版更低)。
*   **方式**: 直接使用 `<PageContainer>`, `<Toolbar>`, `<ProTable>` 组合。无需编写任何 CSS，只需配置 columns 和 API。

### 场景二：重构 Type B (自研旧版) 页面
*   **成本**: **中** (约 1-2 小时/页)。
*   **方式**: 
    1.  替换根节点为 `<PageContainer>`。
    2.  将 `ToolbarBox` + HTML 替换为 `<Toolbar>`。
    3.  将 `el-table` + `Pager` 替换为 `<ProTable>`。
    4.  **收益**: 代码量减少 40%，获得统一的交互体验。

### 场景三：重构 Type A (DTCMS) 页面
*   **成本**: **高** (需重写逻辑)。
*   **建议**: **暂不重构**。除非该页面有重大功能变更，否则维持现状。因为 Type A 页面逻辑与视图耦合较紧，重构风险较大。

## 5. 样式隔离具体实施 (Implementation Details)

### 5.1 变量层 (Variables)
新组件**只引用** `var(--app-padding)`, `var(--el-color-primary)` 等标准 CSS 变量，**绝不引用** SCSS 变量 (`$brand-1`)。

### 5.2 样式层 (Scoped Styles)
所有新组件必须使用 `<style scoped>`。

**Toolbar.vue 示例:**
```vue
<template>
  <div class="toolbar-wrapper">
    <div class="search-area"><slot name="search" /></div>
    <div class="action-area"><slot name="actions" /></div>
  </div>
</template>

<style scoped>
.toolbar-wrapper {
  display: flex;
  justify-content: space-between;
  margin-bottom: 16px;
  /* 不依赖任何外部 .lc-toolbar 类 */
}
</style>
```

## 6. 总结

本方案的核心在于**“做加法不做减法”**：我们添加一套全新的、干净的组件体系，让新页面跑在“高速公路”上，而让旧页面继续在“老路”上运行，互不干扰。随着时间推移，通过自然迭代逐步淘汰旧代码。
