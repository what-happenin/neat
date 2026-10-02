---
title: 域与模块裁剪约定
order: 70
lastUpdated: true
---

# 域与模块裁剪约定

> 适用：neat 底座（.NET 8 + Vue 3 monorepo）｜目的：让"白名单式模板裁剪"长期可靠

本约定规定**业务域在代码库中应如何摆放**。遵守它，新增一个业务域就能被裁剪脚本**自动识别、自动纳入或自动排除**，无需每次改脚本；破坏它，裁剪会留下断编译的残留或漏删业务代码。核心思想一句话：**每个域自带边界、每个引用可定位**。

---

## 1. 为什么是"约定"而非"清单" (Why Convention)

底座交付靠裁剪：把垂直业务域删掉，只保留 `KEEP_DOMAINS` 白名单里的核心。两种做法：

- **黑名单（旧）**：维护一张"要删哪些域"的清单。新增业务时**忘了加就泄漏进模板**（fail-unsafe）。
- **白名单（本约定）**：只列"要保留的核心域"，其余**默认裁掉**（fail-safe）。新增业务天然被排除。

白名单成立的前提是：**脚本能靠"位置 + 标记"自动判断一个域该不该留、并清理它的中央引用**。这正是下面四条约定要保证的。

---

## 2. 约定一：统一域目录（物理边界） (Uniform Per-Domain Folders)

每个业务域 `{D}` 在每一层用**同名文件夹**，让脚本"遍历每层的每个子文件夹"即可判定去留：

```text
server/Domain/Entities/{D}
server/Domain/Dtos/{D}
server/Domain/Enums/{D}
server/Domain/Profiles/{D}
server/Contracts/{D}
server/Services/{D}
server/Web/Controllers/{D}
server/Services/BackgroundJobs/Jobs/{D}   （仅当该域有周期/后台作业时）
clients/admin/src/pages/{kebab}           （前端页面，kebab-case）
```

- **非域的基础目录**（永远保留、不参与"按域"判定）：`Domain/Abstractions`、`Services/Foundation`、`Contracts/Foundation`、`Web/Areas/Dev`（脚手架）等。
- **反例（待归一）**：`Domain/OAuth`、`Domain/Payment` 目前按渠道/provider 平级放在 `Domain/` 顶层，与本约定不一致。它们是保留域、暂不影响当前裁剪正确性，但属**未来归一**对象（建议在 VS2022 用重命名空间统一为 `Domain/Entities/{D}` 等）。

---

## 3. 约定二：中央引用要"可定位"（自描述标记） (Self-Describing References)

域的代码删掉后，仍被少数**中央文件**引用会断编译。约定这些引用必须**按域加标记**，脚本才能精确清理：

| 中央文件 | 标记要求 | 示例 |
| :-- | :-- | :-- |
| `DataAccess/Database/AppDbContext.cs` | 每域的 `DbSet` 用 `#region …({D})` 包裹 | `#region 测评模块 (Testing)` … `#endregion` |
| `Services/GlobalUsings.cs`、`Web/GlobalUsings.cs` | 每域的 `global using` 用一行 `// Module: {D}` 起头 | `// Module: Testing` 下的两行 |
| `Web/Program.cs` | 若域有专属注册，收敛为一个 `builder.Services.Add{D}Module();` 单独一行 | `AddDataOrgModule()` |

规则：**一个域的所有中央引用要么按 `{D}` 命名、要么包在 `#region`/`// Module: {D}` 里**。脚本删域时据此清理；新增域遵守即可自动被处理。

---

## 4. 约定三：注册优先"约定式"，避免中央登记 (Convention Over Registration)

能用扫描/约定注册的，就不要在中央文件里逐条登记——删文件即自动适配、零残留：

- **控制器**：MVC 自动发现，放对目录即可，无需注册。
- **服务**：类名以 `Service` 结尾，被 `AddProjectServices` 程序集扫描自动注册（`Assembly.Load("Services")`）。
- **AutoMapper**：`Profile` 类被 `AddAutoMapper` 程序集扫描自动发现。
- **实体配置**：实现 `IEntityTypeConfiguration`，被 `AppDbContext.OnModelCreating` 的 `ApplyConfigurationsFromAssembly` 自动加载。
- **例外**：只有一域独有的、非 `*Service` 命名的依赖（如 DataOrg 的 Processor/Loader/Orchestrator）才建**专属模块扩展** `Web/Extensions/{D}Extensions.cs` + `Add{D}Module()`，并按约定二在 Program.cs 单行登记（裁剪时删扩展文件 + 删该行）。

> **切勿**：让"底座核心域 / 通用业务域"**反向依赖**"垂直业务域"。跨域强耦合会破坏裁剪（属《禁改红线》与架构原则范畴）。若通用层需调用某垂直能力，走接口或事件总线解耦。

---

## 5. 约定四：前端裁剪天然安全 (Frontend)

- **页面**：放 `clients/admin/src/pages/{kebab}`；`stores/permission.js` 用 `import.meta.glob('../pages/**/*.vue')` 编译期通配——删页面文件夹不影响构建。
- **菜单**：由后端 `MenuSeeder` 驱动动态路由；删除域的菜单在组件缺失时**被 `console.warn` 优雅跳过**，不报错、不白屏（清理对应菜单数据是可选卫生项，非编译必需）。
- **API 封装**：`clients/admin/src/api/{d}.js`；删除前先确认没有被其它文件静态 `import`。

---

## 6. 与裁剪脚本的关系 (Relation to Prune Script)

`scripts/template/prune_template.py` 按本约定工作：

1. 读 `KEEP_DOMAINS` 白名单；扫描 §2 各层目录，**凡不在白名单的域文件夹 → 删除**。
2. 按 §3 的标记，清理 `AppDbContext` region/using、`GlobalUsings` Module 段、专属 `{D}Extensions.cs` 与 `Program.cs` 单行。
3. 跑 `dotnet build` + `pnpm build` **自动校验**，红则报错退出。

**因此：新增一个垂直域，只要遵守 §2/§3/§4 摆放，就自动可裁、无需改脚本。** 反之，不守约定的域（如现状的 `Domain/OAuth`）需要脚本特殊处理或人工清理——尽量避免。

---

## 7. 检查清单（新增业务域时）(New-Domain Checklist)

- [ ] 后端各层用同名文件夹：`Domain/{Entities,Dtos,Enums,Profiles}/{D}`、`Contracts/{D}`、`Services/{D}`、`Web/Controllers/{D}`
- [ ] 服务类名以 `Service` 结尾、Profile 用 AutoMapper 约定、实体配置用 `IEntityTypeConfiguration`
- [ ] `AppDbContext` 的 DbSet 包进 `#region …({D})`
- [ ] `GlobalUsings` 用 `// Module: {D}` 段
- [ ] 有专属非扫描依赖才建 `{D}Extensions.cs` + `Add{D}Module()`，Program.cs 单行登记
- [ ] 前端页面放 `clients/admin/src/pages/{kebab}`
- [ ] 不引入"保留域 → 本域"的反向依赖

---

**结论**：本约定把"裁剪"从"维护会过时的删除清单"升级为"遵守摆放 + 标记即可被自动识别"。白名单 `KEEP_DOMAINS` 定义底座边界，§2–§5 保证任意域可被脚本干净地纳入或剔除——这是"一键裁剪、零手工修改、编译双绿"能长期成立的地基。

**状态**：本文为 neat 域/模块裁剪约定，与《项目模板化实施手册(SOP)》配套。尚未据此改动代码；`Domain/OAuth`、`Domain/Payment` 的现状不一致列为待归一项。
