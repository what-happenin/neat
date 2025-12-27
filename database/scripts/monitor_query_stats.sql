-- =============================================
-- 脚本名称: monitor_query_stats.sql
-- 脚本目标: 识别高负载查询与优化建议
-- 包含功能:
-- 1. Top N CPU 消耗查询
-- 2. Top N IO 消耗查询 (逻辑读/写)
-- 3. 缺失索引建议 (Missing Indexes)
-- 4. 历史高频查询统计
-- =============================================

-- =============================================
-- 1. Top CPU 消耗查询 (当前正在运行或历史累计)
-- =============================================
SELECT TOP 10 
    total_worker_time/execution_count AS [Avg CPU Time],  
    execution_count,
    SUBSTRING(st.text, (qs.statement_start_offset/2)+1,   
        ((CASE qs.statement_end_offset  
          WHEN -1 THEN DATALENGTH(st.text)  
         ELSE qs.statement_end_offset  
         END - qs.statement_start_offset)/2) + 1) AS statement_text,
    qp.query_plan
FROM sys.dm_exec_query_stats AS qs  
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) AS st  
CROSS APPLY sys.dm_exec_query_plan(qs.plan_handle) AS qp
ORDER BY total_worker_time/execution_count DESC; 
GO

-- =============================================
-- 2. Top IO / 时间消耗综合统计
-- =============================================
SELECT TOP 20
    (total_elapsed_time / execution_count)/1000 AS N'平均时间ms'
    ,total_elapsed_time/1000 AS N'总花费时间ms'
    ,total_worker_time/1000 AS N'所用的CPU总时间ms'
    ,total_physical_reads AS N'物理读取总次数'
    ,total_logical_reads/execution_count AS N'每次逻辑读次数'
    ,total_logical_reads AS N'逻辑读取总次数'
    ,total_logical_writes AS N'逻辑写入总次数'
    ,execution_count AS N'执行次数'
    ,SUBSTRING(st.text, (qs.statement_start_offset/2) + 1,
    ((CASE statement_end_offset
    WHEN -1 THEN DATALENGTH(st.text)
    ELSE qs.statement_end_offset END
    - qs.statement_start_offset)/2) + 1) AS N'执行语句'
    ,creation_time AS N'语句编译时间'
    ,last_execution_time AS N'上次执行时间'
FROM sys.dm_exec_query_stats AS qs 
CROSS APPLY sys.dm_exec_sql_text(qs.sql_handle) st
WHERE SUBSTRING(st.text, (qs.statement_start_offset/2) + 1,
    ((CASE statement_end_offset
    WHEN -1 THEN DATALENGTH(st.text)
    ELSE qs.statement_end_offset END
    - qs.statement_start_offset)/2) + 1) NOT LIKE 'tch%' -- 排除部分系统查询
ORDER BY total_elapsed_time / execution_count DESC;
GO

-- =============================================
-- 3. 缺失索引建议 (Missing Indexes)
-- =============================================
-- 使用以下查询检查是否缺少索引，并应用具有高改进度量值的任何建议索引。 
-- 从输出中具有最高 improvement_measure 值的前 5 或 10 条建议开始。
SELECT TOP 10
    CONVERT(VARCHAR(30), GETDATE(), 126) AS runtime,
    mig.index_group_handle,
    mid.index_handle,
    CONVERT(DECIMAL(28, 1), migs.avg_total_user_cost * migs.avg_user_impact * (migs.user_seeks + migs.user_scans)) AS improvement_measure,
    'CREATE INDEX missing_index_' + CONVERT(VARCHAR, mig.index_group_handle) + '_' + CONVERT(VARCHAR, mid.index_handle) + ' ON ' + mid.statement + ' (' + ISNULL(mid.equality_columns,
        '') + CASE WHEN mid.equality_columns IS NOT NULL
    AND mid.inequality_columns IS NOT NULL THEN ','
    ELSE ''
    END + ISNULL(mid.inequality_columns,
        '') + ')' + ISNULL(' INCLUDE (' + mid.included_columns + ')',
        '') AS create_index_statement,
    migs.user_seeks,
    migs.user_scans,
    migs.avg_total_user_cost,
    migs.avg_user_impact
FROM sys.dm_db_missing_index_groups mig
INNER JOIN sys.dm_db_missing_index_group_stats migs ON migs.group_handle = mig.index_group_handle
INNER JOIN sys.dm_db_missing_index_details mid ON mig.index_handle = mid.index_handle
WHERE CONVERT (DECIMAL (28, 1),
               migs.avg_total_user_cost * migs.avg_user_impact * (migs.user_seeks + migs.user_scans)) > 10
ORDER BY improvement_measure DESC;
GO

-- =============================================
-- 4. 纵向扩展分析
-- =============================================
-- 找出超过单个执行的平均 CPU 占用和最大 CPU 占用的特定阈值且已在系统上多次运行的查询数
DECLARE @cputime_threshold_microsec INT = 200*1000
DECLARE @execution_count_threshold INT = 1000

SELECT qs.total_worker_time/1000 as total_cpu_time_ms,
       qs.max_worker_time/1000 as max_cpu_time_ms,
       (qs.total_worker_time/1000)/execution_count as average_cpu_time_ms,
       qs.execution_count,
       q.[text]
FROM sys.dm_exec_query_stats qs 
CROSS APPLY sys.dm_exec_sql_text(plan_handle) AS q
WHERE (qs.total_worker_time/execution_count > @cputime_threshold_microsec
        OR qs.max_worker_time > @cputime_threshold_microsec )
        AND execution_count > @execution_count_threshold
ORDER BY qs.total_worker_time DESC;
GO
