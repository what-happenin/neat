---
title: 数据种子开发指南
order: 2
lastUpdated: true
---

# 数据种子开发指南

本文档详细介绍了 EDUA 项目中数据种子（Seed Data）的开发规范与使用指南。

## 1. 简介

数据种子用于在应用程序启动或数据库初始化时，预先填充必要的初始数据（如管理员账号、基础配置）或测试数据（如演示课程、题库）。

EDUA 项目采用 `IDataSeeder` 接口统一管理所有种子数据的执行逻辑。

## 2. 核心接口设计

### IDataSeeder

所有数据种子类必须实现 `IDataSeeder` 接口：

```csharp
public interface IDataSeeder
{
    // 种子数据的执行顺序（数值越小越先执行）
    int Order { get; }

    // 适用的环境（Development, Production, All）
    string Environment { get; }

    // 执行种子数据填充逻辑
    Task SeedAsync();
}
```

### 依赖注入

种子类需要在 `DatabaseExtensions.cs` 中注册为 Scoped 服务：

```csharp
services.AddScoped<IDataSeeder, JsonDataSeeder>(); // 基础配置
services.AddScoped<IDataSeeder, MenuSeeder>();     // 菜单权限
services.AddScoped<IDataSeeder, DemoDataSeeder>(); // 演示数据
```

## 3. DemoDataSeeder 详解

`DemoDataSeeder` 是专门用于生成演示环境测试数据的种子类，主要包含：

- 课程 (Course)
- 题库 (QuestionBank)
- 题目分类 (QuestionCategory)
- 题目 (Question)

### 3.1 显式 ID 与 IDENTITY_INSERT

为了保证测试数据之间关联关系的稳定性（例如题目必须关联到特定的分类 ID），我们在代码中**显式指定了所有实体的主键 ID**。

**关键注意事项**：
SQL Server 的自增列（Identity Column）默认不允许插入显式值。为了解决这个问题，`DemoDataSeeder` 在插入数据时会自动处理 `IDENTITY_INSERT` 设置。

**开发规范**：

1. **必须指定 ID**：在 `DemoDataSeeder.Data.cs` 中添加新数据时，必须手动分配唯一的 `Id` 值。
2. **避免冲突**：请使用 4000+ 或更高的 ID 段，避免与用户生成的正常数据冲突。

**errors示例**：

```csharp
// errors：未指定 Id，会导致 "IDENTITY_INSERT is set to ON" errors
new() { Title = "新题目", ... }
```

**正确示例**：

```csharp
// 正确：显式指定 Id
new() { Id = 4050, Title = "新题目", ... }
```

### 3.2 数据层级关系

- **QuestionBank (题库)** 关联 **Course (课程)**
- **QuestionCategory (分类)** 关联 **QuestionBank (题库)**
  - 分类支持树形结构 (ParentId, Level, Path)
- **Question (题目)** 关联 **QuestionCategory (分类)**

## 4. 如何添加新的演示数据

1. 打开 `server/DBFactory/Seeders/DemoDataSeeder.Data.cs`。
2. 在对应的 List 集合（如 `Questions`）中添加新的对象。
3. 确保分配一个新的、唯一的 `Id`。
4. 重新运行应用程序，种子数据将在数据库初始化阶段自动应用。

## 5. 常见问题

### Q: 报错 "When IDENTITY_INSERT is set to ON..."

**A:** 这通常是因为您在 `DemoDataSeeder.Data.cs` 中添加了新数据，但忘记给它赋值 `Id` 属性。请检查并补充 `Id`。

### Q: 生产环境会执行 DemoDataSeeder 吗？

**A:** 默认配置下，`DemoDataSeeder` 的 `Environment` 属性通常设置为 `Development`，因此不会在生产环境执行。请检查 `DemoDataSeeder.cs` 中的配置。
