# 简序 · Neat 文档目录与命名规范

为确保文档系统的长期可维护性与清晰度，所有新增文档与目录需遵循以下规范。

## 1. 目录结构规范

文档根目录 (`docs/`) 划分为以下四大核心板块：

| 目录 | 名称 | 用途 | 示例内容 |
| :--- | :--- | :--- | :--- |
| `/standards` | **开发规范** | 强制性或推荐性的代码、架构、流程规范 | 代码风格、Git 提交规范、异常处理原则 |
| `/guide` | **组件指南** | 基础设施、通用组件的使用说明 | 日志组件、缓存 helper、OSS 上传组件 |
| `/modules` | **业务模块** | 具体业务领域的详细设计与实现文档 | 身份认证 (Identity)、教务系统 (Edu)、支付 (Payment) |
| `/ops` | **运维手册** | 部署、监控、CI/CD 相关文档 | Docker 部署、K8s 配置、Jenkins 流水线 |

*注：除此之外的根目录文件夹（如 `public`）通常用于存放静态资源。*

---

## 2. 文件与目录命名规范

### 2.1 命名原则
- **全小写**：避免大小写敏感导致的跨平台问题。
- **Kebab-case**：使用连字符 `-` 分隔单词。
- **数字前缀**：使用 `01-`, `02-` 等前缀控制物理排序（虽然 Frontmatter `order` 优先级更高，但物理排序有助于文件管理器查看）。

### 2.2 示例
✅ **推荐**:
- `01-introduction.md`
- `02-getting-started.md`
- `user-management/`

❌ **避免**:
- `01 Introduction.md` (含空格)
- `UserManagement.md` (大驼峰)
- `01_introduction.md` (下划线，VitePress 路由处理有时不友好)

---

## 3. 元数据规范 (Frontmatter)

每个 Markdown 文件（尤其是 `index.md`）**必须**包含 YAML Frontmatter 头部。

### 3.1 必填字段
```markdown
---
title: 页面标题 (用于侧边栏和浏览器标签页)
order: 10 (用于侧边栏排序，数字越小越靠前，默认 999)
---
```

### 3.2 目录索引文件 (Directory Index)
每个子目录（如 `modules/identity/`）**必须**包含一个 `index.md` 文件。
- **作用**:
  1. 提供该目录的落地页/简介。
  2. 定义该目录在父级侧边栏中显示的名称（通过 `title` 字段）。

**示例 (`modules/identity/index.md`)**:
```markdown
---
title: 身份认证系统
order: 100
---

# 身份认证系统

本模块负责处理用户登录、注册及令牌管理...
```

---

## 4. 侧边栏显示逻辑

侧边栏是全自动生成的，无需手动修改 `config.mjs`。

### 4.1 排序优先级
1. **Frontmatter `order`**: 显式指定的顺序（最高优先级）。
2. **文件名数字前缀**: 如 `01-xxx` 会排在 `02-xxx` 前面。
3. **字母顺序**: 最后的兜底排序。

### 4.2 标题显示优先级
1. **Frontmatter `title`**: 如 `title: 用户管理`。
2. **一级标题 (H1)**: 文件内容的第一个 `# 标题`。
3. **文件名**: 最后的兜底显示（不推荐，通常是英文）。

---

## 5. 图片与资源引用

- **存放位置**: 建议在文档同级建立 `assets` 目录，或统一放在 `docs/public/images`。
- **引用方式**:
  - 相对路径: `![架构图](./assets/arch.png)`
  - 绝对路径 (基于 public): `![Logo](/images/logo.png)`

---

## 6. 维护脚本参考
我们提供了一些 Python 脚本辅助维护（位于 `ink/02-pending/tasks/...`）：
- `inject-frontmatter.py`: 批量为旧文档添加 Frontmatter。
- `generate-index-files.py`: 批量为目录生成缺失的 `index.md`。
