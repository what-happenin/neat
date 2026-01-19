---
title: 生产部署与脚本管理 (Production Deployment)
---

# 生产部署与脚本管理 (Production Deployment)

本文档规范了数据库脚本的版本管理、生成方式及目录结构，适用于生产环境发布。

## 1. 脚本管理策略

我们采用 **版本化目录** + **幂等脚本** 的管理策略。

### 1.1 目录结构
所有数据库脚本统一存放在 `database/scripts` 目录下：

```text
database/
  └── scripts/
      ├── v1.0.0/                  # 版本号目录
      │   ├── 01_init_full.sql     # 全量初始化脚本 (适合新部署)
      │   └── README.txt           # 版本说明
      ├── v1.1.0/
      │   ├── 01_org_update.sql    # 增量更新脚本
      │   └── 02_fix_data.sql      # 数据修复脚本 (如果有)
      └── ...
```

### 1.2 脚本类型
1.  **全量脚本 (Full Script)**: 包含从零开始创建整个数据库的 SQL。通常命名为 `init_full.sql`。
2.  **增量脚本 (Delta Script)**: 包含从上一版本升级到当前版本的 SQL。通常命名为 `update_xxx.sql`。

## 2. 生成生产环境脚本

**必须使用 `--idempotent` (`-i`) 参数**。
幂等脚本包含 `IF NOT EXISTS` 检查，确保即使脚本被重复执行，或者部分迁移已应用，也不会报错或破坏数据。

### 场景 A: 生成全量脚本 (用于新环境)
适用于全新部署系统。

```powershell
# 生成从初始状态到最新迁移的脚本
dotnet ef migrations script --idempotent --output database/scripts/v1.0.0/01_init_full.sql -p server/DBFactory -s server/API
```

### 场景 B: 生成增量脚本 (用于升级)
适用于已部署系统的升级。需要指定**上一版本的最后一次 Migration ID**。

1.  **查看迁移历史**:
    ```powershell
    dotnet ef migrations list -p server/DBFactory -s server/API
    ```
    找到上一版本对应的 Migration ID (例如 `20251228_InitialCreate`)。

2.  **生成增量脚本**:
    ```powershell
    # 语法: dotnet ef migrations script <FromMigration> <ToMigration>
    # From: 上一版本的 Migration ID (不包含该迁移本身)
    # To: 最新版本 (省略则默认为最新)
    
    dotnet ef migrations script 20251228072838_InitialCreate --idempotent --output database/scripts/v1.1.0/01_org_update.sql -p server/DBFactory -s server/API
    ```

## 3. 发布流程 (Release Strategy)

为了避免手动执行多个零散脚本，我们采用 **"一版本一脚本" (One Script Per Release)** 策略。

1.  **确定版本**: 假设当前要发布 `v0.0.2`。
2.  **创建目录**: `database/scripts/v0.0.2`。
3.  **生成增量**: 找到 `v0.0.1` 时的最后一个 Migration ID，执行 `dotnet ef migrations script <LastId_of_v0.0.1> ...`。
    *   这会自动将开发期间产生的 10 个、20 个 Migration 合并为一个 SQL 文件。
4.  **生成全量 (可选)**: 同时生成一份最新的 `init_full.sql` 放入该目录，供新部署使用。
5.  **提交**: 将生成的 SQL 文件提交到 Git，打上 Tag `v0.0.2`。
6.  **部署**: 运维人员只需执行 `v0.0.2/01_update_v0.0.1_to_v0.0.2.sql`。

## 4. 常见问题

- **Q: 为什么生成的脚本里有 CREATE TABLE 即使表已存在?**
  A: 如果没有指定 `<FromMigration>`，默认会生成所有历史脚本。请务必指定起始迁移 ID。另外，使用了 `--idempotent` 后，脚本会包裹在 `IF NOT EXISTS` 中，即使有 `CREATE TABLE` 也是安全的（只要迁移历史表 `__EFMigrationsHistory` 记录正确）。

- **Q: 生产环境手动修改过表结构怎么办?**
  A: EF Core 依赖 `__EFMigrationsHistory` 表。如果手动修改了结构但没更新历史表，迁移脚本可能会失败。原则上禁止手动修改生产环境表结构。
