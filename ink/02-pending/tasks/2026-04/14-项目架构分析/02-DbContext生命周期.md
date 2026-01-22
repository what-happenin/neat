# 架构决策报告：DbContext 生命周期重构方案

> **Status**: Approved (Implemented)  
> **Author**: AI Architect  
> **Date**: 2026-04-14 (Updated 2026-01-23)  
> **Priority**: P0 (Critical) - **COMPLETED**

## 1. 核心结论 (Executive Summary)

**结论**：**必须重构，且越早越好。**

当前项目中使用的 `IDbContextFactory` + `using var context = ...` 模式（Context-Per-Method）是 **ASP.NET Core Web 应用中的反模式**。它虽然源自某些老旧框架（如 DTCMS）为了兼容非依赖注入环境或极端的读写分离场景而设计，但在现代 ASP.NET Core 体系下，这种写法会导致 **事务失效、实体追踪断裂、性能下降** 等严重问题。

对于小团队而言，**彻底重构** 是唯一的正确选择。
*   **成本**: 主要是机械性的代码替换（Refactoring），技术难度低，工作量中等（约 1-2 人天）。
*   **收益**: 获得标准的事务支持（Unit of Work）、自动的变更追踪、更简洁的代码、以及符合主流开发习惯的体验。
*   **风险**: 重构过程需注意所有 Service 的构造函数签名变更，但通过编译器检查很容易发现遗漏。

---

## 2. 深度解析：为什么这是“隐形炸弹”？

### 2.1 事务一致性失效 (Transaction Failure)

EF Core 的事务是基于 `DbContext` 实例的。同一个 Context 内的操作默认在一个隐式事务中（或通过 `BeginTransaction` 显式开启）。

**现状代码**：
```csharp
// Service A
public void CreateOrder() {
    using var ctx1 = factory.Create(); // Context实例 #1
    ctx1.Orders.Add(order);
    ctx1.SaveChanges();
    
    _inventoryService.DeductStock(); // 调用 Service B
}

// Service B
public void DeductStock() {
    using var ctx2 = factory.Create(); // Context实例 #2
    ctx2.Stock.Update(stock);
    ctx2.SaveChanges();
}
```

**后果**：
如果 `DeductStock` 成功，但随后的代码报错抛出异常，`ctx2` 的提交**无法回滚**！因为 `ctx1` 和 `ctx2` 是两个独立的数据库连接，互不感知。
这就导致了典型的“钱扣了，订单没生成”的数据不一致灾难。

### 2.2 实体追踪断裂 (Tracking Issues)

**现状代码**：
```csharp
var user = await _userService.GetById(1); // Context #1 创建，查询完后 Context #1 销毁
// user 此时是 Detached 状态

user.Name = "New Name";
await _userService.Update(user); // Context #2 创建
```

**后果**：
在 `Update` 方法中，Context #2 根本不知道 `user` 是谁，因为它是从已销毁的 Context #1 中来的。你必须手动 `Attach(user)` 并设置状态，极易导致 `InvalidOperationException: The instance of entity type cannot be tracked...` 错误。

---

## 3. 架构方案：回归标准 (The Standard Way)

我们采用 ASP.NET Core 官方推荐的 **Scoped Lifetime** 模式。
即：**一次 HTTP 请求，共用一个 DbContext 实例**。

### 3.1 改造后的模式

**DI 容器**：
```csharp
// Program.cs / DatabaseExtensions.cs
// 保持现状，默认就是 Scoped
services.AddDbContext<AppDbContext>(); 
```

**BaseService**：
```csharp
public class BaseService
{
    // 直接注入 Scoped Context
    protected readonly AppDbContext _context; 

    public BaseService(AppDbContext context)
    {
        _context = context;
    }
    
    // 废弃 ExecuteReadAsync / ExecuteWriteAsync
    // 直接暴露 Context 给子类使用
}
```

**业务 Service**：
```csharp
public class ManagerService : BaseService, IManagerService
{
    public ManagerService(AppDbContext context, ...) : base(context) 
    {
    }

    public void DoSomething()
    {
        // 直接使用 _context
        // 不需要 using，不需要 Create
        _context.Managers.Add(xxx);
        _context.SaveChanges();
    }
}
```

---

## 4. 重构实施路线图 (Step-by-Step Guide)

这是一场“外科手术”，建议按以下步骤进行：

### 第一步：改造 `BaseService` (核心)

修改 `Services/System/BaseService.cs`：
1.  构造函数从 `BaseService(IDbContextFactory factory, ...)` 改为 `BaseService(AppDbContext context, ...)`。
2.  删除 `_contextFactory` 字段。
3.  保留 `QueryAsync` 等辅助方法，但内部实现改为直接使用 `_context`。

```csharp
// 改造前
protected async Task<TResult> ExecuteReadAsync<TResult>(Func<DbContext, Task<TResult>> action)
{
    using var context = _contextFactory.CreateContext(WriteRoRead.Read);
    return await action(context);
}

// 改造后 (过渡方案：为了不修改所有调用 BaseService 方法的代码)
protected async Task<TResult> ExecuteReadAsync<TResult>(Func<DbContext, Task<TResult>> action)
{
    // 直接使用注入的 context，忽略 Read/Write 标记 (对于单库架构)
    return await action(_context); 
}
```

### 第二步：批量替换 Service 构造函数 (繁琐但安全)

这是工作量最大的一步。你需要修改所有继承自 `BaseService` 的类。
可以使用 IDE 的全局替换或正则替换。

**查找**: `(IDbContextFactory) (\w+Factory)`
**替换**: `AppDbContext context` (并修正参数名传递给 base)

例如 `ManagerService.cs`:
```csharp
// Before
public class ManagerService(IDbContextFactory contentFactory, ...) : BaseService(contentFactory, ...)

// After
public class ManagerService(AppDbContext context, ...) : BaseService(context, ...)
```

### 第三步：验证与清理

1.  运行所有单元测试/集成测试。由于集成测试 (`CustomWebApplicationFactory`) 也是基于 Scoped Context 的，这套重构通常会使测试更容易编写。
2.  (可选) 删除 `BaseService` 中的 `ExecuteReadAsync` 包装器，让代码更直观。
3.  在 `DatabaseExtensions.cs` 中移除 `services.AddTransient<IDbContextFactory, DbContextFactory>();` 的注册。

---

## 5. FAQ (常见疑虑)

**Q: 彻底重构成本高吗？**
A: **不高**。虽然涉及的文件多（约 20-30 个 Service 文件），但修改模式非常统一且机械。熟练的开发者配合 IDE 重构工具，半天即可完成代码修改，半天进行回归测试。

**Q: 我们需要读写分离怎么办？**
A: 对于 99% 的中小团队项目，**数据库读写分离是伪需求**。现代数据库单机足以支撑极高的并发。如果确实需要，可以在 `AppDbContext` 内部根据操作类型切换连接字符串，或者在驱动层（如 MySqlConnector）配置 Load Balancing，而**不需要在业务层手动切换 Context**。

**Q: 为什么原来的框架要这么写？**
A: 早期的 .NET Core 迁移阶段，或某些为了兼容 WinForm/WPF 等非 Scoped 环境的框架，会习惯使用 Factory 模式。但在 Web API 场景下，Scoped 是绝对的标准。

## 7. 补充优化建议 (针对小团队的实战指南)

基于对 `BaseService` 和 `ManagerService` 等核心代码的深度分析，除了生命周期重构外，以下优化建议能显著提升开发效率和代码质量，且不会引入过度设计：

### 7.1 彻底清理 BaseService (减负) [已完成]

目前的 `BaseService` 承担了太多“旧时代的包袱”。
*   **移除 `WriteRoRead` 枚举**：既然决定不做代码级读写分离，这个枚举就是干扰项，直接删除。
*   **移除 `ExecuteRead/WriteAsync`**：这两个包装器方法在 Scoped 模式下毫无意义，直接删除，让代码更直观。
*   **简化 Generic CRUD**：保留 `QueryAsync` 等快捷方法作为“语法糖”是 OK 的，但必须确保它们直接使用注入的 `_context`。

### 7.2 修复 Identity 与业务数据的事务割裂 (高危)

在 `ManagerService.AddAsync` 和 `ImportAsync` 中存在一个隐蔽的 **数据一致性 Bug**：
*   **现象**：先调用 `_userManager.CreateAsync` (提交事务1)，再调用 `_context.SaveChanges` (提交事务2)。
*   **后果**：如果第二步报错（如 Manager 表字段校验失败），用户账号已经创建成功，但没有对应的管理员信息。这会产生“僵尸账号”。
*   **解决**：重构为 Scoped 模式后，`AppDbContext` 和 `UserManager` 共享同一个数据库连接。你可以使用 `using var trans = _context.Database.BeginTransaction()` 将两步操作包裹在一个物理事务中。

### 7.3 拥抱 EF Core 新特性 (批量操作)

在 `ManagerService.UpdateStatusBatchAsync` 中，目前的写法是：
1.  查出所有 User
2.  内存循环修改 Status
3.  SaveChanges

这在数据量大时性能极差。建议使用 EF Core 7+ 引入的 `ExecuteUpdateAsync`：
```csharp
await _context.Users
    .Where(u => ids.Contains(u.Id))
    .ExecuteUpdateAsync(s => s.SetProperty(u => u.Status, status));
```
**收益**：一条 SQL 完成更新，无需加载数据到内存，性能提升 10 倍以上。

### 7.4 关于 AutoMapper 的最佳实践

项目中已经使用了 `ProjectTo` (在 `GetAllForExportAsync` 中)，这是**极佳的实践**！
*   **保持**：继续在“读操作”中使用 `ProjectTo` 将 Entity 直接投影为 DTO。
*   **避免**：不要在 Service 内部手动 `new DTO { ... }`，除非逻辑非常特殊。

### 7.6 警惕 MemoryCache 的反射实现 (潜在炸弹) [已完成]

`InMemoryCacheService` 中使用了**反射** (`GetField("_entries")`) 来获取所有缓存 Key，用于支持 `RemovePatternAsync`。
*   **风险**：这是**极度脆弱**的写法。Microsoft 每次更新 .NET 版本（如 .NET 8 -> 9），`MemoryCache` 的内部字段名都可能改变。一旦改变，反射将返回 `null`，导致 `RemovePatternAsync` **静默失败**。
*   **后果**：用户修改数据后，列表页依然显示旧数据（缓存未清除），且没有任何报错。
*   **建议**：
    1.  **短期**：在 `GetCacheKeys` 中增加 `entries == null` 的判断，如果获取失败直接抛出异常，避免静默失败。
    2.  **长期**：自行维护一个 `ConcurrentDictionary<string, bool>` `_allKeys` 集合，在 `SetAsync` 时记录 Key，在 `RemoveAsync` 时移除 Key。不要依赖 `MemoryCache` 的私有字段。

### 7.7 总结：不后悔的架构原则

对于个人开发者或小团队：
1.  **单体优先**：不要搞微服务，不要搞复杂的 CQRS。
2.  **直观优先**：`_context.Orders.Add()` 比 `_repository.Add()` 更直观，更少黑盒。
3.  **强一致性**：业务逻辑必须在同一个 Transaction Scope 内，宁可性能慢一点（数据库锁），也不要数据错乱。


## 8. 最终行动建议 (Call to Action)

**立刻执行重构**。

不要让这个隐患留到业务复杂之后。现在的痛只是“修改构造函数”，留到以后的痛是“生产环境数据不一致无法排查”。


