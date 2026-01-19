---
title: 前端工程化与架构重构方案 (v1.0)
---

# 前端工程化与架构重构方案 (v1.0)

## 1. 现状分析与评估

基于对 `admin` 和 `web` 项目的代码审查，针对您提出的核心问题（路由、工具类、API管理、团队协作），评估如下：

### 1.1 核心问题诊断

| 关注点 | 现状 | 问题/风险 | 建议等级 |
| :--- | :--- | :--- | :--- |
| **路由配置** | `router/config.js` 单文件管理所有路由 | 随着页面增加，文件变得巨大；多人开发时极易产生代码冲突 (Merge Conflicts)。 | **高 (必须拆分)** |
| **工具类** | `utils/useListHelpers.js` 包含状态逻辑 | `utils` 通常存放纯函数（无状态）。`useListHelpers` 是典型的 Vue 3 Composition API 钩子。 | **中 (建议移动)** |
| **API 管理** | 页面组件内直接写 `proxy.$api.request` | 接口分散在各个 `.vue` 文件中。接口变更需全局搜索；无法复用接口调用；缺乏类型提示；无法统一拦截处理特定业务逻辑。 | **高 (强烈建议重构)** |
| **目录结构** | 扁平化结构 | 缺乏领域（Domain）或模块（Module）的概念，业务逻辑与视图逻辑耦合。 | **中 (逐步优化)** |

### 1.2 独立开发 vs 团队协作

*   **独立开发模式**：追求速度。直接在 Vue 文件写 API 调用最快，文件少，跳转少。
*   **团队模式 (10人)**：追求规范、解耦、并行开发。必须将 API、路由、通用逻辑拆分，否则每个人都在修改同一个文件，合并代码将是噩梦。

**结论**：即使是独立开发，采用**“适度分层”**的架构也是利大于弊的。它能显著降低维护成本（Maintenance Cost），并为未来扩展团队打好基础。

---

## 2. 重构建议方案

本方案旨在建立一套**可复用、易维护、适合 1-10 人团队**的前端工程化标准。

### 2.1 目录结构优化 (Directory Structure)

建议引入 `api` 层和 `composables` 目录，将逻辑从视图中剥离。

```bash
src/
├── api/                  # [新增] API 接口层，按模块划分
│   ├── account.js        # 例如：用户相关接口
│   ├── testing.js        # 例如：考试相关接口
│   └── index.js          # 统一导出
├── assets/
├── components/           # 通用组件
├── composables/          # [新增/迁移] 组合式函数 (Hooks)，替代部分 utils
│   ├── useListHelpers.js # 原 utils/useListHelpers.js 移到这里
│   └── usePagination.js  
├── layouts/
├── locales/
├── pages/                # 页面视图 (只负责展示和简单交互)
├── router/
│   ├── modules/          # [新增] 路由模块拆分
│   │   ├── testing.js
│   │   └── member.js
│   ├── index.js          # 路由入口
│   └── guard.js          # 路由守卫
├── stores/               # 状态管理 (Pinia)
├── utils/                # 纯工具函数 (如 formatDate, deepClone)
└── App.vue
```

### 2.2 API 层独立 (API Service Layer)

**现状** (`pages/testing/bank/list.vue`)：
```javascript
// 耦合了 URL、Method 和 UI 逻辑
proxy.$api.request({
  method: 'patch',
  url: `/api/testing/question-banks/${id}`,
  data: [{ op: 'replace', path, value: val }],
  // ...
})
```

**推荐重构** (`src/api/testing.js`)：
```javascript
import request from '@/utils/request' // 假设封装了 axios

export const TestingApi = {
  // 题库列表
  getBanks: (params) => request.get('/api/testing/question-banks', { params }),
  
  // 更新题库状态
  updateBankStatus: (id, status) => request.patch(`/api/testing/question-banks/${id}`, [
    { op: 'replace', path: '/status', value: status }
  ]),
  
  // 删除题库
  deleteBanks: (ids) => request.delete('/api/testing/question-banks', { 
    params: { ids: ids.join(',') } 
  })
}
```

**页面调用**：
```javascript
import { TestingApi } from '@/api/testing'

// 业务含义清晰，无需关心 HTTP 细节
const handleStatusChange = async (id, val) => {
  await TestingApi.updateBankStatus(id, val)
  // ...
}
```

### 2.3 路由模块化拆分 (Router Modularization)

将 `router/config.js` 拆分为多个模块，在 `router/index.js` 中聚合。

**`src/router/modules/testing.js`**:
```javascript
const TestingRoutes = [
  {
    path: '/testing/bank/list',
    component: () => import('@/pages/testing/bank/list.vue'),
    meta: { title: '题库管理', requiresAuth: true }
  },
  // ... 其他考试路由
]
export default TestingRoutes
```

**`src/router/index.js`**:
```javascript
import TestingRoutes from './modules/testing'
import MemberRoutes from './modules/member'

const routes = [
  ...TestingRoutes,
  ...MemberRoutes,
  { path: '/', ... }
]
// ...
```

### 2.4 Composables 规范

将 `src/utils/useListHelpers.js` 移动到 `src/composables/useList.js`（或保持原名）。
Vue 3 社区约定：凡是使用 `ref`, `reactive`, `onMounted` 等 API 的封装函数，都属于 **Composables**，应放在 `composables` 目录，并以 `use` 开头。

## 3. 实施路线图

1.  **基础建设**：
    *   创建 `src/api` 和 `src/composables` 目录。
    *   将 `utils/useListHelpers.js` 移动到 `composables/`。
2.  **路由拆分**：
    *   新建 `router/modules`。
    *   按业务（Testing, Member, Setting）逐步拆分 `config.js`。
3.  **API 抽离（渐进式）**：
    *   不需要一次性改完所有页面。
    *   **新功能**：必须在 `src/api` 定义接口。
    *   **维护旧功能**：修改到哪个页面，顺手将该页面的 API 抽离出来。

## 4. 给“独立开发者”的特别建议

虽然上述是团队规范，但对您个人开发也有巨大帮助：
1.  **IDE 智能提示**：当接口定义在 `api/` 下时，输入 `TestingApi.` 会自动提示所有可用方法，比复制粘贴 URL 快得多。
2.  **批量重构**：如果后端修改了接口路径（如 `/api/v1/` 变 `/api/v2/`），您只需要改 `api/` 下的一个文件，而不是搜索替换 50 个 `.vue` 文件。
3.  **代码复用**：您的 `web` 端和 `admin` 端可能会调用相同的“读取课程列表”接口。将 API 逻辑抽离后，未来可以考虑通过 Monorepo 共享 API 代码库。

## 5. 总结

该方案采用标准的 **Vue 3 工程化结构**，既能满足您当前“快速迭代”的requirements（通过渐进式重构，不中断业务），又能完美承接未来 10 人团队的协作开发（模块化、分层清晰）。建议立即着手进行**路由拆分**和**新功能的 API 抽离**。
