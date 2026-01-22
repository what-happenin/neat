# SQL Server 性能监控指南

## 1. 监控目标
针对 Neat 项目使用的 SQL Server 数据库，建立一套从开发到生产的性能监控体系，重点关注：
- **慢查询 (Slow Queries)**: 执行时间超过 500ms 的 SQL 语句。
- **索引效率**: 缺失索引、索引碎片、未使用的索引。
- **锁与死锁**: 阻塞检测、死锁图谱。
- **资源瓶颈**: CPU、内存、IO 压力。

## 2. 开发环境监控 (Dev)

### 2.1 EF Core 日志
在 `appsettings.Development.json` 中调整日志级别，直接在控制台查看生成的 SQL。

```json
"Serilog": {
  "MinimumLevel": {
    "Override": {
      "Microsoft.EntityFrameworkCore.Database.Command": "Information" 
    }
  }
}
```
*注意：仅在调试特定慢 SQL 时开启，避免日志刷屏。*

### 2.2 SQL Server Profiler / Extended Events
使用 SSMS (SQL Server Management Studio) 自带的工具跟踪具体业务操作生成的 SQL 语句。
- **重点关注**: `RPC:Completed` 和 `SQL:BatchCompleted` 事件。
- **过滤条件**: `DatabaseName = 'Neat'`。

## 3. 生产环境监控 (Prod)

### 3.1 启用 Query Store (查询存储)
Query Store 是 SQL Server 的"黑匣子"，能自动捕获查询历史、执行计划和运行时统计信息。

**启用脚本**:
```sql
ALTER DATABASE [Neat] SET QUERY_STORE = ON;
ALTER DATABASE [Neat] SET QUERY_STORE (OPERATION_MODE = READ_WRITE);
```

**常用报表 (SSMS)**:
- **Top Resource Consuming Queries**: 最耗资源的查询（CPU/IO）。
- **Regressed Queries**: 性能回退的查询（因执行计划变更导致变慢）。

### 3.2 常用性能分析 DMV 脚本

#### (1) 查找最耗时的 Top 10 查询
```sql
SELECT TOP 10
    qs.total_worker_time / qs.execution_count AS AvgCPU,
    qs.total_elapsed_time / qs.execution_count AS AvgDuration,
    qs.execution_count,
    SUBSTRING(qt.text,qs.statement_start_offset/2 +1, 
    (CASE WHEN qs.statement_end_offset = -1 
    THEN LEN(CONVERT(nvarchar(max), qt.text)) * 2 
    ELSE qs.statement_end_offset END - qs.statement_start_offset)/2) AS QueryText
FROM sys.dm_exec_query_stats AS qs
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS qt
ORDER BY AvgDuration DESC;
```

#### (2) 查找缺失索引建议
SQL Server 会自动记录"如果有这个索引，性能会提升"的建议。
```sql
SELECT
    migs.user_seeks * migs.avg_total_user_cost * (migs.avg_user_impact / 100.0) AS ImprovementMeasure,
    'CREATE INDEX [IX_' + CONVERT(varchar, mig.index_group_handle) + '_' + MID.statement + '] ON ' + MID.statement + ' (' + ISNULL(mid.equality_columns, '') + CASE WHEN mid.equality_columns IS NOT NULL AND mid.inequality_columns IS NOT NULL THEN ',' ELSE '' END + ISNULL(mid.inequality_columns, '') + ')' + ISNULL(' INCLUDE (' + mid.included_columns + ')', '') AS CreateIndexStatement
FROM sys.dm_db_missing_index_groups mig
INNER JOIN sys.dm_db_missing_index_group_stats migs ON migs.group_handle = mig.index_group_handle
INNER JOIN sys.dm_db_missing_index_details mid ON mig.index_handle = mid.index_handle
ORDER BY ImprovementMeasure DESC;
```

#### (3) 查找索引碎片 (Fragmentation)
碎片率 > 30% 建议重建 (Rebuild)，> 5% 建议重组 (Reorganize)。
```sql
SELECT 
    dbtables.[name] AS 'Table',
    dbindexes.[name] AS 'Index',
    indexstats.avg_fragmentation_in_percent,
    indexstats.page_count
FROM sys.dm_db_index_physical_stats (DB_ID(), NULL, NULL, NULL, NULL) AS indexstats
INNER JOIN sys.tables dbtables ON dbtables.[object_id] = indexstats.[object_id]
INNER JOIN sys.indexes dbindexes ON dbindexes.[object_id] = indexstats.[object_id]
AND indexstats.index_id = dbindexes.index_id
WHERE indexstats.database_id = DB_ID()
ORDER BY indexstats.avg_fragmentation_in_percent DESC;
```

## 4. 报警策略
建议结合 Prometheus + Grafana 或云厂商监控（如阿里云 RDS 监控）配置以下报警：
- **CPU 使用率** > 80% (持续 5分钟)
- **磁盘 IOPS** 达到上限
- **死锁 (Deadlock)** 发生次数 > 0
- **数据库连接数** > 80% 池上限
