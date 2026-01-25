---
title: 读写分离架构优化方案
order: 1
lastUpdated: true
---

# 读写分离架构优化方案

## 1. 背景与现状

当前项目基于 `EF Core` 和 `DbContextFactory` 实现了应用层的读写分离模式。
- **核心机制**：通过 `WriteRoRead` 枚举区分读/写操作。
- **当前实现**：
    - `Write`：连接主库 (`WriteConnection`)，启用更改追踪。
    - `Read`：连接从库 (`ReadConnectionList` 轮询/随机)，禁用更改追踪 (`AsNoTracking`)。
- **用户requirements**：当前业务规模暂不需要物理读写分离，但希望保留该架构设计，以便未来平滑扩展。

## 2. 优化目标

1.  **降低运维复杂度**：在单库场景下，无需维护复杂的从库配置。
2.  **保留扩展能力**：代码层面保持读写分离的调用方式，通过配置控制实际行为。
3.  **提升健壮性**：增加对从库的健康检查和故障摘除机制（为未来准备）。

## 3. 架构优化建议

### 3.1 配置层面的“逻辑分离，物理统一”

在不需要物理读写分离的阶段，通过 `appsettings.json` 配置将读写指向同一个数据库实例。这是最简单且零代码修改的方案。

**配置示例 (appsettings.json)**：
```json
{
  "DbContextOption": {
    "DBType": "SqlServer",
    "WriteConnection": "Server=127.0.0.1;Database=EduaDB;User Id=sa;Password=...",
    "ReadConnectionList": [
      // 读库列表可以直接填写入库连接，或者留空
      "Server=127.0.0.1;Database=EduaDB;User Id=sa;Password=..."
    ],
    "Strategy": "Polling"
  }
}
```

**代码优化建议**：
在 `DbContextFactory` 中增加容错逻辑：如果 `ReadConnectionList` 为空，自动降级使用 `WriteConnection`。

```csharp
// 优化后的 CreateContext 逻辑
public AppDbContext CreateContext(WriteRoRead writeRoRead)
{
    switch (writeRoRead)
    {
        case WriteRoRead.Write:
            return CreateWriteContext();
        case WriteRoRead.Read:
            // 优化：如果未配置读库，自动降级为写库连接（实现逻辑单库）
            if (Options?.ReadConnectionList == null || !Options.ReadConnectionList.Any())
            {
                 // 复用写库连接，但仍保持 NoTracking 的性能优势
                 var ctx = new AppDbContext(Options?.DBType, Options?.WriteConnection, _auditInterceptor);
                 ctx.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
                 return ctx;
            }
            return CreateReadContext();
    }
}
```

### 3.2 引入连接策略接口 (IConnectionStrategy)

当前 `DbContextFactory` 硬编码了 `Polling` (轮询) 和 `Random` (随机) 策略。建议抽象为接口，方便未来扩展更复杂的策略（如：按地理位置路由、按负载路由）。

**重构方案**：

1.  **定义接口**：
    ```csharp
    public interface IConnectionStrategy
    {
        string GetReadConnection(List<string> connections);
    }
    ```

2.  **实现策略**：
    - `PollingStrategy`: 轮询
    - `RandomStrategy`: 随机
    - `WeightStrategy`: 权重（未来扩展，例如主从同步延迟高的降低权重）

3.  **工厂改造**：
    `DbContextFactory` 不再负责具体的负载均衡算法，而是通过依赖注入获取 `IConnectionStrategy`。

### 3.3 读库健康检查 (Health Check)

在未来真正启用读写分离时，最大的风险是从库宕机或同步延迟过高。

**建议方案**：
引入“被动健康检查”机制。当从库连接失败时，自动将其从可用列表中临时移除，并重试其他节点。

```csharp
private string GetAvailableReadConnection()
{
    // 伪代码：结合 Polly 重试策略
    return Policy.Handle<Exception>()
        .Retry(3, (ex, count) => {
            // 记录日志，切换下一个节点
        })
        .Execute(() => SelectConnection());
}
```

## 4. 总结

对于当前技术团队：

1.  **保持现状**：现有的 `DbContextFactory` 模式非常标准，**不需要重构**。
2.  **配置调整**：在开发和测试环境，直接将 `ReadConnectionList` 配置为与 `WriteConnection` 一致，或者在代码中增加“读库为空则用写库”的兜底逻辑。
3.  **开发习惯**：继续强制要求团队在查询时使用 `CreateContext(WriteRoRead.Read)`。这样未来一旦数据库压力大需要上物理从库时，代码一行都不用改，运维修改连接字符串即可生效。

这种“代码分离，部署合一”的策略是性价比最高的方案。
