---
title: 数据权限架构设计方案
---

# 数据权限架构设计方案

## 1. 设计目标

针对 **10人左右研发团队** 的规模，以及 **教学/考试/多租户** 的业务场景，本方案旨在提供一个 **轻量级、非侵入、高复用** 的数据权限架构。

*   **轻量级**: 避免复杂的动态规则引擎，使用经典的 **RBAC + 数据范围策略**。
*   **非侵入**: 业务开发人员只需关注业务逻辑，数据过滤由底层框架自动完成。
*   **可复用**: 核心逻辑封装在 `AppDbContext` 和 `BaseService` 中，可移植到其他 .NET 项目。
*   **高扩展**: 预留策略接口和多对多关系表，从容应对“跨班级教学”、“临时授权”等复杂场景，杜绝硬编码。

---

## 2. 核心模型设计

### 2.1 组织架构模型 (SysOrg) - *单表统一设计*

**设计决策**：采用 **“单表 + 类型字段”** 的方式存储学校、校区、部门、班级等所有组织形态。
**理由**：
1.  **统一过滤**：数据权限只认 `OrgId`，不关心它是学校还是班级，代码处理逻辑完全一致，避免了 `SchoolId`, `ClassId` 满天飞。
2.  **树形遍历**：继承自 `CategoryEntity<long>`，天然复用其树形结构能力。通过 `Path` 字段（如 `/1/5/12/`）实现高效的子树查询，支持“查询某节点下所有子节点数据”（如：校长看全校）。
3.  **适应性**：字段冗余（如 Type）成本极低，但带来的架构简洁性价值极高。

```csharp
/// <summary>
/// 组织架构表
/// </summary>
[Table("SysOrg")]
[Comment("组织架构表")]
[Index(nameof(Type))]
[Index(nameof(Code))]
public class SysOrg : CategoryEntity<long>
{
    // 注意：继承自 CategoryEntity<long>，已包含以下核心字段：
    // Id (long): 主键
    // Name (string): 组织名称
    // Code (string): 组织编码 (唯一标识)
    // ParentId (long?): 父节点ID
    // Path (string): 路径 (如: /1/5/12/) - 替代 Ancestors，标准化树形查询
    // Level (int): 层级
    // SortOrder (int): 排序
    // IsActive (bool): 状态
    // Description (string): 描述
    // Icon, Cover: 图标/封面 (可选用于校徽/班徽)

    // 核心扩展点：区分组织类型
    public OrgType Type { get; set; } 

    /// <summary>
    /// 负责人 (冗余字段，便于显示)
    /// 复杂场景可关联 SysUserOrg 表
    /// </summary>
    [StringLength(50)]
    [Comment("负责人姓名")]
    public string? Leader { get; set; }

    /// <summary>
    /// 联系电话
    /// </summary>
    [StringLength(20)]
    [Comment("联系电话")]
    public string? Phone { get; set; }
    
    /// <summary>
    /// 详细地址
    /// </summary>
    [StringLength(200)]
    [Comment("详细地址")]
    public string? Address { get; set; }
}

/// <summary>
/// 组织类型枚举
/// </summary>
public enum OrgType
{
    /// <summary>
    /// 学校 (包含校区/分校)
    /// </summary>
    [Display(Name = "学校")]
    School = 1,

    /// <summary>
    /// 班级 (最小教学单元)
    /// </summary>
    [Display(Name = "班级")]
    Class = 2
}
```

### 2.2 用户与权限扩展

#### A. 用户表 (ApplicationUser)
支持“主归属” + “扩展归属”的设计。

```csharp
public class ApplicationUser : IdentityUser<int>
{
    // ... 现有字段
    
    public int? OrgId { get; set; } // [主归属] 组织ID (如：所在班级、所属教研室)
}
```

#### B. 角色表 (ApplicationRole)
将“能看多少数据”的策略绑定在角色上。

```csharp
public class ApplicationRole : IdentityRole<int>
{
    // ... 现有字段
    
    // 数据范围策略
    // 1=全部数据 (All)
    // 2=本部门及以下 (OrgAndChild)
    // 3=本部门 (OrgOnly)
    // 4=仅本人 (Self)
    // 5=自定义/跨部门 (Custom) -> 需配合 SysUserOrg 表
    public DataScopeType DataScope { get; set; } 
}
```

#### C. 跨部门关联表 (SysUserOrg) - *标准多对多扩展*
**场景**：老师A是“三年级2班”的班主任（主OrgId），同时兼任“三年级3班”的数学课（副OrgId）。
**解决**：当 `DataScope = Custom` 时，权限系统会自动查询此表，获取该用户所有可访问的 `OrgId` 列表。

```csharp
public class SysUserOrg
{
    public int UserId { get; set; }
    public int OrgId { get; set; }
}
```

---

## 3. 核心难点解析：它是如何工作的？

很多开发者觉得数据权限“抽象”，是因为看不见 SQL 是怎么生成的。这里为你拆解：

### 3.1 传统写法 vs. 本方案写法

*   **传统写法 (硬编码 - 容易凉)**：
    ```csharp
    // 每次写查询都要手动加一堆 if-else，漏一个就出事故
    public List<Student> GetStudents() {
        var query = db.Students.AsQueryable();
        if (user.Role == "Teacher") {
            query = query.Where(x => x.ClassId == user.ClassId);
        } else if (user.Role == "Headmaster") {
            // ...
        }
        return query.ToList();
    }
    ```

*   **本方案写法 (清爽 - 扩展性强)**：
    ```csharp
    // 业务代码完全不关心权限，只管查数据
    public List<Student> GetStudents() {
        // EF Core 底层会自动把上面的 if-else 逻辑“注入”到生成的 SQL 中
        return db.Students.ToList(); 
    }
    ```

### 3.2 注入原理 (AppDbContext)

我们在 `AppDbContext` 中定义了一个“隐形的过滤器”。当 EF 生成 SQL 时，它会**强制**在 `WHERE` 子句后面追加一段逻辑：

```sql
-- 最终生成的 SQL 伪代码
SELECT * FROM Students 
WHERE IsDeleted = 0 
  AND (
      @IsSuperAdmin = 1                   -- 如果是超管，直接通过
      OR CreateId = @CurrentUserId        -- 或者：是自己的数据
      OR OrgId = @CurrentOrgId            -- 或者：是本班的数据
      OR OrgId IN (101, 102)              -- 或者：在多对多授权列表中 (扩展点!)
  )
```

**扩展性体现**：如果未来requirements变了，比如加了“按行政区划查看”，我们只需要修改 `AppDbContext` 这一处的过滤规则，全系统所有查询**自动生效**。

---

## 4. 技术实现与扩展接口

### 4.1 数据权限上下文 (DataScopeContext)

这是连接“用户登录信息”和“数据库查询”的桥梁。支持携带复杂的多对多组织信息。

```csharp
public class DataScopeContext
{
    public int UserId;
    public bool IsSuperAdmin;
    
    // 核心扩展：不仅仅是一个 OrgId，而是一个列表
    // 简单场景：List里只有主OrgId
    // 复杂场景：List里包含 主OrgId + 兼职OrgId + 临时授权OrgId
    public List<int> AllowedOrgIds { get; set; } = new(); 
    
    public DataScopeType ScopeType; 
}
```

### 4.2 过滤器逻辑升级 (AppDbContext)

修改 `SetDataScopeFilter`，支持 `IN` 操作，完美解决跨部门requirements。

```csharp
// 伪代码：在 OnModelCreating 中配置
modelBuilder.Entity<TEntity>().HasQueryFilter(e =>
    // 1. 超管无敌
    BypassQueryFilters || IsSuperAdmin 
    
    // 2. 策略：全部
    || ScopeType == DataScopeType.All
    
    // 3. 策略：仅自己 (最基础)
    || (ScopeType == DataScopeType.Self && e.CreateId == CurrentUserId)
    
    // 4. 策略：组织范围 (包含 本部门、本部门及以下、自定义跨部门)
    // 这里的 AllowedOrgIds 是关键，它在中间件层计算好了
    // 如果是“本部门”，AllowedOrgIds = [User.OrgId]
    // 如果是“跨部门”，AllowedOrgIds = [User.OrgId, Class2, Class3...]
    || (
        (ScopeType == DataScopeType.OrgOnly || ScopeType == DataScopeType.Custom) 
        && AllowedOrgIds.Contains(e.OrgId)
       )
);
```

---

## 5. 实施路线图 (渐进式)

我们不需要一步登天，可以分三步走，每一步都是可用的，且为下一步打基础。

### 第一阶段：地基 (V1 - Current)
*   **目标**：把 `IDataScoped` (CreateId) 用起来，确保“个人只能看个人”。
*   **动作**：
    1.  确认所有业务表继承 `IDataScoped`。
    2.  `AppDbContext` 开启 `CreateId == CurrentUserId` 过滤。

### 第二阶段：组织互通 (V2 - Recommended)
*   **目标**：引入 `SysOrg`，实现“班主任看本班”、“校长看全校”。
*   **动作**：
    1.  创建 `SysOrg` 表 (带 Type 字段)。
    2.  User 表加 `OrgId`。
    3.  `AppDbContext` 开启 `AllowedOrgIds.Contains(e.OrgId)` 过滤。
    4.  初期 `AllowedOrgIds` 只存用户的主 `OrgId`。

### 第三阶段：复杂矩阵 (V3 - Future)
*   **目标**：支持“兼职老师”、“跨校区协作”。
*   **动作**：
    1.  创建 `SysUserOrg` 表。
    2.  修改中间件逻辑：填充 `AllowedOrgIds` 时，把 `SysUserOrg` 里的 ID 也加进去。
    3.  **代码零修改**：因为 V2 阶段的过滤器已经是基于 `AllowedOrgIds.Contains` 了，底层逻辑完全不用动！

## 6. 总结

*   **关于扩展性**：通过 `AllowedOrgIds` 列表和 `DataScopeType` 枚举，我们把变化的逻辑（如何计算允许的ID列表）从数据库层上浮到了服务层/中间件层。数据库层保持稳定（只认 ID 列表），服务层可以随意变动规则（查表、查缓存、调接口），这就是高扩展性的保证。
*   **关于组织表**：单表 + Type 是小团队最佳实践，避免了多表 Join 的性能损耗和开发复杂度。
*   **关于跨部门**：标准的多对多表 `SysUserOrg` 是正解，配合 V2 阶段的 `List.Contains` 过滤器，可以无缝支持。
