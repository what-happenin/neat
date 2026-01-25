---
title: 数据访问层 (DBFactory) 开发文档
order: 2
lastUpdated: true
---

# 数据访问层 (DBFactory) 开发文档

## 1. 概述

为了支持团队协作开发并保持 `AppDbContext` 的整洁，我们对数据访问层进行了重构。采用了 `IEntityTypeConfiguration<T>` 接口将实体配置分离到独立的文件中，并按模块进行组织。

## 2. 目录结构

```
Server/DBFactory/
├── Configurations/       # 实体配置文件存放目录
│   ├── TestingModuleConfiguration.cs    # 测评模块配置
│   ├── IdentityModuleConfiguration.cs   # 身份认证模块配置
│   └── ...
├── Database/
│   ├── AppDbContext.cs   # 数据库上下文核心类
│   └── ...
├── Seeders/              # 种子数据处理逻辑
│   └── JsonDataSeeder.cs # JSON 数据播种器
└── DataSeed/             # JSON 种子数据文件
```

## 3. 开发指南

### 3.1 添加新实体配置

当需要配置实体的表名、索引、关系时，请遵循以下规则：

1.  **按模块归类**：不要为每个实体创建一个文件。而是将同一模块的实体配置放在一个文件中，例如 `LearningModuleConfiguration.cs`。
2.  **使用 Region**：在模块配置文件中，使用 `#region` 分隔不同实体的配置代码。
3.  **实现接口**：让配置类实现 `IEntityTypeConfiguration<T>` 接口。

**示例代码：**

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Models.Learning;

namespace DBFactory.Configurations
{
    public class LearningModuleConfiguration : IEntityTypeConfiguration<Course>,
                                               IEntityTypeConfiguration<Chapter>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            #region Course 配置
            builder.ToTable("Courses");
            builder.HasIndex(x => x.Title);
            #endregion
        }

        public void Configure(EntityTypeBuilder<Chapter> builder)
        {
            #region Chapter 配置
            builder.ToTable("Chapters");
            builder.HasOne(x => x.Course)
                   .WithMany(x => x.Chapters)
                   .HasForeignKey(x => x.CourseId);
            #endregion
        }
    }
}
```

### 3.2 注册配置

无需手动在 `AppDbContext.cs` 中注册。`AppDbContext` 会自动扫描并加载当前程序集中所有实现了 `IEntityTypeConfiguration<T>` 的类：

```csharp
// AppDbContext.cs
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // 自动加载所有模块配置
    modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
}
```

### 3.3 添加种子数据

种子数据通过 `Seeders/JsonDataSeeder.cs` 进行管理，并实现了 `IDataSeeder` 接口。

1.  将 JSON 数据文件放入 `Server/DBFactory/DataSeed/` 目录。
2.  在 `JsonDataSeeder.cs` 的 `SeedAsync` 方法中添加调用：

```csharp
// JsonDataSeeder.cs
public async Task SeedAsync()
{
    // ...
    await SeedEntityAsync<NewEntity>(seedPath, "new_entity_data.json");
}
```

注意：种子数据是在应用程序启动时（`Program.cs`）通过 DI 容器解析 `IDataSeeder` 并调用的，不再依赖 `AppDbContext.OnModelCreating`。

### 3.4 审计与自动填充

系统使用 EF Core 拦截器 (`AuditInterceptor`) 自动处理审计字段和数据归属。

*   **IAuditableEntity**: 自动填充 `CreatedTime`, `CreatedBy`, `ModifiedTime`, `ModifiedBy`。
*   **IDataScoped**: 自动填充 `CreateId` (当前用户ID)。

无需在 `AppDbContext.SaveChanges` 中手动处理。

### 3.5 服务注册

所有数据库相关服务在 `API/Extensions/DatabaseExtensions.cs` 中统一注册：

*   `AddDbContext<AppDbContext>`
*   `AddSingleton<AuditInterceptor>`
*   `AddScoped<IDataSeeder, JsonDataSeeder>`

## 4. 最佳实践

*   **保持 AppDbContext 整洁**：`AppDbContext` 只应包含 `DbSet` 属性定义和全局性的配置（如全局过滤器）。具体的实体配置逻辑必须移至 `Configurations` 目录。
*   **团队协作**：不同成员负责不同模块时，只需修改对应的模块配置文件，减少代码冲突。
*   **性能优化**：种子数据使用异步批量插入，且仅在表为空时执行。审计逻辑使用拦截器，避免污染 Context 逻辑。
*   **命名规范**：模块配置文件命名为 `XxxModuleConfiguration.cs`。

## 5. 数据权限 (Data Scope)

`AppDbContext` 集成了数据权限过滤功能：

*   实现 `IDataScoped` 接口的实体会自动应用过滤。
*   默认策略：普通用户只能查询自己创建的数据 (`CreateId == CurrentUserId`)。
*   超级管理员 (`IsSuperAdmin = true`) 可绕过过滤。
