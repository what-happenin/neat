# 前端 API 架构彻底重构方案

## 1. 现状分析

当前项目（Admin 端）的 API 调用存在两种风格的混用，且底层依赖关系较为复杂：

*   **旧版核心 (`src/request/index.js`)**: 采用回调风格 (`success`, `error`, `complete`)，代码历史包袱较重，存在死循环风险（已通过适配器模式临时修复）。
*   **新版核心 (`src/request/http.js`)**: 采用现代化的 `Promise` / `async/await` 风格，基于 Axios 拦截器实现了完善的 Token 刷新、错误处理和响应解包。
*   **业务层 (`src/api/*.js`)**: 大部分 API 定义文件目前依赖旧版 `request`，虽然部分页面（如 `manager/edit.vue`）已经开始尝试用 `await` 调用，但这是因为旧版 `request` 也返回了 Promise（resolve 结果不统一）。
*   **调用层 (`src/pages/*.vue`)**:
    *   **列表页**: 大量依赖 `useListHelpers`。好消息是 `useListHelpers` 已经封装了 `fetchApiList` (新版) 和 `fetchPagedList` (旧版)，只需切换调用方式即可。
    *   **表单页**: 像 `manager/edit.vue` 这样的页面，其实已经是 `async/await` 风格了。

**结论**：所谓的“彻底重构”，实际上并没有预想的那么可怕。因为我们的页面代码（特别是最近修改过的）已经写得很像新风格了。**真正的瓶颈在于 `src/api` 下的那些文件还在调用旧的 `request.request({...})`。**

## 2. 重构目标

将所有 `src/api/*.js` 文件中的 API 定义，从调用 `request.request` 迁移到直接调用 `http.js` (或其别名 `service`)。

**对比：**

| 维度 | 旧版 (Current) | 新版 (Target) |
| :--- | :--- | :--- |
| **引用** | `import request from '@/request/index.js'` | `import http from '@/request/http.js'` |
| **定义** | `return request.request({ url: '...', method: 'get', params })` | `return http.get('...', params)` |
| **响应** | 返回包含 `{ data, status, headers }` 的 Axios 原始对象 | 直接返回业务数据 `data` (拦截器自动解包) |
| **异常** | 需在 `error` 回调中处理，或 `catch` 后手动判断 | 拦截器统一 `ElMessage` 提示，业务层只需 `try/catch` 处理特定逻辑 |

## 3. 实施步骤

### 第一步：API 层改造 (核心)

我们需要逐个修改 `src/api/` 下的文件。

**示例：改造 `src/api/manager.js`**

*修改前：*
```javascript
import request from '@/request/index.js'

export const ManagerApi = {
  getManagers(params) {
    return request.request({
      url: '/admin/manager',
      method: 'get',
      params: params
    })
  },
  // ...
}
```

*修改后：*
```javascript
import { http } from '@/request/http.js' // 使用封装好的 http 对象

export const ManagerApi = {
  getManagers(params) {
    return http.get('/admin/manager', params)
  },
  
  createManager(data) {
    return http.post('/admin/manager', data)
  },
  
  // 更多...
}
```

### 第二步：适配页面调用 (兼容性修复)

由于新版 `http.js` 的拦截器默认会**自动解包**响应数据（即直接返回 `res.data`，而不是 `{ data: ... }`），而旧版代码通常习惯于访问 `res.data`。

**两种策略：**

1.  **激进策略（推荐）**：修改所有页面的调用处。 就用这个方案
    *   将 `res.data` 改为 `res`。
    *   将 `if (res.status === 200)` 改为直接判断数据有效性（因为出错会进 catch）。



### 第三步：特殊场景处理 (`useListHelpers`)

列表页通过 `useListHelpers` 统一处理了。我们需要检查 `src/composables/useListHelpers.js`。

*   `fetchApiList` 方法已经是为新版设计的，它期望 `apiMethod` 返回的是解包后的数据或包含 `items` 的对象。
    *   目前逻辑：`const body = res?.data` —— 这意味着它期望 `res` 是 Axios 原始对象。
    *   **修改点**：需要修改 `useListHelpers.js`，适配新版“直接返回数据”的行为。

## 4. 工作量预估

1.  **API 文件重写**：约 8-10 个文件。耗时：**30分钟**。
2.  **Helper 适配**：修改 `useListHelpers.js`。耗时：**10分钟**。
3.  **页面回归测试与微调**：
    *   列表页（约 40 个）：修改 Helper 后大部分自动恢复，需抽查。
    *   表单页（约 40 个）：需逐个检查 `await Api.xxx()` 后的 `res.data` 访问代码。耗时：**2-3小时**。

**总计耗时**：约 **半个工作日** (3-4小时)。

## 5. 自动化辅助建议

可以使用 VS Code 的全局搜索替换功能来加速页面层的修改：

1.  **搜索**：`res.data`
2.  **确认**：在 `try` 块中且紧跟 `await Api` 调用的。
3.  **替换**：`res` (需人工确认，不可无脑批量)。

## 6. 非 API 层封装页面的特殊处理

### 6.1 现状说明
部分旧页面（如早期开发的文章管理页面）没有经过 `src/api` 层封装，直接调用了 `src/request/index.js`。

### 6.2 处理策略
1. **保留 `src/request/index.js`**：作为兼容层，不可直接移除。
2. **代理转发**：`src/request/index.js` 底层已全部代理到 `src/request/http.js`，所有旧页面的请求最终都会经过统一的拦截器逻辑。
3. **迁移路径**：后续逐步将非 API 层封装的页面迁移到 `src/api` 层，完成后可考虑移除 `src/request/index.js`。

### 6.3 关于移除适配器的成本（FAQ）
**问：如果想彻底移除 `src/request/index.js` 这个空壳适配器，改动量大吗？**
**答：是的，改动量较大。**
*   **原因**：`src/request/index.js` 暴露的是 `request({ success, error })` 这种回调风格的 API。
*   **影响**：移除它意味着必须找到所有引用它的 `.vue` 文件（可能有几十个），将里面的回调逻辑全部重写为 `await http.get()` 的 Promise 风格。
*   **建议**：保留适配器是最具性价比的方案。它让旧代码“以为”自己还在用旧接口，实际上底层已经跑在现代化的 `http.js` 上了。

## 7. 立即执行计划

鉴于您倾向于“彻底重构”，建议按以下顺序立即开始：

1.  **修改 `src/composables/useListHelpers.js`**：使其兼容“直接返回数据”的新 API 风格。
2.  **重构 `src/api/manager.js`**：作为试点。
3.  **验证 `manager/list.vue` 和 `manager/edit.vue`**：确保试点模块正常。
4.  **批量推广**：对其余 API 文件进行重构。

---

*文档位置：`docs/02-pending/tasks/2026-03/08-系统通知/02-前端API架构重构方案.md`*
