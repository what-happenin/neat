-- 清空演示数据脚本 (SQL Server)
-- 作用：删除 Article 和 Apply 模块的演示数据，以便重新运行 Seeder 生成新数据。
-- 用法：复制以下 SQL 语句并在数据库管理工具中执行。

-- =============================================
-- 1. 清理 Apply (应用) 模块数据
-- =============================================
DELETE FROM [app].[AdvertBanner];  -- 广告内容 (依赖 Advert)
DELETE FROM [app].[Advert];        -- 广告位
DELETE FROM [app].[Links];         -- 友情链接
DELETE FROM [app].[Feedback];      -- 留言反馈

-- =============================================
-- 2. 清理 Article (文章) 模块数据
--    注意删除顺序：先子表/关联表，后主表
-- =============================================

-- 2.1 删除文章关联数据
DELETE FROM [article].[Album];            -- 文章相册
DELETE FROM [article].[CategoryRelation]; -- 文章分类关联
DELETE FROM [article].[LabelRelation];    -- 文章标签关联
DELETE FROM [article].[Attach];           -- 文章附件 (如果有)
DELETE FROM [article].[Comment];          -- 文章评论 (如果有)
DELETE FROM [article].[Like];             -- 文章点赞 (如果有)
DELETE FROM [article].[Group];            -- 文章用户组权限 (如果有)
DELETE FROM [article].[FieldValue];       -- 文章扩展字段 (如果有)

-- 2.2 删除文章主表
DELETE FROM [article].[Article];

-- 2.3 删除基础分类和标签
DELETE FROM [article].[Category];
DELETE FROM [article].[Label];

-- =============================================
-- 3. (可选) 重置自增 ID 计数器
--    如果希望下次生成的数据 ID 从 1 开始，可以执行以下命令
-- =============================================
-- DBCC CHECKIDENT ('[app].[Advert]', RESEED, 0);
-- DBCC CHECKIDENT ('[article].[Article]', RESEED, 0);
-- DBCC CHECKIDENT ('[article].[Category]', RESEED, 0);

PRINT '演示数据清理完成。请重启后端服务以重新生成种子数据。';
