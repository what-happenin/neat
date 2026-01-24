# 10. API 使用指南与异常处理机制

## 1. 核心网络请求方法 (useApi.ts)

Web 端项目统一使用 `apps/web/composables/useApi.ts` 提供的三个核心方法进行网络请求。这三个方法基于 Nuxt 3 的 `useFetch` 和 `$fetch` 封装，自动处理了 Token 注入、401 刷新和服务端/客户端环境切换。

### 1.1 `useApi<T>`
- **用途**：常规数据获取 (Data Fetching)。
- **底层**：封装 `useFetch`。
- **场景**：页面初始化数据、详情页数据、不带分页的简单列表。
- **特点**：
    - 返回响应式数据 `Ref` (`data`, `pending`, `error`)。
    - **支持 SSR**：在服务端预取数据，客户端直接注水 (Hydration)，利于 SEO。
    - **自动 Key**：根据 URL 自动生成 Key，防止客户端重复请求导致的水合错误。
- **示例**：
  ```typescript
  // 获取文章详情
  const { data: article } = await useApi(`/api/article/${id}`)
  ```

### 1.2 `useApiList<T>`
- **用途**：分页列表数据获取。
- **底层**：封装 `useFetch` 并拦截 `onResponse`。
- **场景**：新闻列表、商品列表、评论列表。
- **特点**：
    - **自动解析分页**：拦截 Response Header 中的 `x-pagination`。
    - **数据重组**：将返回数据结构调整为 `{ data: [...], pagination: {...} }`。
- **示例**：
  ```typescript
  const { data: res } = await useApiList(`/api/news?page=1`)
  const list = res.value?.data || []
  const total = res.value?.pagination?.totalCount || 0
  ```

### 1.3 `fetchApi<T>`
- **用途**：交互式请求 (Actions)。
- **底层**：封装 `$fetch`。
- **场景**：登录、注册、提交表单、点赞、删除、修改。
- **特点**：
    - **返回 Promise**：不返回 Ref，适合在 `async/await` 函数中使用。
    - **不触发 SSR**：仅在客户端执行（除非显式在服务端调用）。
    - **异常抛出**：遇到 4xx/5xx 错误会抛出异常，需自行 `try-catch`。
- **示例**：
  ```typescript
  async function onLogin() {
    try {
      await fetchApi('/api/login', { method: 'POST', body: form })
      router.push('/')
    } catch (err) {
      ElMessage.error('登录失败')
    }
  }
  ```

---

## 2. 异常处理机制

当前 `useApi.ts` 的异常处理策略如下：

1.  **认证错误 (401)**：
    - **全局拦截**：在 `onResponseError` 中统一处理。
    - **自动刷新**：尝试使用 Refresh Token 获取新 Access Token。
    - **失败跳转**：如果刷新失败，自动清理 Token 并跳转至登录页。

2.  **业务错误 (400/403/500)**：
    - **默认不全局弹窗**：为了保持灵活性，`useApi` 目前**没有**全局弹出 `ElMessage.error`。
    - **原因**：某些 API 报错可能需要静默处理（如“未读消息数”获取失败），或者需要自定义错误提示。
    - **处理建议**：
        - 对于 `fetchApi` (交互类)，建议在组件层 `try-catch` 并弹出错误。
        - 对于 `useApi` (数据类)，可检查 `error.value` 状态。

3.  **未来优化建议**：
    - 如果希望对 500 等服务器错误进行全局提示，可以在 `onResponseError` 中增加判断逻辑。

---

## 3. 生成代码 (Generated API) 的使用策略

项目目前引入了 `openapi-generator` 生成 TypeScript 接口代码（位于 `apps/web/api/generated`）。

### 3.1 现状
- **Web 端**：已配置为 `typescript-fetch` 模板。
- **Admin 端**：保持 `typescript-axios` 模板。

### 3.2 是否应该使用生成的 API？
**推荐策略：混合使用**

1.  **复杂交互请求 (POST/PUT) -> 推荐使用 Generated API**
    - **优势**：强类型检查。输入参数 (Body) 和返回结果都有严格的 TypeScript 定义，避免字段拼写错误。
    - **用法**：
      ```typescript
      import { ArticleApi, Configuration } from '@/api/generated/article'
      
      // 需注入 fetch 实现以复用拦截器逻辑 (需要适配)
      const api = new ArticleApi(new Configuration({ 
        basePath: '/api',
        fetchApi: fetchApi // 注入我们的 fetchApi 包装器
      }))
      
      await api.createArticle({ title: '...' })
      ```
    - *注意*：由于 `typescript-fetch` 生成的代码默认使用原生 `fetch`，如果直接使用可能无法享受 `useApi` 的 Token 自动注入功能。**建议**：继续使用 `fetchApi` 手动调用，或者需要编写一个适配器将 `fetchApi` 传递给生成的 Configuration。

2.  **简单数据获取 (GET) -> 推荐继续使用 `useApi`**
    - **原因**：Nuxt 的 `useFetch` 生态（SSR、缓存、去重）非常强大。如果使用生成的 Class，需要额外包装：
      ```typescript
      // 繁琐的写法
      useAsyncData(() => api.getArticle(id))
      ```
    - 直接用 `useApi('/article/' + id)` 更加简洁且符合 Nuxt 惯例。

### 3.3 结论
- **短期**：继续主要使用 `useApi` / `fetchApi`，它们轻量且深度集成 Nuxt。
- **长期**：对于复杂的表单提交（如发布文章、复杂的设置表单），可以引入生成的 Model 类型来定义接口，但请求发送仍建议通过 `fetchApi` 保持拦截器逻辑一致。

---

## 4. 常见问题 (Q&A)

### Q: 登录请求不需要 SSR，用哪个？
**A:** 使用 `fetchApi`。
```typescript
await fetchApi('/login', { method: 'POST', body: ... })
```
因为它直接返回 Promise，不会引起 SSR  hydration 问题，也不会在服务端预执行（除非你在 setup 顶层调用它，但登录通常在方法里调用）。

### Q: useApi 支持 CSR 吗？
**A:** 支持。
`useApi` 是同构的。
-如果在 `setup()` 顶层调用，Nuxt 会尝试在服务端执行它（SSR）。
-如果在 `onMounted` 或点击事件中调用，它只在客户端执行（CSR）。
-如果设置 `{ server: false }`，则强制仅在客户端执行。

### Q: 生成的 API 代码能否直接用？
**A:** 可以，但需要配置 Token。
生成的 API 类通常需要你传入 `Configuration` 对象。如果不配置，它就是一个裸的 `fetch` 请求，不会带 Token，也无法自动刷新 Token。
为了复用 `useApi.ts` 里的 Token 逻辑，你需要将 `fetchApi` 作为参数传给生成的 API 类（如果生成的代码支持注入 fetch）。
