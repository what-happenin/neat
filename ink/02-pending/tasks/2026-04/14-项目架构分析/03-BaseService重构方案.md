# BaseService 重构与 WriteRoRead 移除方案

## 1. 背景与目标
目前的 `BaseService` 承担了过多 `IDbContextFactory` 时代的遗留功能。本次重构旨在彻底清理这些不再需要的代码，使架构更加清晰，符合 Scoped DbContext 的最佳实践。

**核心目标**：
1. **移除 `WriteRoRead` 枚举**：不再需要在代码层面区分读写库，直接移除。
2. **移除 `ExecuteRead/WriteAsync`**：Scoped 模式下无需这两个包装器，直接使用 `_context`。
3. **清理方法签名**：移除所有 Service 接口和实现中的 `WriteRoRead` 参数。

## 2. 影响范围
- **核心文件**：`BaseService.cs`, `IBaseService.cs`
- **枚举文件**：`Core/Enums/WriteRoRead.cs` (将被删除)
- **涉及文件**：约 100 个 `.cs` 文件 (Service 接口、Service 实现、Controller)

## 3. 重构策略

### 3.1 自动化脚本处理
由于涉及文件众多且修改模式固定，将使用 Python 脚本进行批量处理。脚本将执行以下操作：

1.  **文件编码保护**：严格保留 UTF-8 (BOM/No BOM) 编码，防止乱码。
2.  **清理方法定义**：
    -   移除 `WriteRoRead writeAndRead = WriteRoRead.Read` (带默认值)
    -   移除 `WriteRoRead writeAndRead` (无默认值)
3.  **清理方法调用**：
    -   移除 `, WriteRoRead.Read` 或 `, WriteRoRead.Write` 实参
    -   移除命名参数 `, writeAndRead: WriteRoRead.Read`
4.  **清理 BaseService**：
    -   移除 `ExecuteReadAsync` 和 `ExecuteWriteAsync` 方法定义。
    -   移除泛型 CRUD 方法中的 `WriteRoRead` 参数。

### 3.2 手动修正与验证
脚本执行后，需进行以下手动检查：
1.  编译项目 `dotnet build`，修复可能的语法错误 (如逗号残留)。
2.  删除 `WriteRoRead.cs` 文件。
3.  运行单元测试/集成测试确保业务逻辑不受影响。

## 4. 执行脚本 (refactor_baseservice.py)

该脚本放置于同目录下，使用 Python 编写以确保文件编码处理正确。

### 使用方法
```bash
python refactor_baseservice.py
```

### 脚本逻辑
脚本会自动扫描 `server/` 目录下所有 `.cs` 文件，应用正则替换，并自动处理 `BaseService.cs` 的特殊清理。

## 5. 预期结果
- 所有 Service 方法签名不再包含 `WriteRoRead`。
- `BaseService` 代码量减少，不再包含过时的包装方法。
- 项目不再依赖 `IDbContextFactory` 相关模式。
