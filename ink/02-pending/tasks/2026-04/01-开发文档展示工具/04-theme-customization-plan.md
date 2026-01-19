# VitePress 主题定制方案 (简序 · Neat)

## 1. 目标
打造“简序 · Neat”专属的高级感、极简黑白配色主题。移除默认的绿色调，采用深邃的黑色系（Based on `#1c1c1c`），强调专业、稳重与阅读体验。

## 2. 配色系统 (Color Palette)

### 2.1 核心品牌色 (Brand Colors)
基于用户提供的 SCSS 变量进行映射和加深处理。

| 变量名 | 原值 | 调整后 (VitePress) | 说明 |
| :--- | :--- | :--- | :--- |
| Primary (Base) | `#1c1c1c` | `#1a1a1a` | 主品牌色，用于按钮、高亮边框 |
| Primary Light | `#585858` | `#404040` | 悬停状态 (Hover) |
| Primary Dark | `#000000` | `#000000` | 激活状态/点击 (Active) |
| Primary BG | - | `rgba(28, 28, 28, 0.05)` | 浅色背景装饰 |

### 2.2 语义化映射 (CSS Variables Override)

我们将覆盖 VitePress 默认的 CSS 变量：

```css
:root {
  /* 品牌色 - 核心覆盖 */
  --vp-c-brand-1: #1a1a1a;        /* 主色 */
  --vp-c-brand-2: #333333;        /* 辅助色 (稍浅) */
  --vp-c-brand-3: #1c1c1c;        /* 强调色 */
  --vp-c-brand-soft: rgba(26, 26, 26, 0.14); /* 柔和背景 */

  /* 首页 Hero 区域 */
  --vp-home-hero-name-color: transparent;
  --vp-home-hero-name-background: -webkit-linear-gradient(120deg, #000000 30%, #555555);
  
  /* 按钮 - 强制黑白 */
  --vp-button-brand-bg: var(--vp-c-brand-1);
  --vp-button-brand-text: #ffffff;
  --vp-button-brand-hover-bg: #000000;
  --vp-button-brand-hover-text: #ffffff;
}

.dark {
  /* 深色模式适配 */
  --vp-c-brand-1: #ffffff;        /* 深色模式下主色反转为白 */
  --vp-c-brand-2: #e5e5e5;
  --vp-c-brand-3: #d4d4d4;
  
  --vp-home-hero-name-background: -webkit-linear-gradient(120deg, #ffffff 30%, #a0a0a0);
  
  --vp-button-brand-bg: #ffffff;
  --vp-button-brand-text: #000000;
  --vp-button-brand-hover-bg: #e5e5e5;
}
```

## 3. 字体与排版 (Typography)

### 3.1 字体栈
优先使用系统默认的高质量无衬线字体，确保加载速度和原生体验。

```css
:root {
  --vp-font-family-base: "Inter", "SF Pro SC", "SF Pro Text", "Helvetica Neue", Helvetica, "PingFang SC", "Segoe UI", Roboto, Arial, sans-serif;
  --vp-font-family-mono: "JetBrains Mono", "Fira Code", monospace; /* 代码字体 */
}
```

### 3.2 布局微调
- **导航栏**：移除多余边框，采用纯净背景。
- **侧边栏**：选中项左侧添加黑色竖线指示条，替代默认的文字变色，增强设计感。

## 4. 实施步骤

1.  **创建目录结构**：建立 `docs/.vitepress/theme/`。
2.  **入口文件**：创建 `index.js` 扩展默认主题。
3.  **样式文件**：创建 `style.css` 写入上述变量覆盖。
4.  **验证与微调**：检查首页、文档页、深色模式切换效果。
