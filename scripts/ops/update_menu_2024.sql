
-- 1. 禁用不需要的导航菜单 (新闻资讯, 图片分享, 视频中心, 资源下载)
UPDATE Sys_SiteMenus
SET IsActive = 0, IsHidden = 1
WHERE Name IN ('新闻资讯', '图片分享', '视频中心', '资源下载');

-- 2. 确保 "数据整理" 改名为 "数据精炼" 并且启用
UPDATE Sys_SiteMenus
SET Name = '数据精炼', IsActive = 1, IsHidden = 0, LinkUrl = '/data-org/import'
WHERE Name = '数据整理' OR LinkUrl LIKE '%/data-org/import%';

-- 3. 添加开发文档和管理端入口 (如果不存在)
IF NOT EXISTS (SELECT 1 FROM Sys_SiteMenus WHERE Name = '开发文档')
BEGIN
    INSERT INTO Sys_SiteMenus (ParentId, Name, LinkUrl, SortOrder, IsActive, CreatedBy, CreatedTime, Path, Level, IsHidden)
    VALUES (1, '开发文档', 'https://neat.hongjy.cn/docs/', 90, 1, 'system', GETDATE(), ',1,', 2, 0);
    
    -- 更新 Path (假设ID自增)
    DECLARE @NewId INT = SCOPE_IDENTITY();
    UPDATE Sys_SiteMenus SET Path = ',1,' + CAST(@NewId AS VARCHAR) + ',' WHERE Id = @NewId;
END

IF NOT EXISTS (SELECT 1 FROM Sys_SiteMenus WHERE Name = '管理端')
BEGIN
    INSERT INTO Sys_SiteMenus (ParentId, Name, LinkUrl, SortOrder, IsActive, CreatedBy, CreatedTime, Path, Level, IsHidden)
    VALUES (1, '管理端', 'https://neat-admin.hongjy.cn/', 91, 1, 'system', GETDATE(), ',1,', 2, 0);
    
    DECLARE @NewId2 INT = SCOPE_IDENTITY();
    UPDATE Sys_SiteMenus SET Path = ',1,' + CAST(@NewId2 AS VARCHAR) + ',' WHERE Id = @NewId2;
END
