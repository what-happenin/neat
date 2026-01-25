---
title: 分布式业务ID (Snowflake) 集成规范
order: 1
lastUpdated: true
---

# 分布式业务ID (Snowflake) 集成规范

## 1. 概述 (Overview)

### 1.1 背景
在分布式系统及高安全性要求的业务场景中，传统的数据库自增 ID (Auto Increment) 存在以下劣势：
*   **安全性低**：ID 连续，容易被猜测出业务量（如订单数、用户数）。
*   **扩展性差**：分库分表时 ID 极易冲突，数据迁移困难。
*   **依赖性强**：强依赖数据库生成，无法在入库前预先获取 ID。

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
*   **算法库**：使用 `IdGen` (稳定、高性能的 C# 雪花算法实现)。
*   **生成器**：`Common.Infrastructure.Id.Snowflake` 静态类。
    *   *设计决策*：保持静态调用，无需依赖注入 (DI)，确保在任何层（Model, Service, Infra）均可极速获取。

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

### 2.3 生成机制
利用 **EF Core Interceptor (拦截器)** 在数据写入数据库前自动赋值。
*   **切入点**：`AuditInterceptor` 或新增 `SnowflakeInterceptor`。
*   **逻辑**：在 `SavingChanges` 阶段，扫描所有状态为 `Added` 且实现了 `IBusinessSnowflakeId` 的实体，若 `SnowId` 为空，则自动生成。

---

## 3. 开发规范 (Standard)

### 3.1 实体定义 (Entity)
**原则**：按需接入。只有核心业务表才需要雪花 ID。

**✅ 推荐场景**：
*   核心业务对象（课程、试卷、题目、订单、支付记录）。
*   需要对外暴露 URL 的资源（如 `/course/{snowId}`）。
*   涉及数据导入导出的表（SnowId 可作为跨环境的唯一识别码）。

**❌ 不推荐场景**：
*   配置表、字典表（数据量小，ID 不敏感）。
*   多对多关联表（Mapping Tables）。
*   日志表、流水表（通常不需要对外查询）。

**代码示例**：
```csharp
[Table("biz_courses")]
public class Course : AuditedEntity, IBusinessSnowflakeId
{
    // 物理主键 (由基类继承)
    // public long Id { get; set; }

    // 业务主键 (手动添加)
    [Comment("业务唯一ID")]
    public long SnowId { get; set; }

    public string Title { get; set; }
}
```

### 3.2 数据传输对象 (DTO)
**⚠️ 关键注意**：前端 JavaScript 的 `Number` 类型最大安全整数 (`2^53 - 1`) 小于 C# 的 `long` (`2^63 - 1`)。
**直接传输 `long` 类型的 SnowId 会导致前端精度丢失（最后几位变 0）！**

**规范**：
1.  **API 输出 (Response)**：后端需将 `SnowId` 序列化为 `string` 传输给前端。
    *   *方案 A (推荐)*：DTO 中定义为 `string` 类型。
    *   *方案 B*：DTO 保持 `long`，配置 `System.Text.Json` 或 `Newtonsoft` 全局转换规则 (`[JsonConverter(typeof(StringConverter))]`)。
2.  **API 输入 (Request)**：前端传字符串，后端 DTO 接收 `long` (框架会自动转换) 或 `string`。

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
*   新表：直接添加 `SnowId` 列，建立 **唯一索引 (Unique Index)** 以加速查询。
    *   `builder.Entity<Course>().HasIndex(x => x.SnowId).IsUnique();`
*   旧表改造：
    1.  添加 `SnowId` 列 (nullable 或 default 0)。
    2.  编写 SQL 脚本为历史数据补充生成 SnowId。
    3.  改为非空并添加唯一索引。

---

## 4. 常见问题 (FAQ)

### Q1: 为什么不直接用 SnowId 替换 Id 做物理主键？
*   **性能考量**：雪花 ID 是非连续的（虽然趋势有序），在大数据量写入时，可能导致数据库页分裂（Page Splits），影响插入性能。传统的自增 ID (`int`/`long`) 在 B+ 树索引维护上效率最高。
*   **存储考量**：自增 ID 通常占用空间更小，作为外键时也能减少索引体积。
*   **灵活性**：保留自增 ID 可以在不影响业务（SnowId 不变）的情况下，方便地进行数据库重构（如重置自增 ID）。

### Q2: 既然有了 Id，为什么导入导出要用 SnowId？
*   **环境冲突**：开发环境的 `Id=100` 可能是“Java课程”，生产环境的 `Id=100` 可能是“C#课程”。自增 ID 是环境相关的。
*   **唯一性**：SnowId 是全球唯一的。在 Excel 导入导出时，通过 SnowId 匹配可以确保存储的是同一条数据，无论在哪个数据库环境。

### Q3: 机器 ID (WorkId) 如何配置？
*   当前 `Snowflake.cs` 使用默认配置（WorkId=0）。
*   **单机部署**：无需调整。
*   **集群/多实例部署**：必须为每个服务实例分配不同的 WorkId（0-1023），通常通过环境变量或 Redis 动态分配，否则会产生 ID 冲突。

---

## 5. 实施清单 (Checklist)

1.  [x] **引入依赖**: `IdGen` 库 (已完成).
2.  [x] **工具类**: `Snowflake.cs` 封装 (已完成).
3.  [ ] **接口定义**: 创建 `IBusinessSnowflakeId` 接口.
4.  [ ] **拦截器升级**: 修改 `AuditInterceptor` 或创建新拦截器，实现 `IBusinessSnowflakeId` 的自动赋值逻辑.
5.  [ ] **实体改造**: 识别核心业务实体，添加 `SnowId` 属性并实现接口.
6.  [ ] **数据库迁移**: 生成并执行 Migration，更新数据库结构.
