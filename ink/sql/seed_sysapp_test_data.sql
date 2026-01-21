USE [Neat]
GO

SET NOCOUNT ON;

-- 插入 12 条测试数据
INSERT INTO [dbo].[SysApp] 
    ([Name], [AppKey], [AppSecret], [Permissions], [OwnerUserId], [IsActive], [RateLimitPerMinute], [SortOrder], [Remark], [CreatedTime], [CreatedBy], [CreateId], [ModifiedTime], [ModifiedBy], [OrgId]) 
VALUES 
(N'测试应用01', N'app_key_01', N'secret_01', NULL, NULL, 1, 60, 1, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用02', N'app_key_02', N'secret_02', NULL, NULL, 1, 60, 2, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用03', N'app_key_03', N'secret_03', NULL, NULL, 1, 60, 3, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用04', N'app_key_04', N'secret_04', NULL, NULL, 1, 60, 4, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用05', N'app_key_05', N'secret_05', NULL, NULL, 1, 60, 5, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用06', N'app_key_06', N'secret_06', NULL, NULL, 1, 60, 6, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用07', N'app_key_07', N'secret_07', NULL, NULL, 1, 60, 7, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用08', N'app_key_08', N'secret_08', NULL, NULL, 1, 60, 8, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用09', N'app_key_09', N'secret_09', NULL, NULL, 1, 60, 9, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用10', N'app_key_10', N'secret_10', NULL, NULL, 1, 60, 10, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用11', N'app_key_11', N'secret_11', NULL, NULL, 1, 60, 11, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL),
(N'测试应用12', N'app_key_12', N'secret_12', NULL, NULL, 1, 60, 12, NULL, SYSDATETIME(), N'System', 1, NULL, NULL, NULL);

PRINT 'Successfully inserted 12 test records into [SysApp] table.';
GO
