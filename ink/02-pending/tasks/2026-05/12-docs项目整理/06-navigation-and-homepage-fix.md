# 导航体系与首页修复方案 (Navigation & Home Page)

## 1. 首页 (Home Page) 修复
当前 `clients/docs/index.md` 存在文案过时和链接断裂问题。

### 1.1 文案修正
- **Features 区域**:
  - `组件指南 (Guide)` -> **开发指南 (Guide)**
  - `业务模块 (Modules)` -> 链接需指向未来回归的目录或暂改为 `archive`。

### 1.2 链接修正
由于文件重命名（去除了 `01-` 等前缀），首页硬编码的链接必须更新：

| 原链接 | 修正后链接 (示例) | 备注 |
| :--- | :--- | :--- |
| `/standards/01-core-principles` | `/standards/core-principles` | 对应文件名变更 |
| `/guide/infrastructure/core-setup/01-program-refactoring` | `/guide/infrastructure/core-setup/program-refactoring` | 去除序号 |
| `/modules/dataorg/readme` | (待定) | 需确认模块回归路径 |

## 2. 导航栏 (Nav Bar) 优化
配置位于 `.vitepress/config.mjs`。

### 2.1 结构调整
建议精简 Top Nav，聚焦核心路径：

```javascript
nav: [
  { text: '开发规范', link: '/standards/core-principles' }, // 指向该模块首篇文档
  { text: '开发指南', link: '/guide/getting-started' },     // 指向 Guide 入口
  { text: '架构设计', link: '/architecture/data-access/' }, // 指向 Architecture 入口
  { text: '运维手册', link: '/ops/deployment/' },           // 指向 Ops 入口
  // 业务模块暂时隐藏，待回归后开启
  // { text: '业务模块', link: '/modules/index' }
]
```

## 3. 侧边栏 (Sidebar) 逻辑优化
当前 `getSidebarItems` 脚本基于文件系统动态生成，存在以下限制需注意：
- **排序依赖**: 必须依赖 `index.md` 中的 `order` 字段。
- **目录入口**: 每个子目录必须包含 `index.md` 才能在侧边栏显示为可折叠父级。

### 优化动作
- 检查所有目录（如 `guide/frontend`）是否具备 `index.md`。
- 确保 `index.md` 的 Front Matter 中 `title` 为中文，否则侧边栏将显示英文目录名。
