---
title: 实体与数据建模规范
order: 60
lastUpdated: true
---

# 实体与数据建模规范

> 适用：neat 底座（.NET 8 + EF Core）｜目的：让实体建模不再返祖、让库基线始终可重建

这份规范规定 **实体类应该长什么样**：继承哪个基类、字段怎么命名、状态用什么类型、枚举放哪里、表名如何映射、迁移怎么产生。它既是代码质量约定，也是《域与模块裁剪约定》的配套——因为实体层一旦"返祖"（手写审计字段、用 `byte` 当布尔、用 `int` 当状态），既污染公开模板，又会在剪裁与迁移重建时制造额外风险。

> **一句话结论**：**审计字段一律交给基类，排序统一 `SortOrder`，布尔就用 `bool`，状态一律枚举，跨域导航必须标记。** 违反任何一条，都要在下一个实体的评审里被打回。

---

## 1. 基类选择 (Base Entities)

所有实体继承 `server/src/Domain/Abstractions/Entities` 下的基类，**不再手写主键与审计字段**：

| 基类 | 追加提供的字段 | 适用场景 |
| :-- | :-- | :-- |
| `Entity<TKey>` | `Id`（自增主键） | 纯字典/无审计需求的表 |
| `AuditableEntity<TKey>` | `CreatedTime`/`CreatedBy`/`CreateId`/`ModifiedTime`/`ModifiedBy`/`OrgId` | 配置型、主数据表（默认选择） |
| `FullAuditableEntity<TKey>` | 上者 + `IsDeleted`/`DeletedTime`（软删除） | 需要软删除的业务表 |
| `CategoryEntity<TKey>` | `FullAuditableEntity` + `Name`/`Code`/`Description`/`ParentId`/`Level`/`Path`/`Icon`/`Cover`/`IsActive`/`SortOrder`/`ExtendedProperties` | 树形分类/菜单/组织 |

约定：

- **主键类型写在泛型参数上**（`AuditableEntity<int>`、`CategoryEntity<long>`），不再依赖"默认 long"的印象。新建实体**默认用 `int`**；仅在预计数据量或既有外部标识需要时用 `long`。
- **`CategoryEntity` 自带 `SortOrder` 与 `Name`**：树形实体不要再声明 `Title`/`SortId` 之类的同义字段。
- **`FullAuditableEntity` 带全局软删除过滤器**：查询"已删除"数据必须显式 `IgnoreQueryFilters()`。
- 无状态字段的纯关联表（如用户-组织多对多）可用 `[PrimaryKey(...)]` 的裸实体，不强求继承。

---

## 2. 字段命名禁则 (Forbidden Field Names)

下列写法一律禁止，出现即视为历史遗留未清理：

- **禁止手写审计字段**：`AddBy`、`AddTime`、`CreateTime`、`UpdateTime`、`UpdateBy`、`EditBy` —— 全部由基类提供（`CreatedBy`/`CreatedTime`/`ModifiedBy`/`ModifiedTime`）。
- **禁止 `SortId`**：统一为 `SortOrder`（与 `CategoryEntity.SortOrder` 对齐）。
- **禁止用 `byte`/`int` 当布尔**：`byte IsComment`、`int IsRecom` 之类一律改为 `bool`，命名用 `Is`/`Has`/`Can` 前缀。
- **禁止裸数字状态**：`byte Status = 0`、`int Type = 1` 一律改为枚举。
- **禁止历史缩写**：`Crod`（备案号）之类转为可读英文（如 `IcpRecord`）；域名相关字段统一 `IcpRecord` / `WebIcpRecord`。
- **禁止在实体上直接挂业务域导航**：如内核实体上的 `Members? Member`。跨域导航必须用 `#region ({D})` 包住（见《域与模块裁剪约定》§3），随域一起被裁掉。

---

## 3. 状态与布尔 (Status & Boolean)

- **可启停的配置型实体统一用 `EnableStatus`**（`Domain/Enums/System/CommonEnums.cs`，`Enabled = 0` / `Disabled = 1`），落地为 `tinyint`，前端开关沿用 0/1 语义。
- 具有领域含义的状态（订单、任务、通知等）用**各自域的专用枚举**，不复用 `EnableStatus`。
- 布尔字段默认值必须显式写（`= false`），避免依赖约定。

---

## 4. 枚举 (Enums)

- **位置**：`server/src/Domain/Enums/{D}/{名称}Enums.cs`；跨域通用的枚举放内核域的 `Domain/Enums/System/`。
- **注解**：每个成员带 `[Description("中文名")]` 与 `[EnumMeta(TagType = "success|warning|info|danger")]`（`Core.Attributes`），供前端按标签色渲染。
- **取值显式赋值**，不依赖默认递增；留出扩展间隙（如 `10/20/100`），并把语义写进注释。
- **底层类型按需显式声明**：状态类用 `: byte`（落库 `tinyint`）；组合权限用 `[Flags]`。
- **不要用 `static class` + 字符串常量代替枚举**——它不会进 OpenAPI，前端也拿不到标签色。

```csharp
public enum EnableStatus : byte
{
    [Description("启用")]
    [EnumMeta(TagType = "success")]
    Enabled = 0,

    [Description("关闭")]
    [EnumMeta(TagType = "danger")]
    Disabled = 1
}
```

---

## 5. 表名、索引与配置类 (Mapping)

- **表名显式指定**：在 `DataAccess/Configurations/{D}ModuleConfiguration.cs` 里用 `builder.ToTable("Xxx")` 写死，采用**单数 PascalCase**（现状：`Site`、`Channel`、`Payment`、`ManagerMenu`、`OAuthProvider`）。表名不随实体类名漂移，改类名不等于改表名。
- **索引优先用实体特性**：`[Index(nameof(X))]`、`[Comment("...")]`、`[Display(Name = "...")]` 与 `[StringLength(n)]` 必须成组写全，`Comment` 会落成数据库注释。
- **配置类按域分文件**：`{D}ModuleConfiguration.cs` 实现该域全部 `IEntityTypeConfiguration<T>`，被 `ApplyConfigurationsFromAssembly` 自动加载，**不需要在任何地方登记**。
- **域内表命名不要带域前缀**：`OAuthProvider` 而不是 `SiteOAuthProvider`——历史前缀是裁剪与语义切割的负担来源之一。

---

## 6. 迁移 (Migrations)

- **新增迁移**：`dotnet ef migrations add <Name> --project server/src/DataAccess --startup-project server/src/Web --context AppDbContext`。
- **禁止手改已提交的历史迁移**；需要修正就追加新迁移。
- **基线重置只发生在剪裁产物**：`prune_template.py` 会清空 Template 的 `Migrations/` 并重建单一 `InitialCreate`，`main` 的历史迁移不受影响。因此**主项目不要为了"让模板干净"而删历史迁移**。
- 改动模型后必须确保主项目能编译，否则剪裁产物重建基线会直接失败（脚本会以此报错退出）。

---

## 7. 检查清单（新增/改造实体时）(Entity Checklist)

- [ ] 继承正确的基类，主键类型显式写在泛型参数上
- [ ] 没有任何手写审计字段（`AddBy`/`AddTime`/`SortId`/`Crod`）
- [ ] 布尔字段是 `bool`，状态字段是枚举且带 `[Description]` + `[EnumMeta]`
- [ ] 枚举放在 `Domain/Enums/{D}/`，取值显式赋值
- [ ] `[Comment]`/`[Display]`/`[StringLength]`/`[Index]` 写全
- [ ] 表名在 `{D}ModuleConfiguration` 中显式指定，且不带域前缀
- [ ] 跨域导航属性已用 `#region ({D})` 包住
- [ ] DTO 与前端字段同步（`sortOrder`/`createdTime`/`enabled` 等命名一致）
- [ ] 生成迁移后，主项目 `dotnet build` 通过

---

**结论**：实体是"纯净度"的最底层载体——审计、排序、布尔、状态、命名这五件事只要按本规范落地，公开模板就不会再出现"一眼就是历史项目"的字段，剪裁与迁移重建也会保持零意外。

**状态**：本规范为《域与模块裁剪约定》的配套文档，与该约定同步维护。
