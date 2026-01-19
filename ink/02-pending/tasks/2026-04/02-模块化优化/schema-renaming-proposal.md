# 数据库 Schema 重命名方案 (Database Schema Renaming Proposal)

> **状态**: 待定 (Pending)
> **创建时间**: 2026-01-20
> **更新时间**: 2026-01-20 (调整为使用默认 Schema)
> **关联任务**: [模块化优化](file:///c:/Users/hongj/source/my-projects/neat/ink/02-pending/tasks/2026-04/02-模块化优化/backend-system-slimming-plan.md)

## 1. 背景与问题

当前系统核心模块 (System Module) 和身份认证模块 (Identity Module) 使用了 `system` 作为数据库 Schema 名称。
*   `builder.ToTable("User", "system");`
*   `builder.ToTable("Config", "system");`

**存在问题**:
1.  **关键字冲突**: `system` 是许多数据库 (如 PostgreSQL, Oracle, SQL Server) 的保留关键字或系统内置 Schema，直接使用可能导致 SQL 编写困难（必须加引号 `[system]`）或潜在的工具兼容性问题。
2.  **开发体验**: 每次写 SQL 或查看表时都需要带上前缀，对于核心基础表来说略显繁琐。

## 2. 解决方案：回归默认 Schema (dbo)

经过评估，决定**移除系统模块的 Schema 前缀**，直接使用数据库的默认 Schema (SQL Server 中通常为 `dbo`)。

| 方案 | Schema 名称 | 示例表名 | 优点 | 缺点 | 推荐指数 |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **方案 A** | `core` | `core.User` | 语义准确。 | 仍需管理 Schema。 | ⭐⭐⭐ |
| **方案 B** | **默认 (dbo)** | **`User`** | **最简单，SQL 编写最方便，兼容性最好。** | 表多时可能略显杂乱(但在 IDE 中可搜索)。 | ⭐⭐⭐⭐⭐ |

**结论**: 移除 `ToTable` 中的 schema 参数，让系统表回归默认命名空间。

## 3. 影响范围 (Impact Analysis)

需要修改的文件和逻辑：

### 3.1 实体配置 (Entity Configurations)
*   `server/DBFactory/Configurations/SystemModuleConfiguration.cs`
*   `server/DBFactory/Configurations/IdentityModuleConfiguration.cs`
*   **修改动作**: 将所有 `.ToTable("TableName", "system")` 替换为 `.ToTable("TableName")`。

### 3.2 数据种子 (Seeders)
*   `MenuSeeder.cs` (及拆分后的 System 部分)
*   检查是否存在 `SET IDENTITY_INSERT [system].[ManagerMenu] ON` 语句，需同步修改为 `SET IDENTITY_INSERT [ManagerMenu] ON` (或 `[dbo].[ManagerMenu]`)。

### 3.3 原始 SQL (Raw SQL)
*   全量搜索项目中的 `[system]` 或 `"system"` 字符串，确保没有硬编码的 SQL 语句。

## 4. 执行步骤 (Execution Steps)

1.  **修改代码**:
    *   批量移除 Configuration 文件中的 Schema 参数。
    *   修正 Seeder 中的 SQL 语句。
2.  **生成迁移**:
    ```powershell
    dotnet ef migrations add RemoveSystemSchema -p server/DBFactory -s server/API -c AppDbContext
    ```
    *EF Core 会自动生成 `RenameTable(name: "User", schema: "system", newSchema: null)` 操作，将表移动到默认 Schema。*
3.  **应用迁移**:
    ```powershell
    dotnet ef database update -p server/DBFactory -s server/API -c AppDbContext
    ```
4.  **验证**:
    *   检查数据库表是否已移除 `system` 前缀。
    *   启动 API，测试登录和基本页面访问。

## 5. 风险控制

*   **表名冲突**: 如果默认 Schema 下已经存在同名表（可能性极小，因为之前都在 `system` 下），迁移会失败。
*   **依赖中断**: 任何依赖 `[system].[User]` 的外部 SQL 脚本或报表工具都需要更新为直接访问 `[User]`。
