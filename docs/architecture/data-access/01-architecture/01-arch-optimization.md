---
title: 数据访问层 (DBFactory) 重构优化方案
---

# 数据访问层 (DBFactory) 重构优化方案

## 1. 现状分析

当前的 `AppDbContext.cs` 承担了过多的职责，导致代码臃肿、难以维护，主要存在以下问题：

1.  **代码杂糅 (God Class)**：`OnModelCreating` 方法中混合了 表名映射、索引配置、关系配置、全局过滤器配置 以及 **大量的种子数据加载逻辑**。
2.  **启动性能与依赖**：在 `OnModelCreating` 中读取 JSON 文件进行 `HasData` 数据填充，会导致每次构建 Model（包括运行迁移命令时）都需要访问磁盘 I/O，且强依赖文件路径，容易引发 `FileNotFoundException`。
3.  **协作冲突**：所有实体的配置都写在一个文件中，多人开发不同模块时容易产生 Git 冲突。
4.  **扩展性差**：新增实体需要修改 `AppDbContext` 的多个位置（DbSet、OnModelCreating），不符合开闭原则。

---

## 2. 重构目标

针对 1-10 人规模的小型团队，我们建议采用 **"适度拆分、约定优于配置"** 的原则，既不引入过度的架构复杂度，又能保证代码的清晰和可维护性。

**目标架构：**
*   **配置分离**：使用 `IEntityTypeConfiguration<T>` 将每个实体的配置拆分到单独的文件。
*   **种子数据解耦**：将数据播种（Seeding）逻辑从 `DbContext` 中移除，改为应用启动时的独立服务。
*   **审计拦截器**：使用 EF Core 拦截器（Interceptors）处理审计字段（`CreatedBy`, `ModifiedTime`），替代重写 `SaveChanges`。

---

## 3. 具体实施方案

### 3.1 拆分实体配置 (Entity Configuration)

不要在 `OnModelCreating` 中写一长串的 `modelBuilder.Entity<T>(...)`。

**做法**：
1.  在 `DBFactory` 下新建 `Configurations` 文件夹。
2.  为每个实体（或每个模块）创建一个配置类，实现 `IEntityTypeConfiguration<T>`。

**示例代码**：

```csharp
// 文件: DBFactory/Configurations/Testing/QuestionConfiguration.cs
public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");
        
        // 索引配置
        builder.HasIndex(x => x.CategoryId);
        builder.HasIndex(x => x.CourseId);

        // 关系配置 (不级联)
        builder.HasOne<QuestionCategory>()
               .WithMany()
               .HasForeignKey(x => x.CategoryId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}
```

**改造 AppDbContext**：

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // 一行代码自动加载当前程序集下所有的 IEntityTypeConfiguration 实现
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

    // 仅保留全局性的配置，如全局查询过滤器
    ConfigureDataScopeFilters(modelBuilder);
}
```

### 3.2 独立种子数据服务 (Data Seeder)

移除 `AppDbContext` 中的 `File.ReadAllText` 和 `HasData` 代码。这些数据属于"运行时初始数据"，不应硬编码在"架构定义"中。

**做法**：
1.  创建 `IDataSeeder` 接口和实现类 `JsonDataSeeder`。
2.  在 `Program.cs` 应用启动完成后调用。

**示例代码**：

```csharp
public class JsonDataSeeder
{
    private readonly AppDbContext _context;
    
    public async Task SeedAsync()
    {
        // 检查是否已有数据
        if (!await _context.SysConfigs.AnyAsync())
        {
            var data = await File.ReadAllTextAsync("DataSeed/sysconfig.json");
            var entities = JsonHelper.ToJson<List<SysConfig>>(data);
            await _context.SysConfigs.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
        }
        // ... 其他表的处理
    }
}
```

**优势**：
*   迁移文件（Migrations）会变得非常干净，不再包含成百上千行的 Insert Data 语句。
*   可以灵活控制是否覆盖数据、是否仅在开发环境运行。

### 3.3 使用拦截器处理审计 (Audit Interceptor)

目前的审计逻辑写在 `SaveChanges` 重写方法中。EF Core 5.0+ 推荐使用 `SaveChangesInterceptor`。

**做法**：
1.  创建 `DBFactory/Interceptors/AuditInterceptor.cs`。
2.  继承 `SaveChangesInterceptor`，重写 `SavingChanges` 方法。
3.  在 `DbContextOption` 或 `AddDbContext` 时注册拦截器。

```csharp
public class AuditInterceptor : SaveChangesInterceptor
{
    // 可以注入 ICurrentUserAccessor 获取当前用户
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        var context = eventData.Context;
        // ... 执行原本在 SaveChanges 中的审计逻辑
        return base.SavingChanges(eventData, result);
    }
}
```

---

## 4. 目录结构建议

重构后的 `DBFactory` 目录结构：

```text
DBFactory/
├── Database/
│   ├── AppDbContext.cs          // 极简，只包含 DbSet 和 ApplyConfigurations
│   ├── DbContextFactory.cs
├── Configurations/              // [新增] 存放实体配置
│   ├── System/                  // 按模块分文件夹
│   │   ├── UserConfiguration.cs
│   │   └── RoleConfiguration.cs
│   ├── Testing/
│   │   └── QuestionConfiguration.cs
├── Seeders/                     // [新增] 种子数据服务
│   ├── IDataSeeder.cs
│   └── JsonDataSeeder.cs
├── Interceptors/                // [新增] 拦截器
│   └── AuditInterceptor.cs
├── DataSeed/                    // JSON 文件保持不变
└── Migrations/                  // 自动生成的迁移文件
```

## 5. 总结

对于 10 人左右的团队，这种结构提供了最好的平衡：
1.  **清晰**：新成员看 `Configurations` 文件夹就能了解数据库设计，不用在几千行的 Context 中翻找。
2.  **安全**：种子数据逻辑分离，避免了迁移时的意外数据覆盖。
3.  **高效**：减少了 Git 冲突，每个人只修改自己模块的 Configuration 文件。
