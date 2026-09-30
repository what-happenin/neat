---
title: Neat 后端注释与可读性规范
lastUpdated: 2026-09-30
tags: [neat, 编码规范, 注释, 可读性, 命名, dotnet8]
summary: "Neat server 底座的代码级可维护性规范：注释分层、文件/函数红线、命名口径、债务可见（TODO/Obsolete）、查询校验与塑形约定，以及 Code Review 检查项。目标是让代码『读得懂、改得动、不踩坑』，与《可维护性与可读性优化建议》配套落地。"
---

# Neat 后端注释与可读性规范

本规范面向 `server/` 全部 .NET 8 项目，把《Neat 后端底座可维护性与可读性优化建议》的结论固化为团队约定。原则一句话：**注释解释"为什么"，命名与结构承担"是什么"，债务必须可见**。新增/修改代码一律遵循；存量代码在触碰时顺手对齐（boy-scout rule），不做无回归保障的大范围批量重写。

## 1. 注释分层 (Comment Layering)

- **公共 API 必须有 XML 文档注释**：Core 基础设施、Contracts 接口、Repository/BaseService 的公开成员，写 `<summary>`；有参数/返回值补 `<param>`/`<returns>`；设计意图、并发/事务/缓存等关键约束写 `<remarks>`。
- **业务实现只在"非显而易见的决策点"写行内注释**，回答"为什么这么做、有什么坑、边界是什么"。
- **禁止复述式注释**：不写与代码同义、甚至误导的注释（典型反例：在纯 LINQ 查询上标 `//连接数据库`、在 `SaveChanges` 上标 `//保存`）。这类注释一律删除。
- **正例**：`ArticleService.UpdateClickAsync` 用 `Entry.State=Unchanged` + `Property.IsModified` 只更新单列——注释要说明"为何这样能避免加载整行、不覆盖其他字段"，而不是"设置修改状态"。

## 2. 文件与函数红线 (Size Limits)

- **单文件**：目标 200–400 行，硬上限 800；超限按职责拆分（协作类 / `partial` / DTO 按 Add·Update·List·Detail 分文件）。
- **单函数**：< 50 行；**嵌套** < 4 层；超限先抽私有方法或提前 return。
- `#region` 用于组织阅读顺序，**不得用来掩盖巨类**（region 内仍受行数红线约束）。

## 3. 命名口径 (Naming)

- **唯一真理源 = 文件夹/领域名**：程序集 `Product`、缓存 `InstanceName`、配置注释等一律与文件夹名（Core/Domain/DataAccess/Contracts/Services/Web）对齐；清理 `edua`/`DataOrg`/`Common`/`Model`/`DBFactory`/`IServices` 等旧名残留。
- **通用约定**：接口 `I` 前缀；异步方法 `Async` 后缀；私有字段 `_camelCase`；常量 `PascalCase`。
- **数据库名/连接串**属高风险迁移，单独专项评估，不随命名清理强改。

## 4. 债务可见 (Visible Debt)

- **TODO 必带上下文**：`// TODO(负责人, yyyy-MM-dd): 做什么 / 为什么没做`，或建对应 issue；禁止裸 `TODO`/`暂时`/`hack`。
- **未实现的能力要"显式失败"**：占位实现不得静默返回"看似成功"的空结果（反例：PDF 导出返回占位文本）。应抛 `NotSupportedException` 或在工厂白名单中不注册，让调用方明确知道不支持。
- **`[Obsolete]` 必须给替代方案且限期清理**；不要用关闭 `CS0618` 来"眼不见为净"。若某 API 是团队公认的正式入口，则不应标 `Obsolete`（避免"废弃标记与真实用法自相矛盾"）。
  - 现状约定：`BaseService` 上标注 `[Obsolete]` 的泛型转发方法，是**面向 Service 子类的内部指引**（提示新代码直接用 `_repository.*`）；外部调用方走 `IBaseService` 接口不受影响。此为有意保留，非矛盾。

## 5. 查询校验与塑形约定 (Query Validation & Shaping)

- **字段/排序校验统一走 `IsPropertyExists<T>()`**（`Core/Extensions/MethodExtensions.cs`）：该方法**内部已按逗号拆分并逐字段 `TrimStart('-')`**，天然支持 `SortId,-Id` 这类多字段降序。
- **因此外层的 `.Replace("-","")` / `.TrimStart('-')` 均为冗余**（属性名不含中划线，二者行为等价）。**新代码直接写 `orderBy.IsPropertyExists<T>()`，不要再加外层归一**。
- **存量**：当前控制器混用 `.Replace("-","")` 与 `.TrimStart('-')`（19+ 文件），属**装饰性不一致、非 Bug**；随重构分批去除外层归一即可，**不做无测试保障的一次性盲改**。
- 响应塑形统一用 `ShapeData(fields)`；分页信息统一走 `x-pagination` 响应头。

## 6. Code Review 检查项 (Checklist)

- [ ] 公共成员有 XML 注释？有无复述式/误导式注释需删除？
- [ ] 文件 ≤ 800 行、函数 ≤ 50 行、嵌套 < 4 层？
- [ ] 命名对齐文件夹口径、无旧名残留？
- [ ] TODO 带负责人+期限？未实现能力是否显式失败而非静默返回？
- [ ] 查询校验直接用 `IsPropertyExists<T>()`（无冗余外层归一）？
- [ ] 是否绕过 `AuditInterceptor`/数据权限基座？（对照《禁改红线》）

---

**状态**：本规范自 2026-09-30 起作为 Neat server 的代码级可维护性基线，配合《可维护性与可读性优化-实施清单》推进；存量代码遵循 boy-scout rule 逐步对齐，高风险结构性重构（抽象下沉、巨型文件拆分）待测试网落地后进行。
