# 简序 · Neat 文档系统安装与配置指南

本文档详细说明如何安装、配置及维护基于 VitePress 的文档系统。

## 1. 快速开始 (Quick Start)

### 1.1 前置条件
- **Node.js**: 版本 >= 18.0.0
- **npm**: 随 Node.js 安装

### 1.2 安装依赖
在项目根目录执行：
```bash
npm install
```
*注：本项目是一个 Monorepo，VitePress 依赖已在根目录 `package.json` 中定义。*

### 1.3 启动开发服务器
启动本地实时预览服务（热更新）：
```bash
npm run docs:dev
```
- 访问地址：`http://localhost:5173` (端口可能会变动)

### 1.4 构建生产版本
生成静态文件（输出至 `docs/.vitepress/dist`）：
```bash
npm run docs:build
```
- 用于部署到 Nginx、GitHub Pages 或其他静态托管服务。

---

## 2. 核心配置说明 (Configuration)

### 2.1 配置文件
- **路径**: `docs/.vitepress/config.mjs`
- **主要功能**:
  - **站点元数据**: 标题 (`title`)、描述 (`description`)。
  - **主题配置**: 导航栏 (`nav`)、社交链接 (`socialLinks`)。
  - **动态侧边栏**: 使用 `getSidebarItems` 函数自动扫描目录生成侧边栏。

### 2.2 动态侧边栏逻辑
我们实现了一套自动化的侧边栏生成机制，无需手动维护巨大的 JSON 配置。
- **扫描规则**: 递归扫描 `docs/` 下的子目录。
- **排序逻辑**: 优先读取 Markdown Frontmatter 中的 `order` 字段，其次按文件夹/文件名排序。
- **标题获取**: 优先读取 Frontmatter 中的 `title`，其次读取文件内第一个 H1 标题 (`# Title`)，最后使用文件名。

**示例 Frontmatter**:
```markdown
---
title: 身份认证模块
order: 10
---
```

---

## 3. 主题定制 (Theming)

### 3.1 自定义主题目录
- **路径**: `docs/.vitepress/theme/`
- **入口文件**: `index.js` (扩展默认主题)
- **样式文件**: `style.css` (CSS 变量覆盖)

### 3.2 视觉风格 (极简黑白 · High-End Monochrome)
我们移除了 VitePress 默认的绿色调，采用了一套高级的黑白配色方案。

- **核心变量覆盖** (`style.css`):
  ```css
  :root {
    --vp-c-brand-1: #1a1a1a; /* 主色：深黑 */
    --vp-button-brand-bg: var(--vp-c-brand-1);
  }
  ```
- **特殊效果**:
  - **流光标题**: 首页 "简序 · Neat" 采用了 CSS 动画实现的流光渐变效果。
  - **氛围光晕**: 标题后方添加了巨大的模糊光场，增强纵深感。
  - **玻璃拟态**: 特性卡片悬停时具有磨砂玻璃边框效果。

---

## 4. 常见维护操作

### 4.1 修复中文目录显示
如果目录名是英文（如 `identity`），但侧边栏需要显示中文（如 `身份认证`）：
1. 在该目录下创建一个 `index.md` 文件。
2. 添加 Frontmatter：
   ```markdown
   ---
   title: 身份认证
   order: 10
   ---
   ```
3. 系统会自动读取该 title 作为目录在侧边栏的显示名称。

### 4.2 添加新模块
1. 在 `docs/` 下创建新目录（建议使用 `kebab-case` 命名，如 `payment-gateway`）。
2. 在目录内添加 `index.md` 作为入口。
3. 添加其他文档文件 (`01-concept.md`, `02-api.md`)。
4. 运行 `npm run docs:dev`，侧边栏会自动更新。

### 4.3 Git 提交注意事项
- **必须提交**:
  - `docs/.vitepress/config.mjs`
  - `docs/.vitepress/theme/`
  - 所有 `.md` 文档
- **忽略提交** (已配置在 `.gitignore`):
  - `docs/.vitepress/cache/`
  - `docs/.vitepress/dist/`
  - `node_modules/`
