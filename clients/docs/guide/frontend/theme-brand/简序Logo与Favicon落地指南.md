---
title: 简序 Logo 与 Favicon 落地指南
lastUpdated: true
---

# 简序 Logo 与 Favicon 落地指南

> **适用人群**：后端程序员 / 独立开发者（无设计经验）
> **目标**：1 小时内产出专业级 SVG Logo 和全套 Favicon
> **核心工具**：Recraft.ai (AI生成) + RealFaviconGenerator (自动切图)

---

## 1. 准备工作 (5分钟)

我们只需要两个在线工具，无需安装任何软件：

1. **AI 作图 (生成矢量源文件)**
    * 网址：[Recraft.ai](https://www.recraft.ai/) (推荐，可直接生成 SVG 矢量图)
    * 备选：[LogoFast](https://logofast.com/) (如果想要纯文字+简单图标，这个最快)

2. **Favicon 自动化生成器**
    * 网址：[RealFaviconGenerator](https://realfavicongenerator.net/)
    * 作用：上传一张图，自动生成 `favicon.ico`, `apple-touch-icon.png` 等所有尺寸代码。

---

## 2. 核心 Logo 生成 (20分钟)

### 方案 A：使用 Recraft.ai (推荐，效果最专业)

1. **注册/登录** Recraft.ai。
2. **选择模式**：在左侧选择 **"Vector Art"** (矢量图) -> **"Icon"** 或 **"Logo"**。
3. **输入提示词 (Prompt)**：
    * *复制以下内容（根据喜好微调）：*
    > Minimalist logo for a software project named "Neat", abstract geometric shape combining letter N, tech startup style, clean lines, flat vector, blue and dark grey color palette, white background.
4. **生成与微调**：
    * 点击 Generate。
    * 选中喜欢的图，点击顶部 **"Export"** -> 选择 **SVG** 格式下载。
    * **文件重命名为**：`logo-neat.svg`

### 方案 B：使用 LogoFast (极简，无需 Prompt)

1. 打开 [LogoFast](https://logofast.com/)。
2. 输入文字 "Neat"。
3. 点击 "Icon" 图标库，搜 "Code", "Cube", "Abstract" 选一个图标。
4. 点击右上角 "Download" -> **SVG**。

---

## 3. Favicon 图标生成 (10分钟)

不要自己用画图工具去缩放！用工具自动生成。

1. 打开 [RealFaviconGenerator.net](https://realfavicongenerator.net/)。
2. 点击 **"Select your Favicon image"**，上传刚才下载的 Logo 图片（SVG 或 PNG 均可）。
3. **配置页面**：
    * 它会预览在 Google 搜索、iOS 桌面、Android 里的样子。
    * 保持默认即可，或者调整背景色。
4. 拉到底部，点击 **"Generate your Favicons and HTML code"**。
5. 下载 **"Favicon package"** (ZIP包)。

---

## 4. 工程落地 (15分钟)

现在你有一个 SVG Logo 和一个 ZIP 包，按以下标准放入项目。

### 4.1 文件归档

解压 ZIP 包，你只需要以下核心文件：

| 文件名 | 说明 | 存放位置（admin 为 Vite 工程） |
| :--- | :--- | :--- |
| `logo.png` | **主 Logo**（`BasicLayout.vue` 的本地兜底标） | `clients/admin/src/assets/images/logo.png` |
| `favicon.ico` | **浏览器图标** (32x32) | `clients/admin/public/favicon.ico` |
| `favicon.svg` | **矢量图标**（现代浏览器优先采用） | `clients/admin/public/favicon.svg` |
| `apple-touch-icon.png` | **iOS/手机桌面图标** (180x180) | `clients/admin/public/` |
| `site.webmanifest` | **PWA 清单** | `clients/admin/public/site.webmanifest` |

> 说明：admin 是 Vite（Vue 3）工程——放 `public/` 的静态资源会被原样拷到构建产物根目录，随源码 `import` 的图（如 `src/assets/images/logo.png`）则走 Vite 打包（带 hash）。旧 Nuxt web 端已废弃，落地目录统一以 `clients/admin/` 为准。

### 4.2 代码引用（Vue3 / Vite）

`clients/admin/index.html` 的 `<head>` 已内置下列声明，替换对应图片即可，无需改代码：

```html
<link rel="icon" href="/favicon.ico" sizes="32x32">
<link rel="icon" type="image/svg+xml" href="/favicon.svg">
<link rel="apple-touch-icon" href="/apple-touch-icon.png">
<link rel="manifest" href="/site.webmanifest">
```

### 4.3 页面使用 Logo

头部 Logo 有两处来源：优先取「系统设置」里配置的 `webLogo`（走文件服务），未配置时回退本地品牌标 `@/assets/images/logo.png`（见 `clients/admin/src/layouts/BasicLayout.vue`）：

```vue
<div class="logo">
  <!-- 系统设置里配置了用配置的（走文件服务），否则回退本地品牌标 -->
  <img v-if="datas.config.webLogo" :src="$api.loadFile(datas.config.webLogo)" alt="Logo">
  <img v-else src="@/assets/images/logo.png" alt="Logo">
  <span>{{ datas.config.webName || '简序 · Neat' }}</span>
</div>
```

---

## 5. 总结

1. 去 **Recraft.ai** 用 Prompt 生成 SVG。
2. 去 **RealFaviconGenerator** 上传 SVG，下载 ZIP 包。
3. 解压归档到 `clients/admin/`：图标进 `public/`，主 Logo 进 `src/assets/images/`。
4. 收工！☕️
