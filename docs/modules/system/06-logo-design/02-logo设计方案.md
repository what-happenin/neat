---
title: 🎨 简序 (Neat) · 极速 Logo & Favicon 落地指南
---

# 🎨 简序 (Neat) · 极速 Logo & Favicon 落地指南

> **适用人群**：后端程序员 / 独立开发者（无设计经验）
> **目标**：1 小时内产出专业级 SVG Logo 和全套 Favicon
> **核心工具**：Recraft.ai (AI生成) + RealFaviconGenerator (自动切图)

---

## 1. 准备工作 (5分钟)

我们只需要两个在线工具，无需安装任何软件：

1.  **AI 作图 (生成矢量源文件)**
    *   网址：[Recraft.ai](https://www.recraft.ai/) (推荐，可直接生成 SVG 矢量图)
    *   备选：[LogoFast](https://logofast.com/) (如果想要纯文字+简单图标，这个最快)

2.  **Favicon 自动化生成器**
    *   网址：[RealFaviconGenerator](https://realfavicongenerator.net/)
    *   作用：上传一张图，自动生成 `favicon.ico`, `apple-touch-icon.png` 等所有尺寸代码。

---

## 2. 核心 Logo 生成 (20分钟)

### 方案 A：使用 Recraft.ai (推荐，效果最专业)

1.  **注册/登录** Recraft.ai。
2.  **选择模式**：在左侧选择 **"Vector Art"** (矢量图) -> **"Icon"** 或 **"Logo"**。
3.  **输入提示词 (Prompt)**：
    *   *复制以下内容（根据喜好微调）：*
    > Minimalist logo for a software project named "Neat", abstract geometric shape combining letter N, tech startup style, clean lines, flat vector, blue and dark grey color palette, white background.
4.  **生成与微调**：
    *   点击 Generate。
    *   选中喜欢的图，点击顶部 **"Export"** -> 选择 **SVG** 格式下载。
    *   **文件重命名为**：`logo-neat.svg`

### 方案 B：使用 LogoFast (极简，无需 Prompt)

1.  打开 [LogoFast](https://logofast.com/)。
2.  输入文字 "Neat"。
3.  点击 "Icon" 图标库，搜 "Code", "Cube", "Abstract" 选一个图标。
4.  点击右上角 "Download" -> **SVG**。

---

## 3. Favicon 图标生成 (10分钟)

不要自己用画图工具去缩放！用工具自动生成。

1.  打开 [RealFaviconGenerator.net](https://realfavicongenerator.net/)。
2.  点击 **"Select your Favicon image"**，上传刚才下载的 Logo 图片（SVG 或 PNG 均可）。
3.  **配置页面**：
    *   它会预览在 Google 搜索、iOS 桌面、Android 里的样子。
    *   保持默认即可，或者调整背景色。
4.  拉到底部，点击 **"Generate your Favicons and HTML code"**。
5.  下载 **"Favicon package"** (ZIP包)。

---

## 4. 工程落地 (15分钟)

现在你有一个 SVG Logo 和一个 ZIP 包，按以下标准放入项目。

### 4.1 文件归档

解压 ZIP 包，你只需要以下核心文件：

| 文件名 | 说明 | 存放位置 (建议) |
| :--- | :--- | :--- |
| `logo-neat.svg` | **主 Logo** (矢量高清) | `web/public/images/logo.svg` |
| `favicon.ico` | **浏览器图标** (32x32) | `web/public/favicon.ico` |
| `apple-touch-icon.png` | **iOS/手机桌面图标** (180x180) | `web/public/apple-touch-icon.png` |
| `android-chrome-192x192.png`| **安卓/PWA图标** | `web/public/android-chrome-192x192.png` |

*(注：Nuxt 3 项目通常放在 `public` 根目录下)*

### 4.2 代码引用 (Nuxt 3)

修改 `nuxt.config.ts` 配置 Head 信息：

```typescript
export default defineNuxtConfig({
  app: {
    head: {
      title: '简序 · Neat',
      link: [
        { rel: 'icon', type: 'image/x-icon', href: '/favicon.ico' },
        { rel: 'apple-touch-icon', sizes: '180x180', href: '/apple-touch-icon.png' }
      ]
    }
  }
})
```

### 4.3 页面使用 Logo

在 Vue 组件中直接使用 SVG：

```vue
<template>
  <div class="header-logo">
    <!-- 直接引用 public 下的 SVG -->
    <img src="/images/logo.svg" alt="Neat Logo" class="h-8" />
    <span class="ml-2 font-bold text-xl">Neat 简序</span>
  </div>
</template>
```

---

## 5. 总结

1.  去 **Recraft.ai** 用 Prompt 生成 SVG。
2.  去 **RealFaviconGenerator** 上传 SVG，下载 ZIP 包。
3.  解压扔进 `web/public` 文件夹。
4.  收工！☕️
