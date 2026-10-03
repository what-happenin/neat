---
title: 开发工作流
order: 1
lastUpdated: true
---

# 开发工作流

本文档指导开发人员如何使用 Entity Framework Core 进行数据库迁移开发。

## 1. 环境准备

确保已安装 EF Core CLI 工具：

```powershell
dotnet tool install --global dotnet-ef
```

## 2. 常用命令速查

所有命令请在 **解决方案根目录** (`neat/`) 下执行。

| 操作 | 命令 | 说明 |
| :--- | :--- | :--- |
| **创建迁移** | `dotnet ef migrations add <Name> -p server/src/DataAccess -s server/src/Web -c AppDbContext` | 修改实体后生成迁移文件 |
| **更新数据库** | `dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext` | 将迁移应用到本地数据库 |
| **移除迁移** | `dotnet ef migrations remove -p server/src/DataAccess -s server/src/Web -c AppDbContext` | 撤销最近一次未应用的迁移 |
| **生成脚本** | `dotnet ef migrations script -p server/src/DataAccess -s server/src/Web -c AppDbContext` | 生成 SQL 脚本 (详见部署文档) |

> **参数说明**：
>
> - `-p` (`--project`): 指定包含 DbContext 和 Migrations 的项目 (DataAccess)。
> - `-s` (`--startup-project`): 指定启动项目 (Web)，用于解析连接字符串和配置。
> - `-c` (`--context`): **必须指定** `AppDbContext`，因为项目中存在多个 DbContext。

## 3. 标准开发流程

### 步骤 1: 修改实体模型 (Entity)
在 `server/src/Domain` 或 `server/src/DataAccess` 中修改实体类、配置类 (`IEntityTypeConfiguration`)。

### 步骤 2: 生成迁移文件

```powershell
# 命名规范: 动词+名词，如 AddSysOrg, UpdateUserSchema
dotnet ef migrations add UpdateOrgStructure -p server/src/DataAccess -s server/src/Web -c AppDbContext
```

检查 `server/src/DataAccess/Migrations` 下生成的新文件，确认 `Up` 和 `Down` 方法符合预期。

### 步骤 3: 验证本地数据库

```powershell
dotnet ef database update -p server/src/DataAccess -s server/src/Web -c AppDbContext
```

检查本地数据库表结构是否正确更新。

### 步骤 4: 提交代码
将生成的 Migration 文件 (`.cs`) 和 `ModelSnapshot.cs` 一同提交到 Git。

## 4. 注意事项

- **不要手动修改数据库**: 任何手动修改都会导致 EF Core 模型与数据库状态不一致。
- **不要删除 Migrations 文件夹**: 除非你完全确定要重置整个数据库历史（这在团队开发中是灾难性的）。
- **合并冲突**: 如果多人同时提交了 Migration，`ModelSnapshot.cs` 可能会冲突。通常需要重新生成迁移（删除你的迁移 -> 拉取最新代码 -> 重新添加迁移）。
