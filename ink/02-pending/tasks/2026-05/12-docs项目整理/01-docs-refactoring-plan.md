# 文档重构整理计划

## 1. 目标
优化 `clients/docs` 文档结构，提升可读性和规范性。

## 2. 核心调整项

### 2.1 导航栏调整
- **组件指南** -> 重命名为 **开发指南**。

### 2.2 目录显示中文化 (通过 Front Matter `title`)
保持物理目录名为英文 (kebab-case)，但通过 `index.md` 的 `title` 属性实现侧边栏中文显示。

| 路径 | 原英文/显示 | 目标中文显示 |
| :--- | :--- | :--- |
| `guide/data` | Data | **数据存储** |
| `guide/features` | Features | **业务功能** |
| `guide/frontend` | Frontend | **前端开发** |
| `guide/infrastructure` | Infrastructure | **基础设施** |
| `architecture` | Architecture | **架构设计** |
| `ops` | Ops | **运维手册** |

### 2.3 移除序号前缀
遵循规范，移除物理文件/目录名的序号前缀，改用 Front Matter 的 `order` 字段控制排序。

**Architecture 模块:**
- `data-access/01-architecture` -> `data-access/architecture`
- `data-access/02-data-permission` -> `data-access/data-permission`
- `data-access/03-seed-data` -> `data-access/seed-data`
- `data-access/04-migration` -> `data-access/migration`
- `data-access/06-read-write-splitting` -> `data-access/read-write-splitting`
- `data-access/07-multi-database` -> `data-access/multi-database`

**Ops 模块:**
- `01-deployment` -> `deployment`
- `02-hub-https` -> `hub-https`
- `03-troubleshooting` -> `troubleshooting`
    - `01-启动失败` -> `startup-failure` (需修正中文目录名)
    - `02-访问异常` -> `access-issue` (需修正中文目录名)
    - `03-性能异常` -> `performance-issue` (需修正中文目录名)

**Guide 模块:**
- 检查并移除如 `01-dev-guide.md` 等文件的前缀。

## 3. 执行步骤
1.  **创建计划文档**: 本文档。
2.  **更新 `config.mjs`**: 修改导航名称及硬编码的链接。
3.  **重命名目录/文件**: 使用脚本或命令批量重命名，移除序号并修正中文目录名。
4.  **更新 Front Matter**: 遍历相关 `index.md` 和文档，确保 `title` 为中文，`order` 正确设置。
5.  **验证**: 确保 VitePress 构建无误。
