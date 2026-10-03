---
title: 域与模块裁剪约定
order: 70
lastUpdated: true
---

# 域与模块裁剪约定

> 适用：neat 底座（.NET 8 + Vue 3）｜目的：让"白名单式模板裁剪"长期可靠

本约定规定**业务域在代码库中如何摆放、跨域如何解耦、中央引用如何标记**，使 `scripts/template/prune_template.py` 能把 `KEEP_DOMAINS` 之外的一切裁干净，并保证剪裁产物**开箱即编译**。核心思想一句话：**每个域自带边界，每个引用可定位，任何跨域耦合都要经得起"删掉一个域"的验证。**

> **一句话结论**：一次干净的裁剪只依赖三条硬约束——**域按目录摆放**、**中央引用按域标记**、**跨域只走抽象不直接引用**。破坏任一条，剪裁产物就会出现断编译残留；2026-10 的首次真剪裁暴露的 6 类问题，全部源于这三条被破坏（见 §8）。

---

## 1. 为什么是"约定"而非"清单" (Why Convention)

底座交付靠裁剪：把垂直业务域删掉，只保留 `KEEP_DOMAINS` 里的系统内核。两种做法：

- **黑名单（旧）**：维护一张"要删哪些域"的清单。新增业务时**忘了加就泄漏进模板**（fail-unsafe）。
- **白名单（本约定）**：只列"要保留的核心域"，其余**默认裁掉**（fail-safe）。新增业务天然被排除。

白名单成立的前提是：**脚本能靠"位置 + 标记"自动判断一个域该不该留、并清理它的中央引用**。这正是下面五条约定要保证的。

---

## 2. 约定一：统一域目录（物理边界） (Uniform Per-Domain Folders)

每个业务域 `{D}` 在每一层用**同名文件夹**，让脚本"遍历每层的每个子文件夹"即可判定去留：

```text
server/src/Domain/Entities/{D}
server/src/Domain/Dtos/{D}
server/src/Domain/Enums/{D}
server/src/Domain/Profiles/{D}
server/src/Contracts/{D}
server/src/Services/{D}
server/src/Web/Controllers/{D}
server/src/Services/Shared/BackgroundJobs/Jobs/{D}   （仅当该域有周期/后台作业时）
clients/admin/src/pages/{kebab}           （前端页面，kebab-case）
```

- **域的唯一判定源是 `server/src/Domain/Entities/{D}`**：一个域必须在此拥有实体目录，否则脚本不会把它的其它层目录当成"这个域的一部分"。
- **非域的基础目录**（永远保留、不参与"按域"判定）：`Domain/Abstractions`、`Services/Foundation`、`Contracts/Foundation`、`Web/Areas/Dev`（脚手架）等。
- **业务闭环不得散落在非域目录**：若某业务能力（如支付执行链路）没有独立域名、却又有自己的 Service/Controller 目录，脚本既不会自动裁它、它又会依赖其它域。这类目录必须收敛成正式域，或显式登记进脚本的丢弃清单。

### 2.1 现状待归一项 (Known Deviation)

`server/src/Domain/OAuth/`（QQ/WeChat 平台配置类）与 `server/src/Domain/Payment/`（支付宝/微信/余额支付报文与配置）目前平级放在 `Domain/` 顶层，不属 `{D}` 形态：

- `Domain/OAuth/{QQ,WeChat}`：`OAuth` 是保留域，其实体已归一为 `Domain/Entities/OAuth`，因此这里属"保留域下的 provider 配置"，**建议**再收拢为 `Domain/Entities/OAuth/Providers/`。
- `Domain/Payment/{Alipay,WeChat,Balance}`：支付执行链路已从公开内核剔除（脚本按目录丢弃），这部分随之退出模板；主项目中是否归一为 `Domain/Entities/Payment/` 属待定项。

---

## 3. 约定二：中央引用必须按域标记 (Self-Describing References)

域的代码删掉后，仍被少数**中央/共享文件**引用就会断编译。约定下列位置**必须**按域标记，脚本据此精确清理：

- `DataAccess/Database/AppDbContext.cs`：每域的 `DbSet` 用 `#region ({D})` 包裹。
- 四个 `GlobalUsings.cs`（`Contracts`、`DataAccess`、`Services`、`Web`）：每域的 `global using` 用一行 `// Module: {D}` 起头。
- `Web/Extensions/DatabaseExtensions.cs`：每域的 Seeder 注册用 `#region ({D})` 包裹。
- `DataAccess/Seeders/System/MenuSeeder.cs`：每域的菜单聚合调用用 `#region ({D})` 包裹。
- `Services/BackgroundJobs/Scheduling/HangfireJobRegistrar.cs`：每域的 `using` 用 `// Module: {D}` 起头，周期作业注册用 `#region ({D})` 包裹。
- **任意共享文件**：只要一段代码只服务于某个域（一段查询分支、一个导航属性、一个接口方法），就用 `#region ({D})` 包住。

两条清理规则的分工：

- **`#region ({D})`**：块内一切（含 using、注册、属性、分支）在剪裁时整体消失。
- **`// Module: {D}`**：标记行与**其后紧跟的 `using` 行**一起消失。用于**命名空间段与域名不一致**的情形——例如 Article 域的作业类放在 `Services.Shared.BackgroundJobs.Jobs.Content`，光靠 `using Services.*.Content` 的字符串规则扫不出来，必须靠标记。

---

## 4. 约定三：跨域只走抽象，不直接引用 (Cross-Domain Via Abstraction)

> **要点**：这是首次真剪裁暴露的最大一类问题，也是唯一一条**必须靠架构而非标记**解决的约定。

- **内核域**（`KEEP_DOMAINS`：`System` / `Manager` / `OAuth` / `Notification` / `OpenApi`）**严禁**直接引用业务域的实体、DTO、枚举、权限常量与服务接口。
- 内核需要业务能力时，在 **Contracts 定义扩展点接口**（放内核侧目录，如 `Contracts/OAuth/`、`Contracts/System/`），由业务域提供实现：
  - 内核侧注入 **`IEnumerable<{扩展点}>`** 再用 `FirstOrDefault()` 取实现，**未接入实现时自动降级**。注意：可空注入（`{扩展点}?`）在 DI 容器里会直接抛异常，**必须用集合注入**。
  - 实现类放业务域目录下、类名以 `Service` 结尾，随域一起被裁掉。
- **已有范例**（可作为新扩展点的模板）：

| 扩展点 | 内核侧 | 业务侧实现 |
| :-- | :-- | :-- |
| `IOAuthAccountProvisioner` | `OAuth` 只负责拿 OpenId | `MemberAccountProvisionService` 负责开户 |
| `IChannelMenuProvisioner` | 内核只管频道本身 | `ArticleChannelMenuProvisionService` 负责内容菜单同步 |

- **反例（本轮已修）**：`WeChatAuthService` 直接构造 `MembersEditDto` 调 `IMemberService`；`SiteChannelService` 直接引用 `Permissions.Article.*` 与内容菜单模板。
- **允许的引用方向**：内核域之间可以互相引用；业务域可以引用内核；**内核引用业务域永远不允许**。

---

## 5. 约定四：注册优先"约定式"，避免中央登记 (Convention Over Registration)

能用扫描/约定注册的，就不要在中央文件里逐条登记——删文件即自动适配、零残留：

- **控制器**：MVC 自动发现，放对目录即可，无需注册。
- **服务**：类名以 `Service` 结尾，被 `AddProjectServices` 程序集扫描自动按接口注册。
- **AutoMapper**：`Profile` 类被 `AddAutoMapper` 程序集扫描自动发现。
- **实体配置**：实现 `IEntityTypeConfiguration`，被 `AppDbContext.OnModelCreating` 的 `ApplyConfigurationsFromAssembly` 自动加载。
- **例外**：只有一域独有的、非 `*Service` 命名的依赖才建**专属模块扩展** `Web/Extensions/{D}Extensions.cs` + `Add{D}Module()`，并按约定二在 `Program.cs` 单行登记（裁剪时删扩展文件 + 删该行）。

---

## 6. 约定五：前端裁剪天然安全 (Frontend)

- **页面**：放 `clients/admin/src/pages/{kebab}`；路由由后端菜单驱动，删页面文件夹不影响构建。
- **菜单**：由后端 `MenuSeeder` 驱动；删除域的菜单在组件缺失时优雅跳过，不报错、不白屏。
- **API 封装**：手写封装放 `clients/admin/src/api/{d}.js`；删除前先确认没有被其它文件静态 `import`。
- **生成物**：`clients/admin/src/api/generated/**` 是 OpenAPI 生成物，页面不直接 import，裁剪时无需处理；改动接口模型后重新执行 `cd clients/admin && pnpm gen:system` 即可（需后端在跑）。

---

## 7. 与裁剪脚本的关系 (Relation to Prune Script)

`scripts/template/prune_template.py` 的实际动作顺序：

1. **发现域**：扫描 `Domain/Entities` 下的子目录得到全部域；**删除集 = 域 − `KEEP_DOMAINS`**（fail-safe）。
2. **删域**：各层域目录 + 前端页面 + 后台作业目录 + 专属丢弃清单（孤儿实体、业务闭环目录、实体根下的业务文档等）。
3. **清中央引用**：`AppDbContext` 的 region/using、四个 `GlobalUsings` 段、`Program.cs` 单行、`{D}Extensions.cs`。
4. **二次清扫**：按域命名的散落文件（`*ModuleConfiguration.cs`、`MenuSeeder.{D}.cs`、`Permissions.{D}.cs` 等）、按域 `#region`、`// Module: {D}` 标记、散落的 `using`、已丢弃种子的引用行。
5. **重建库基线**：清空**剪裁产物**的 `Migrations/` 并重新生成单一 `InitialCreate`（`main` 的历史迁移完全不动）。
6. **收尾校验**：`dotnet build` + `cd clients/admin && pnpm build` 双绿，任一失败即报错退出，便于按报错补标记后重跑（脚本幂等）。

**因此：新增一个垂直域，只要遵守 §2/§3/§4 摆放，就自动可裁、无需改脚本。**

---

## 8. 剪裁红线与典型失败模式 (Red Lines & Failure Modes)

> **要点**：以下 6 条来自 2026-10 首次真剪裁的实测结果，每一条都曾导致剪裁产物断编译。

- **内核引用业务域权限常量**：如内核 `SiteChannelService` 用 `Permissions.Article.*`。治法：抽成扩展点（约定三）。
- **内核引用业务域实体/DTO**：如 `OAuth` 直接构造 `MembersEditDto`、系统控制器读 `MemberConfig`。治法：抽成扩展点，或把该概念改造成中性内核语义（如"账户注册设置"）。
- **业务闭环散落在非域目录**：如 `Services/Payment`、`Controllers/Payment` 依赖订单域。治法：要么按 `{D}` 成域，要么显式登记进脚本丢弃清单。
- **命名空间段与域名不一致**：如 Article 域的作业放在 `Jobs.Content`。治法：加 `// Module: {D}` 标记（约定二）。
- **散落文件放在域目录之外**：如域根下的业务说明文档、`Domain/Dtos/Config/{D}Config.cs`。治法：跟随域目录，或登记进丢弃清单。
- **共享文件里按域分支**：如共享控制器里的域专属接口、内核实体上的业务域导航属性。治法：`#region ({D})` 标记。

---

## 9. 检查清单（新增业务域时）(New-Domain Checklist)

- [ ] 各层用同名文件夹，且 `Domain/Entities/{D}` 存在（域的唯一判定源）
- [ ] 实体遵守《实体与数据建模规范》（基类、字段命名、枚举、表名）
- [ ] 服务类名以 `Service` 结尾、Profile 用 AutoMapper 约定、实体配置用 `IEntityTypeConfiguration`
- [ ] `AppDbContext` 的 DbSet 包进 `#region ({D})`
- [ ] 四个 `GlobalUsings` 用 `// Module: {D}` 段
- [ ] `DatabaseExtensions` 的 Seeder 注册、`MenuSeeder` 的菜单聚合调用包进 `#region ({D})`
- [ ] 与内核的交互只通过 Contracts 扩展点，不做直接引用
- [ ] 有专属非扫描依赖才建 `{D}Extensions.cs` + `Add{D}Module()`，并在 `Program.cs` 单行登记
- [ ] 前端页面放 `clients/admin/src/pages/{kebab}`
- [ ] 提交前跑 `python scripts/template/prune_template.py --dry-run`（仅在 `template-prune` 分支真跑），确认本域出现在删除集、且没有意外的"将修改"文件

---

**结论**：本约定把"裁剪"从"维护会过时的删除清单"升级为"遵守摆放 + 标记即可被自动识别"。`KEEP_DOMAINS` 定义底座边界，§2–§6 保证任意域能被脚本干净地纳入或剔除，"一键裁剪、零手工修改、编译双绿"由此长期成立；§4 的跨域抽象约定是新增的一条硬约束，任何绕过它的耦合都会在下一次裁剪时暴露。

**状态**：已按 2026-10 首次真剪裁结果修订，配套《实体与数据建模规范》；`Domain/OAuth`、`Domain/Payment` 的目录现状列为待归一项。
