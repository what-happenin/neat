# Bug修复记录：Nuxt Hydration Mismatch 与 Duplicate Keys

**日期**: 2026-01-07  
**模块**: 前端 (Nuxt 3 / Vue 3)  
**涉及文件**: `web/composables/useSite.js`, `web/components/common/PageFooter.vue`, `web/components/common/PageHeader.vue`

---

## 1. 站点信息不显示 (Hydration Mismatch)

### 🔴 问题现象
- **界面表现**：页面底部的“联系我们”（邮箱）和“版权信息”区域空白，未显示具体内容。
- **网络请求**：浏览器开发者工具 Network 面板显示 `/api/client/site/domain` 接口请求成功 (200 OK)，且返回了完整的站点数据（包含 email, copyright 等）。
- **控制台报错**：
  ```
  [Vue warn]: Hydration text content mismatch on <span class="info">...</span>
  - rendered on server: ""
  - expected on client: "652971723@qq.com"
  ```

### 🧐 原因分析
这是 Nuxt 3 (SSR) 常见的**水合 (Hydration) 不匹配**问题。

1.  **数据获取策略差异**：
    在 `useSite.js` 中，为了避免服务端网络问题（如 Docker 容器内无法访问宿主机域名），`useAsyncData` 被配置为 `server: false`：
    ```javascript
    // useSite.js
    const { data: res } = await useAsyncData(..., { server: false })
    ```
2.  **SSR 渲染结果**：
    因为 `server: false`，在服务端预渲染 (Server Side Rendering) 阶段，`siteConfig` 数据为初始默认值（通常是空字符串或 undefined）。服务端生成的 HTML 中，邮箱和版权位置是空的。
3.  **客户端接管 (Hydration)**：
    当浏览器加载页面后，客户端 JS 开始执行。此时 `useSite` 在客户端成功请求到了数据。
4.  **冲突发生**：
    Vue 在客户端尝试接管 DOM 时，发现客户端数据（有值）与服务端发来的 HTML（空值）不一致。Vue 抛出 `Hydration text content mismatch` 警告。在某些情况下（尤其是节点结构简单时），Vue 为了性能可能会保留服务端渲染的 DOM 结构，导致客户端的更新被丢弃，从而导致数据明明拿到了，界面却不显示。

### ✅ 解决方案
使用 Nuxt 内置的 `<ClientOnly>` 组件。

**原理**：`<ClientOnly>` 告诉 Nuxt：“这部分内容**只在客户端渲染**，服务端渲染时请跳过（通常渲染占位符）”。这样就避免了服务端和客户端 HTML 结构的比对冲突。

**代码修改示例 (`PageFooter.vue`)**：

```vue
<!-- 修改前：直接绑定数据，导致 SSR 空值与 CSR 有值冲突 -->
<div class="text">
    <span>邮箱：</span>
    <span class="info">{{siteConfig.email}}</span>
</div>

<!-- 修改后：包裹 ClientOnly，明确告知仅在客户端渲染 -->
<ClientOnly>
    <div class="text">
        <span>邮箱：</span>
        <span class="info">{{siteConfig.email}}</span>
    </div>
</ClientOnly>
```

---

## 2. 菜单栏重复 Key 警告 (Duplicate keys)

### 🔴 问题现象
- **控制台报错**：
  ```
  [Vue warn]: Duplicate keys found during update: 0 Make sure keys are unique.
  ```
- **潜在风险**：可能导致菜单渲染异常、高亮状态错误或性能下降。

### 🧐 原因分析
这是一个典型的 **“列表 key 反模式”** 问题，由三个“雷点”叠加导致：

1.  **致命错误：使用 Index 作为 Key**
    ```vue
    <template v-for="(item,index) in datas.menuList" :key="index">
    ```
    `index` 在多层菜单 + 条件渲染 + 数据更新（SSR -> CSR）的情况下非常不稳定。当数据从空变为有值，或者发生筛选/排序时，Vue 的 Diff 算法会因为 Key 的复用而产生混淆。

2.  **Element Plus `el-menu` 的特殊机制**
    ```vue
    <el-menu-item :index="item.linkUrl">
    ```
    `el-menu` 组件内部将 `index` 属性作为唯一标识。代码中存在拼写错误（写成了 `linkurl`），导致值为 `undefined`，或者当 `linkUrl` 为空/重复时，也会在 Element Plus 内部引发 Key 冲突。

3.  **双重渲染加剧冲突**
    页面同时渲染了顶部的横向菜单和抽屉菜单（Mobile）。两者使用相同的数据源和相同的渲染逻辑（甚至相同的错误 Key 策略）。在 Nuxt 水合过程中，这种重复性极大地增加了 Key 碰撞（尤其是 `0` 这种初始下标）的概率。

### ✅ 解决方案 (Robust Fix)

遵循 Vue Key 的核心原则：**Key 必须是业务数据的唯一标识（身份证），而不是渲染顺序的座位号（Index）。**

1.  **优先使用 ID**：后端 `SiteMenusDto` 提供了 `Id` 字段，这是最可靠的唯一标识。
2.  **修正属性拼写**：确保 `el-menu-item` 的 `index` 绑定正确的 `linkUrl`。
3.  **区分不同菜单实例**：虽然数据源相同，但在 Key 生成策略上（如果必须用 Index 兜底）应加上前缀区分。

**代码修改示例 (`PageHeader.vue`)**：

```vue
<!-- 修改前 (反模式) -->
<template v-for="(item,index) in datas.menuList" :key="index">
    <el-sub-menu v-else :index="sitem.linkurl">

<!-- 修改后 (最佳实践) -->
<!-- 1. 优先使用 item.id -->
<!-- 2. 仅在 id 缺失时使用带前缀的 index 兜底 -->
<template v-for="(item,index) in datas.menuList" :key="item.id || 'menu-'+index">
    <el-sub-menu v-else :index="sitem.linkUrl"> <!-- 修正拼写 -->
```

**对于子菜单同样适用**：
```vue
<template v-for="(sitem,sindex) in item.children" :key="sitem.id || 'sub-'+sindex">
```

**补充说明 (`ListPage.vue`)**：
在列表页中，同样应避免使用 `index` 作为 Key。
```vue
<!-- 推荐 -->
<account-mobile-data-card v-for="item in listData" :key="item.id">
```

---

## 3. 经验总结

> **Vue 的 Key = 身份证，不是座位号**

*   ❌ 避免使用 `index` (下标) 作为 Key。
*   ❌ 避免使用 `sindex` / `cindex` 等嵌套下标。
*   ✅ 使用 `id` / `uuid` / `linkUrl` 等业务唯一值。
*   ✅ 在 Element Plus 菜单中，确保 `:index` 属性值全站唯一且非空。
