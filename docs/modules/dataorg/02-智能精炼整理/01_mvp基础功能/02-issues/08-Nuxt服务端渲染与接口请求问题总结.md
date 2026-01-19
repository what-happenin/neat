---
title: Nuxt 服务端渲染与接口请求问题总结
---

# Nuxt 服务端渲染与接口请求问题总结

## 1. 问题复盘
在使用 Nuxt 3 开发过程中，遇到了 `[useSite] 获取站点信息失败` 导致的 500 errors，以及客户端/服务端请求不一致的问题。

### 现象
- 控制台报错：`WARN [useSite] 获取站点信息失败，使用默认配置`
- 页面显示 500 errors（在服务端渲染失败时）
- 接口请求 URL 在服务端为 `http://localhost:3000/api...`，而在客户端通常是相对路径 `/api...`

## 2. 核心原因分析

### 2.1 服务端与客户端环境差异
- **客户端 (Client)**: 浏览器环境。请求相对路径 `/api/xxx` 会被 Vite 开发服务器或 Nginx 代理转发到后端服务器。浏览器会自动处理 Cookie。
- **服务端 (Server)**: Node.js 环境（Nuxt Nitro 引擎）。请求相对路径 `/api/xxx` **无法识别**，因为 Node.js 不知道 "当前域名" 是什么。必须使用绝对路径 `http://localhost:端口/api/xxx` 或配置 Nitro 的 `devProxy` / `routeRules`。且服务端请求不会自动带上浏览器的 Cookie，需要手动透传。

### 2.2 `useState` 的作用
`useState` 是 Nuxt 3 提供的一个组合式函数（Composable），用于在服务端和客户端之间共享响应式状态。

- **为什么需要它？**
  Nuxt 是同构渲染（Isomorphic Rendering）。
  1. **服务端阶段**：组件在服务器运行，获取数据（如站点信息），生成 HTML。此时数据被保存在 `useState` 中。
  2. **序列化**：Nuxt 将 `useState` 中的数据序列化为 JSON，注入到 HTML 的 `<script>` 标签中 (`window.__NUXT__`)。
  3. **客户端阶段 (Hydration)**：浏览器下载 HTML 和 JS。JS 执行时，`useState` 会直接读取 `window.__NUXT__` 中的数据，**不再重新请求接口**。
  
  如果没有 `useState`，服务端请求了一次数据渲染了 HTML，客户端 JS 执行时又会请求一次数据，导致“双重请求”甚至内容闪烁（Hydration Mismatch）。

### 2.3 `host` 概念与 DTCMS 多站点
DTCMS 是多站点系统，依赖 `Host` 请求头来判断当前访问的是哪个站点。
- 浏览器访问 `www.example.com`，请求头 Host 为 `www.example.com`。
- 服务端渲染时，Node.js 接收到的请求也有 Host 头。
- 我们需要将这个 Host 传递给后端 API，以便后端知道返回哪个站点的数据。

## 3. 解决方案

### 3.1 区分 BaseURL
在 `useHttp` 或 API 请求封装中，区分服务端和客户端：

```javascript
// 伪代码示例
const baseURL = process.server 
  ? 'http://localhost:5000' // 服务端必须用绝对路径，直连后端或通过 Nginx
  : '/api'                  // 客户端用相对路径，走代理
```

### 3.2 errors降级处理
对于关键的基础数据（如站点信息），如果服务端获取失败（可能是构建时网络问题、配置问题），**不能抛出 500 errors**，否则整个网站无法访问。
应返回默认的兜底数据，允许页面渲染，然后在客户端再次尝试获取（或者就在客户端显示默认状态）。

```javascript
// useSite.js 示例
if (process.server && error) {
    console.warn('服务端获取失败，使用默认配置');
    return { id: 1, name: '默认站点' }; // 兜底
}
```

## 4. Nuxt 必备学习资料

- **官方文档 (必读)**
  - [Data Fetching (数据获取)](https://nuxt.com/docs/getting-started/data-fetching): 详解 `useFetch`, `useAsyncData` 的区别。
  - [State Management (状态管理)](https://nuxt.com/docs/getting-started/state-management): 详解 `useState` 原理。
  - [Rendering Modes (渲染模式)](https://nuxt.com/docs/guide/concepts/rendering): 理解 SSR, CSR, SSG 的区别。

- **中文资源**
  - [Nuxt 3 中文文档 (非官方)](https://nuxt.com.cn/)
  - [Vue 3 组合式 API](https://cn.vuejs.org/guide/extras/composition-api-faq.html)

## 5. 关键代码片段解释

```javascript
// 定义一个全局状态 'dtcms_web_site'
// 这个状态在服务端生成后，会自动传递给客户端，客户端直接复用，不会再次执行 init 函数
const state = useState('dtcms_web_site', () => initData())
```
