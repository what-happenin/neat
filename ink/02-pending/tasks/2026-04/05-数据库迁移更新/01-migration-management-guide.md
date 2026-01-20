# 数据库迁移管理与常见问题解答

本文档旨在解决关于版本边界界定、脚本生成策略及 Migration 文件管理的疑问。

## 1. 版本边界与分解线 (Version Boundary)

### Q: 如何确定 v0.0.1 到 v0.1.0 的分解线？

**A: 分解线由 Migration ID (迁移ID) 确定。**

在 EF Core 中，数据库的状态由 `__EFMigrationsHistory` 表中记录的最后一条 Migration ID 决定。
*   **v0.0.1 (基准版本)**: 对应于 `20251228072838_InitialCreate`。这是线上初始安装时的状态。
*   **v0.1.0 (开发版本)**: 包含从 `InitialCreate` 之后的所有新迁移 (如 `AddRefineTemplates`, `UpdateSysOrgStructure` 等)。

**确定方法**:
查看 `database/scripts/v0.0.1/01_init_full.sql` 或生产环境数据库的 `__EFMigrationsHistory` 表，找到最后应用的 Migration ID。这个 ID 就是生成下一版本增量脚本的“起点” (FromMigration)。

---

## 2. 幂等增量脚本生成 (Idempotent Delta Script)

### Q: v0.1.0 的更新脚本应该包含什么？

**A: 仅包含 v0.0.1 之后的新增变更，不包含初始建表语句。**

我们使用 `dotnet ef migrations script <FromMigration>` 命令生成增量脚本。
*   **FromMigration**: 指定为 v0.0.1 的结束点 (`20251228072838_InitialCreate`)。
*   **ToMigration**: 默认为最新 (Latest)。
*   **--idempotent**: 必须加上，确保脚本包含 `IF NOT EXISTS` 检查，避免重复执行报错。

**执行命令**:
```powershell
# 在 server 目录下执行
dotnet ef migrations script 20251228072838_InitialCreate --idempotent --output ../database/scripts/v0.1.0/02_update_v0.0.1_to_v0.1.0.sql --project DataAccess/DataAccess.csproj --startup-project Web/Web.csproj --context AppDbContext
```

生成的 `02_update_v0.0.1_to_v0.1.0.sql` 仅包含 `InitialCreate` **之后** 的所有变更（如新增表、修改字段等），完全符合从 v0.0.1 升级到 v0.1.0 的需求。

---

## 3. Migration 文件管理

### Q: DataAccess/Migrations 下的文件越来越多，如何管理？可以合并吗？

**A: 推荐保留历史，但在特定的大版本节点可以进行“压缩 (Squash)”。**

#### 方案 A: 保留所有文件 (推荐标准做法)
*   **优点**: 完整的源代码级变更历史，方便回溯、Revert 任何一次微小的结构变更。
*   **缺点**: 文件数量多，看着乱。
*   **结论**: 只要编译速度不受影响，通常建议保留。EF Core 能够很好地处理数百个迁移文件。

#### 方案 B: 压缩/重置迁移 (Squashing)
如果你觉得文件实在太多（例如超过 50 个），或者准备发布 v2.0 大版本，可以进行“压缩”。

**操作步骤**:
1.  **备份数据库**: 确保所有环境数据安全。
2.  **删除文件**: 删除 `server/DataAccess/Migrations` 文件夹下的所有 `.cs` 文件（保留文件夹）。
3.  **重置本地库**: 删除本地开发库中的 `__EFMigrationsHistory` 表（或直接重建本地库）。
4.  **重新初始化**:
    ```powershell
    dotnet ef migrations add InitialCreate_v2 -c AppDbContext ...
    ```
    这会根据当前的 Entity 状态生成这一个全新的、巨大的 `Up()` 方法。

**风险与代价**:
*   **生产环境不兼容**: 生产环境的 `__EFMigrationsHistory` 记录的是旧的 ID (e.g. `20251228...`)。如果你发布了新的 `InitialCreate_v2`，EF Core 无法自动识别它是旧迁移的“总和”。
*   **解决办法**:
    *   **脚本发布**: 因为我们使用 SQL 脚本发布 (One Script Per Release)，运维执行的是 SQL。只要新的 SQL 结构正确，生产库就能工作。
    *   **历史表修正**: 可以在发布 SQL 中手动清空生产库的 `__EFMigrationsHistory` 并插入新的 `InitialCreate_v2` 记录（高风险，需谨慎）。

#### 建议方案
*   **当前阶段 (v0.x - v1.0)**: **不要合并**。保持完整的演进记录，直到 v1.0 正式版发布。
*   **未来阶段 (v2.0)**: 在 v2.0 开发启动时，执行一次 Squashing，作为新的起点。

---

## 4. 总结

1.  **分解线**: 以 `InitialCreate` (20251228) 为界。
2.  **脚本**: 已为您重新生成 `database/scripts/v0.1.0/02_update_v0.0.1_to_v0.1.0.sql`，它是纯增量的、幂等的。
3.  **文件清理**: 已删除 `v0.1.0` 目录下旧的混淆文件。
