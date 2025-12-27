-- =============================================
-- 脚本名称: monitor_resource_usage.sql
-- 脚本目标: 监控 SQL Server 实例级别的资源使用情况 (CPU & 内存)
-- 包含功能:
-- 1. CPU 使用率 (按调度器)
-- 2. 内存使用概览 (Buffer Pool, Plan Cache)
-- 3. 内存中缓存的数据页 (按表统计)
-- 4. 执行计划缓存统计
-- =============================================

-- =============================================
-- 1. CPU 使用率检查
-- =============================================
-- 验证 SQL Server 是否导致 CPU 使用率过高
-- 任务管理器：在“进程”选项卡上，检查“64 位版本的 SQL Server Windows NT”的“CPU”列的值是否接近 100%

-- 了解查询当前在总 CPU 使用率中的占比 (采样 5秒)
DECLARE @init_sum_cpu_time int,
        @utilizedCpuCount int 
-- Get CPU count used by SQL Server
SELECT @utilizedCpuCount = COUNT( * )
FROM sys.dm_os_schedulers
WHERE status = 'VISIBLE ONLINE' 

-- Calculate the CPU usage by queries OVER a 5 sec interval 
SELECT @init_sum_cpu_time = SUM(cpu_time)
FROM sys.dm_exec_requests 

WAITFOR DELAY '00:00:05'

SELECT CONVERT(DECIMAL(5, 2),
         ((SUM(cpu_time) - @init_sum_cpu_time) / (@utilizedCpuCount * 5000.00)) * 100) AS [CPU From Queries AS Percent of Total CPU Capacity]
FROM sys.dm_exec_requests;
GO

-- =============================================
-- 2. 内存使用概览
-- =============================================
-- 查询 SqlServer 总体的内存使用情况
SELECT type
      , sum(virtual_memory_reserved_kb) as VM_Reserved_KB
      , sum(virtual_memory_committed_kb) as VM_Commited_KB
      , sum(awe_allocated_kb) as AWE_Allocated_KB
      , sum(shared_memory_reserved_kb) as Shared_Reserved_KB
      , sum(shared_memory_committed_kb) as Shared_Commited_KB
FROM sys.dm_os_memory_clerks
GROUP BY type
ORDER BY sum(virtual_memory_committed_kb) DESC;
GO

-- =============================================
-- 3. 缓冲池(Buffer Pool) 统计
-- =============================================
-- 查询当前数据库缓存的所有数据页面，哪些数据表，缓存的数据页面数量
-- 从这些信息可以看出，系统经常要访问的都是哪些表，有多大？
SELECT 
    p.object_id, 
    object_name = OBJECT_NAME(p.object_id), 
    p.index_id, 
    buffer_pages = COUNT(*) 
FROM sys.allocation_units a, 
    sys.dm_os_buffer_descriptors b, 
    sys.partitions p 
WHERE a.allocation_unit_id = b.allocation_unit_id 
    AND a.container_id = p.hobt_id 
    AND b.database_id = DB_ID()
GROUP BY p.object_id, p.index_id 
ORDER BY buffer_pages DESC;
GO

-- =============================================
-- 4. 执行计划缓存统计
-- =============================================
-- 查询缓存的各类执行计划，及分别占了多少内存
-- 可以对比动态查询与参数化SQL（预定义语句）的缓存量
SELECT cacheobjtype
      , objtype
      , sum(cast(size_in_bytes as bigint))/1024 as size_in_kb
      , count(bucketid) as cache_count
FROM sys.dm_exec_cached_plans
GROUP BY cacheobjtype, objtype
ORDER BY cacheobjtype, objtype;
GO
