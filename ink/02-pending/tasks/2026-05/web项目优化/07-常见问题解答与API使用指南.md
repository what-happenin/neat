# Web 项目常见问题与 API 使用指南

## 1. 核心概念对比：useApi vs useHttp

| 特性 | `useApi.ts` (基于 Nuxt `useFetch`) | `useHttp.js` (基于 `axios`) |
| :--- | :--- | :--- |
| **底层库** | `ofetch` / `useFetch` (Nuxt 3 原生) | `axios` (第三方库) |
| **SSR 支持** | **完美支持**。在服务端渲染期间直接发起请求，并将数据序列化（Hydration）传输给客户端。客户端**不会**再次发起请求，直接使用服务端获取的数据。 | **支持较差**。如果在服务端执行（如 `setup` 中），会发起 HTTP 请求，但数据很难自动传递给客户端，导致客户端可能需要再次请求（Double Fetch）。 |
| **网络面板 (Network)** | 客户端导航时可见请求。**SSR 渲染（刷新页面）时，请求在服务器内部发生，浏览器 Network 面板看不到 HTTP 请求，只能看到 HTML 返回**。 | 只要发起请求，Network 面板通常都能看到（如果在客户端执行）。如果在服务端执行，Network 面板看不到。 |
| **用途** | **首选**。用于页面数据获取、SSR 渲染。 | **备选/特定场景**。用于生成的 API 客户端（因为生成的代码依赖 axios）或需要特定拦截器逻辑的场景。 |
| **自动刷新 Token** | 支持（已封装在 composable 中）。 | 支持（通过拦截器实现）。 |

### Q: 为什么使用 `useApi` 在 Network 里看不到请求？
**A:** 如果你在浏览器刷新页面（SSR），`useApi` 是在**Node.js 服务端**执行的，它直接向后端 API 发起 HTTP 请求（内网或 localhost），这个过程浏览器是感知不到的。浏览器只接收到了包含数据的最终 HTML。这是 SSR 的核心优势（SEO 和 首屏速度）。

如果在页面加载后，你点击按钮触发的 `useApi` 请求，或者客户端路由跳转，那么你应该能在 Network 面板看到请求。

---

## 2. API 生成与缺失问题

### Q: 为什么生成的 API 里面没有“新闻/文章”接口？
**A:** 因为之前的生成脚本 `gen:system` 只配置了生成 `System` 模块的接口（`/swagger/system/swagger.json`）。文章相关的接口在 `Article` 模块中。

**解决方案**：
我已经为你修改了 `apps/web/package.json`，增加了一个新的命令 `gen:article`。

请在终端运行以下命令来生成新闻/文章接口：
```bash
# 确保后端服务已启动
cd apps/web
npm run gen:article
```
运行后，可以在 `apps/web/api/generated/article` 目录下看到新生成的接口。

### Q: 如果我想生成所有接口怎么办？
你需要为每个 Swagger 分组（System, Article, Auth 等）配置一个生成命令。目前后端是按模块分组的。

---

## 3. `useHttp.js` 去留问题

### Q: 需要移除 `useHttp.js` 吗？
**A: 暂时不能移除。**
原因：
1. **生成的 API 依赖 Axios**：目前使用的 `openapi-generator` 模板 (`typescript-axios`) 生成的代码内部直接导入了 `axios`。如果移除 `useHttp` (虽然生成的代码可能用自己的 axios 实例，但通常项目会共享配置)，或者完全卸载 axios 库，生成的 API 代码会报错。
2. **迁移成本**：将生成的 API 迁移到 `fetch` (ofetch) 需要更改生成器模板配置，这是一个较大的改动。

**建议**：
- **新写的代码**：尽量使用 `useApi` (基于 `useFetch`)，特别是涉及页面渲染的数据获取。
- **生成的代码**：继续使用生成的 Client 类（它们底层使用 Axios）。
- **手动请求**：如果 `useApi` 无法满足（如上传进度监听等特殊需求），可以使用 `useHttp` 或直接使用 `axios`。

---

## 4. SSR 警告问题

### Q: 为什么会有 `ssr:warn [useSite] Fetch failed (Server)` 警告？
**A:** 这个警告表示 Nuxt 在服务端渲染 (SSR) 阶段尝试调用 `/client/site/domain` 接口失败了。

**原因排查**：
1. **网络不通**：在 `nuxt.config.ts` 中，`runtimeConfig.apiBase` 被设置为 `http://127.0.0.1:5200`。
   - 这意味着 Nuxt 服务端（Node.js 进程）会尝试连接本机的 5200 端口。
   - 如果你的后端没有启动，或者防火墙拦截，或者后端监听的是 IPv6 (`::1`) 而不是 IPv4 (`127.0.0.1`)，就会失败。
2. **接口报错**：后端接口本身抛出了 500 错误。

**验证方法**：
确保后端服务已启动，并且在浏览器中访问 `http://127.0.0.1:5200/swagger` 能正常打开。

---

## 5. 开发建议

1. **导入错误**：遇到 `index.vue` 等文件报导入错误，通常是 VS Code 缓存问题。尝试 `Ctrl+Shift+P` -> `Reload Window`。
2. **HMR (热更新)**：Nuxt 3 支持热更新。如果修改 `vue` 文件不生效，可能是代码中有语法错误导致编译中断，或者文件系统权限问题（极少见）。查看终端控制台是否有报错。
3. **ListTop.vue 写法**：该组件中手动写 `useHttp` 是因为之前没有生成 Article 相关的 API。生成 `gen:article` 后，你可以重构该组件，改用生成的 `ArticleApi` 类（注意生成的 API 是基于 Axios 的，在 SSR 中使用需要小心 hydration 问题，建议仅在客户端动作中使用，或者在 `useAsyncData` 中包裹）。
