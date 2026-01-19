---
title: 控制器与服务层优化建议方案
---

# 控制器与服务层优化建议方案

## 1. 核心架构原则

鉴于本项目采用 **.NET 8 + EF Core** 且无独立仓储层（Repository Layer），架构应追求 **"轻控制器，重服务，强复用"** 的目标。

### 1.1 职责划分
*   **Controller (控制器层)**：
    *   **只做三件事**：接收参数（DTO）、调用 Service、返回结果（ViewModel/IActionResult）。
    *   **禁止**：包含复杂业务逻辑、直接操作 DbContext、复杂的循环/数据拼装。
    *   **允许**：简单的参数校验（如 `ModelState`）、文件流处理（导入导出）、HTTP 协议相关逻辑（Header 设置）。
*   **Service (服务层)**：
    *   **核心职责**：业务逻辑、数据查询构建、事务控制、异常抛出（`ResponseException`）。
    *   **禁止**：依赖 `HttpContext`（保持服务可被后台任务/Console调用）、直接返回 `IActionResult`。
*   **Extension (扩展层)**：
    *   替代仓储层，用于封装通用的查询逻辑（如 `WhereActive()`, `WhereKeyword(...)`）。

---

## 2. 具体优化建议

### 2.1 解决 "无仓储层，查询逻辑难以复用" 的问题

目前代码中 `BuildQuestionQuery` 是私有方法，其他 Service 无法复用。建议使用 **IQueryable 扩展方法** 模式。

**优化方案：**
在 `Server/Common/Extensions/QueryableExtensions.cs` 中定义通用查询：

```csharp
public static class QuestionQueryExtensions
{
    // 封装通用筛选
    public static IQueryable<Question> WhereActive(this IQueryable<Question> query)
    {
        return query.Where(q => q.IsActive == true && !q.IsDeleted);
    }

    // 封装关键字搜索
    public static IQueryable<Question> Search(this IQueryable<Question> query, string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword)) return query;
        return query.Where(q => q.Title.Contains(keyword) || q.Content.Contains(keyword));
    }
}
```

**使用效果：**
无论在 `QuestionService` 还是 `PaperService`（组卷），都可以这样写：
```csharp
var list = await _context.Set<Question>()
    .WhereActive()
    .Search(keyword)
    .ToListAsync();
```

### 2.2 服务层状态管理与 DbContext 生命周期

**现状分析**：
`BaseService` 使用 `IDbContextFactory` 手动创建 `_context`。
*   **风险**：如果在 `MethodA` 中调用 `MethodB`，而 `MethodB` 又调用 `CreateContext`，可能会覆盖 `_context` 导致状态丢失或连接泄漏。
*   **建议**：
    1.  **推荐**：Web API 场景下，直接使用 **Scoped** 生命周期的 `DbContext` 注入，而非 Factory（除非涉及并行处理）。
    2.  **若必须保持 Factory**：确保 `_context` 在一次业务操作中只创建一次，或通过参数传递 `DbContext` 给私有方法。

### 2.3 导入导出逻辑优化

**现状**：
`QuestionController.Import` 中包含大量逻辑（文件读取、获取 Importer、Try-Catch 循环、errors收集）。这使得 Controller 臃肿且逻辑难以复用（例如未来想通过定时任务扫描文件夹导入）。

**优化方案**：
将导入的**编排逻辑**下沉到 Service。

**Controller (瘦身)**：
```csharp
[HttpPost("import")]
public async Task<IActionResult> Import(IFormFile file)
{
    using var stream = file.OpenReadStream();
    var result = await _questionService.ImportAsync(stream, Path.GetExtension(file.FileName));
    return Ok(result);
}
```

**Service (充血)**：
```csharp
public async Task<ImportResultDto> ImportAsync(Stream fileStream, string fileExtension)
{
    // 1. 获取 Importer
    // 2. 解析数据
    // 3. 开启事务
    // 4. 批量保存
    // 5. 返回结果
}
```

### 2.4 提示文字与多语言

**原则**：
*   **业务errors**（如 "余额不足"、"题目已存在"）：在 **Service** 层抛出 `ResponseException(_textProvider.Get("Key"))`。
*   **参数校验**（如 "必填"）：在 **DTO** 上使用 `[Required(ErrorMessage = "...")]`。
*   **成功提示**：通常由前端根据 HTTP 200/201 自动处理，后端无需返回 "保存成功" 字样，除非有特殊业务数据。

### 2.5 避免服务层平级调用 (Circular Dependency)

**问题**：`CourseService` 需要查 `Chapter`，`ChapterService` 需要查 `Course`。互相注入会导致死循环。

**解决方案**：
1.  **下沉通用逻辑**：将共用的查询逻辑提取到 `Extension` 方法（如 2.1 所述）。
2.  **引入 Manager 层（可选）**：如果逻辑非常复杂，创建一个 `CourseManager` 来协调多个 Service。
3.  **直接查询**：在 `CourseService` 中直接使用 `_context.Set<Chapter>()` 进行简单查询，而不是调用 `ChapterService` 的方法。这是允许的，因为 EF Core 的实体是共享的。

---

## 3. 代码细节改进建议

### 3.1 `BaseService` 改进
目前 `BaseService` 承担了 Repository 的角色，但 `CreateContext` 的调用时机分散。
建议增加 `ExecuteAsync` 包装方法，确保 Context 的统一销毁：

```csharp
// 封装一个执行器，自动处理 Context 生命周期
protected async Task<TResult> ExecuteReadAsync<TResult>(Func<DbContext, Task<TResult>> action)
{
    using var context = _contextFactory.CreateContext(WriteRoRead.Read);
    return await action(context);
}
```

### 3.2 树形结构处理 (`ChapterService`)
目前的 `GetTreeListAsync` 逻辑很棒（先查平铺数据，内存构建树），性能优于递归查询数据库。
**优化点**：
*   `TreeHelper` 应该是一个纯静态工具类。
*   可以将 `BuildFilteredSeedList` 逻辑封装进 `TreeHelper`，使其更通用。

## 4. 总结

1.  **查询逻辑**：从 `private` 方法改为 `IQueryable` 扩展方法，实现复用。
2.  **导入导出**：将文件处理外的所有逻辑移入 Service。
3.  **多语言**：Service 层负责业务异常的多语言，Controller 层负责 HTTP 协议适配。
4.  **基类利用**：`BaseService` 应提供更安全的 Context 管理，防止连接泄漏。
