# Nuxt 3 服务端渲染(SSR)与接口请求“避坑”指南

## 1. 问题复盘：为什么后端收不到请求？

### 现象描述
*   **场景**：在 `useSite.js` 中调用 `useHttp` 请求 `/client/site/domain` 接口。
*   **报错**：服务端控制台报 "获取站点信息失败"，客户端报 404 或 500。
*   **诡异点**：后端 API 设置了断点，但根本没有触发，说明请求没有到达后端。

### 根本原因
**环境差异**是核心原因。

1.  **客户端 (Browser)**：
    *   请求 `/api/xxx` 时，浏览器会自动补全为 `http://localhost:3000/api/xxx`。
    *   Nuxt 开发服务器（Nitro）通过 `routeRules` 或 `server/api` 代理，将其转发给后端 `http://localhost:5200`。
    *   **结果**：通。

2.  **服务端 (Node.js)**：
    *   Nuxt 进行 SSR 时，代码在 Node.js 环境运行。
    *   Node.js **不认识** 相对路径 `/api/xxx`。它不知道这个请求该发给谁（是发给自己，还是发给别的服务器？）。
    *   **结果**：请求直接在 Node 内部失败，根本没有发出网络包，所以后端断点不触发。

### 解决方案
明确区分运行环境，为服务端提供绝对路径。

1.  **配置 `nuxt.config.ts`**：
    ```typescript
    runtimeConfig: {
        // 服务端专用：直接指向后端真实地址 (Docker内网IP 或 localhost:5200)
        apiBase: 'http://localhost:5200', 
        public: {
            // 客户端专用：指向 Nuxt 代理地址 (通过 Nginx 或 Nitro 转发)
            baseURL: '/api' 
        }
    }
    ```

2.  **封装 `useHttp.js`**：
    ```javascript
    const instance = axios.create()
    // 核心判断：如果是服务端(process.server)，用 apiBase；否则用 baseURL
    instance.defaults.baseURL = process.server 
        ? (runConfig.apiBase || runConfig.public.baseURL) 
        : runConfig.public.baseURL
    ```

---

## 2. 核心概念解析

### 什么是 `useState`？
`useState` 是 Nuxt 3 在服务端和客户端之间**搬运数据**的卡车。

*   **问题**：SSR 期间，服务端已经请求过一次 API (比如获取站点信息) 并渲染好了 HTML。如果浏览器加载 JS 后再次请求同一个 API，就是浪费资源，还可能导致页面内容闪烁（Hydration Mismatch）。
*   **机制**：
    1.  **服务端**：请求 API -> 拿到数据 -> 存入 `useState('key', () => data)`。
    2.  **传输**：Nuxt 会把这个数据序列化成 JSON，塞在 HTML 的 `<script>` 标签里发给浏览器（Payload）。
    3.  **客户端**：浏览器初始化 Vue 时，直接从 payload 读取这个 key 的数据，**不再发起网络请求**。
*   **代码示例**：
    ```javascript
    // useSite.js
    const state = useState('dtcms_web_site') // 定义一个状态容器
    if (!state.value) {
        // 只有当状态为空时（第一次），才去请求接口
        // 服务端请求后，state.value 有值了，会同步给客户端
        // 客户端执行这行代码时，state.value 已经有值了，直接跳过请求
        await fetchApi(...) 
    }
    ```

### 什么是 Hydration (水合)？
*   **比喻**：服务端渲染的 HTML 是“干”的（只有骨架和内容，没有交互）。浏览器下载 JS 后，Vue 会“注水”激活这些 DOM 元素，绑定事件，使其变成“活”的单页应用。
*   **黑盒坑点**：如果服务端渲染的 HTML 和客户端计算出的 DOM 结构不一致（例如服务端显示“未登录”，客户端从 LocalStorage 读到 Token 算出“已登录”），就会发生 **Hydration Mismatch** 报错。

---

## 3. Nuxt 3 必备学习资料

建议按顺序阅读，重点关注 **Data Fetching** 和 **Deployment** 章节。

1.  **官方文档 (英文/中文)**
    *   [Nuxt 3 官方文档 (英文)](https://nuxt.com/docs/getting-started/introduction) - 最权威，更新最快。
    *   [Nuxt 3 中文文档 (非官方翻译)](https://nuxt.com.cn/) - 适合快速入门。
    *   **重点章节**：
        *   [Data Fetching (数据获取)](https://nuxt.com/docs/getting-started/data-fetching) - 必读！解释 `useAsyncData` vs `useFetch`。
        *   [State Management (状态管理)](https://nuxt.com/docs/getting-started/state-management) - 解释 `useState`。
        *   [Rendering Modes (渲染模式)](https://nuxt.com/docs/guide/concepts/rendering) - 解释 SSR, CSR, SSG 的区别。

2.  **核心 API 速查**
    *   `useFetch` / `useAsyncData`: 服务端兼容的数据请求工具（自动处理 SSR/CSR 差异）。
    *   `useState`: 跨端状态共享。
    *   `useRuntimeConfig`: 环境变量配置（区分 server/public）。
    *   `navigateTo`: 路由跳转（支持服务端重定向）。

3.  **调试技巧**
    *   安装 **Vue.js devtools** (Chrome 插件)。
    *   使用 **Nuxt DevTools** (开发环境底部的小浮窗)，可以查看 Payload、Routes、Components 等内部状态，非常有帮助。

---

## 4. 常见“坑”总结

| 场景 | 问题 | 解决方案 |
| :--- | :--- | :--- |
| **API 请求** | 服务端报 connect ECONNREFUSED | 配置 `runtimeConfig.apiBase` 指向后端真实 IP/端口，而非相对路径。 |
| **LocalStorage** | `window is not defined` | `localStorage` 只能在客户端使用。使用 `process.client` 判断，或放在 `onMounted` 中。 |
| **Cookie** | 服务端无法获取 Token | 使用 `useCookie` (Nuxt 自带组合式函数)，它能自动读写请求头中的 Cookie，兼容 SSR。 |
| **页面跳转** | `router.push` 在服务端无效 | 优先使用 `navigateTo(path)`，它在服务端会发送 302 重定向头，在客户端执行路由跳转。 |
