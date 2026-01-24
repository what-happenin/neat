# 网络层重构与问题解答 (2026-05)

## 1. 任务完成情况

### 1.1 `useApi` 升级 (Pagination Support)
*   **状态**: ✅ 已完成
*   **改动**: 在 `apps/web/composables/useApi.ts` 中新增了 `useApiList` 组合式函数。
*   **功能**: 它基于 `useFetch`，但在响应拦截器 (`onResponse`) 中自动提取 `x-pagination` 头信息，并将其与响应体合并。
*   **用法**:
    ```typescript
    const { data: res } = await useApiList('/api/list')
    // res.value.data -> 列表数据
    // res.value.pagination -> 分页信息 { totalCount, pageSize, ... }
    ```

### 1.2 频道页组件改造
*   **状态**: ✅ 已完成
*   **改动**: `ListTextPage.vue` 和 `ListImgPage.vue` 已从 `useHttp` (Axios) 迁移至 `useApiList`。
*   **效果**: 彻底移除了频道页对 Axios 的依赖，解决了 SSR 下的水合不匹配 (Hydration Mismatch) 风险，同时保留了服务端渲染能力。

### 1.3 代码生成器配置
*   **状态**: ✅ 已完成
*   **改动**: 修改了 `apps/web/package.json` 中的 `gen:system` 和 `gen:article` 命令。
*   **详情**: 将模板生成器从 `typescript-axios` 更改为 `typescript-fetch`。
*   **注意**: 此修改仅影响 Web 项目。Admin 项目 (`apps/admin`) 保持使用 Axios 不变，两者互不干扰。

---

## 2. 问题解答 (Q&A)

### Q1: `useApi` (及 `useFetch`) 是支持 SSR 也支持 CSR 吗？
**A: 是的，它们是“同构” (Isomorphic) 的。**

*   **SSR (服务端渲染)**: 当用户首次访问页面或刷新时，`useApi` 会在 **Node.js 服务端** 直接发起 HTTP 请求（通常走内网或本地回环），获取数据并渲染成 HTML 返回给浏览器。
*   **CSR (客户端渲染)**: 当用户在页面内点击链接跳转时（路由切换），`useApi` 会在 **浏览器端** 发起标准的 `fetch` 请求。
*   **自动处理**: Nuxt 会自动判断当前环境，您无需关心是在服务端还是客户端，代码写法完全一致。

### Q2: 像登录这样的请求，不需要 SSR，用这个帮助类有什么区别呢？
**A: 登录/提交表单建议使用 `fetchApi` (基于 `$fetch`)，而不是 `useApi` (基于 `useFetch`)。**

虽然 `useApi` 也可以用于登录，但它们的设计目的不同：

| 特性 | `useApi` (useFetch) | `fetchApi` ($fetch) |
| :--- | :--- | :--- |
| **核心用途** | **获取状态 (State)** | **执行动作 (Action)** |
| **典型场景** | 页面加载数据、列表展示、用户信息 | 登录、注册、提交表单、按钮点击 |
| **返回值** | **响应式对象** (`ref`)。会自动追踪 `pending` (加载中)、`error` (错误) 状态。 | **Promise**。直接返回数据或抛出异常。 |
| **SSR 行为** | 默认尝试 SSR，可配置 `server: false` 禁用。 | 默认不随页面渲染自动执行，由事件触发。 |

**为什么登录推荐用 `fetchApi`？**
1.  **逻辑更自然**: 登录是一个“动作”，你通常希望点击按钮后 `await` 结果，成功了跳转，失败了弹窗。使用 `fetchApi` 写法更像标准 JavaScript：
    ```javascript
    // 推荐
    async function onLogin() {
      try {
        await fetchApi('/login', { method: 'POST', body: ... })
        router.push('/')
      } catch (err) {
        alert('失败')
      }
    }
    ```
2.  **避免不必要的响应式**: `useApi` 会创建一系列 Ref 对象来追踪请求状态，对于登录这种“一锤子买卖”，这些响应式开销是多余的。

**总结**:
*   **页面数据渲染** (需要 SEO 或 页面初始化显示) -> 用 `useApi` / `useApiList`。
*   **用户交互事件** (点击按钮、提交表单、登录) -> 用 `fetchApi`。

---

## 3. 后续建议
1.  **清理 `useHttp.js`**: 既然主要的分页组件已迁移，建议在测试通过后，从项目中彻底移除 `useHttp.js` 及 `axios` 依赖（仅 Web 端），以减小打包体积。
2.  **Account 列表迁移**: 检查 `apps/web/components/account` 下是否还有使用 `useHttp` 的列表组件（如 `BalanceList.vue`），参照 `ListTextPage.vue` 的方式进行迁移。
