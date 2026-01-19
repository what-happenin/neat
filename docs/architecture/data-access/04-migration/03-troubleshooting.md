---
title: 常见问题与故障排除 (Troubleshooting)
---

# 常见问题与故障排除 (Troubleshooting)

## 1. IDENTITY_INSERT errors

**errors信息**:
> Cannot insert explicit value for identity column in table 'Questions' when IDENTITY_INSERT is set to OFF.

**原因**:
尝试在种子数据中插入带有显式 ID 的记录，但 SQL Server 默认禁止插入自增列。

**解决方案**:
在 Seeder 代码中使用 `SeedHelper.InsertWithIdentityAsync` 方法，它会自动处理 `SET IDENTITY_INSERT ON/OFF`。

```csharp
// errors写法
// context.SysOrg.AddRange(orgs);
// await context.SaveChangesAsync();

// 正确写法
await SeedHelper.InsertWithIdentityAsync(context, orgs);
```

## 2. 迁移文件冲突

**现象**:
多人开发时，`Migrations` 目录下出现多个基于同一父节点的迁移，导致 `ModelSnapshot` 冲突。

**解决方案**:
1.  撤销你的迁移：`dotnet ef migrations remove`
2.  拉取最新代码：`git pull`
3.  更新本地数据库：`dotnet ef database update`
4.  重新生成迁移：`dotnet ef migrations add <Name>`

## 3. 脚本执行报错 "Table already exists"

**原因**:
生成的 SQL 脚本不是幂等的，或者 `__EFMigrationsHistory` 表缺失/数据不全。

**解决方案**:
1.  始终使用 `--idempotent` 参数生成脚本。
2.  确保生产数据库中有 `__EFMigrationsHistory` 表。如果是手动初始化的数据库，可能需要手动插入对应的 Migration ID 记录。

## 4. "The sequence has been exhausted" (SQL Server)

**原因**:
手动插入了大量 ID 很大的数据，导致自增序列值小于当前最大 ID，下次插入时可能会冲突。

**解决方案**:
在种子数据插入后，重置自增序列（DBCC CHECKIDENT）。
*注：EF Core 通常会自动处理，但在混合手动 SQL 插入时需注意。*
