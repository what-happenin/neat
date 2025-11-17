-- 启用手动插入标识列
SET IDENTITY_INSERT [dbo].[manager_menus] ON;
GO

-- 1. 插入顶级菜单：教学管理 (ID: 200)
IF NOT EXISTS (SELECT 1 FROM [dbo].[manager_menus] WHERE Id = 200)
BEGIN
    INSERT INTO [dbo].[manager_menus] 
        ([Id], [ParentId], [ChannelId], [Name], [Title], [SubTitle], [IconUrl], [SortId], [Status], [IsSystem], [Remark], [Controller], [Resource], [AddTime])
    VALUES 
        (200, 0, 0, 'sys_learning', '教学管理', '教学', 'iconfont icon-read', 104, 0, 0, '教学相关功能模块', 'Learning', 'Show', GETDATE());
    PRINT '菜单 "教学管理" 已插入。';
END
ELSE
BEGIN
    PRINT '菜单 "教学管理" 已存在，跳过插入。';
END
GO

-- 2. 插入二级菜单：课程管理 (ID: 201)
IF NOT EXISTS (SELECT 1 FROM [dbo].[manager_menus] WHERE Id = 201)
BEGIN
    INSERT INTO [dbo].[manager_menus] 
        ([Id], [ParentId], [ChannelId], [Name], [Title], [SortId], [Status], [IsSystem], [Controller], [Resource], [AddTime])
    VALUES 
        (201, 200, 0, 'learning_course_manage', '课程管理', 99, 0, 0, 'Course', 'Show', GETDATE());
    PRINT '菜单 "课程管理" 已插入。';
END
ELSE
BEGIN
    PRINT '菜单 "课程管理" 已存在，跳过插入。';
END
GO

-- 3. 插入三级菜单：课程列表 (ID: 202)
IF NOT EXISTS (SELECT 1 FROM [dbo].[manager_menus] WHERE Id = 202)
BEGIN
    INSERT INTO [dbo].[manager_menus] 
        ([Id], [ParentId], [ChannelId], [Name], [Title], [LinkUrl], [SortId],[Status],[IsSystem], [Controller], [Resource], [AddTime])
    VALUES 
        (202, 201, 0, 'learning_course_list', '课程列表', '/learning/course/list', 99,0,0, 'Course', 'Show,View,Add,Edit,Delete', GETDATE());
    PRINT '菜单 "课程列表" 已插入。';
END
ELSE
BEGIN
    PRINT '菜单 "课程列表" 已存在，跳过插入。';
END
GO

-- 4. 插入三级菜单：课程分类 (ID: 203)
IF NOT EXISTS (SELECT 1 FROM [dbo].[manager_menus] WHERE Id = 203)
BEGIN
    INSERT INTO [dbo].[manager_menus] 
        ([Id], [ParentId], [ChannelId], [Name], [Title], [LinkUrl], [SortId],[Status],[IsSystem], [Controller], [Resource], [AddTime])
    VALUES 
        (203, 201, 0, 'learning_category_list', '课程分类', '/learning/category/list', 100,0, 0,'CourseCategory', 'Show,View,Add,Edit,Delete', GETDATE());
    PRINT '菜单 "课程分类" 已插入。';
END
ELSE
BEGIN
    PRINT '菜单 "课程分类" 已存在，跳过插入。';
END
GO

-- 关闭手动插入标识列
SET IDENTITY_INSERT [dbo].[manager_menus] OFF;
GO