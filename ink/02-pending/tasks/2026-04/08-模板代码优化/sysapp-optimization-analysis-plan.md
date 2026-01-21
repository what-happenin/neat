# 系统架构优化方案：事务一致性与 UnitOfWork

**创建日期**: 2026-04-XX
**状态**: 待评审
**目标**: 解决 Service 层跨服务调用时的事务一致性问题，移除 Service 内部的直接写库提交（`SaveAsync`），确保业务操作原子性。

---

## 1. 现状问题分析

当前项目采用 `BaseService` 模式，每个 Service 方法（如 `AddAsync`, `UpdateAsync`）内部独立管理 `DbContext` 生命周期并直接调用 `SaveAsync`。

```csharp
// BaseService.cs 现状
public virtual async Task<T> AddAsync<T>(T t) 
{
    _context = _contextFactory.CreateContext(WriteRoRead.Write); // 创建新连接
    await _context.Set<T>().AddAsync(t);
    await this.SaveAsync(); // 立即提交事务
    return t;
}
```

**存在的问题：**
1.  **事务割裂**：当 Service A 调用 Service B 时，A 和 B 分别创建了独立的 `DbContext` 实例（或连接），导致 B 的操作先提交。如果 A 随后报错，无法回滚 B 的操作。
2.  **原子性丧失**：复杂的业务流程（如“注册用户”同时“发送欢迎消息”并“创建默认账本”）无法在一个数据库事务中完成。
3.  **连接浪费**：一次 HTTP 请求中多次创建和销毁 `DbContext`。

---

## 2. 优化方案：引入 UnitOfWork (工作单元)

我们将引入 `IUnitOfWork` 接口来管理 `DbContext` 的生命周期和事务提交，将“数据操作”与“事务提交”分离。

### 2.1 核心设计

#### (1) 定义 `IUnitOfWork`
```csharp
public interface IUnitOfWork : IDisposable
{
    // 获取当前作用域下的 DbContext
    DbContext Context { get; }
    
    // 显式开启事务（可选，EF Core SaveChanges 默认自带事务，但在多步操作时需要显式开启）
    Task BeginTransactionAsync();
    
    // 提交所有更改
    Task<int> CommitAsync();
    
    // 回滚
    Task RollbackAsync();
}
```

#### (2) 改造 `BaseService`
`BaseService` 不再直接依赖 `IDbContextFactory` 创建新连接，而是依赖 `IUnitOfWork` 获取共享的 Context。

```csharp
public class BaseService(IUnitOfWork unitOfWork) : IBaseService
{
    protected readonly IUnitOfWork _unitOfWork;
    protected DbContext _context => _unitOfWork.Context; // 始终获取当前请求作用域内的 Context

    // 移除 SaveAsync 的自动调用
    public virtual async Task<T> AddAsync<T>(T t) 
    {
        await _context.Set<T>().AddAsync(t);
        // 注意：不再调用 SaveChangesAsync()
        // 由上层（Controller 或 编排服务）统一调用 _unitOfWork.CommitAsync()
        return t;
    }
}
```

### 2.2 事务控制策略

为了保持开发体验并兼容旧代码，建议采用 **AOP (切面编程)** 或 **显式编排** 两种方式。

#### 方案 A：显式编排 (推荐用于复杂业务)
在 Controller 或 独立的 `AppService` (Application Layer) 中控制事务边界。

```csharp
// SysAppController.cs
[HttpPost]
public async Task<IActionResult> CreateComplexApp(ReqDto dto)
{
    // 开启事务（如果需要强一致性）
    // await _unitOfWork.BeginTransactionAsync(); 
    
    try {
        await _sysAppService.AddAsync(dto); // 仅 Add 到内存
        await _logService.AddLogAsync("Created app"); // 仅 Add 到内存
        
        // 统一提交
        await _unitOfWork.CommitAsync(); 
        
        return Ok();
    } catch {
        // await _unitOfWork.RollbackAsync();
        throw;
    }
}
```

#### 方案 B：事务切面 (Attribute) (推荐用于减少样板代码)
利用 ActionFilter 或 Interceptor 自动管理事务。

1.  定义 `[Transactional]` 属性。
2.  Action 开始时：开启事务。
3.  Action 结束无异常时：`CommitAsync`。
4.  Action 异常时：`RollbackAsync`。

```csharp
[HttpPost]
[Transactional] // 自动处理事务提交
public async Task<IActionResult> Add(SysAppReqDto reqDto)
{
    await _sysAppService.AddAsync(reqDto); // Service 内部不 Save
    return Ok(); // Filter 会在 return 后自动 Commit
}
```

---

## 3. 实施步骤

### 第一阶段：基础设施建设
1.  创建 `Core/Infrastructure/Database/UnitOfWork.cs` 实现 `IUnitOfWork`。
2.  在 DI 容器中注册 `IUnitOfWork` 为 **Scoped** 生命周期。
3.  确保 `AppDbContext` 也是 **Scoped** 生命周期。

### 第二阶段：Service 层改造
1.  修改 `BaseService`，构造函数接收 `IUnitOfWork`。
2.  **关键变更**：将 `BaseService` 中的 `AddAsync`, `UpdateAsync`, `DeleteAsync` 修改为 **不自动调用 SaveAsync**（或者增加一个参数 `bool autoSave = false` 以兼容旧代码）。
3.  对于 `Query` 操作，直接使用 `_unitOfWork.Context`。

### 第三阶段：兼容性过渡
由于全量修改风险较大，建议采用 **渐进式策略**：
*   **重载方法**：`AddAsync(T t, bool autoSave = true)`。默认保持 `true` 兼容旧逻辑。
*   **新模块采用**：新编写的 `SysApp` 模块 Controller 调用时传入 `autoSave: false`，并在 Controller 结尾手动 `Commit` 或使用 `[Transactional]`。

---

## 4. SysApp 模块重构示例 (Target State)

**SysAppService.cs**
```csharp
public async Task<SysAppDto> AddAsync(SysAppReqDto reqDto)
{
    // 业务逻辑检查
    if (await _context.Set<SysApp>().AnyAsync(x => x.AppKey == reqDto.AppKey))
        throw new ResponseException(...);

    var entity = _mapper.Map<SysApp>(reqDto);
    
    // 调用基类 Add，但不立即保存
    await _context.Set<SysApp>().AddAsync(entity); 
    
    // 返回 DTO (此时 ID 可能为 0，如果依赖数据库自增 ID，则必须在 Commit 后才能获取 ID)
    // 这是一个权衡点：如果需要返回 ID，必须先 Flush。
    // _context.SaveChanges(); // 此时 SaveChanges 仅作为 Flush，如果在事务中，不会真正提交到物理库，直到 Transaction.Commit
    
    return _mapper.Map<SysAppDto>(entity);
}
```

**SysAppController.cs**
```csharp
[HttpPost]
[Transactional] // 标记需要事务
public async Task<IActionResult> Add([FromBody] SysAppReqDto reqDto)
{
    // Service 只负责内存操作和逻辑校验
    var result = await _sysAppService.AddAsync(reqDto);
    
    // [Transactional] 过滤器会在 Result 执行前调用 UnitOfWork.CommitAsync()
    return Ok(result);
}
```

## 5. 待确认事项
*   [ ] 是否引入 `MediatR` 进一步解耦？(目前建议暂不引入，保持架构简单)
*   [ ] 读写分离 (`WriteRoRead`) 策略在 UnitOfWork 中如何体现？(建议：UnitOfWork 默认管理主库/写库连接。读操作如果需要高性能副本，可单独注入 `IReadOnlyContext`)。

