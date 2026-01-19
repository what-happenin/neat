# VitePress 使用指南

> **文档定位**: 帮助团队成员快速上手新的文档编写流程。  
> **适用对象**: 全体开发人员

## 1. 为什么选择 VitePress？

我们引入 VitePress 是为了解决原有 Markdown 文档“只能看源码、无法搜索、缺乏导航”的痛点。它具有以下优势：

*   **所见即所得**: 基于 Vue 驱动，支持在 Markdown 中直接写 Vue 组件。
*   **极速预览**: 修改文档后，浏览器毫秒级热更新。
*   **结构清晰**: 自动生成侧边栏和目录，方便查阅。

## 2. 如何启动文档服务？

在项目根目录下，我们新增了以下命令：

```bash
# 1. 安装依赖 (仅首次需要)
npm install

# 2. 启动本地文档预览 (推荐)
npm run docs:dev
```

启动后，访问终端显示的地址 (通常是 `http://localhost:5173`) 即可看到文档站点。

## 3. 如何编写文档？

所有文档源文件均位于根目录的 `site/` 文件夹下。

### 3.1 新增一篇文章

1.  在 `site/guide/` 目录下新建一个 `.md` 文件，例如 `my-feature.md`。
2.  编写标准的 Markdown 内容。
3.  **关键一步**: 打开 `site/.vitepress/config.js`，在 `sidebar` 配置中将新文件加入导航菜单。

```javascript
// site/.vitepress/config.js
sidebar: {
  '/guide/': [
    {
      text: '基础指南',
      items: [
        { text: '快速开始', link: '/guide/getting-started' },
        { text: '我的新功能', link: '/guide/my-feature' } // <-- 新增这一行
      ]
    }
  ]
}
```

### 3.2 使用高级特性

**提示块 (Admonitions)**

```markdown
::: info
这是一个信息提示块。
:::

::: warning
这是一个警告提示块。
:::

::: danger
这是一个危险操作提示块。
:::
```

**代码组 (Code Groups)**

```markdown
::: code-group

```bash [npm]
npm install
```

```bash [yarn]
yarn install
```

:::
```

## 4. 部署与发布

目前文档配置为静态站点生成。

```bash
# 构建生产环境文档
npm run docs:build

# 预览构建后的结果
npm run docs:preview
```

构建产物位于 `site/.vitepress/dist`，可以直接部署到 Nginx 或 GitHub Pages。

## 5. 迁移计划

我们将逐步把 `docs/` 目录下的旧文档迁移到 `site/` 中：

1.  **P0**: 迁移“快速开始”、“开发环境配置”。
2.  **P1**: 迁移“API 规范”、“数据库设计”。
3.  **P2**: 迁移“运维手册”。

在迁移完成前，旧文档依然保留在 `docs/` 中备查。
