# Nuxt 项目构建问题记录

## 2026-01-03 500 Prerender Error

### 问题描述
用户反馈 `npm run generate` 过程中，预渲染（prerender）阶段报错，导致构建失败。
错误表现为构建日志中出现 500 错误，特别是针对 `/account/*` 等需要登录或 API 支持的路由。

### 原因分析
1. **API 不可用**: 构建环境（Docker 容器构建阶段）无法访问 `dataorg-api` 服务（因为 API 容器可能还没启动，或者构建网络环境隔离），导致 `useSite` 等组合式函数在服务端获取数据失败。
2. **爬虫机制**: Nuxt 3 默认的 `nitro.prerender.crawlLinks` 为 `true`，会从首页开始爬取所有链接。当爬取到需要认证的页面（如 `/account/login`）或依赖 API 的页面时，由于环境限制导致 500 错误。
3. **Vue Cropper 兼容性**: 之前遇到的 `File is not defined` 错误是因为 `vue-cropper` 库在服务端（Node.js）环境中引用了浏览器特有的 `File` 对象。

### 解决方案

#### 1. 禁用预渲染爬虫与忽略错误
在 `nuxt.config.ts` 中配置 `nitro.prerender`，禁用自动爬虫并允许预渲染出错时不中断构建。

```typescript
// nuxt.config.ts
export default defineNuxtConfig({
  // ...
  nitro: {
    prerender: {
      crawlLinks: false, // 禁止自动爬取链接
      failOnError: false // 忽略预渲染错误
    }
  },
  // ...
})
```

#### 2. 服务端数据获取兜底
在 `composables/useSite.js` 中增加服务端环境的错误处理与兜底数据，防止 API 请求失败导致 500 错误。

```javascript
// composables/useSite.js
if (process.server) {
    // 如果是服务端环境（如构建时），且请求失败，使用默认值以防止构建中断
    console.warn('[useSite] 获取站点信息失败，使用默认配置 (Build/Prerender Mode)')
    state.value = { /* 默认配置 */ }
    return state.value
}
```

#### 3. 动态加载非 SSR 友好组件
对于 `vue-cropper` 等不兼容 SSR 的组件，使用 `defineAsyncComponent` 和 `<ClientOnly>` 进行加载。

```vue
<script setup>
const VueCropper = defineAsyncComponent(() => import('vue-cropper'))
</script>

<template>
  <ClientOnly>
    <vue-cropper ... />
  </ClientOnly>
</template>
```

## 原始报错日志 (部分)

```text
hongjy@ubuntu:~/dataorg$ docker compose up -d --build --no-deps dataorg-nginx
[+] Building 40.6s (17/19)
=> ERROR [dataorg-nginx web-build 6/6] RUN npm run generate
...
0.452 > nuxt generate
...
Errors prerendering:
├─ /account/register (397ms)
│ ├── Error: [500]
│ └── Linked from /account/login
```
