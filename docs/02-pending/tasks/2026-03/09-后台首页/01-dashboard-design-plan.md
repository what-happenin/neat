# 后台首页设计与开发方案 (Dashboard Design & Development Plan)

## 1. 项目背景与目标 (Background & Goals)
*   **当前状态**: 使用 dtcms 默认首页，功能单一，样式陈旧。
*   **重构目标**: 
    *   打造一个**通用性强**、**不绑定具体业务**的技术资产（Technical Asset）。
    *   作为 Neat Admin 的标准 Dashboard 模板，可复用于未来的各种管理系统。
    *   **视觉风格**: 现代、简洁、数据驱动（Data-Driven）。
    *   **交互体验**: 单屏显示（无滚动条），响应式布局，图表动态交互。

## 2. 设计理念 (Design Philosophy)
*   **Single View (单屏视图)**: 核心数据一目了然，利用 Flex/Grid 布局撑满剩余空间，避免页面滚动。
*   **Generic & Abstract (通用抽象)**: 数据展示形式通用化（如“访问量”、“用户数”、“系统负载”），而非特定业务逻辑（如“某某班级成绩”）。
*   **Visual First (视觉优先)**: 充分利用 ECharts 展示趋势与分布，减少枯燥的文字列表。

## 3. 页面布局 (Layout)
基于 Element Plus 24栅格系统，采用 **Top-Middle-Bottom** 结构，整体高度自适应。

### 3.1 顶部：关键指标卡片 (Key Metrics Cards)
*   **布局**: 1行 4列 (每列 span=6)。
*   **内容**: 
    1.  **总用户数/访问量** (Total Users/Visits) - 展示系统活跃度。
    2.  **今日新增** (New Added) - 展示增长趋势。
    3.  **任务/消息处理** (Pending Tasks) - 提示待办事项。
    4.  **系统负载/资源** (System Load) - 展示技术健康度。
*   **组件设计**: 
    *   左侧: 图标 (Icon) + 背景色块。
    *   右侧: 标题 (Title) + 数值 (Value, 启用数字滚动动画) + 环比/同比 (Trend, 红涨绿跌)。

### 3.2 中部：核心图表区 (Core Charts)
*   **布局**: 1行 2列 (左 span=16, 右 span=8)。
*   **左侧 (Main Chart)**: **流量/趋势分析 (Trend Analysis)**
    *   类型: 折线图 (Line Chart) 或 面积图 (Area Chart)。
    *   功能: 展示最近 7天/30天 的数据变化趋势。
    *   交互: 支持切换时间维度 (日/周)。
*   **右侧 (Sub Chart)**: **数据分布/占比 (Distribution)**
    *   类型: 饼图 (Pie Chart) 或 环形图 (Donut Chart)。
    *   内容: 如“访问来源”、“用户设备分布”、“数据类型占比”。

### 3.3 底部：系统信息与快捷入口 (System & Quick Actions)
*   **布局**: 1行 2列 (左 span=12, 右 span=12) 或 根据高度自适应。
*   **左侧**: **服务器状态 (Server Status)**
    *   形式: 进度条 (Progress Bar) 或 仪表盘 (Gauge)。
    *   内容: CPU 使用率、内存使用率、磁盘空间。
*   **右侧**: **技术栈/关于 (About/Tech Stack)**
    *   形式: 标签云 (Tag Cloud) 或 描述列表。
    *   内容: 显示当前框架版本 (Vue 3, Element Plus, .NET 8) 及运行时间。

## 4. 技术实现 (Technical Implementation)

### 4.1 技术栈
*   **Frontend**: Vue 3 (Composition API) + Vite
*   **UI Framework**: Element Plus
*   **Charts**: ECharts 5.x
*   **State Management**: Pinia (可选，暂不需要复杂状态)
*   **Mock Data**: 前期使用 Mock 数据开发，确保 UI 先行。

### 4.2 目录结构
```
admin/src/views/home/
├── Index.vue            # 入口文件，负责布局容器
├── components/
│   ├── StatCard.vue     # 指标卡片组件
│   ├── TrendChart.vue   # 趋势图组件 (ECharts封装)
│   ├── PieChart.vue     # 分布图组件
│   └── SystemInfo.vue   # 系统信息组件
└── composables/
    └── useDashboard.js  # 负责数据获取逻辑 (Mock/Real API切换)
```

### 4.3 关键开发点
1.  **ECharts 响应式**: 监听窗口 `resize` 事件，调用 `chart.resize()`，确保图表随容器变化。
2.  **数字滚动**: 使用 `count-up.js` 或手写简单的数字递增动画，增加动态感。
3.  **无滚动条适配**: 使用 CSS `calc(100vh - HeaderHeight - Padding)` 或 `flex: 1` 确保内容刚好填满屏幕。

## 5. 开发计划 (Roadmap)
1.  **Phase 1 (Design & Layout)**: 搭建页面骨架，实现静态布局，拆分组件。
2.  **Phase 2 (Charts Integration)**: 引入 ECharts，实现折线图和饼图的渲染与配置。
3.  **Phase 3 (Data Binding)**: 定义 Mock 数据结构，绑定视图，调试动画效果。
4.  **Phase 4 (Refinement)**: 调整配色 (适配深色模式 Dark Mode)，优化细节 (Padding, Shadow, Radius)。

## 6. 后端接口规划 (Future Backend API)
*   `GET /api/dashboard/stats`: 获取卡片指标数据。
*   `GET /api/dashboard/trend`: 获取趋势图数据 (参数: timeRange)。
*   `GET /api/dashboard/distribution`: 获取分布图数据。
*   `GET /api/server/status`: 获取服务器运行状态。
