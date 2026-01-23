# 缓存与仓储架构重构及 BaseService 治理分析

## 1. 现状问题分析

### 1.1 Repository 与 Cache 的强耦合
目前 `Repository` 类中直接依赖 `ICacheService` 并内置了缓存逻辑（Cache-Aside 模式）。
*   **代码位置**: `DataAccess/Repositories/Repository.cs`
*   **耦合方式**:
    *   查询方法（如 `QueryAsync`）接受 `cacheKey` 参数。
    *   增删改方法（如 `AddAsync`, `UpdateAsync`）自动调用 `RemoveCacheAsync`。
    *   缓存 Key 生成策略硬编码为 `${ClassName}:List:${Key}` 或 `${ClassName}:Show:${Key}`。

**存在的问题**:
1.  **违反单一职责原则 (SRP)**: 仓储层应专注于数据持久化，缓存策略属于业务或应用层关注点。
2.  **缓存粒度僵化**: 硬编码的 Key 策略无法满足复杂业务场景（例如：需要按组合条件缓存、按不同维度缓存）。
3.  **测试复杂性**: 单元测试 Repository 时必须 Mock 缓存服务。
4.  **性能隐患**: 如果业务层使用了自定义的缓存 Key（非 Repository 生成），Repository 的自动清除逻辑将失效，导致脏读。

### 1.2 BaseService 的代理方法冗余
`BaseService` 包含大量直接代理到 `Repository` 的方法（如 `QueryAsync`, `AddAsync` 等）。
*   **代码位置**: `Services/Foundation/BaseService.cs`
*   **问题**:
    *   **误导开发者**: 开发者困惑于使用 `_repository.QueryAsync` 还是 `base.QueryAsync`。
    *   **维护成本**: Repository 接口变动需要同步修改 BaseService。
    *   **隐藏依赖**: 继承 BaseService 会获得大量未使用的 API，破坏接口隔离原则。

### 1.3 InMemoryCacheService 的性能瓶颈
*   **代码位置**: `Core/Infrastructure/Cache/InMemoryCacheService.cs`
*   **问题**: 使用了全局锁 `private readonly SemaphoreSlim _lock = new(1, 1);`。
*   **后果**: 在高并发场景下，所有调用 `GetOrSetAsync` 的请求（无论 Key 是否相同）都会串行化，导致严重的性能瓶颈（吞吐量急剧下降）。

---

## 2. 重构解决方案

### 2.1 缓存与仓储解耦方案

#### 方案 A：彻底重构（装饰器模式/AOP）- **推荐长期演进**
将缓存逻辑从泛型 `Repository` 中剥离，创建专用的缓存层。

*   **实现方式**:
    1.  `Repository` 回归纯粹的 DB 操作，移除 `ICacheService` 依赖。
    2.  定义 `ICachedRepository<T>` 或在 Service 层使用装饰器。
    3.  或者，在 Service 层显式管理缓存（利用 `ICacheService`）。

*   **优点**: 架构清晰，职责分明，灵活性高。
*   **缺点**: 改动量大，涉及所有现有调用带缓存查询的代码。

#### 方案 B：务实优化（保留现状 + 规范化）- **推荐当前阶段**
鉴于项目处于快速迭代期，完全剥离缓存会增加大量样板代码。建议**保留 Repository 的轻量级缓存功能作为“语法糖”**，但明确其适用边界。

*   **改进措施**:
    1.  **保留** Repository 中的缓存方法，便于简单的 CRUD 场景（后台管理系统中最常见）。
    2.  **规范**：文档明确指出，复杂缓存逻辑（如关联查询缓存、自定义 Key）**必须**在 Service 层手动处理，不得使用 Repository 的自动缓存。
    3.  **重构成本**: 低。

### 2.2 BaseService 治理
*   **措施**: 对 `BaseService` 中所有代理到 `Repository` 的方法标记 `[Obsolete]` 特性。
*   **理由**: 引导开发者在新的 Service（如 `SysAppService`）中直接注入 `Repository`，逐步淘汰 BaseService 的上帝类职责。

### 2.3 InMemoryCacheService 性能优化
*   **措施**: 将全局锁替换为细粒度锁（Key-Level Locking）。
*   **实现**: 使用 `ConcurrentDictionary<string, SemaphoreSlim>` 或类似机制，确保只有访问同一个 Key 时才发生锁竞争。

---

## 3. 实施计划

1.  **优化 CacheService**: 立即修复全局锁问题（P0级性能风险）。
2.  **标记 BaseService**: 添加 `[Obsolete]`，并提供替代说明（P1级规范引导）。
3.  **保留 Repository 现状**: 暂时不剥离缓存，但在开发规范中明确其局限性（避免过度设计）。

## 4. 结论
推荐采用 **方案 B (务实优化)**。对于管理后台类系统，Repository 内置简单的缓存清除策略能显著减少代码量。只要解决了 `InMemoryCacheService` 的并发锁问题，并规范了 `BaseService` 的使用，当前的架构是平衡了开发效率与运行效率的最佳选择。
