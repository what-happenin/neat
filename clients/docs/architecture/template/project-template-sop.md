---
title: 项目模板化实施手册 (SOP)
order: 2
lastUpdated: true
---

# 项目模板化实施手册 (SOP)

> **版本**: V3.0（白名单·保留式）
> **核心理念**: Neat 是唯一的"活体"项目，Template 只是它在特定阶段的"精简快照"。
> **适用场景**: 将 Neat 沉淀为个人/团队的基础开发底座，用于快速启动新项目（Personal Asset Reuse）。

---

## 一、方案总览 (Overview)

不长期维护一个独立的 `neat-template` 分支，而是采用**"快照裁剪法"**：从主项目一次性裁出纯净底座，强推到模板仓库。

### 1.1 为什么这样做

- **低维护成本**：只维护 Neat 一个项目，不做双向同步。
- **高纯净度**：每次模板都基于最新架构，且**默认拒绝**未列入白名单的业务。
- **自动化 + 自校验**：Python 脚本删除 + 清理残留 + **内置编译校验**，一条命令出双绿快照。

### 1.2 角色定义

| 仓库/分支 | 角色 | 是否日常开发 |
| :-- | :-- | :-- |
| **Neat（develop/main）** | 主力活体项目 | ✅ 是（核心资产） |
| **template-prune** | 临时裁剪分支，出快照后即删 | ❌ 否 |
| **neat-template**（`gitee.com/allenhong/neat-template`） | 只读快照，新项目 Clone 源 | ❌ 否 |

---

## 二、裁剪策略：白名单保留式 (Retention = Whitelist)

**只定义"保留哪些核心域"，其余一律裁掉。** 好处：将来新增业务域**默认被排除**，不会泄漏进模板（fail-safe）。

- **保留白名单 `KEEP_DOMAINS`**（只保留系统/权限内核）：

    ```text
    系统/权限内核:  System, Manager, OAuth, Notification, OpenApi
    基础设施(非域):  Core, DataAccess, Domain.Abstractions, Contracts.Foundation, Services.Shared.Foundation, Web(Areas/Dev 脚手架)
    ```

- **删除集 = 全部业务域 − `KEEP_DOMAINS`**（当前 = `Apply`、`Article`、`DataOrg`、`Learning`、`Member`、`Order`、`Testing`）。
- **保留域内的进一步剔除**：站点内容（`Sites`/`SiteDomains`/`SiteChannels`/`SiteChannelFields`/`SiteMenus`/`SitePayments`）虽落在 `System` 内部，但整条链路（实体/DTO/契约/服务/控制器/种子/管理端页面）不进入公开模板，见脚本的 `EXTRA_DROP_DIRS` / `EXTRA_DROP_FILES`。
- **发布范围以产物实际内容为准**：不采信任何文档声明。脚本的 `ARTIFACT_EXCLUDE_DIRS` 定义"无论是否被别的规则命中都不属于公开模板"的目录（当前为用户端 `clients/web`），`clients/` 下只允许出现 `admin` 与 `docs`。
- 域的摆放须遵守《[域与模块裁剪约定](../standards/domain-module-convention.md)》：每域每层同名文件夹 + 中央引用带 `#region ({D})`/`// Module: {D}` 标记，脚本才能自动清理。

---

## 三、标准操作流程 (SOP)

当 Neat 的基础架构有重大更新、或当前版本适合作为新项目起点时执行。

### Step 1：准备（在 Neat 仓库）

```bash
git checkout develop          # 或 main：确认基线干净、能正常编译
git pull
git switch -c template-prune  # 临时裁剪分支（护栏要求当前分支必须是它）
```

### Step 2：预览将删/将改清单（dry-run）

脚本位于 `scripts/template/prune_template.py`（白名单驱动，见 §6）。先 dry-run，**不实际改动**：

```bash
python scripts/template/prune_template.py --dry-run
```

dry-run 会先做**目录结构自检**（`verify_layout`）：结构锚点对不上会直接报错退出，而不是"跑完了却什么都没删"。请核对：

- "扫描到的域"与"删除集"是否符合预期（删除集应等于全部业务域）
- "将移出公开模板"是否包含用户端 `clients/web`
- "将替换为产物版本"是否列出了需要换形态的文件（README / 工作台）

### Step 3：执行裁剪 + 自动清理 + 构建校验

```bash
python scripts/template/prune_template.py
```

脚本会自动完成：

1. **结构自检**（`verify_layout`）：结构锚点缺失立即中止（这是防止"静默不删"的护栏）；
2. 删除未保留域的各层文件夹；
3. 清理中央引用（5 类残留）：
   - `DataAccess/Database/AppDbContext.cs`：删该域的 `using` + `#region ({D})` DbSet 块；
   - `Services/GlobalUsings.cs`、`Web/GlobalUsings.cs`：删 `// Module: {D}` 段；
   - `Web/Extensions/{D}Extensions.cs`：删整文件（如 DataOrg）；
   - `Web/Program.cs`：删 `builder.Services.Add{D}Module();` 一行。
4. **产物边界处置**：删除 `ARTIFACT_EXCLUDE_DIRS`（用户端 `clients/web`）与 `ARTIFACT_DROP_FILES`（产物中已无消费方的文件）；
5. **替换产物变体**：按 `ARTIFACT_VARIANTS` 把 `README`、工作台换成交付形态（缺变体文件即中止）；
6. **产物边界校验**（`report_artifact`）：`clients/` 下出现允许清单外的目录即判定失败；
7. 重建迁移基线（清空历史迁移，按剪裁后模型重建 `InitialCreate`）；
8. 自动跑 `dotnet build server/Neat.sln -c Release` 与 `cd clients/admin && pnpm build`，**红则打印错误并中止、绿则报告可发布**。

> ⚠️ **执行前请停止本机的开发服务器与编辑器进程**：Windows 下被占用的目录无法删除，
> 脚本会明确报出失败的路径并中止（退出码 6），不会留下"看起来跑完了"的半剪裁产物。

> 若校验报红：多为跨模块组件引用等"需人判断"的残留，按报错逐个处理后重跑脚本（幂等）。目标是把残留收敛到脚本可自动处理，逼近"零手工修改"。

### Step 4：生成并推送模板快照

```bash
git add -A
git commit -m "chore: prune business modules for template snapshot v0.0.7"
git remote add template https://gitee.com/allenhong/neat-template.git   # 初次才需要
git push template template-prune:main --force
```

### Step 5：打标签并善后

```bash
git tag v0.0.7-template            # 或先切回 develop 基线再打，按需
git checkout develop
git branch -D template-prune       # 删除临时分支，人工确认：千万别合并回主干/develop！
```

---

## 四、如何使用模板 (How to Use)

```bash
git clone https://gitee.com/allenhong/neat-template.git MyNewProject
```

1. **重命名**：全局替换解决方案名（`Neat` → `MyProject`），改 `server/src/Web/appsettings.json` 连接串。
2. **初始化**：`cd clients/admin && pnpm install` → `dotnet restore` → `dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext`（生成纯净系统表）。
3. **开发**：在此之上加新业务域（遵守裁剪约定，将来也能被干净移除）。

---

## 五、维护策略 (Evolution)

- **单向流动**：永远不在 `neat-template` 里修 Bug；有 Bug 改 Neat 主项目，择机重跑本 SOP 发布新快照。
- **版本**：给模板打 tag（如 `v0.0.7-template`），与主干 tag 对齐，便于回溯。
- **边界即文档**：`KEEP_DOMAINS` 清单就是"底座的正式定义"，改它 = 改底座边界，需在 CHANGELOG 记一笔。

---

## 六、脚本与残留（实现细节）

裁剪脚本的完整设计（`KEEP_DOMAINS` 驱动、分支护栏、幂等、UTF-8、构建校验）见 `scripts/template/prune_template.py` 头部。

脚本 V5.0 起有两条约定，改动脚本前务必了解：

- **【路径配置区】**：全部路径常量集中在脚本顶部单一配置区，其余清单由其派生。目录结构发生变化时（例如后续的目录重构或控制器分域调整），**只改这一区**；改完先跑 `--dry-run`，`verify_layout` 会指出还有哪些锚点对不上。任何路径都不能散落在处理函数里。
- **产物变体文件**：主项目与产物形态不同的文件，用 `scripts/template/variants/` 下的变体文件表达（当前为 `README.md` 与工作台 `center.vue`），由 `ARTIFACT_VARIANTS` 声明。行级清扫只适合"删整行"，需要改变内容结构的一律用变体文件，不要在脚本里做行级拼装。

---

**结论**：本 SOP 从 V2.0 的"黑名单删业务 + 手工修残留"升级为 V3.0 的"**白名单保留核心 + 脚本自动清理 + 内置构建校验**"，路径全部对齐现行布局（`server/src/Web`/`server/src/Domain`/`server/src/DataAccess`/`clients/admin`/`cd clients/admin && pnpm build`），目标是"一条命令、零手工修改、编译双绿"的模板快照。

**状态**：本手册已更新为白名单口径；实施前请先读《域与模块裁剪约定》，并确认目录结构已稳定。
