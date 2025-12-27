-- =============================================
-- 脚本名称: monitor_live_sessions.sql
-- 脚本目标: 实时监控数据库连接、会话与阻塞情况
-- 包含功能:
-- 1. 活跃会话与执行语句 (sys.dm_exec_requests)
-- 2. 阻塞链分析 (Blocking / Deadlocks)
-- 3. 连接数统计 (按用户/主机)
-- 4. 事务与锁信息
-- 5. 数据库负载概览 (Database Load Summary)
-- 6. 活跃会话 (Legacy - sysprocesses)
-- =============================================

-- =============================================
-- 1. 活跃会话 (Active Requests)
-- =============================================
-- 查询 session_id > 50 的所有活跃请求，包含 SQL 文本与等待信息
SELECT 
    r.session_id, 
    r.status, 
    r.command,
    DB_NAME(r.database_id) as database_name,
    r.cpu_time, 
    r.total_elapsed_time,
    r.wait_type,
    r.wait_time,
    r.blocking_session_id,
    SUBSTRING(st.text, (r.statement_start_offset/2)+1,   
        ((CASE r.statement_end_offset  
          WHEN -1 THEN DATALENGTH(st.text)  
         ELSE r.statement_end_offset  
         END - r.statement_start_offset)/2) + 1) AS statement_text,
    s.login_name,
    s.host_name,
    s.program_name
FROM sys.dm_exec_requests r
JOIN sys.dm_exec_sessions s ON r.session_id = s.session_id
CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) as st
WHERE r.session_id > 50
ORDER BY r.cpu_time DESC;
GO

-- =============================================
-- 2. 阻塞与死锁分析
-- =============================================
-- 查找 SQL 阻塞进程，高并发情况下使用
SELECT  t1.request_session_id AS 'wait_sid' ,
        t1.resource_type AS '锁类型' ,
        DB_NAME(resource_database_id) AS '库名称' ,
        t1.request_mode AS 'wait锁类型' ,
        t2.wait_duration_ms AS 'wait_time_ms' ,
        ( SELECT    SUBSTRING(qt.text, r.statement_start_offset / 2 + 1,
                              ( CASE WHEN r.statement_end_offset = -1
                                     THEN DATALENGTH(qt.text)
                                     ELSE r.statement_end_offset
                                END - r.statement_start_offset ) / 2 + 1)
          FROM      sys.dm_exec_requests AS r
                    CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) AS qt
          WHERE     r.session_id = t1.request_session_id
        ) AS 'wait 运行的SQL语句' ,
        t2.blocking_session_id AS '锁定sid' ,
        ( SELECT    text
          FROM      sys.sysprocesses AS p
                    CROSS APPLY sys.dm_exec_sql_text(p.sql_handle)
          WHERE     p.spid = t2.blocking_session_id
        ) AS '锁定SQL'
FROM    sys.dm_tran_locks AS t1
        INNER JOIN sys.dm_os_waiting_tasks AS t2 ON t1.lock_owner_address = t2.resource_address;
GO

-- 简单对象锁检查
SELECT OBJECT_NAME(resource_associated_entity_id) AS tableName,
       request_session_id AS pid
FROM sys.dm_tran_locks
WHERE resource_type = 'OBJECT';
GO

-- =============================================
-- 3. 连接数统计
-- =============================================
-- 检查当前服务器有多少连接请求 (详细列表)
SELECT * FROM sys.dm_exec_sessions WHERE host_name IS NOT NULL;

-- 按用户统计
SELECT login_name, COUNT(0) AS user_count
FROM sys.dm_exec_sessions
WHERE session_id > 50
GROUP BY login_name 
ORDER BY 2 DESC;

-- 按主机统计
SELECT host_name, COUNT(0) AS host_count
FROM sys.dm_exec_sessions
WHERE session_id > 50
GROUP BY host_name 
ORDER BY 2 DESC;
GO

-- =============================================
-- 4. 事务信息
-- =============================================
SELECT * FROM sys.dm_tran_active_transactions;
GO

-- =============================================
-- 5. 数据库负载概览 (Database Load Summary)
-- =============================================
-- 统计各数据库的连接数、阻塞数、资源占用 (基于 sysprocesses)
SELECT SUBSTRING(a.name, 0, 20) AS [数据库名],
       [连接数] = (SELECT COUNT(*) FROM master..sysprocesses b WHERE a.dbid = b.dbid),
       [阻塞进程] = (SELECT COUNT(*) FROM master..sysprocesses b WHERE a.dbid = b.dbid AND blocked <> 0),
       [总内存] = ISNULL((SELECT SUM(memusage) FROM master..sysprocesses b WHERE a.dbid = b.dbid), 0),
       [总IO] = ISNULL((SELECT SUM(physical_io) FROM master..sysprocesses b WHERE a.dbid = b.dbid), 0),
       [总CPU] = ISNULL((SELECT SUM(cpu) FROM master..sysprocesses b WHERE a.dbid = b.dbid), 0),
       [总等待时间] = ISNULL((SELECT SUM(waittime) FROM master..sysprocesses b WHERE a.dbid = b.dbid), 0)
FROM master.dbo.sysdatabases a WITH (NOLOCK)
WHERE DATABASEPROPERTYEX(a.name, 'Status') = 'ONLINE'
ORDER BY [数据库名];
GO

-- =============================================
-- 6. 活跃会话 (Legacy - sysprocesses)
-- =============================================
-- 传统方式查看活跃会话 (兼容性好)
SELECT spid,
       blocked,
       DB_NAME(sp.dbid) AS DBName,
       program_name,
       waitresource,
       lastwaittype,
       sp.loginame,
       sp.hostname,
       A.[text] AS [TextData],
       SUBSTRING(A.text, sp.stmt_start / 2,
           (CASE WHEN sp.stmt_end = -1 THEN DATALENGTH(A.text) ELSE sp.stmt_end END - sp.stmt_start) / 2) AS [current_cmd]
FROM sys.sysprocesses AS sp
OUTER APPLY sys.dm_exec_sql_text(sp.sql_handle) AS A
WHERE spid > 50 AND status <> 'sleeping';
GO
