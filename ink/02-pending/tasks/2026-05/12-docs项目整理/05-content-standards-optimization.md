# 内容规范与排版优化方案 (Content & Formatting)

## 1. 现有问题分析
- **标题混乱**: 部分文档文件名带数字前缀（`01-xxx.md`），部分无；H1 标题与 Front Matter `title` 不一致。
- **元数据缺失**: 缺少 `order` 导致排序依赖文件名；缺少 `description` 影响 SEO/搜索。
- **排版不均**: 代码块语言标记不规范（如 `csharp:path`），图片引用路径混乱。

## 2. 内容排版规范 (强制执行)

### 2.1 文件命名与 Front Matter
所有 `.md` 文件必须包含以下头部：

```yaml
---
title: 页面中文标题
order: 10              # 排序权重 (越小越前)
description: 页面简要说明 (可选，用于搜索)
lastUpdated: true      # 显示最后更新时间
---
```

- **文件名**: 仅限英文小写、数字、中划线 (`kebab-case`)。禁止中文、空格、下划线。
- **反例**: `01_需求.md`, `Setup Guide.md`。
- **正例**: `requirements.md`, `setup-guide.md`。

### 2.2 标题层级
- **H1 (#)**: 全文唯一，通常与 Front Matter `title` 一致。
- **H2 (##)**: 主要章节。
- **H3 (###)**: 子章节。
- **注意**: 避免跨级使用（如直接从 H2 跳到 H4）。

### 2.3 代码块规范
必须指定标准语言标识符，禁止自定义后缀。

- **正确**:
  ```csharp
  // Services/UserService.cs
  public class UserService { }
  ```
- **错误**:
  ` ```csharp:Services/UserService.cs ` (会导致语法高亮失效)

### 2.4 图片引用
统一使用**相对路径**，便于未来迁移或组件化。

- **目录结构**:
  ```
  guide/
    assets/
      architecture-diagram.png
    getting-started.md
  ```
- **引用**: `![架构图](./assets/architecture-diagram.png)`

## 3. 批量优化策略
1.  **脚本扫描**: 编写脚本扫描所有 `.md` 文件，列出缺失 Front Matter 的文件。
2.  **正则替换**: 使用 VS Code 全局替换修正代码块标记（如 ` ```csharp:.* ` -> ` ```csharp `）。
3.  **人工校对**: 重点检查 `guide` 和 `architecture` 核心文档的 H1 和图片显示。
