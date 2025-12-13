-- 删除当前数据库中的所有外键（不区分架构）
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql = @sql +
    'ALTER TABLE ' + QUOTENAME(SCHEMA_NAME(t.schema_id)) + '.' + QUOTENAME(t.name) +
    ' DROP CONSTRAINT ' + QUOTENAME(fk.name) + ';' + CHAR(13)
FROM sys.foreign_keys AS fk
JOIN sys.tables AS t ON fk.parent_object_id = t.object_id;

PRINT @sql; -- 可先检查
EXEC sp_executesql @sql;