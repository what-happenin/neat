---
title: 分布式业务ID集成规范
order: 1
lastUpdated: true
---

# 分布式业务ID集成规范

## 1. 概述 (Overview)

### 1.1 背景

在分布式系统及高安全性要求的业务场景中，传统的数据库自增 ID (Auto Increment) 存在以下劣势：

* **安全性低**：ID 连续，容易被猜测出业务量（如订单数、用户数）。
* **扩展性差**：分库分表时 ID 极易冲突，数据迁移困难。
* **依赖性强**：强依赖数据库生成，无法在入库前预先获取 ID。

### 1.2 目标

引入 **雪花算法 (Snowflake)**，为核心业务实体生成 **全局唯一**、**趋势有序** 的 64 位整数 ID。

### 1.3 核心策略：双主键机制 (Dual Key Strategy)

为了兼顾数据库性能与业务灵活性，本项目采用 **“内部主键 + 业务主键”** 的双 ID 策略：

| ID 类型 | 字段名 | 类型 | 用途 | 优势 |
| :--- | :--- | :--- | :--- | :--- |
| **物理主键** | `Id` | `long` / `int` | **数据库内部使用**<br>聚簇索引、外键关联、物理存储 | 写入性能最高，占用空间小，索引碎片少 |
| **业务主键** | `SnowId` | `long` | **外部交互使用**<br>API 参数、前端展示、第三方对接、数据导入导出 | 全局唯一，防爬虫，支持分布式，无需回表查询即可生成 |

---

## 2. 架构设计 (Architecture)

### 2.1 基础组件

* **算法库**：使用 `IdGen` (稳定、高性能的 C# 雪花算法实现，依赖声明见 `server/src/Core/Core.csproj`)。
* **生成器**：`Core.Infrastructure.Id.Snowflake` 静态类（`server/src/Core/Infrastructure/Id/Snowflake.cs`），对外仅暴露 `Snowflake.Next()` 生成 ID。
    * *设计决策*：保持静态调用，无需依赖注入 (DI)，确保在任何层（Model, Service, Infra）均可极速获取。
    * *机器号*：优先读环境变量 `SNOWFLAKE_MACHINE_ID`（0-1023），未设置回退 0（详见 §4 Q3）。

### 2.2 接入方式

采用 **接口标记 (Interface Marker)** 模式。任何需要雪花 ID 的实体，只需实现指定接口，系统将自动注入 ID。

```csharp
/// <summary>
/// 业务雪花ID接口
/// </summary>
public interface IBusinessSnowflakeId
{
    /// <summary>
    /// 业务唯一标识 (雪花ID)
    /// </summary>
    long SnowId { get; set; }
}
```

接口定义位于 `server/src/Domain/Abstractions/Entities/IBusinessSnowflakeId.cs`（`SnowId` 属性自带 `[Comment]` 注解）。

### 2.3 生成机制

利用 **EF Core Interceptor (拦截器)** 在数据写入数据库前自动赋值。

* **切入点**：已落地在 `AuditInterceptor`（`server/src/DataAccess/Interceptors/AuditInterceptor.cs`），与审计字段、数据范围归属（`IDataScoped`）一并处理，**无需单独的 `SnowflakeInterceptor`**。
* **逻辑**：在 `SavingChanges` 阶段，扫描所有状态为 `Added` 且实现了 `IBusinessSnowflakeId` 的实体，若 `SnowId <= 0`，则调用 `Snowflake.Next()` 自动生成。
* **种子数据**：`SeedHelper.Create<T>` 构造种子实体时也会补一次 `SnowId`（`SnowId == 0` 时生成），避免绕过拦截器的场景落空。

---

## 3. 开发规范 (Standard)

### 3.1 实体定义 (Entity)

**原则**：按需接入。只有核心业务表才需要雪花 ID。

**✅ 推荐场景**：

* 核心业务对象（课程、试卷、题目、订单、支付记录）。
* 需要对外暴露 URL 的资源（如 `/course/{snowId}`）。
* 涉及数据导入导出的表（SnowId 可作为跨环境的唯一识别码）。

**❌ 不推荐场景**：

* 配置表、字典表（数据量小，ID 不敏感）。
* 多对多关联表（Mapping Tables）。
* 日志表、流水表（通常不需要对外查询）。

**代码示例**：

```csharp
[Table("biz_courses")]
public class Course : AuditableEntity, IBusinessSnowflakeId
{
    // 物理主键 (由基类继承)
    // public long Id { get; set; }

    // 业务主键 (接口已声明，实现类只需提供属性)
    public long SnowId { get; set; }

    public string Title { get; set; }
}
```

### 3.2 数据传输对象 (DTO)

**⚠️ 关键注意**：前端 JavaScript 的 `Number` 类型最大安全整数 (`2^53 - 1`) 小于 C# 的 `long` (`2^63 - 1`)。
**直接传输 `long` 类型的 SnowId 会导致前端精度丢失（最后几位变 0）！**

**规范**：

1. **API 输出 (Response)**：后端需将 `SnowId` 序列化为 `string` 传输给前端。
    * *方案 A (推荐)*：DTO 中定义为 `string` 类型。
    * *方案 B*：DTO 保持 `long`，配置 `System.Text.Json` 或 `Newtonsoft` 全局转换规则 (`[JsonConverter(typeof(StringConverter))]`)。
2. **API 输入 (Request)**：前端传字符串，后端 DTO 接收 `long` (框架会自动转换) 或 `string`。

> 注：当前框架**未配置**全局 `long → string` 转换器，请优先采用**方案 A**（DTO 显式声明 `string`），避免前端精度丢失。

**DTO 示例**：

```csharp
public class CourseDto
{
    // 输出给前端时，建议转为 string，或确保全局配置了 long->string 转换器
    public string SnowId { get; set; }
    public string Title { get; set; }
}
```

### 3.3 数据库迁移 (Migration)

* 新表：**唯一索引由框架自动生成**——`AppDbContext.GenSnowIdIndex` 在构建模型时扫描所有实现 `IBusinessSnowflakeId` 的实体，自动执行 `HasIndex(nameof(IBusinessSnowflakeId.SnowId)).IsUnique()`。执行 `dotnet ef migrations add` 时索引会一并写入迁移，无需手写。
* 旧表改造：
    1. 添加 `SnowId` 列 (nullable 或 default 0)。
    2. 编写 SQL 脚本为历史数据补充生成 SnowId。
    3. 改为非空（实体实现接口后，唯一索引由框架在模型中自动添加，随下次迁移落库）。

---

## 4. 常见问题 (FAQ)

### Q1: 为什么不直接用 SnowId 替换 Id 做物理主键？

* **性能考量**：雪花 ID 是非连续的（虽然趋势有序），在大数据量写入时，可能导致数据库页分裂（Page Splits），影响插入性能。传统的自增 ID (`int`/`long`) 在 B+ 树索引维护上效率最高。
* **存储考量**：自增 ID 通常占用空间更小，作为外键时也能减少索引体积。
* **灵活性**：保留自增 ID 可以在不影响业务（SnowId 不变）的情况下，方便地进行数据库重构（如重置自增 ID）。

### Q2: 既然有了 Id，为什么导入导出要用 SnowId？

* **环境冲突**：开发环境的 `Id=100` 可能是“Java课程”，生产环境的 `Id=100` 可能是“C#课程”。自增 ID 是环境相关的。
* **唯一性**：SnowId 是全球唯一的。在 Excel 导入导出时，通过 SnowId 匹配可以确保存储的是同一条数据，无论在哪个数据库环境。

### Q3: 机器 ID (WorkId) 如何配置？

* `Snowflake.cs` 优先读取环境变量 `SNOWFLAKE_MACHINE_ID`（取值 0-1023），未设置时回退 0；ID 结构为「41 位时间戳 + 10 位机器号 + 12 位序列号」，纪元起点 `2024-01-01`。
* **单机部署**：无需调整（回退 0 即可）。
* **集群/多实例部署**：必须为每个服务实例设置不同的 `SNOWFLAKE_MACHINE_ID`（0-1023，在部署编排中按实例注入环境变量），否则会产生 ID 冲突。

---

## 5. 实施清单 (Checklist)

1. [x] **引入依赖**: `IdGen` 库（`server/src/Core/Core.csproj`）.
2. [x] **工具类**: `Snowflake.cs` 封装（`Core/Infrastructure/Id/Snowflake.cs`）.
3. [x] **接口定义**: `IBusinessSnowflakeId` 接口（`Domain/Abstractions/Entities/IBusinessSnowflakeId.cs`）.
4. [x] **拦截器升级**: 在 `AuditInterceptor` 中实现 `IBusinessSnowflakeId` 的自动赋值逻辑.
5. [x] **唯一索引**: `AppDbContext.GenSnowIdIndex` 已为所有实现接口的实体自动建唯一索引（无需手写迁移）.
6. [ ] **实体改造**: 识别核心业务实体，添加 `SnowId` 属性并实现接口（**当前尚无业务实体接入，属预留能力**；接入后迁移随 `dotnet ef` 自动生成）.
