---
title: 数据种子与演示数据管理方案
order: 1
lastUpdated: true
---

# 数据种子与演示数据管理方案

## 1. 背景与痛点

当前项目在使用 SQL 脚本 (`.sql`) 管理种子数据时遇到了以下问题：

1.  **维护成本高**：随着领域模型 (`Entity`) 的演进（如添加 `AuditableEntity` 的 `CreateId` 必填字段），旧的 SQL 脚本会立即失效，必须手动逐行修正 SQL 语句，工作量大且容易出错。
2.  **类型不安全**：SQL 脚本无法享受编译器的类型检查，字段名拼写errors或类型不匹配只有在运行时才能发现。
3.  **数据污染与重置困难**：开发过程中经常需要重置数据库，但又希望保留某些基础配置（如菜单、角色），同时能够快速生成一套干净的演示数据用于测试。
4.  **配置管理不便**：使用 JSON 管理菜单数据虽然解耦，但缺乏灵活性（如无法方便地处理“如果存在则更新，不存在则插入”的逻辑），且 JSON 文件容易随着菜单增多变得难以维护。

## 2. 核心原则

为了解决上述问题，建议遵循以下原则进行改造：

*   **Code First (代码优先)**：放弃纯 SQL 脚本，使用 C# 代码 (`Entity Framework Core`) 来生成种子数据。这样当实体模型变化时，编译器会强制要求更新种子代码，避免运行时errors。
*   **分层管理**：
    *   **系统数据 (System Data)**：系统运行必须的数据（如：内置菜单、超级管理员角色、基础字典）。**生产环境也需要执行**。
    *   **演示数据 (Demo Data)**：开发和测试用的模拟数据（如：test-questions、模拟用户、测试文章）。**仅开发环境执行，且允许随时重置**。
*   **幂等性 (Idempotency)**：种子数据加载程序必须是幂等的，即运行一次和运行多次的效果是一样的（不会重复插入数据）。

## 3. 详细方案设计

### 3.1. 放弃 SQL，采用 C# Seeder

建议在 `Server` 端建立专门的 `DataSeed` 模块或服务，通过依赖注入 `DbContext` 来操作数据。

#### 3.1.1. 基础架构

定义一个种子数据接口：

```csharp
public interface IDataSeeder
{
    // 优先级（越小越先执行，例如 基础数据=10, 业务数据=100）
    int Order { get; }

    // 环境限制（例如 "Development", "Production" 或 "All"）
    string Environment { get; }

    // 执行种子数据逻辑
    Task SeedAsync(AppDbContext context);
}
```

#### 3.1.2. 解决审计字段 (CreateId) 问题

为了避免每次创建对象都手动填写 `CreateId`, `CreatedTime`, `SnowId` 等字段，可以创建一个 `SeedHelper` 或工厂方法：

```csharp
public static class SeedHelper
{
    // 模拟的系统种子用户ID
    public const int SeedUserId = 1;
    public const string SeedUserName = "system_seed";

    // 泛型创建方法，自动填充审计字段
    public static T Create<T>(T entity) where T : AuditableEntity
    {
        entity.CreateId = SeedUserId;
        entity.CreatedBy = SeedUserName;
        entity.CreatedTime = DateTime.UtcNow;
        entity.IsDeleted = false;

        // 如果需要 SnowId，也可以在这里生成
        if (entity is IBusinessSnowflakeId snowflakeEntity)
        {
             // snowflakeEntity.SnowId = ...; // 调用雪花ID生成器
        }
        return entity;
    }
}
```

这样，在编写种子代码时，只需要关注业务字段：

```csharp
// 示例：创建题库
var bank = SeedHelper.Create(new QuestionBank
{
    Name = "计算机基础题库",
    IsActive = true
});
context.QuestionBanks.Add(bank);
```

### 3.2. 菜单管理优化方案 (已实现)

针对菜单数据更新问题，采用了 **Code First C# Seeder** 方案。

**核心逻辑**:
1.  **数据源**: 在 `MenuSeeder.Data.cs` 中维护菜单数据的 C# List。
2.  **幂等同步**: 遍历菜单列表，根据 `Id` 判断是否存在。
    *   **不存在**: 执行 `INSERT` (开启 `IDENTITY_INSERT` 以保留 ID)。
    *   **存在**: 执行 `UPDATE`，更新 Title, LinkUrl 等字段，但不覆盖 AddBy/AddTime 等审计字段。
3.  **递归支持**: 虽然数据源是扁平列表，通过 `ParentId` 关联，只要保证父节点 ID 存在即可（通常按 ID 排序插入即可满足）。

**实现代码示例**:

```csharp
public async Task SeedAsync()
{
    // 开启 IDENTITY_INSERT 以便插入指定 ID (SQL Server 特有)
    // ...
    await _context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [ManagerMenus] ON");

    foreach (var menu in Menus)
    {
        var existingMenu = await _context.Set<ManagerMenus>().FirstOrDefaultAsync(m => m.Id == menu.Id);

        if (existingMenu == null)
        {
            // 不存在则插入
            await _context.Set<ManagerMenus>().AddAsync(menu);
        }
        else
        {
            // 存在则更新属性
            existingMenu.Title = menu.Title;
            existingMenu.LinkUrl = menu.LinkUrl;
            // ...
            _context.Set<ManagerMenus>().Update(existingMenu);
        }
    }
    // ...
}
```

### 3.3. 关于生产环境迁移 (Q&A)

**Q: 迁移的时候，是否生成一个 SQL 脚本去更新线上环境？**

**A: 本方案采用的是 "Runtime Seeding" (运行时种子填充)，** **默认不生成 SQL 脚本**。

*   **工作原理**: 当应用程序（或专门的 Admin 工具）启动时，`IDataSeeder` 会自动运行，连接到配置的数据库，执行上述的 "检查 -> 插入/更新" 逻辑。
*   **优点**: 逻辑灵活（支持复杂的 If-Else），维护简单（直接改 C# 代码），自动化程度高。
*   **缺点**: DBA 无法预先审核 SQL 脚本。

**如果必须需要 SQL 脚本**:
如果不允许程序自动修改生产数据库，必须提供 SQL 脚本，则需要：
1.  **方案 A (推荐)**: 在开发环境运行程序，利用 EF Core Logging 捕获生成的 SQL 语句。
2.  **方案 B**: 使用 EF Core Migrations 的 `HasData` 功能（但这会限制灵活性，不建议用于复杂的菜单管理）。
3.  **方案 C**: 编写一个专门的 "Dry Run" 模式，运行 Seeder 但不提交事务，而是将操作输出为 SQL 文本（需要额外开发）。

**建议**: 对于菜单、字典等配置数据，推荐使用 **Runtime Seeding**，让程序自动维护一致性。

### 3.3. 开发环境数据重置策略

针对“开发阶段需要删除数据库但又想保留数据”的requirements，建议在 API 或 CLI 工具中提供一个 **"Reset & Seed"** 功能。

**方案**：
1.  **保留数据库结构**：不直接 Drop Database，而是使用 `context.Database.EnsureDeleted()` + `EnsureCreated()` (仅限本地开发) 或者执行 `TRUNCATE TABLE` 清空业务表。
2.  **一键执行**：
    *   在 `Program.cs` 启动参数中增加 `--seed` 标志。
    *   或者提供一个 `Admin` 接口 `POST /api/admin/system/reset-demo-data`。

**推荐流程**：
1.  开发人员修改了模型。
2.  运行 `Add-Migration` 更新数据库结构。
3.  发现测试数据脏乱或不兼容。
4.  运行 `dotnet run --seed`。
    *   程序自动清空业务表（保留系统表如菜单、用户）。
    *   程序重新生成干净的演示数据。

## 4. 总结与行动指南

1.  **停止维护 SQL 脚本**：`v0.0.10_init_test_data.sql` 可以归档或删除。
2.  **创建 Seeder 目录**：在 `Server` 项目中创建 `DataSeed` 目录。
3.  **实现 `MenuSeeder`**：将 `manager_menus.json` 的内容迁移到 C# 代码中，实现智能同步（存在即跳过/更新，不存在即插入）。
4.  **实现 `DemoDataSeeder`**：使用 C# 循环生成批量测试数据（如 100 道题目），利用 `SeedHelper` 自动处理 `CreateId` 等审计字段。
5.  **文档位置**：本方案文档保存在 `docs/data_access/02_种子数据/01_数据种子与演示数据管理方案.md`。

这样调整后，无论实体模型如何增加必填字段，只需要在 `SeedHelper` 这一处修改，所有的种子数据都会自动适配，极大降低了维护成本。
