---
title: Service 层重构建议报告
---

# Service 层重构建议报告

**适用场景**：10人左右研发团队 | **当前架构风格**：Rich Base Service (继承式服务) | **目标**：提升稳定性、规范性，避免过度设计。

## 1. 现状分析 (Status Quo)

当前 Service 层采用 **"万能基类 (BaseService)"** 模式：
*   **优点**：开发效率高，CRUD 代码量极少，统一处理了缓存、数据权限、审计等逻辑。
*   **风险**：`BaseService` 承担了过多职责（Context 管理、缓存、通用业务），且存在 **数据库连接上下文 (DbContext) 管理风险**。

## 2. 核心风险与重构建议 (Critical Issues)

### 🔴 风险：DbContext 生命周期管理混乱 (高危)

在 `BaseService.cs` 中，`_context` 是一个类级别的 Protected 属性，但在不同方法中被反复赋值/复用。这在 **读写分离** 场景下会导致严重 Bug。

**问题场景复现**：
```csharp
// 1. 调用查询 (默认使用 Read 库)
await _service.QueryAsync(id); 
// --> _context 被赋值为 ReadContext

// 2. 紧接着调用更新
await _service.UpdateAsync(entity);
// --> UpdateAsync 代码：_context ??= CreateContext(Write);
// --> 因为 _context 只有 ReadContext，导致 Update 操作在只读库上执行，或者由只读连接执行写入（违背读写分离原则）。
```

**✅ 重构建议**：
1.  **短期方案 (Hotfix)**：在 `UpdateAsync`, `AddAsync`, `DeleteAsync` 等写操作开头，**强制重置** `_context`，或者检查当前 `_context` 是否为 Write 模式。如果不匹配，则 Dispose 旧的并创建新的。
2.  **长期方案 (推荐)**：
    *   移除 `BaseService` 中的类级别 `_context` 状态。
    *   将 `_context` 作用域限制在方法内部（`using var context = ...`）。
    *   或者，如果依赖 DI 的 Scoped 生命周期，则完全移除 `IDbContextFactory`，改为构造函数注入 `DbContext`（前提是读写分离策略由中间件或连接串层面处理，而不是代码层面手动切换）。
    *   *鉴于目前架构使用了 `IDbContextFactory` 和手动读写分离，建议采用“方法级作用域”方案。*

---

## 3. 架构规范建议 (Architecture Standards)

对于 10 人团队，建议保持结构的简单性，不要引入 MediatR 或 CQRS 等复杂模式。

### 3.1 目录结构
保持当前按**业务模块**划分的结构，这非常好。
```
Services/
├── System/           # 系统模块
├── Learning/         # 学习模块 (Course, Chapter...)
├── Member/           # 用户模块
└── GlobalUsings.cs   # 统一引用
```

### 3.2 接口定义 (Interface)
*   **现状**：每个 Service 都有对应的 Interface (`IUserService` -> `UserService`)。
*   **建议**：继续保持。这有利于单元测试 Mock 和依赖倒置。

### 3.3 依赖注入 (DI)
*   **现状**：混合使用了构造函数注入和属性注入（`BaseService` 中有 `protected IUserService? _userService { get; set; }`）。
*   **建议**：
    *   **强制构造函数注入**：明确依赖关系。
    *   **避免属性注入**：除非是解决循环依赖（Circular Dependency）。如果出现循环依赖，通常说明业务边界划分不清，应通过提取第三个服务或使用事件总线来解决。

### 3.4 缓存策略 (Caching)
*   **现状**：`BaseService` 封装了 `GetOrSetAsync`。
*   **建议**：
    *   目前的封装是基于 `ClassName:List` 或 `ClassName:Show`。这粒度很粗。
    *   对于高频变动的数据，建议慎用 `BaseService` 的自动缓存，或者确保 `RemoveCacheAsync` 能精确清除。
    *   **规范**：在 `QueryAsync` 重载中增加 `bool useCache = false` 参数，默认关闭缓存，只有明确需要缓存的字典/配置类数据才开启。避免业务数据缓存导致的数据不一致问题。

---

## 4. 具体重构任务清单 (Action Plan)

建议按以下优先级进行重构：

### 🚨 P0: 修复 DbContext 混用风险
修改 `BaseService.cs` 中的写操作方法 (`Add`, `Update`, `Delete`)。

**修改前**:
```csharp
_context ??= _contextFactory.CreateContext(WriteRoRead.Write);
```

**修改后 (示例)**:
```csharp
// 确保获取到的是写库连接
if (_context == null || /* 检查是否是 Write 连接的逻辑，或者简单粗暴地强制重建 */ true) 
{
    _context?.Dispose();
    _context = _contextFactory.CreateContext(WriteRoRead.Write);
}
```

### 🔸 P1: 规范化 BaseService
*   移除不常用的重载方法，减少维护成本。
*   将 `IDataScoped` (数据权限) 和 `IAuditable` (审计) 逻辑提取为独立的 `Interceptors` (EF Core 拦截器) 或 `SaveChanges` 重写，而不是写在 `BaseService` 的 `Add/Update` 方法中。这样更解耦。

### 🔹 P2: 代码清理
*   检查所有 Service，确保没有在 `foreach` 循环中调用数据库查询（N+1 问题）。
*   统一 `GlobalUsings`，减少单文件头部引用噪音。

---

**总结**：
目前的架构对于 10 人团队是 **合适且高效** 的。不需要大改，只需要修复 `BaseService` 中的 DbContext 状态管理 Bug，并规范化部分代码风格即可。
