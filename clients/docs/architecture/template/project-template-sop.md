---
title: 📦 项目模板化实施手册 (SOP)
order: 2
lastUpdated: true
---

# 📦 项目模板化实施手册 (SOP)

> **版本**: V2.0 (Script-Enhanced)
> **核心理念**: Neat 是唯一的“活体”项目，Template 只是它在特定阶段的“精简快照”。
> **适用场景**: 将 Neat 沉淀为个人/团队的基础开发底座，用于快速启动新项目 (Personal Asset Reuse)。

---

## 一、方案总览 (Overview)

我们不维护一个长期存在的 `Neat-Template` 仓库或分支，而是采用**“快照裁剪法”**。

### 1.1 为什么这样做？
*   **低维护成本**：你只需要维护 Neat 一个项目，不需要在新旧项目间双向同步代码。
*   **高纯净度**：每次生成的模板都是基于最新的架构，且剔除了过时的业务逻辑。
*   **自动化辅助**：使用 Python 脚本辅助清理，减少人工误删风险。

### 1.2 角色定义
| 仓库/分支 | 角色 | 说明 | 是否日常开发 |
| :--- | :--- | :--- | :--- |
| **Neat (Main)** | 主力项目 | 包含所有业务、实验性功能、完整架构 | ✅ 是 (核心资产) |
| **template-prune** | 临时修剪分支 | 仅用于删除业务代码，生成模板后即丢弃 | ❌ 否 |
| **NeatTemplates** | 模板仓库 | 仅存放生成的快照代码，作为新项目的 Clone 源 | ❌ 否 (只读) |

---

## 二、标准操作流程 (SOP)

当 Neat 的基础架构（如 Auth, Job, Ops）有重大更新，或你觉得当前版本非常适合作为新项目起点时，执行此流程。

### Step 1: 准备工作 (在 Neat 仓库)
确保主分支代码干净且能正常运行。
```bash
# 1. 切换到主分支并拉取最新
git checkout main
git pull

# 2. 创建临时修剪分支 (遵循全小写规范)
git checkout -b template-prune
```

### Step 2: 执行“自动化裁剪” (Auto Pruning)
我们使用预置的 Python 脚本来删除特定业务逻辑，只保留通用基础设施。

#### 2.1 裁剪策略 (Retention Policy)
*   **保留 (Keep)**:
    *   基础底座: `System`, `Manager`, `OAuth`, `Member`, `Payment`
    *   通用业务: `Article` (CMS/文章), `Order` (基础订单/DTCMS), `Apply` (报名/广告)
*   **删除 (Delete)**:
    *   垂直业务: `DataOrg` (数据整理), `Learning` (在线教育), `Testing` (考试题库)

#### 2.2 运行脚本
脚本位于: `docs/02-pending/tasks/05-项目模版化方案/prune_template.py`

```bash
# 在项目根目录下运行 (确保已安装 Python)
python docs/02-pending/tasks/05-项目模版化方案/prune_template.py
```
> **注意**: 脚本会要求输入 `yes` 确认。

### Step 3: 手动修复与验证 (Manual Fixes)
脚本只负责删除文件，你需要手动修复因删除文件导致的编译errors。

1.  **修复 DbContext**:
    *   打开 `server/Model/AppDbContext.cs`。
    *   删除已删实体对应的 `public DbSet<xxx> xxxs { get; set; }`。
2.  **修复服务注册**:
    *   打开 `server/API/Program.cs`。
    *   删除报错的 `AddScoped<IxxxService, xxxService>()`。
3.  **修复 AutoMapper**:
    *   检查 `server/Model/Profiles/`，确认业务 Profile 是否已由脚本删除，若有残留手动删除。
4.  **修复前端路由**:
    *   检查 `admin/src/router/index.js` 或 `config.js`，确保没有 import 已删除的路由模块。
5.  **编译验证**:
    ```bash
    # 后端
    cd server
    dotnet build

    # 前端
    cd ../admin
    npm run build
    ```
    *确保无报错后再进行下一步。*

### Step 4: 生成模板快照
```bash
# 1. 提交裁剪后的代码
git add .
git commit -m "chore: prune business modules for template snapshot"

# 2. 推送到模板仓库 (初次需要添加 remote)
# 模板仓库地址: https://gitee.com/allenhong/neat-template.git
git remote add template https://gitee.com/allenhong/neat-template.git

# 3. 强制推送到模板仓库的 main 分支
git push template template-prune:main --force
```

### Step 5: 善后
```bash
# 回到 Neat 主分支
git checkout main

# 删除临时分支 (这个人工手动删除！！  千万别合并回 main!)
git branch -D template-prune
```

---

## 三、如何使用模板 (How to Use)

当你（或你的团队）需要开启一个新项目（例如：接了一个外包，或开发一个新的 SaaS）时：

1.  **Clone 模板**:
    ```bash
    git clone https://gitee.com/allenhong/neat-template.git MyNewProject
    ```
2.  **重命名 (Rename)**:
    *   使用 IDE 或脚本全局替换解决方案名称（如 `Neat` -> `MyProject`）。
    *   修改 `appsettings.json` 中的数据库连接字符串。
3.  **初始化**:
    *   `dotnet restore`
    *   `dotnet ef database update` (生成纯净的系统表)
4.  **开发**:
    *   在此基础上开发新的业务模块。

---

## 四、维护策略 (Evolution)

*   **单向流动**: 永远不要在 `NeatTemplates` 中修 Bug。
*   **Bug 修复**: 如果在模板中发现了 Bug，去 `Neat` 主项目中修复，然后择机重新执行一次 SOP 发布新版模板。
*   **版本控制**: 建议给 `NeatTemplates` 打 Tag，例如 `v2026.01-cms-edition`，方便回溯。
