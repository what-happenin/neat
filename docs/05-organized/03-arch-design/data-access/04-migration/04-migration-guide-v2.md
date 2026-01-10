# 数据库迁移与版本管理规范 (V2.0)

> **摘要**: 本文档整合了 EF Core Code-First 迁移的最佳实践、命令速查以及生产环境脚本生成规范，旨在替代旧版零散的文档。

---

## 1. 核心原则

1.  **Code-First**: 所有数据库结构变更必须通过 C# 代码 (Entity) 发起，严禁手动修改数据库表结构。
2.  **幂等性 (Idempotency)**: 生产环境脚本必须是幂等的（即重复执行不会报错），通过 `__EFMigrationsHistory` 表自动判断是否需要应用变更。
3.  **版本化**: 每个 SQL 脚本文件应对应一个明确的版本号或发布阶段。

---

## 2. 开发环境工作流

### 2.1 创建新迁移
当您修改了实体类 (`server/Model`) 或配置类 (`server/DBFactory/Configurations`) 后，需生成迁移文件。
**注意**: 由于项目中存在多个 DbContext (如 `AppDbContext`, `TeachingDbContext`), 必须使用 `--context` 参数指定上下文。

```powershell
# 在项目根目录执行
dotnet ef migrations add <MigrationName> `
    --context AppDbContext `
    --project server/DBFactory/DBFactory.csproj `
    --startup-project server/API/API.csproj
```

*   **命名规范**: `<Action><Module><Description>`
    *   ✅ `AddMemberBalance` (添加会员余额字段)
    *   ✅ `UpdateSystemConfigIndex` (更新系统配置索引)
    *   ❌ `Update1`, `FixBug` (无意义名称)

### 2.2 应用到开发库
将变更应用到本地开发数据库进行测试。

```powershell
dotnet ef database update `
    --context AppDbContext `
    --project server/DBFactory/DBFactory.csproj `
    --startup-project server/API/API.csproj
```

### 2.3 撤销迁移
如果生成的迁移文件有误（且尚未提交代码），可以撤销。

```powershell
dotnet ef migrations remove `
    --context AppDbContext `
    --project server/DBFactory/DBFactory.csproj `
    --startup-project server/API/API.csproj
```

---

## 3. 生产环境发布流程

生产环境**严禁**直接运行 `dotnet ef database update`。必须生成 SQL 脚本，由运维人员或自动化流水线执行。

### 3.1 脚本生成规范

我们使用 **幂等脚本 (Idempotent Script)**，生成的 SQL 会自动检查 `__EFMigrationsHistory` 表，只执行那些未应用的迁移。

**命令模板**:
```powershell
dotnet ef migrations script <FromMigration> <ToMigration> `
    --context AppDbContext `
    --project server/DBFactory/DBFactory.csproj `
    --startup-project server/API/API.csproj `
    --output <OutputPath> `
    --idempotent
```

### 3.2 常用场景

#### 场景 A: 全量初始化脚本 (InitDB)
用于全新部署环境，包含从零开始的所有表结构。

*   **输出路径**: `database/upgrade/initdb.sql`
*   **命令**:
    ```powershell
    dotnet ef migrations script `
        --context AppDbContext `
        --project server/DBFactory/DBFactory.csproj `
        --startup-project server/API/API.csproj `
        --output database/upgrade/initdb.sql `
        --idempotent
    ```

#### 场景 B: 增量更新脚本 (Upgrade)
用于版本升级（例如从 v1.0 升级到 v1.1）。虽然幂等脚本可以全量执行，但为了脚本文件不过大，建议按版本生成增量脚本。

*   **命名规范**: `database/upgrade/update_v<Major>.<Minor>.<Patch>.sql`
*   **命令**:
    ```powershell
    # 生成从上一次发布点到最新迁移的脚本
    # 示例：生成 v0.0.2 的更新脚本
    dotnet ef migrations script 20251228072838_InitialCreate `
        --context AppDbContext `
        --project server/DBFactory/DBFactory.csproj `
        --startup-project server/API/API.csproj `
        --output database/upgrade/update_v0.0.2.sql `
        --idempotent
    ```

---

## 4. 常见问题 (FAQ)

### Q1: 为什么生产环境不能用 `dotnet ef database update`?
1.  **安全性**: 生产服务器通常不安装 .NET SDK。
2.  **可控性**: SQL 脚本可以被 DBA 审查，避免意外的数据丢失（如 Drop Column）。
3.  **权限**: 运行应用程序的账号不应拥有 DDL (建表/删表) 权限，部署应使用高权限账号执行 SQL。

### Q2: 遇到 `IDENTITY_INSERT` 错误怎么办？
通常发生在种子数据 (Seed Data) 插入时。
*   **原因**: 试图给自增主键列赋值，但未开启 `SET IDENTITY_INSERT ON`。
*   **解决**: 确保在 Seeder 代码中显式指定 ID，或者在 SQL 脚本中检查是否包含了正确的 `SET IDENTITY_INSERT [Table] ON` 语句。

### Q3: 脚本中的 `__EFMigrationsHistory` 是什么？
这是 EF Core 自动创建的一张表，用于记录已经应用了哪些迁移。幂等脚本会生成类似这样的 SQL：

```sql
IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = '20251228072838_InitialCreate')
BEGIN
    CREATE TABLE ...
    INSERT INTO [__EFMigrationsHistory] ...
END
```
这保证了即使脚本被重复执行，也不会重复创建表或报错。
