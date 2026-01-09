# Nuxt 3 开发指南 & 常见问题

本文档旨在帮助开发者快速上手本项目的 Nuxt 3 前端开发，理解核心概念、项目结构以及常见问题的解决方案。

## 1. 项目架构概述

本项目基于 **Nuxt 3** 框架构建，采用 **SSR (服务端渲染)** 模式，结合 **Element Plus** UI 库。前端通过 REST API 与 .NET Core 后端进行通信。

### 核心技术栈
- **Framework**: Nuxt 3 (Vue 3 + Nitro Engine)
- **UI Library**: Element Plus
- **State Management**: `useState` (Nuxt 内置)
- **HTTP Client**: `axios` (封装在 `useHttp`)
- **CSS Preprocessor**: SCSS

## 2. 目录结构说明

```
web/
├── api/                # API 接口定义 (按模块划分)
├── assets/             # 静态资源 (SCSS, Images, Fonts)
├── components/         # Vue 组件 (自动导入)
│   ├── common/         # 公共组件 (Header, Footer, etc.)
│   ├── account/        # 会员中心组件
│   └── ...
├── composables/        # 组合式函数 (自动导入)
│   ├── useHttp.js      # HTTP 请求封装
│   ├── useSite.js      # 站点信息管理
│   └── ...
├── layouts/            # 页面布局 (Default, Account, Home)
├── pages/              # 页面路由 (基于文件系统的路由)
├── public/             # 公共文件 (favicon, robots.txt)
├── plugins/            # Nuxt 插件
├── server/             # Nitro 服务端代码 (可选)
├── utils/              # 工具函数
├── app.vue             # 根组件
└── nuxt.config.ts      # Nuxt 配置文件
```

## 3. 核心开发概念

### 3.1 数据获取 (Data Fetching)
Nuxt 3 提供了 `useAsyncData` 和 `useFetch` 用于处理 SSR 数据获取。本项目主要使用封装好的 `useHttp` 配合 `useAsyncData`。

**示例：获取站点信息 (`useSite.js`)**
```javascript
// 使用 useAsyncData 确保在 SSR 期间获取数据并序列化到客户端
// server: false 表示仅在客户端获取 (用于避免 Docker 内部网络 host 差异)
const { data: res } = await useAsyncData('site', () => useHttp({
    url: `/client/site/domain?host=${host}`
}), { server: false })
```

### 3.2 状态管理 (State Management)
使用 `useState` 在服务端和客户端之间共享响应式状态。

```javascript
// 创建一个全局唯一的响应式状态
const state = useState('dtcms_web_site', () => null)
```
**注意**：`useState` 的值会包含在 Nuxt Payload 中，随 HTML 一起发送给客户端，从而实现**状态注水 (Hydration)**。

### 3.3 HTTP 请求封装 (`useHttp`)
`useHttp` 是对 axios 的封装，统一处理了：
- **Base URL**: 区分服务端 (Docker 内部) 和客户端 (浏览器 /api 代理)。
- **Token**: 自动注入 Bearer Token。
- **Response**: 统一格式化响应 `{ status, data, message }`。
- **Error Handling**: 统一处理 401/403 跳转、错误提示。

### 3.4 代理与环境变量
在 `nuxt.config.ts` 中配置了开发环境代理，模拟生产环境的 Nginx 转发。

```typescript
// nuxt.config.ts
export default defineNuxtConfig({
    runtimeConfig: {
        // 服务端请求 API 的地址 (Docker 内部网络或 localhost:5200)
        apiBase: 'http://localhost:5200',
        public: {
            // 客户端请求的基础路径 (会被 Nginx 或 Nitro 代理转发)
            baseURL: '/api'
        }
    },
    routeRules: {
        // 开发环境代理：将 /api/** 转发到后端
        '/api/**': { proxy: 'http://localhost:5200/**' },
    }
})
```

## 4. 常见问题排查 (Troubleshooting)

### Q1: 接口返回 200 但页面数据未渲染？
**原因分析**：
1. **SSR 默认值缺失**：如果使用了 `server: false` 或者服务端请求失败，组件会使用默认值渲染。如果默认值对象中缺少必要的字段 (如 `email`, `crod`)，会导致模板渲染为空。
2. **字段名大小写**：后端 C# DTO 属性通常为 PascalCase (如 `Email`)，但 JSON 序列化后通常为 camelCase (如 `email`)。前端应使用 `email`。
3. **响应解包问题**：`useHttp` 返回的结构是 `{ data: Body }`，如果直接将 `res.value` 赋值给状态，需确保路径正确 (通常是 `res.value.data`)。

**解决方案**：
- 检查 `useSite.js` 或对应 Composable 中的默认值对象，确保包含所有模板所需的字段。
- 确认前端引用的字段名与 API 返回的 JSON 字段名一致。

### Q2: 开发环境与生产环境的区别？
- **开发环境 (`npm run dev`)**:
    - Nuxt 启动 Nitro 开发服务器 (localhost:3000)。
    - `/api` 请求通过 `routeRules` 代理转发到 `localhost:5200` (后端)。
    - `useHttp` 在服务端执行时，直接请求 `http://localhost:5200`。
    - `useHttp` 在客户端执行时，请求 `http://localhost:3000/api/...`，再由 Nitro 转发。

- **生产环境 (`npm run build`)**:
    - 构建产物在 `.output/` 目录。
    - 通常部署在 Docker 或 PM2 中。
    - **必须** 配置 Nginx 反向代理，将 `/api` 转发到后端服务，将 `/` 转发到 Nuxt 服务。
    - Nuxt 服务端请求通过 `apiBase` (通常配置为后端容器名或内网IP) 直接访问后端。

### Q3: 页面刷新 404 或样式丢失？
- 确保 `nuxt.config.ts` 中的 `baseURL` 和 Nginx 配置匹配。
- 检查 `app.vue` 是否正确使用了 `<NuxtLayout>` 和 `<NuxtPage>`。

### Q4: `useState` 数据不更新？
- `useState` 的 key 必须全局唯一。
- 如果在 `useAsyncData` 之外修改 `useState`，请确保是在 Setup 阶段或响应式上下文中。
- 避免直接赋值 `state.value = ...` 除非你确定需要替换整个对象；对于部分更新，使用 `Object.assign` 或响应式属性修改。

## 5. 开发建议
1. **优先使用 Composables**: 将业务逻辑提取到 `composables/` 目录，保持组件简洁。
2. **类型安全**: 虽然目前主要是 JS，但建议逐步引入 TS 类型定义，特别是 API 响应结构。
3. **服务端兼容性**: 编写代码时时刻注意 `process.server` 和 `process.client`，避免在服务端访问 `window` 或 `document`。

---
*文档更新日期: 2026-01-07*
