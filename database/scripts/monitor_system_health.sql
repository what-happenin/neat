-- =============================================
-- 脚本名称: monitor_system_health.sql
-- 脚本目标: 数据库系统层面的健康检查与元数据查询 (包含开发常用工具)
-- 包含功能:
-- 1. 磁盘空间与日志使用率 (兼容 2005-2022)
-- 2. 数据库文件与日志概览
-- 3. 备份历史查询
-- 4. 数据字典 (详细表结构、字段说明)
-- 5. 作业 (Job) 状态
-- 6. 开发辅助工具 (索引脚本生成、依赖分析、外键检查、扩展属性等)
-- =============================================

-- =============================================
-- 1. 磁盘空间与日志使用率
-- =============================================
SET NOCOUNT ON;
-- 检查磁盘分区剩余空间 (适用于 SQL Server 2012+)
IF @@VERSION LIKE 'Microsoft SQL Server 2012%'
   OR @@VERSION LIKE 'Microsoft SQL Server 2014%'
   OR @@VERSION LIKE 'Microsoft SQL Server 2016%'
   OR @@VERSION LIKE 'Microsoft SQL Server 2017%'
   OR @@VERSION LIKE 'Microsoft SQL Server 2019%'
   OR @@VERSION LIKE 'Microsoft SQL Server 2022%'
BEGIN
    SELECT DISTINCT
           LEFT(vs.volume_mount_point, 1) AS '盘符',
           CONVERT(VARCHAR(30), CONVERT(DECIMAL(18, 2), vs.total_bytes / 1073741824.0)) + 'GB ' AS '总大小',
           CONVERT(VARCHAR(30), CONVERT(DECIMAL(18, 2), vs.available_bytes / 1073741824.0)) + 'GB' AS '可用大小',
           CONVERT(
                      VARCHAR(30),
                      CAST((CAST(vs.total_bytes AS FLOAT) - CAST(vs.available_bytes AS FLOAT))
                           / CAST(vs.total_bytes AS FLOAT) AS DECIMAL(18, 2)) * 100
                  ) + '%' AS '磁盘使用率'
    FROM sys.master_files AS f WITH (NOLOCK)
        CROSS APPLY sys.dm_os_volume_stats(f.database_id, f.[file_id]) AS vs
    ORDER BY LEFT(vs.volume_mount_point, 1)
    OPTION (RECOMPILE);
END;
ELSE IF @@VERSION LIKE '%2005%' OR @@VERSION LIKE '%2008%'
BEGIN
    -- Legacy support for 2005/2008 (仅检查可用空间)
    CREATE TABLE #server_disk_usage (
        disk_num NVARCHAR(10),
        total_size_mb NVARCHAR(100) DEFAULT (''),
        free_siez_mb NVARCHAR(100) DEFAULT ('')
    );
    
    INSERT INTO #server_disk_usage (disk_num, free_siez_mb)
    EXEC xp_fixeddrives;
    
    SELECT disk_num AS '盘符',
           free_siez_mb + 'MB' AS '可用空间'
    FROM #server_disk_usage;

    DROP TABLE #server_disk_usage;
END;

-- 检查日志文件空间使用率
DBCC SQLPERF(LOGSPACE);
GO

-- =============================================
-- 2. 数据库关键属性与文件信息
-- =============================================
-- 2.1 概览 (日志使用率等)
SELECT db.[name] AS [Database Name], 
       db.recovery_model_desc AS [Recovery Model],  
       db.log_reuse_wait_desc AS [Log Reuse Wait Description],  
       ls.cntr_value AS [Log Size (KB)], 
       lu.cntr_value AS [Log Used (KB)],  
       CAST(CAST(lu.cntr_value AS FLOAT) / CAST(ls.cntr_value AS FLOAT)AS DECIMAL(18,2)) * 100 AS [Log Used %]
FROM sys.databases AS db WITH (NOLOCK)  
INNER JOIN sys.dm_os_performance_counters AS lu WITH (NOLOCK)  ON db.name = lu.instance_name  
INNER JOIN sys.dm_os_performance_counters AS ls WITH (NOLOCK)  ON db.name = ls.instance_name 
WHERE lu.counter_name LIKE N'Log File(s) Used Size (KB)%' 
  AND ls.counter_name LIKE N'Log File(s) Size (KB)%';

-- 2.2 详细文件列表与增长设置
SELECT DB_NAME(database_id) as dbName,
       file_id,
       type_desc,
       physical_name,
       (size*8/1024) as [size(mb)],
       CASE WHEN is_percent_growth = 1 THEN '10%' ELSE CONVERT(varchar(10),growth*8/1024)+'M' END as growth
FROM sys.master_files 
WHERE state = 0;
GO

-- =============================================
-- 3. 备份历史查询 (最近7天)
-- =============================================
SELECT user_name AS [User]
      ,server_name AS [Server]
      ,database_name AS [Database]
      ,recovery_model AS RecoveryModel 
      ,CASE type 
         WHEN 'D' THEN 'Full'
         WHEN 'I' THEN 'Differential'
         WHEN 'L' THEN 'Log'
         ELSE type END AS [BackupType]
      ,CONVERT(numeric(10,2),backup_size/1024/1024) AS [Size(MB)]
      ,backup_start_date AS StartTime
      ,backup_finish_date AS FinishTime
      ,name AS BackupName
FROM msdb.dbo.backupset 
WHERE backup_start_date >= DATEADD(D,-7,GETDATE())
ORDER BY backup_start_date DESC;
GO

-- =============================================
-- 4. 数据字典 (详细表结构)
-- =============================================
-- 查询表的结构、字段类型、主键、外键、说明等
SELECT 表名 = CASE
                WHEN a.colorder = 1 THEN
                    d.name
                ELSE
                    ''
            END,
       表说明 = CASE
                 WHEN a.colorder = 1 THEN
                     ISNULL(f.value, '')
                 ELSE
                     ''
             END,
       字段序号 = a.colorder,
       字段名 = a.name,
       类型 = b.name,
       长度 = b.length,
       小数位 = ISNULL(COLUMNPROPERTY(a.id, a.name, 'Scale'), 0),
       标识 = CASE
                WHEN COLUMNPROPERTY(a.id, a.name, 'IsIdentity') = 1 THEN
                    '是'
                ELSE
                    ''
            END,
       主键 = CASE
                WHEN EXISTS
                     (
                         SELECT 1
                         FROM sysobjects
                         WHERE xtype = 'PK'
                               AND name IN
                                   (
                                       SELECT name
                                       FROM sysindexes
                                       WHERE indid IN
                                             (
                                                 SELECT indid FROM sysindexkeys WHERE id = a.id AND colid = a.colid
                                             )
                                   )
                     ) THEN
                    '是'
                ELSE
                    ''
            END,
       外键 = CASE
                WHEN EXISTS
                     (
                         SELECT 1 FROM sysforeignkeys WHERE fkeyid = d.id AND fkey = a.colid
                     ) THEN
                    '是'
                ELSE
                    ''
            END,
       外键名 = ISNULL(
             (
                 SELECT dd.name
                 FROM sysobjects dd,
                      sysforeignkeys sf
                 WHERE fkeyid = d.id
                       AND fkey = a.colid
                       AND dd.id = sf.constid
             ),
             ''
                   ),
       允许空 = CASE
                 WHEN a.isnullable = 1 THEN
                     '是'
                 ELSE
                     '否'
             END,
       默认值 = ISNULL(e.text, ''),
       字段说明 = ISNULL(g.[value], '')
FROM syscolumns a
    LEFT JOIN systypes b
        ON a.xtype = b.xusertype
    INNER JOIN sysobjects d
        ON a.id = d.id
           AND d.xtype = 'U'
           AND d.name <> 'dtproperties'
    LEFT JOIN syscomments e
        ON a.cdefault = e.id
    LEFT JOIN sys.extended_properties g
        ON a.id = g.major_id
           AND a.colid = g.minor_id
    LEFT JOIN sys.extended_properties f
        ON d.id = f.major_id
           AND f.minor_id = 0
--WHERE d.name LIKE '%TableName%' --如果只查询指定表,加上此条件   
ORDER BY d.name,
         a.id,
         a.colorder;
GO

-- =============================================
-- 5. 作业 (Job) 状态
-- =============================================
SELECT a.job_id, a.name, a.enabled, b.name as owner_name
FROM msdb.dbo.sysjobs a
INNER JOIN master.sys.syslogins b ON a.owner_sid=b.sid
ORDER BY a.name;
GO

-- =============================================
-- 6. 开发辅助工具 (Schema Tools)
-- =============================================

-- 6.1 生成索引脚本 (根据现有索引生成 CREATE 语句)
;WITH indexInfo as (
  SELECT SCHEMA_NAME(t.schema_id) [schema_name],t.name as [table_name],t1.name as [index_name]
  ,t1.type,t1.type_desc,t1.is_unique,t1.is_primary_key,t1.is_unique_constraint,t1.has_filter,t1.filter_definition
  ,STUFF((SELECT ','+t4.name FROM sys.sysindexkeys t2 
    inner join sys.index_columns  t3 ON t2.id=t3.object_id and t2.indid=t3.index_id and t2.colid=t3.column_id
    inner join sys.syscolumns t4 ON t2.id=t4.id and t2.colid=t4.colid
    WHERE t2.id=t1.object_id and t1.index_id=t2.indid  and t2.keyno <> 0 ORDER BY t3.key_ordinal FOR XML PATH('')),1,1,'') AS index_cols
  ,STUFF((SELECT ','+t4.name FROM sys.sysindexkeys t2 
    inner join sys.index_columns  t3 ON t2.id=t3.object_id and t2.indid=t3.index_id and t2.colid=t3.column_id
    inner join sys.syscolumns t4 ON t2.id=t4.id and t2.colid=t4.colid
    WHERE t2.id=t1.object_id and t1.index_id=t2.indid  and t2.keyno = 0 ORDER BY t3.key_ordinal FOR XML PATH('')),1,1,'')  AS include_cols
  FROM sys.tables as t
  inner join sys.indexes as t1 on (t1.index_id > 0 and t1.is_hypothetical = 0) and (t1.object_id=t.object_id)
  WHERE t1.type in(1,2)
), indexInfo2 AS (
SELECT * ,(CASE 
  WHEN is_primary_key = 1 
    THEN 'alter table '+[schema_name]+'.'+[table_name]+' add constraint '+[index_name]+' primary key '+(CASE WHEN [type]=1 THEN 'clustered' ELSE 'nonclustered' END)+'('+index_cols+')'
  WHEN is_unique = 1 AND is_unique_constraint = 1 
    THEN 'alter table '+[schema_name]+'.'+[table_name]+' add constraint '+[index_name]+' unique '+(CASE WHEN [type]=1 THEN 'clustered' ELSE 'nonclustered' END)+'('+index_cols+')'
  WHEN is_unique = 1 AND (is_primary_key = 0 OR is_unique_constraint = 0)
    THEN 'create unique '+(CASE WHEN [type]=1 THEN 'clustered' ELSE 'nonclustered' END)+' index '+[index_name]+'  on '+[schema_name]+'.'+[table_name]+'('+index_cols+')'
  ELSE 'create '+(CASE WHEN [type]=1 THEN 'clustered' ELSE 'nonclustered' END)+' index '+[index_name]+' on '+[schema_name]+'.'+[table_name]+'('+index_cols+') '
  END) script
FROM indexInfo
) SELECT [schema_name],[table_name],[index_name],script
+(CASE WHEN include_cols IS NOT NULL THEN ' include('+include_cols+')' ELSE '' END)
+(CASE WHEN has_filter = 1THEN ' where '+filter_definition ELSE '' END)
FROM indexInfo2
ORDER BY [schema_name],[table_name],[type],[index_name],is_primary_key DESC,is_unique_constraint DESC,is_unique DESC
GO

-- 6.2 依赖分析 (查询存储过程调用了哪些表)
SELECT DISTINCT OBJECT_NAME(id) AS [ProcedureName]
FROM syscomments
WHERE id IN (SELECT id FROM sysobjects WHERE type = 'P')
      AND text LIKE '%TableName%'; -- 替换为你要查找的表名
GO

-- 6.3 生成添加扩展属性的脚本 (导出列注释)
SELECT 表名 = d.name,字段名 = a.name, 字段说明 = isnull(g.[value],'') 
,'EXEC sys.sp_addextendedproperty @name=N''MS_Description'', @value=N'''+CONVERT(VARCHAR(MAX),g.[value])
+''',@level0type=N''SCHEMA'',@level0name=N''dbo'',@level1type=N''TABLE'',@level1name=N'''+CONVERT(VARCHAR(MAX),d.name)
+''',@level2type=N''COLUMN'',@level2name=N'''+CONVERT(VARCHAR(MAX),a.name)+'''' 
FROM syscolumns a left join systypes b on a.xusertype=b.xusertype    
inner join sysobjects d on a.id=d.id  and d.xtype='U' and  d.name<>'dtproperties'    
left join syscomments e on a.cdefault=e.id    
left join sys.extended_properties g on a.id=g.major_id and a.colid=g.minor_id 
WHERE g.[value] IS NOT NULL
ORDER BY d.name,a.name;
GO

-- 6.4 当前数据库表大小及行数
SELECT SCHEMA_NAME(tbl.schema_id) [Schema],tbl.name AS [TableName],
(CAST(ISNULL((select 8 * SUM(CASE WHEN a.type <> 1 THEN a.used_pages WHEN p.index_id < 2 THEN a.data_pages ELSE 0 END) 
FROM sys.indexes as i
JOIN sys.partitions as p ON p.object_id = i.object_id and p.index_id = i.index_id
JOIN sys.allocation_units as a ON a.container_id = p.partition_id
where i.object_id = tbl.object_id),0.0)*1.0/1024 AS DECIMAL(18,3))) AS [DataSpaceUsed(MB)],SI.[rows]
FROM sys.tables AS tbl LEFT JOIN sys.sysindexes si ON tbl.object_id=si.id AND si.indid IN(0,1)
ORDER BY [Schema],[DataSpaceUsed(MB)] DESC;
GO

-- 6.5 查看所有外键关系
select oMain.name  AS  [主表名称]
,oSub.name  AS  [子表名称]
,fk.name AS  [外键名称]
,MainCol.name AS [主表列名]
,SubCol.name AS [子表列名]
from sys.foreign_keys fk  
JOIN sys.all_objects oSub  ON (fk.parent_object_id = oSub.object_id)
JOIN sys.all_objects oMain ON (fk.referenced_object_id = oMain.object_id)
JOIN sys.foreign_key_columns fkCols ON (fk.object_id = fkCols.constraint_object_id)
JOIN sys.columns SubCol ON (oSub.object_id = SubCol.object_id  
    AND fkCols.parent_column_id = SubCol.column_id)
JOIN sys.columns MainCol ON (oMain.object_id = MainCol.object_id  
    AND fkCols.referenced_column_id = MainCol.column_id);
GO

-- 6.6 查看表分区情况
select OBJECT_NAME(object_id) as tab,COUNT(partition_number) as part 
from sys.partitions 
where index_id in(0,1)
and OBJECT_NAME(object_id) not like 'conflict%'
and OBJECT_NAME(object_id) not like 'sys%'
group by object_id order by tab;
GO

-- 6.7 查看对象定义 (示例)
-- exec sp_helptext 'dbo.YourTable';
-- SELECT * from sys.sql_modules;
GO
