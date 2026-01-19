---
title: 会员中心重构方案 (Refactoring Plan)
---

# 会员中心重构方案 (Refactoring Plan)

> **版本**：V2.0  
> **日期**：2026-01-05  
> **适用场景**：独立开发者 / 小规模技术团队 (1-10人)  
> **核心依据**：`01_项目核心开发原则.md` (KISS, SRP, OCP), `06-代码开发规范.md`

## 1. 现状与问题分析 (Current Status)

### 1.1 界面与交互体验
1.  **PC端布局不稳**：
    *   **高度塌陷**：当内容较少时（如空记录），Footer 直接上浮，视觉割裂。
    *   **侧边栏交互**：缺乏折叠/展开的平滑过渡，或折叠后导致布局跳动。
2.  **移动端适配缺失**：
    *   **导航灾难**：左侧菜单在移动端直接堆叠，占据首屏核心区域。
    *   **操作拥挤**：表单 Label 与 Input 在小屏下并排显示，挤压输入空间；表格缺乏横向滚动支持。
    *   **导航冗余**：移动端 Header 已有全局导航，Sidebar 再次出现造成视觉干扰。

### 1.2 代码架构与扩展性
1.  **硬编码菜单 (Violation of OCP)**：
    *   `Navbar.vue` 中菜单项直接写死在 Template 中。
    *   **风险**：后续增加“数据精炼历史”、“文件整理”等功能时，需频繁修改组件模板，容易破坏原有逻辑。
2.  **样板代码重复 (DRY Principle)**：
    *   每个页面（`index.vue`, `info.vue`）都重复书写 `<NuxtLayout>`, `<el-breadcrumb>`, SEO Meta 等代码。
    *   **风险**：修改面包屑样式或 SEO 策略时，需要修改所有页面。
3.  **业务耦合度高**：
    *   “账户设置”与“业务功能”（如投稿、未来的数据整理）混合在一起，缺乏逻辑分层。

---

## 2. 重构目标 (Goals)

1.  **稳定性 (Stability)**：解决布局塌陷，确保 PC/Mobile 视觉稳定。
2.  **规范性 (Standardization)**：符合团队开发规范，统一命名、统一结构，降低维护成本。
3.  **扩展性 (Extensibility)**：
    *   支持未来“数据精炼”、“文件整理”等业务模块的快速接入。
    *   菜单配置化，页面结构组件化。
4.  **PC端优先 (PC First Strategy)**：PC端体验优先，移动端作为辅助（Auxiliary），确保核心功能可用。

---

## 3. 架构与扩展性优化方案 (Architecture Proposal)

### 3.1 菜单配置化 (Config-Driven Menu)
*   **建议**：将菜单数据从 `Navbar.vue` 剥离，提取为 Composable 或常量配置。
*   **实现方式**：
    *   新建 `composables/account/useAccountMenu.js`。
    *   定义菜单结构：`[{ title: '资金管理', icon: 'ElIconPostcard', children: [...] }]`。
    *   **优势**：符合 **OCP (开闭原则)**。新增“数据整理”模块时，只需在配置文件追加配置，无需改动 Navbar UI 代码。

### 3.2 页面容器标准化 (Page Container Component)
*   **建议**：封装 `<AccountPageContainer>` 组件。
*   **原则**：**只负责结构，不负责业务 UI**。
*   **职责**：
    *   自动处理面包屑 (`Breadcrumb`)。
    *   统一的 Padding 和 背景样式。
    *   统一的 Mobile 适配处理。
*   **接口设计 (Slots over Props)**：
    *   **Toolbar**: 工具栏区域（搜索、按钮），使用 `slot="toolbar"`。
    *   **Default**: 核心内容区域。
    *   **Footer**: 底部操作区（可选）。
*   **调用示例**：
    ```vue
    <AccountPageContainer title="数据精炼历史" :breadcrumbs="['会员中心', '数据整理']">
        <template #toolbar>
             <SearchBox />
        </template>
        
        <DataTable />
    </AccountPageContainer>
    ```
*   **优势**：符合 **DRY** 和 **SRP**。业务组件（如 SearchBox）通过 Slot 注入，容器不关心具体业务逻辑。

### 3.3 业务模块分层 (Module Separation)
考虑到后续要增加“数据精炼”、“统计分析”等重业务功能：
*   **账户域 (Account Domain)**：保留在 `/account/setting`，`/account/balance`。负责个人信息、安全、资金。
*   **业务域 (Work Domain)**：建议规划新路径或在菜单中明确分区。
    *   例如：`/account/data-refine` (数据精炼记录), `/account/files` (文件整理)。
    *   **布局复用**：业务域页面可能需要更宽的视野（如宽表格），Layout 应支持 `is-fluid` (全宽) 模式。

---

## 4. 界面与样式实施方案 (Implementation)

### 4.1 布局重构 (`layouts/account.vue`)
1.  **Min-Height 策略**：
    *   给主内容区 `.account-box` 设置 `min-height: calc(100vh - 380px)` (Header+Footer+Padding)。
    *   **移动端**：重置为 `min-height: auto`，由内容自然撑开。
2.  **响应式栅格**：
    *   **Sidebar**：`hidden-xs-only` (移动端隐藏)。
    *   **Content**：`:xs="24" :sm="16" :md="18"` (移动端占满)。

### 4.2 移动端交互优化
1.  **导航入口**：
    *   由于隐藏了 Sidebar，需确保移动端 Header 的“汉堡菜单”中包含会员中心的完整导航链接；或者在会员中心首页 (`/account/index`) 提供九宫格导航入口。
2.  **表单降级策略 (CSS Patch)**：
    *   利用 Media Query (`max-width: 768px`)。
    *   强制 `el-form-item` 变为 `display: block`，Label 独占一行，Input 独占一行。
    *   **解决**：避免 Input 宽度过窄，提升移动端录入体验。
3.  **表格滚动策略**：
    *   **禁止**：复杂的卡片式重写 (成本高，维护难)。
    *   **采用**：`Wrapper + Overflow-x` 策略。
    *   在表格外层包裹 `.table-responsive-wrapper`，允许横向滚动。

### 4.3 样式规范 (Style Guide)
*   **CSS变量**：严格使用 `style.scss` 定义的 `--primary-color`, `--border-color`，禁止硬编码颜色值。
*   **功能类**：使用 `.pad-20`, `.marb-20` 等原子类控制间距，减少随意写的 `margin-top: 13px`。

---

## 5. 未来功能支持 (Future Proofing)

| 未来功能 | 适配建议 |
| :--- | :--- |
| **数据精炼历史** | 列表页直接复用 `ListPage` 模板；若字段多，开启 Layout 的全宽模式。 |
| **统计分析图表** | 首页 Dashboard 区域设计为可插拔的 Widget 结构；移动端单列显示，PC端双列/三列显示。 |
| **文件/编码整理** | 属于“工具型”功能，建议在左侧菜单新增一级分类“工具箱”，与“账户设置”平级。 |

## 6. 执行步骤 (Action Plan)

1.  **Step 1 (基建)**: 创建 `<AccountPageContainer>` 组件，支持 Slot 插槽结构。（*已完成*）
2.  **Step 2 (组件化)**: 提取 `useAccountMenu` 配置逻辑，重构 `Navbar.vue` 循环渲染菜单。（*已完成*）
3.  **Step 3 (页面重构)**: 
    *   应用 `.table-responsive-wrapper` 到余额/投稿/积分/充值列表。（*已完成*）
    *   重构 `BindPage`, `PasswordPage`, `InfoPage` 使用 `<AccountPageContainer>`。（*已完成*）
4.  **Step 4 (验证)**: 验证 PC 端 Footer 位置，验证移动端表单输入和菜单导航。
