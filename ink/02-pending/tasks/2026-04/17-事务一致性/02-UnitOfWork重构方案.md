# 事务一致性重构方案 (UnitOfWork Pattern)

## 1. 重构目标

1.  **原子性 (Atomicity)**: 确保跨多个 Service 方法的业务操作要么全部成功，要么全部失败回滚。
2.  **解耦 (Decoupling)**: 将“业务逻辑操作”与“数据库提交”分离。
3.  **兼容性 (Compatibility)**: 在引入新模式的同时，尽量保持对现有代码（简单 CRUD）的兼容，避免大规模破坏性修改。

## 2. 核心设计方案

我们采用 **显式 UnitOfWork + 改进版 BaseService** 的组合策略。

### 2.1 定义 IUnitOfWork 接口

在 `Contracts` 或 `DataAccess.Abstractions` 中定义标准接口。

```csharp
// Contracts/IUnitOfWork.cs
public interface IUnitOfWork : IDisposable
{
    // 获取当前 DbContext (可选，用于高级操作)
    AppDbContext Context { get; }

    // 显式开启事务
    Task BeginTransactionAsync();

    // 提交事务
    Task CommitAsync();

    // 回滚事务
    Task RollbackAsync();

    // 保存更改（但不一定提交事务，取决于是否开启了 BeginTransaction）
    Task<int> SaveChangesAsync();
}
```

### 2.2 实现 UnitOfWork

在 `DataAccess` 中实现该接口。利用 EF Core 的 `IDbContextTransaction`。

```csharp
// DataAccess/UnitOfWork.cs
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private readonly AppDbContext _context = context;
    private IDbContextTransaction? _transaction;

    public AppDbContext Context => _context;

    public async Task BeginTransactionAsync()
    {
        // 仅当没有活跃事务时开启
        if (_transaction == null) 
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }
    }

    public async Task CommitAsync()
    {
        try
        {
            await _context.SaveChangesAsync(); // 确保内存变更已刷入数据库
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackAsync();
            throw;
        }
        finally
        {
            DisposeTransaction();
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            DisposeTransaction();
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        DisposeTransaction();
        // Context 生命周期由 DI 管理 (Scoped)，此处无需 Dispose Context
        GC.SuppressFinalize(this);
    }

    private void DisposeTransaction()
    {
        if (_transaction != null)
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }
}
```

### 2.3 改造 BaseService (关键步骤)

我们需要修改 `BaseService`，使其不再“自作主张”地立即提交，而是允许调用方控制。

**策略：增加 `autoSave` 参数（默认值设为 `true` 以保持向后兼容，或者设为 `false` 强制规范）。建议设为 `true` 但在复杂业务中显式传 `false`。**

```csharp
// Services/System/BaseService.cs

// 注入 IUnitOfWork 而不是直接使用 Context Save
// 但为了保持继承结构简单，我们可以在 BaseService 中继续持有 Context，
// 只是修改 Add/Update/Delete 方法。

public virtual async Task<T> AddAsync<T>(T t, bool autoSave = true) where T : class
{
    await _context.Set<T>().AddAsync(t);
    
    // 只有在 autoSave 为 true 时才提交
    if (autoSave)
    {
        await this.SaveAsync();
    }
    
    // 清除缓存逻辑需注意：如果未提交，是否应该清除缓存？
    // 最佳实践：事务提交成功后再清除缓存。这需要 UnitOfWork 提供事件或在 Service 层手动处理。
    // 简单起见，暂保持原有逻辑，或仅在 autoSave=true 时清除。
    if (autoSave) 
    {
        await RemoveCacheAsync<T>();
    }

    return t;
}

// UpdateAsync, DeleteAsync 同理增加 bool autoSave = true
```

## 3. 业务代码重构示例

### 场景：创建应用的同时，自动创建一个默认管理员 (跨表事务)

**旧代码 (错误示范)**:
```csharp
public async Task CreateAppWithUser() {
    await _sysAppService.AddAsync(app); // 事务1提交
    // 如果这里报错，app 已创建，但 user 未创建 -> 数据不一致
    await _userService.AddAsync(user);  // 事务2提交
}
```

**新代码 (重构后)**:

```csharp
// 在 Controller 或 编排级 Service 中
public class SysAppController(
    ISysAppService sysAppService, 
    IUserService userService, 
    IUnitOfWork uow // 注入 UoW
) : ControllerBase 
{
    [HttpPost("complex-create")]
    public async Task<IActionResult> CreateComplex(Dto dto) 
    {
        // 1. 开启事务
        await uow.BeginTransactionAsync();
        
        try 
        {
            // 2. 执行业务操作，传入 autoSave: false
            // 此时只是 Add 到 DbContext 内存，未生成 SQL，未 Commit
            var app = await sysAppService.AddAsync(dto.ToApp(), autoSave: false);
            
            var user = dto.ToUser();
            user.AppId = app.Id; // 依赖关系
            await userService.AddAsync(user, autoSave: false);

            // 3. 统一提交
            // 此时 EF Core 会计算依赖图，生成 INSERT 语句，并在同一个事务中执行
            await uow.CommitAsync(); 
            
            // 4. 手动处理缓存（如果需要）
            
            return Ok();
        }
        catch (Exception) 
        {
            // 5. 失败回滚
            await uow.RollbackAsync();
            throw;
        }
    }
}
```

## 4. 实施计划

1.  **基础设施准备**:
    - 创建 `IUnitOfWork` 接口与实现。
    - 在 `Program.cs` 注册 DI: `builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();`。

2.  **BaseService 改造**:
    - 修改 `IBaseService` 接口，为 Add/Update/Delete 增加 `bool autoSave = true` 参数。
    - 修改 `BaseService` 实现，根据 `autoSave` 决定是否调用 `SaveAsync` 和 `RemoveCacheAsync`。

3.  **试点重构**:
    - 选择一个复杂的业务场景（如 `SysAppService` 中的复杂逻辑），应用 UoW 模式进行验证。

4.  **全量推广**:
    - 对所有涉及多步写操作的业务逻辑进行 UoW 改造。

## 5. 进阶建议 (架构师视角)

- **移除 BaseService 中的 SaveAsync**: 长期来看，`BaseService`（作为 Repository 角色）**不应该** 包含 `SaveAsync`。Save 应该是 Application Service（业务逻辑层）的职责。建议逐步将 `SaveAsync` 从 `BaseService` 的原子操作中剥离，甚至废弃 `autoSave` 参数，改为**永远不自动保存**，强制上层调用 `uow.SaveChangesAsync()`。这将彻底根治“隐式提交”问题。
