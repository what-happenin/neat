# 二次开发与功能扩展指南

本文档旨在为基于现有 DTcms 框架进行二次开发（如开发公司官网、教学模块、测评模块等）提供技术指导和最佳实践建议。

## 1. 前端界面定制方案

### 1.1 替换 vs 复用
针对您提出的“开发公司官网”需求，建议根据改动幅度选择方案：

*   **方案 A：直接修改（推荐用于初期/改动较小）**
    *   **适用场景**：如果您对当前布局结构（Header, Footer, 栏目列表）基本满意，仅需调整配色、图片和部分排版。
    *   **操作方式**：
        *   直接修改 `web/pages/index/index.vue` 调整首页。
        *   修改 `web/assets/styles` 下的 CSS 变量调整主题色。
        *   复用现有组件（如 `channel-list-banner`, `page-footer`）。
    *   **优点**：开发速度快，利用现有逻辑。

*   **方案 B：新建布局与页面（推荐用于全新设计）**
    *   **适用场景**：如果您有全新的 UI 设计稿，结构与当前模版差异巨大。
    *   **操作方式**：
        *   在 `web/layouts/` 下新建布局文件（如 `company.vue`）。
        *   在 `web/pages/` 下新建目录（如 `web/pages/company/`）。
        *   **保留** 原有 `index` 页面作为参考，或将其重命名备份。
    *   **优点**：代码隔离，互不影响，利于后续维护。

### 1.2 建议路径
对于**公司官网**，建议采用**方案 A**。DTcms 的组件化程度较高，通过修改配置和组件参数通常能满足需求。
对于**教学/测评系统**，建议采用**方案 B** 的思路，在现有项目中开辟新的功能模块区域。

---

## 2. 新功能模块开发方案

您需要开发的模块包括：**教学模块**、**测评模块**、**题目整理模块**。

### 2.1 目录结构规划
建议遵循 Nuxt 3 的目录规范，并按业务领域划分：

```
web/
├── components/          # 组件库
│   ├── common/          # 通用组件
│   ├── teaching/        # [新增] 教学模块组件 (CourseCard, VideoPlayer...)
│   ├── assessment/      # [新增] 测评模块组件 (ExamPaper, Timer...)
│   └── question/        # [新增] 题库模块组件 (QuestionItem, AnswerSheet...)
├── pages/               # 页面路由
│   ├── index.vue        # 官网首页
│   ├── teaching/        # [新增] 教学中心
│   │   ├── index.vue    # 课程列表
│   │   └── [id].vue     # 课程详情/播放页
│   ├── assessment/      # [新增] 测评中心
│   │   ├── index.vue    # 试卷列表
│   │   └── do/[id].vue  # 答题页面
│   └── question/        # [新增] 题库中心
├── composables/         # 组合式函数
│   ├── useTeaching.ts   # [新增] 教学相关逻辑
│   └── useExam.ts       # [新增] 考试相关逻辑
```

### 2.2 接口与服务封装

**是否有必要单独封装接口服务？**
**非常有必要。** 将 API 请求与 UI 组件解耦是大型项目维护的关键。

建议在 `web/composables` 或 `web/api` (如果新建) 中封装：

**示例代码 (`web/composables/useTeaching.ts`)：**
```typescript
export const useTeaching = () => {
    // 获取课程列表
    const getCourseList = (params) => {
        return useHttp({
            url: '/client/teaching/course',
            method: 'GET',
            params
        })
    }

    // 获取课程详情
    const getCourseDetail = (id) => {
        return useHttp({
            url: `/client/teaching/course/${id}`,
            method: 'GET'
        })
    }

    return {
        getCourseList,
        getCourseDetail
    }
}
```

在页面中使用：
```vue
<script setup>
const { getCourseList } = useTeaching()
const { data: courses } = await useAsyncData('courses', () => getCourseList({ page: 1 }))
</script>
```

### 2.3 复用现有技术
您可以复用以下 DTcms 核心能力：

1.  **用户系统 (`useUser`)**：直接复用登录、注册、用户信息获取逻辑，无需重写。
2.  **网络请求 (`useHttp`)**：已封装 Token 拦截、错误处理，直接调用即可。
3.  **UI 组件库**：
    *   `Element Plus`：后台管理和复杂交互（如答题卡、表格）。
    *   `Common` 组件：如 `PageHeader`, `PageFooter`, `PageSearch`。
4.  **CMS 内容能力**：教学资料的下载、介绍文章可以直接复用 `Article` 模块的功能。

---

## 3. 核心功能开发思路

### 3.1 教学模块 (Teaching)
*   **核心实体**：课程 (Course), 章节 (Chapter), 课时 (Lesson/Resource).
*   **功能点**：视频点播（对接阿里云/腾讯云点播或本地存储）、学习进度记录（前端定时上报心跳）、课程购买（复用 Order 模块）。

### 3.2 测评模块 (Assessment)
*   **核心实体**：试卷 (Paper), 考试记录 (ExamRecord).
*   **前端难点**：
    *   **倒计时控制**：使用 `setInterval` 或 `useIntervalFn` (VueUse)。
    *   **防作弊**：监听 `visibilitychange` 事件，检测切屏。
    *   **答题卡同步**：使用 `Provide/Inject` 或 `Pinia` 管理当前答题状态。

### 3.3 题目整理模块 (Question Bank)
*   **核心实体**：题目 (Question), 选项 (Option), 知识点 (KnowledgePoint).
*   **功能点**：
    *   **富文本编辑器**：复用 `Editor.vue` 组件，支持题目中插入公式（MathJax/Katex）和图片。
    *   **批量导入**：开发 Excel/Word 解析功能（通常在后端实现，前端负责上传）。

## 4. 后端开发建议 (Server)

*   **利用 EF Core 生成器**：复用 `DBFactory` 中的模式，快速生成 Entity 和 Configuration。
*   **控制器规范**：
    *   管理端接口放在 `API/Controllers/Teaching/Manager`。
    *   客户端接口放在 `API/Controllers/Teaching/Client`。
*   **依赖注入**：在 `Program.cs` 或 `ServiceExtensions.cs` 中注册新的 Service。

## 5. 总结

1.  **界面**：初期基于现有模版修改，复用 Header/Footer。
2.  **架构**：在 `pages` 下新增目录，逻辑封装在 `composables`。
3.  **复用**：最大化利用现有的 `useHttp` 和 `useUser`。
4.  **流程**：先定义数据库实体 -> 生成后端 API -> 封装前端 `useXXX` -> 开发 UI 页面。
