IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'app') IS NULL EXEC(N'CREATE SCHEMA [app];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'article') IS NULL EXEC(N'CREATE SCHEMA [article];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'testing') IS NULL EXEC(N'CREATE SCHEMA [testing];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'system') IS NULL EXEC(N'CREATE SCHEMA [system];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'member') IS NULL EXEC(N'CREATE SCHEMA [member];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'learning') IS NULL EXEC(N'CREATE SCHEMA [learning];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'order') IS NULL EXEC(N'CREATE SCHEMA [order];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [app].[Advert] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [CallIndex] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [SortId] int NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Advert] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'广告位';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Advert';
    SET @description = N'站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Advert', 'COLUMN', N'SiteId';
    SET @description = N'调用标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Advert', 'COLUMN', N'CallIndex';
    SET @description = N'广告位名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Advert', 'COLUMN', N'Title';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Advert', 'COLUMN', N'SortId';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Advert', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Advert', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Area] (
        [Id] int NOT NULL IDENTITY,
        [ParentId] int NOT NULL,
        [Title] nvarchar(128) NULL,
        [SortId] int NOT NULL,
        CONSTRAINT [PK_Area] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'全国省市区';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Area';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Area', 'COLUMN', N'Id';
    SET @description = N'父级ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Area', 'COLUMN', N'ParentId';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Area', 'COLUMN', N'Title';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Area', 'COLUMN', N'SortId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Category] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [ChannelId] int NOT NULL,
        [ParentId] int NOT NULL,
        [CallIndex] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [ImgUrl] nvarchar(512) NULL,
        [LinkUrl] nvarchar(512) NULL,
        [Content] nvarchar(1024) NULL,
        [SortId] int NOT NULL,
        [SeoTitle] nvarchar(256) NULL,
        [SeoKeyword] nvarchar(512) NULL,
        [SeoDescription] nvarchar(512) NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(128) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Category] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章类别';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'SiteId';
    SET @description = N'所属频道ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'ChannelId';
    SET @description = N'所属父类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'ParentId';
    SET @description = N'调用标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'CallIndex';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'Title';
    SET @description = N'图片地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'ImgUrl';
    SET @description = N'外部链接';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'LinkUrl';
    SET @description = N'内容介绍';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'Content';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'SortId';
    SET @description = N'SEO标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'SeoTitle';
    SET @description = N'SEO关健字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'SeoKeyword';
    SET @description = N'SEO描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'SeoDescription';
    SET @description = N'状态(0正常1禁用)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'Status';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Category', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[Chapter] (
        [Id] bigint NOT NULL IDENTITY,
        [CourseId] bigint NOT NULL,
        [IsDirectory] bit NOT NULL,
        [IsRequired] bit NOT NULL,
        [EstimatedMinutes] int NOT NULL,
        [DifficultyLevel] int NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        [Name] nvarchar(100) NOT NULL,
        [Code] nvarchar(50) NULL,
        [Description] nvarchar(500) NULL,
        [ParentId] bigint NULL,
        [Level] int NOT NULL,
        [Path] nvarchar(500) NOT NULL,
        [Icon] nvarchar(100) NULL,
        [Cover] nvarchar(512) NULL,
        [Enable] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [ExtendedProperties] text NULL,
        CONSTRAINT [PK_Chapter] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'分类实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'DeletedTime';
    SET @description = N'分类名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Name';
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Code';
    SET @description = N'分类描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Description';
    SET @description = N'父分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'ParentId';
    SET @description = N'分类层级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Level';
    SET @description = N'分类路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Path';
    SET @description = N'分类图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Icon';
    SET @description = N'分类封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Cover';
    SET @description = N'是否启用（已过时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'Enable';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'IsActive';
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'SortOrder';
    SET @description = N'扩展属性';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Chapter', 'COLUMN', N'ExtendedProperties';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Config] (
        [Id] int NOT NULL IDENTITY,
        [Type] nvarchar(30) NULL,
        [JsonData] nvarchar(max) NULL,
        CONSTRAINT [PK_Config] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'系统配置';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Config';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Config', 'COLUMN', N'Id';
    SET @description = N'配置类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Config', 'COLUMN', N'Type';
    SET @description = N'Json格式数据';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Config', 'COLUMN', N'JsonData';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[CourseCategory] (
        [Id] bigint NOT NULL IDENTITY,
        [Color] nvarchar(20) NULL,
        [ShowInNav] bit NOT NULL,
        [CourseCount] int NOT NULL,
        [Remark] nvarchar(1000) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        [Name] nvarchar(100) NOT NULL,
        [Code] nvarchar(50) NULL,
        [Description] nvarchar(500) NULL,
        [ParentId] bigint NULL,
        [Level] int NOT NULL,
        [Path] nvarchar(500) NOT NULL,
        [Icon] nvarchar(100) NULL,
        [Cover] nvarchar(512) NULL,
        [Enable] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [ExtendedProperties] text NULL,
        CONSTRAINT [PK_CourseCategory] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'课程分类表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Id';
    SET @description = N'分类颜色';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Color';
    SET @description = N'是否显示在导航中';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'ShowInNav';
    SET @description = N'分类下的课程数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'CourseCount';
    SET @description = N'分类备注';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Remark';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'DeletedTime';
    SET @description = N'分类名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Name';
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Code';
    SET @description = N'分类描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Description';
    SET @description = N'父分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'ParentId';
    SET @description = N'分类层级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Level';
    SET @description = N'分类路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Path';
    SET @description = N'分类图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Icon';
    SET @description = N'分类封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Cover';
    SET @description = N'是否启用（已过时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'Enable';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'IsActive';
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'SortOrder';
    SET @description = N'扩展属性';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseCategory', 'COLUMN', N'ExtendedProperties';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [app].[Feedback] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Content] nvarchar(max) NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        [ReplyContent] nvarchar(max) NULL,
        [ReplyBy] nvarchar(30) NULL,
        [ReplyTime] datetime2 NULL,
        [Status] tinyint NOT NULL,
        CONSTRAINT [PK_Feedback] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'留言反馈';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'SiteId';
    SET @description = N'留言内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'Content';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'AddBy';
    SET @description = N'留言时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'AddTime';
    SET @description = N'回复内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'ReplyContent';
    SET @description = N'回复人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'ReplyBy';
    SET @description = N'回复时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'ReplyTime';
    SET @description = N'状态(0未审核1正常)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Feedback', 'COLUMN', N'Status';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[FileAsset] (
        [Id] bigint NOT NULL IDENTITY,
        [OwnerUserId] int NOT NULL,
        [StorageProvider] nvarchar(32) NOT NULL,
        [Path] nvarchar(1024) NOT NULL,
        [Sha256] nvarchar(128) NULL,
        [Size] bigint NOT NULL,
        [ContentType] nvarchar(128) NULL,
        [MetaJson] nvarchar(max) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_FileAsset] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'通用文件资产';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'Id';
    SET @description = N'所有者用户ID（冗余以便查询）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'OwnerUserId';
    SET @description = N'存储提供者(Local/Oss等)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'StorageProvider';
    SET @description = N'文件路径（相对/绝对）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'Path';
    SET @description = N'文件哈希（SHA256）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'Sha256';
    SET @description = N'字节大小';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'Size';
    SET @description = N'内容类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'ContentType';
    SET @description = N'扩展元数据（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'MetaJson';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [member].[Group] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(128) NULL,
        [Grade] int NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Exp] int NOT NULL,
        [IsUpgrade] tinyint NOT NULL,
        [IsDefault] tinyint NOT NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Group] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'会员组表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'Id';
    SET @description = N'组名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'Title';
    SET @description = N'等级排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'Grade';
    SET @description = N'升级所需预存款';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'Amount';
    SET @description = N'升级所需经验值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'Exp';
    SET @description = N'是否参与升级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'IsUpgrade';
    SET @description = N'是否默认';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'IsDefault';
    SET @description = N'状态(0正常1不启用)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'Status';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Group', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Job] (
        [Id] bigint NOT NULL IDENTITY,
        [JobCategory] nvarchar(32) NOT NULL,
        [Status] int NOT NULL,
        [Total] int NOT NULL,
        [Succeeded] int NOT NULL,
        [Failed] int NOT NULL,
        [Progress] int NOT NULL,
        [StartedAt] datetime2 NULL,
        [FinishedAt] datetime2 NULL,
        [MetaJson] nvarchar(max) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_Job] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'通用任务表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'Id';
    SET @description = N'任务类别（如：QO）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'JobCategory';
    SET @description = N'任务状态（Pending:待处理；Running:进行中；Succeeded:全部成功；Failed:全部失败；PartiallySucceeded:部分成功；Canceled:已取消）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'Status';
    SET @description = N'总项数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'Total';
    SET @description = N'成功项数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'Succeeded';
    SET @description = N'失败项数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'Failed';
    SET @description = N'进度百分比 0-100';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'Progress';
    SET @description = N'开始时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'StartedAt';
    SET @description = N'完成时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'FinishedAt';
    SET @description = N'任务元数据（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'MetaJson';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Job', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[JobItem] (
        [Id] bigint NOT NULL IDENTITY,
        [JobId] bigint NOT NULL,
        [Status] int NOT NULL,
        [PayloadJson] nvarchar(max) NULL,
        [ResultJson] nvarchar(max) NULL,
        [IssuesJson] nvarchar(max) NULL,
        [FinishedTime] datetime2 NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_JobItem] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'通用任务明细表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'Id';
    SET @description = N'所属任务ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'JobId';
    SET @description = N'明细状态（Pending:待处理；Running:进行中；Succeeded:成功；Failed:失败；Skipped:跳过；Canceled:已取消）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'Status';
    SET @description = N'原始负载（JSON，如文件/段落信息）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'PayloadJson';
    SET @description = N'处理结果（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'ResultJson';
    SET @description = N'问题列表（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'IssuesJson';
    SET @description = N'完成时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'FinishedTime';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'JobItem', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Label] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(128) NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Label] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章标签';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Label';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Label', 'COLUMN', N'Id';
    SET @description = N'标签标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Label', 'COLUMN', N'Title';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Label', 'COLUMN', N'SortId';
    SET @description = N'状态(0正常1禁用)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Label', 'COLUMN', N'Status';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Label', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Label', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [app].[Links] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Title] nvarchar(128) NULL,
        [TelPhone] nvarchar(30) NULL,
        [SiteUrl] nvarchar(512) NULL,
        [LogoUrl] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [IsRecom] tinyint NOT NULL,
        [Status] tinyint NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Links] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'友情链接';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links';
    SET @description = N'站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'SiteId';
    SET @description = N'网站标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'Title';
    SET @description = N'联系电话';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'TelPhone';
    SET @description = N'网址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'SiteUrl';
    SET @description = N'网站LOGO';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'LogoUrl';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'SortId';
    SET @description = N'是否推荐(0不推荐1推荐)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'IsRecom';
    SET @description = N'状态(0未审核1正常)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'Status';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'Links', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[ManagerLog] (
        [Id] int NOT NULL IDENTITY,
        [UserName] nvarchar(128) NULL,
        [ControllerName] nvarchar(128) NULL,
        [ActionName] nvarchar(128) NULL,
        [Method] nvarchar(128) NULL,
        [Path] nvarchar(512) NULL,
        [Query] nvarchar(512) NULL,
        [StatusCode] nvarchar(128) NULL,
        [IP] nvarchar(50) NULL,
        [Duration] bigint NOT NULL,
        [BrowserInfo] nvarchar(256) NULL,
        [OsInfo] nvarchar(256) NULL,
        [RequestHeaders] nvarchar(max) NULL,
        [Body] nvarchar(max) NULL,
        [ResponseBody] nvarchar(max) NULL,
        [ErrorMessage] nvarchar(max) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_ManagerLog] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'管理日志';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'Id';
    SET @description = N'用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'UserName';
    SET @description = N'控制器名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'ControllerName';
    SET @description = N'Action名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'ActionName';
    SET @description = N'请求方法(GET/POST/PUT/DELETE)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'Method';
    SET @description = N'请求路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'Path';
    SET @description = N'请求URL参数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'Query';
    SET @description = N'响应状态码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'StatusCode';
    SET @description = N'客户端IP';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'IP';
    SET @description = N'耗时(毫秒)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'Duration';
    SET @description = N'浏览器信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'BrowserInfo';
    SET @description = N'操作系统信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'OsInfo';
    SET @description = N'请求头信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'RequestHeaders';
    SET @description = N'请求体(JSON)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'Body';
    SET @description = N'响应体(JSON)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'ResponseBody';
    SET @description = N'异常信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'ErrorMessage';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[ManagerMenu] (
        [Id] int NOT NULL IDENTITY,
        [ParentId] int NOT NULL,
        [ChannelId] int NOT NULL,
        [Name] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [SubTitle] nvarchar(128) NULL,
        [IconUrl] nvarchar(512) NULL,
        [LinkUrl] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        [IsSystem] tinyint NOT NULL,
        [Remark] nvarchar(512) NULL,
        [Controller] nvarchar(128) NULL,
        [Resource] nvarchar(512) NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_ManagerMenu] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'导航菜单';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Id';
    SET @description = N'父导航ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'ParentId';
    SET @description = N'所属频道ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'ChannelId';
    SET @description = N'导航标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Name';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Title';
    SET @description = N'副标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'SubTitle';
    SET @description = N'图标地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IconUrl';
    SET @description = N'链接地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'LinkUrl';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'SortId';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Status';
    SET @description = N'系统默认';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IsSystem';
    SET @description = N'备注说明';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Remark';
    SET @description = N'控制器名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Controller';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[ManagerMenuModel] (
        [Id] int NOT NULL IDENTITY,
        [ParentId] int NOT NULL,
        [NavType] nvarchar(128) NULL,
        [Name] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [SubTitle] nvarchar(128) NULL,
        [IconUrl] nvarchar(512) NULL,
        [LinkUrl] nvarchar(512) NULL,
        [Controller] nvarchar(128) NULL,
        [Resource] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        CONSTRAINT [PK_ManagerMenuModel] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'导航菜单生成模型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'Id';
    SET @description = N'父节点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'ParentId';
    SET @description = N'导航类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'NavType';
    SET @description = N'导航标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'Name';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'Title';
    SET @description = N'副标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'SubTitle';
    SET @description = N'图标地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'IconUrl';
    SET @description = N'链接地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'LinkUrl';
    SET @description = N'控制器名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'Controller';
    SET @description = N'资源权限';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'Resource';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenuModel', 'COLUMN', N'SortId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Menu] (
        [Id] int NOT NULL IDENTITY,
        [ParentId] int NOT NULL,
        [Title] nvarchar(128) NULL,
        [SubTitle] nvarchar(512) NULL,
        [IconUrl] nvarchar(512) NULL,
        [LinkUrl] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        [Remark] nvarchar(512) NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Menu] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'站点菜单';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Id';
    SET @description = N'所属父级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'ParentId';
    SET @description = N'菜单标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Title';
    SET @description = N'副标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'SubTitle';
    SET @description = N'图标地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'IconUrl';
    SET @description = N'链接地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'LinkUrl';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'SortId';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Status';
    SET @description = N'备注说明';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Remark';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[NotifyTemplate] (
        [Id] int NOT NULL IDENTITY,
        [Type] tinyint NOT NULL,
        [CallIndex] nvarchar(128) NULL,
        [Title] nvarchar(512) NULL,
        [TemplateId] nvarchar(128) NULL,
        [Content] nvarchar(max) NULL,
        [IsSystem] tinyint NOT NULL,
        [UpdateTime] datetime2 NULL,
        CONSTRAINT [PK_NotifyTemplate] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'系统通知模板';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'Id';
    SET @description = N'模板类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'Type';
    SET @description = N'调用名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'CallIndex';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'Title';
    SET @description = N'模板标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'TemplateId';
    SET @description = N'内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'Content';
    SET @description = N'系统默认';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'IsSystem';
    SET @description = N'更新时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'NotifyTemplate', 'COLUMN', N'UpdateTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Payment] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(128) NOT NULL,
        [ImgUrl] nvarchar(512) NULL,
        [Remark] nvarchar(512) NULL,
        [Type] tinyint NOT NULL,
        [PayUrl] nvarchar(512) NULL,
        [NotifyUrl] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        CONSTRAINT [PK_Payment] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'支付方式';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'Id';
    SET @description = N'支付名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'Title';
    SET @description = N'显示图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'ImgUrl';
    SET @description = N'备注说明';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'Remark';
    SET @description = N'收款类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'Type';
    SET @description = N'支付接口页面';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'PayUrl';
    SET @description = N'支付通知页面';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'NotifyUrl';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'SortId';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Payment', 'COLUMN', N'Status';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[Question] (
        [Id] bigint NOT NULL IDENTITY,
        [Type] int NOT NULL,
        [Title] nvarchar(1000) NULL,
        [Content] nvarchar(4000) NOT NULL,
        [Options] text NULL,
        [Answer] nvarchar(500) NULL,
        [Explanation] text NULL,
        [Difficulty] int NULL,
        [Score] decimal(5,2) NULL,
        [QuestionBankId] bigint NOT NULL,
        [CategoryId] bigint NOT NULL,
        [CourseId] bigint NULL,
        [IsVisible] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [Tags] nvarchar(500) NULL,
        [UsageCount] int NOT NULL,
        [CorrectRate] decimal(5,4) NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_Question] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'题目表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Id';
    SET @description = N'题目类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Type';
    SET @description = N'题目标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Title';
    SET @description = N'题目内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Content';
    SET @description = N'选项内容（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Options';
    SET @description = N'正确答案';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Answer';
    SET @description = N'答案解析';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Explanation';
    SET @description = N'题目难度';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Difficulty';
    SET @description = N'题目分值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Score';
    SET @description = N'所属题库ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'QuestionBankId';
    SET @description = N'题目分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'CategoryId';
    SET @description = N'所属课程ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'CourseId';
    SET @description = N'是否显示';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'IsVisible';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'IsActive';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'SortOrder';
    SET @description = N'题目标签';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'Tags';
    SET @description = N'使用次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'UsageCount';
    SET @description = N'正确率';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'CorrectRate';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Question', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[QuestionBank] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [CourseId] bigint NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [Cover] nvarchar(512) NULL,
        [Tags] nvarchar(500) NULL,
        [QuestionCount] int NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_QuestionBank] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'题库表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'Id';
    SET @description = N'题库名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'Name';
    SET @description = N'题库描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'Description';
    SET @description = N'所属课程ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'CourseId';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'IsActive';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'SortOrder';
    SET @description = N'题库封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'Cover';
    SET @description = N'题库标签';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'Tags';
    SET @description = N'题目总数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'QuestionCount';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionBank', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[QuestionCategory] (
        [Id] bigint NOT NULL IDENTITY,
        [QuestionBankId] bigint NOT NULL,
        [CourseId] bigint NULL,
        [QuestionCount] int NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        [Name] nvarchar(100) NOT NULL,
        [Code] nvarchar(50) NULL,
        [Description] nvarchar(500) NULL,
        [ParentId] bigint NULL,
        [Level] int NOT NULL,
        [Path] nvarchar(500) NOT NULL,
        [Icon] nvarchar(100) NULL,
        [Cover] nvarchar(512) NULL,
        [Enable] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [ExtendedProperties] text NULL,
        CONSTRAINT [PK_QuestionCategory] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'题目分类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Id';
    SET @description = N'所属题库ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'QuestionBankId';
    SET @description = N'所属课程ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'CourseId';
    SET @description = N'题目数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'QuestionCount';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'DeletedTime';
    SET @description = N'分类名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Name';
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Code';
    SET @description = N'分类描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Description';
    SET @description = N'父分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'ParentId';
    SET @description = N'分类层级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Level';
    SET @description = N'分类路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Path';
    SET @description = N'分类图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Icon';
    SET @description = N'分类封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Cover';
    SET @description = N'是否启用（已过时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Enable';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'IsActive';
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'SortOrder';
    SET @description = N'扩展属性';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'ExtendedProperties';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[Resource] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Content] nvarchar(max) NULL,
        [ResourceType] int NOT NULL,
        [Url] nvarchar(500) NULL,
        [FilePath] nvarchar(500) NULL,
        [FileSize] bigint NOT NULL,
        [PageView] int NOT NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_Resource] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Resource', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Role] (
        [Id] int NOT NULL IDENTITY,
        [RoleType] tinyint NOT NULL,
        [Title] nvarchar(128) NOT NULL,
        [IsSystem] tinyint NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Role] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'应用角色';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role';
    SET @description = N'角色类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'RoleType';
    SET @description = N'备注名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'Title';
    SET @description = N'系统默认';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'IsSystem';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[School] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [ShortName] nvarchar(100) NULL,
        [Code] nvarchar(50) NULL,
        [Type] tinyint NOT NULL,
        [Status] tinyint NOT NULL,
        [Address] nvarchar(500) NULL,
        [Phone] nvarchar(20) NULL,
        [Website] nvarchar(200) NULL,
        [Description] nvarchar(max) NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [ExpiredTime] datetime2 NULL,
        [MaxUsers] int NOT NULL,
        [CurrentUsers] int NOT NULL,
        [RequirePostAudit] bit NOT NULL,
        [ShowLiveStream] bit NOT NULL,
        [AuthorizedCourseIds] nvarchar(max) NULL,
        [EnableMultiLanguage] bit NOT NULL,
        [CanAccessRealTimeData] bit NOT NULL,
        [Edition] tinyint NOT NULL,
        [Language] tinyint NOT NULL,
        [CourseNavTemplate] tinyint NOT NULL,
        [IsTrainingAIEnabled] bit NOT NULL,
        [Logo] nvarchar(512) NULL,
        [Cover] nvarchar(512) NULL,
        [Email] nvarchar(100) NULL,
        [EstablishedTime] datetime2 NULL,
        [StudentCount] int NULL,
        [TeacherCount] int NULL,
        [ExtendedConfig] nvarchar(max) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_School] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'学校信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Id';
    SET @description = N'学校名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Name';
    SET @description = N'学校简称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'ShortName';
    SET @description = N'学校编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Code';
    SET @description = N'学校类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Type';
    SET @description = N'学校状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Status';
    SET @description = N'学校地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Address';
    SET @description = N'联系电话';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Phone';
    SET @description = N'学校网站';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Website';
    SET @description = N'学校描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Description';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'SortOrder';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'IsActive';
    SET @description = N'授权到期时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'ExpiredTime';
    SET @description = N'最大用户数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'MaxUsers';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Site] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(128) NOT NULL,
        [DirPath] nvarchar(128) NOT NULL,
        [Title] nvarchar(128) NOT NULL,
        [Logo] nvarchar(512) NULL,
        [Company] nvarchar(128) NULL,
        [Address] nvarchar(512) NULL,
        [Tel] nvarchar(20) NULL,
        [Fax] nvarchar(20) NULL,
        [Email] nvarchar(30) NULL,
        [Crod] nvarchar(30) NULL,
        [Copyright] nvarchar(512) NULL,
        [SeoTitle] nvarchar(512) NULL,
        [SeoKeyword] nvarchar(512) NULL,
        [SeoDescription] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [IsDefault] tinyint NOT NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NULL,
        CONSTRAINT [PK_Site] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'站点列表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Id';
    SET @description = N'站点英文名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Name';
    SET @description = N'模板目录名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'DirPath';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Title';
    SET @description = N'网站LOGO';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Logo';
    SET @description = N'单位名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Company';
    SET @description = N'单位地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Address';
    SET @description = N'联系电话';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Tel';
    SET @description = N'传真号码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Fax';
    SET @description = N'电子邮箱';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Email';
    SET @description = N'备案号';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Crod';
    SET @description = N'版权信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Copyright';
    SET @description = N'SEO标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'SeoTitle';
    SET @description = N'SEO关健字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'SeoKeyword';
    SET @description = N'SEO描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'SeoDescription';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'SortId';
    SET @description = N'是否默认站';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'IsDefault';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'Status';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Site', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[User] (
        [Id] int NOT NULL IDENTITY,
        [Status] tinyint NOT NULL,
        [RefreshToken] nvarchar(512) NULL,
        [LastLoginIp] nvarchar(30) NULL,
        [LastLoginTime] datetime2 NULL,
        [LastUserAgent] nvarchar(512) NULL,
        [LoginCount] int NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_User] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'应用用户';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User';
    SET @description = N'账户状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'Status';
    SET @description = N'刷新Token';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'RefreshToken';
    SET @description = N'最后登录IP';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'LastLoginIp';
    SET @description = N'最后登录时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'LastLoginTime';
    SET @description = N'最后登录用户代理';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'LastUserAgent';
    SET @description = N'登录次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'LoginCount';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[WorkTemplate] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [FormConfig] nvarchar(max) NOT NULL,
        [FormFields] nvarchar(max) NOT NULL,
        [ScoringRules] nvarchar(max) NULL,
        [TemplateType] int NOT NULL,
        [IsActive] bit NOT NULL,
        [IsSystemTemplate] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_WorkTemplate] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkTemplate', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [app].[AdvertBanner] (
        [Id] int NOT NULL IDENTITY,
        [AdvertId] int NOT NULL,
        [Title] nvarchar(128) NULL,
        [Content] nvarchar(max) NULL,
        [FilePath] nvarchar(512) NULL,
        [LinkUrl] nvarchar(512) NULL,
        [StartTime] datetime2 NULL,
        [EndTime] datetime2 NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_AdvertBanner] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'广告内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner';
    SET @description = N'所属广告位ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'AdvertId';
    SET @description = N'广告名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'Title';
    SET @description = N'广告内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'Content';
    SET @description = N'上传文件';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'FilePath';
    SET @description = N'链接地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'LinkUrl';
    SET @description = N'开始时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'StartTime';
    SET @description = N'结束时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'EndTime';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'SortId';
    SET @description = N'状态(0关闭1开启)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'app', 'TABLE', N'AdvertBanner', 'COLUMN', N'Status';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[Content] (
        [Id] bigint NOT NULL IDENTITY,
        [SnowId] bigint NOT NULL,
        [ChapterId] bigint NOT NULL,
        [CourseId] bigint NULL,
        [ContentType] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [ContentData] nvarchar(max) NULL,
        [Attachment] nvarchar(500) NULL,
        [Video] nvarchar(500) NULL,
        [ResourceUrl] nvarchar(500) NULL,
        [SortOrder] int NOT NULL,
        [IsOptional] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [EstimatedMinutes] int NOT NULL,
        [DifficultyLevel] int NULL,
        [CompletionCriteria] nvarchar(max) NULL,
        [TotalScore] decimal(18,2) NULL,
        [PassScore] decimal(18,2) NULL,
        [ScorePoints] nvarchar(max) NULL,
        [ContentId] bigint NULL,
        [TaskType] int NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_Content] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'可审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'Id';
    SET @description = N'业务唯一ID (Snowflake)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'SnowId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Content', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[Course] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [Summary] nvarchar(500) NULL,
        [Cover] nvarchar(512) NULL,
        [Tags] nvarchar(500) NULL,
        [Type] int NOT NULL,
        [Level] int NULL,
        [Status] int NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [IsRecommended] bit NOT NULL,
        [IsHot] bit NOT NULL,
        [Price] decimal(18,2) NULL,
        [OriginalPrice] decimal(18,2) NULL,
        [IsFree] bit NOT NULL,
        [MaxStudents] int NULL,
        [CurrentStudents] int NOT NULL,
        [EstimatedHours] int NULL,
        [StartTime] datetime2 NULL,
        [EndTime] datetime2 NULL,
        [RegistrationDeadline] datetime2 NULL,
        [Rating] decimal(3,2) NULL,
        [ReviewCount] int NOT NULL,
        [ViewCount] int NOT NULL,
        [FavoriteCount] int NOT NULL,
        [InstructorId] bigint NULL,
        [CategoryId] bigint NULL,
        [OrganizationId] bigint NULL,
        [CourseCategoryId] bigint NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_Course] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'课程表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Id';
    SET @description = N'课程名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Name';
    SET @description = N'课程编码 - 唯一标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Code';
    SET @description = N'课程描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Description';
    SET @description = N'课程简介';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Summary';
    SET @description = N'课程封面图片URL';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Cover';
    SET @description = N'课程标签（JSON格式）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Tags';
    SET @description = N'课程类型 1=公开 2=私有';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Type';
    SET @description = N'课程难度级别 1=初级 2=中级 3=高级 4=专家级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Level';
    SET @description = N'课程状态 0=草稿 1=已发布 2=已归档 3=已暂停';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Status';
    SET @description = N'课程是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'IsActive';
    SET @description = N'课程排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'SortOrder';
    SET @description = N'课程是否推荐';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'IsRecommended';
    SET @description = N'课程是否热门';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'IsHot';
    SET @description = N'课程价格';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Price';
    SET @description = N'课程原价';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'OriginalPrice';
    SET @description = N'课程是否免费';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'IsFree';
    SET @description = N'课程最大学员数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'MaxStudents';
    SET @description = N'课程当前学员数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'CurrentStudents';
    SET @description = N'课程预计学习时长（小时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'EstimatedHours';
    SET @description = N'课程开始时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'StartTime';
    SET @description = N'课程结束时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'EndTime';
    SET @description = N'课程报名截止时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'RegistrationDeadline';
    SET @description = N'课程评分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'Rating';
    SET @description = N'课程评价数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'ReviewCount';
    SET @description = N'课程浏览次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'ViewCount';
    SET @description = N'课程收藏次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'FavoriteCount';
    SET @description = N'课程主讲师ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'InstructorId';
    SET @description = N'课程分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'CategoryId';
    SET @description = N'课程所属机构ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'OrganizationId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Course', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[Paper] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [Type] int NOT NULL,
        [Status] int NOT NULL,
        [Difficulty] int NOT NULL,
        [Scope] int NOT NULL,
        [IsActive] bit NOT NULL,
        [IsComposed] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [TotalScore] decimal(18,2) NOT NULL,
        [PassScore] decimal(18,2) NOT NULL,
        [QuestionCount] int NOT NULL,
        [Tags] nvarchar(500) NULL,
        [QuestionBankId] bigint NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_Paper] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'试卷表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Id';
    SET @description = N'试卷名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Name';
    SET @description = N'试卷编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Code';
    SET @description = N'试卷描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Description';
    SET @description = N'试卷类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Type';
    SET @description = N'试卷状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Status';
    SET @description = N'难度级别';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Difficulty';
    SET @description = N'适用范围';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Scope';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'IsActive';
    SET @description = N'是否已组卷';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'IsComposed';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'SortOrder';
    SET @description = N'总分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'TotalScore';
    SET @description = N'及格分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'PassScore';
    SET @description = N'题目总数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'QuestionCount';
    SET @description = N'试卷标签';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'Tags';
    SET @description = N'关联题库ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'QuestionBankId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Paper', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[RoleClaim] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaim] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[ClassInfo] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Code] nvarchar(50) NULL,
        [Type] tinyint NOT NULL,
        [Status] tinyint NOT NULL,
        [SchoolId] bigint NOT NULL,
        [Description] nvarchar(1000) NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [IsLiveStreamRestricted] bit NOT NULL,
        [IsShowCorrectAnswer] bit NOT NULL,
        [IsTrainingAIEnabled] bit NOT NULL,
        [ExpiredTime] datetime2 NULL,
        [AuthorizedCourseGroupIds] nvarchar(2000) NULL,
        [MaxStudents] int NULL,
        [CurrentStudents] int NOT NULL,
        [TeacherName] nvarchar(100) NULL,
        [ExtendedConfig] nvarchar(max) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_ClassInfo] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'班级信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'Id';
    SET @description = N'班级名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'Name';
    SET @description = N'班级编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'Code';
    SET @description = N'班级类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'Type';
    SET @description = N'班级状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'Status';
    SET @description = N'所属学校ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'SchoolId';
    SET @description = N'班级描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'Description';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'SortOrder';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'IsActive';
    SET @description = N'限制直播功能';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'IsLiveStreamRestricted';
    SET @description = N'显示正确答案';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'IsShowCorrectAnswer';
    SET @description = N'启用实训AI';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'IsTrainingAIEnabled';
    SET @description = N'授权到期时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'ExpiredTime';
    SET @description = N'授权课程组ID列表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'AuthorizedCourseGroupIds';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Channel] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Name] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [IsComment] tinyint NOT NULL,
        [IsAlbum] tinyint NOT NULL,
        [IsAttach] tinyint NOT NULL,
        [IsContribute] tinyint NOT NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Channel] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'站点频道';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'SiteId';
    SET @description = N'频道名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'Name';
    SET @description = N'频道标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'Title';
    SET @description = N'是否开启评论';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'IsComment';
    SET @description = N'是否开启相册';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'IsAlbum';
    SET @description = N'是否开启附件';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'IsAttach';
    SET @description = N'是否允许投稿';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'IsContribute';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'SortId';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'Status';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Channel', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[SiteDomain] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Domain] nvarchar(128) NOT NULL,
        [Remark] nvarchar(512) NULL,
        CONSTRAINT [PK_SiteDomain] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'站点域名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteDomain';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteDomain', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteDomain', 'COLUMN', N'SiteId';
    SET @description = N'站点域名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteDomain', 'COLUMN', N'Domain';
    SET @description = N'备注说明';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteDomain', 'COLUMN', N'Remark';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[SiteOAuth] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Provider] nvarchar(128) NULL,
        [Type] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [ImgUrl] nvarchar(512) NULL,
        [ClientId] nvarchar(512) NULL,
        [ClientSecret] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_SiteOAuth] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'第三方开放平台';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'SiteId';
    SET @description = N'平台标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'Provider';
    SET @description = N'接口类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'Type';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'Title';
    SET @description = N'显示图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'ImgUrl';
    SET @description = N'AppId';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'ClientId';
    SET @description = N'AppKey';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'ClientSecret';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'SortId';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'Status';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuth', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[SitePayment] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [PaymentId] int NOT NULL,
        [Type] nvarchar(30) NULL,
        [Title] nvarchar(128) NULL,
        [Key1] nvarchar(1024) NULL,
        [Key2] nvarchar(1024) NULL,
        [Key3] nvarchar(1024) NULL,
        [Key4] nvarchar(1024) NULL,
        [Key5] nvarchar(1024) NULL,
        [SortId] int NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_SitePayment] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'站点支付方式';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'SiteId';
    SET @description = N'支付方式ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'PaymentId';
    SET @description = N'接口类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Type';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Title';
    SET @description = N'通讯密钥1';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Key1';
    SET @description = N'通讯密钥2';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Key2';
    SET @description = N'通讯密钥3';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Key3';
    SET @description = N'通讯密钥4';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Key4';
    SET @description = N'通讯密钥5';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'Key5';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'SortId';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SitePayment', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [member].[AttachRecord] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [AttachId] bigint NOT NULL,
        [FileName] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_AttachRecord] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'会员附件记录表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'AttachRecord';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'AttachRecord', 'COLUMN', N'Id';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'AttachRecord', 'COLUMN', N'UserId';
    SET @description = N'用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'AttachRecord', 'COLUMN', N'UserName';
    SET @description = N'所属附件ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'AttachRecord', 'COLUMN', N'AttachId';
    SET @description = N'文件名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'AttachRecord', 'COLUMN', N'FileName';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'AttachRecord', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [member].[BalanceRecord] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [CurrAmount] decimal(18,2) NOT NULL,
        [Value] decimal(18,2) NOT NULL,
        [Description] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_BalanceRecord] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'会员余额记录表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord', 'COLUMN', N'Id';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord', 'COLUMN', N'UserId';
    SET @description = N'用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord', 'COLUMN', N'UserName';
    SET @description = N'当前金额';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord', 'COLUMN', N'CurrAmount';
    SET @description = N'增减金额';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord', 'COLUMN', N'Value';
    SET @description = N'备注说明';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord', 'COLUMN', N'Description';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'BalanceRecord', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Manager] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Avatar] nvarchar(512) NULL,
        [RealName] nvarchar(30) NULL,
        [IsAudit] tinyint NOT NULL,
        [AddTime] datetime2 NOT NULL,
        [IsSuperAdmin] bit NOT NULL,
        [ManagerCode] nvarchar(30) NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_Manager] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'管理员信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'Id';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'UserId';
    SET @description = N'头像';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'Avatar';
    SET @description = N'姓名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'RealName';
    SET @description = N'启用发布审核';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'IsAudit';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'AddTime';
    SET @description = N'是否超级管理员';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'IsSuperAdmin';
    SET @description = N'管理员编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'ManagerCode';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [member].[Member] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [UserId] int NOT NULL,
        [ReferrerId] int NOT NULL,
        [GroupId] int NOT NULL,
        [Avatar] nvarchar(512) NULL,
        [RealName] nvarchar(20) NULL,
        [Sex] nvarchar(20) NULL,
        [Birthday] datetime2 NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Point] int NOT NULL,
        [Exp] int NOT NULL,
        [Status] tinyint NOT NULL,
        [RegIp] nvarchar(128) NULL,
        [RegTime] datetime2 NOT NULL,
        [IsReseller] tinyint NOT NULL,
        [OrderAmount] decimal(18,2) NOT NULL,
        [CommAmount] decimal(18,2) NOT NULL,
        [ExpiryTime] datetime2 NULL,
        CONSTRAINT [PK_Member] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'会员主表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'SiteId';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'UserId';
    SET @description = N'推荐用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'ReferrerId';
    SET @description = N'所属会员组ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'GroupId';
    SET @description = N'会员头像';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Avatar';
    SET @description = N'姓名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'RealName';
    SET @description = N'性别';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Sex';
    SET @description = N'生日';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Birthday';
    SET @description = N'余额';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Amount';
    SET @description = N'积分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Point';
    SET @description = N'经验值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Exp';
    SET @description = N'状态(0正常1待审2黑名单)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'Status';
    SET @description = N'注册IP';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'RegIp';
    SET @description = N'注册时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'RegTime';
    SET @description = N'是否分销商';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'IsReseller';
    SET @description = N'消费总金额';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'OrderAmount';
    SET @description = N'佣金总金额';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'CommAmount';
    SET @description = N'到期时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Member', 'COLUMN', N'ExpiryTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [member].[Message] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Title] nvarchar(128) NULL,
        [Content] text NULL,
        [AddTime] datetime2 NOT NULL,
        [IsRead] tinyint NOT NULL,
        [ReadTime] datetime2 NULL,
        CONSTRAINT [PK_Message] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'站内消息表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message', 'COLUMN', N'Id';
    SET @description = N'接收用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message', 'COLUMN', N'UserId';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message', 'COLUMN', N'Title';
    SET @description = N'内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message', 'COLUMN', N'Content';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message', 'COLUMN', N'AddTime';
    SET @description = N'是否已读';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message', 'COLUMN', N'IsRead';
    SET @description = N'读取时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Message', 'COLUMN', N'ReadTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [member].[PointRecord] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [CurrPoint] int NOT NULL,
        [Value] int NOT NULL,
        [Description] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_PointRecord] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'会员积分记录表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord', 'COLUMN', N'Id';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord', 'COLUMN', N'UserId';
    SET @description = N'用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord', 'COLUMN', N'UserName';
    SET @description = N'当前积分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord', 'COLUMN', N'CurrPoint';
    SET @description = N'增减积分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord', 'COLUMN', N'Value';
    SET @description = N'备注说明';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord', 'COLUMN', N'Description';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'PointRecord', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [member].[Recharge] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Status] tinyint NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Recharge] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'会员充值表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Recharge';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Recharge', 'COLUMN', N'Id';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Recharge', 'COLUMN', N'UserId';
    SET @description = N'用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Recharge', 'COLUMN', N'UserName';
    SET @description = N'充值金额';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Recharge', 'COLUMN', N'Amount';
    SET @description = N'充值状态(0待办1完成2取消)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Recharge', 'COLUMN', N'Status';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'member', 'TABLE', N'Recharge', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserClaim] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaim] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserLogin] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_UserLogin] PRIMARY KEY ([LoginProvider], [ProviderKey])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserRole] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_UserRole] PRIMARY KEY ([UserId], [RoleId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserToken] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserToken] PRIMARY KEY ([UserId], [LoginProvider], [Name])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[CourseResourceMap] (
        [Id] bigint NOT NULL IDENTITY,
        [CourseId] bigint NOT NULL,
        [ResourceId] bigint NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_CourseResourceMap] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'可审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'CourseResourceMap', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[Work] (
        [Id] bigint NOT NULL IDENTITY,
        [CourseId] bigint NOT NULL,
        [ChapterId] bigint NULL,
        [TemplateId] bigint NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(max) NULL,
        [Requirements] nvarchar(max) NULL,
        [WorkType] int NOT NULL,
        [TotalScore] decimal(18,2) NOT NULL,
        [PassScore] decimal(18,2) NOT NULL,
        [StartTime] datetime2 NOT NULL,
        [EndTime] datetime2 NOT NULL,
        [AllowLateSubmission] bit NOT NULL,
        [LateEndTime] datetime2 NULL,
        [LatePenaltyRate] decimal(18,2) NOT NULL,
        [MaxSubmissions] int NOT NULL,
        [AutoGrading] bit NOT NULL,
        [PublishGrades] bit NOT NULL,
        [Status] int NOT NULL,
        [DifficultyLevel] int NOT NULL,
        [EstimatedMinutes] int NOT NULL,
        [Attachments] nvarchar(max) NULL,
        [SortOrder] int NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_Work] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[PaperQuestion] (
        [Id] bigint NOT NULL IDENTITY,
        [QuestionNumber] int NOT NULL,
        [SourceType] int NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [Score] decimal(18,2) NOT NULL,
        [AllowPartialScore] bit NOT NULL,
        [MinScore] decimal(18,2) NULL,
        [DisplayMode] int NOT NULL,
        [ShowScore] bit NOT NULL,
        [IsRequired] bit NOT NULL,
        [AllowSkip] bit NOT NULL,
        [Remarks] nvarchar(500) NULL,
        [Instructions] nvarchar(500) NULL,
        [TestPaperId] bigint NOT NULL,
        [SectionId] bigint NOT NULL,
        [QuestionId] bigint NULL,
        [QuestionCategoryId] bigint NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_PaperQuestion] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'试卷题目表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperQuestion', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[PaperSection] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Code] nvarchar(50) NULL,
        [Description] nvarchar(4000) NULL,
        [Type] int NOT NULL,
        [Status] int NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [QuestionCount] int NOT NULL,
        [ActualQuestionCount] int NULL,
        [IsRequired] bit NOT NULL,
        [AllowSkip] bit NOT NULL,
        [TotalScore] decimal(18,2) NOT NULL,
        [ScorePerQuestion] decimal(18,2) NULL,
        [ScoringMethod] int NOT NULL,
        [AllowPartialScore] bit NOT NULL,
        [ShowQuestionNumber] bit NOT NULL,
        [ShowScore] bit NOT NULL,
        [IsPaginated] bit NOT NULL,
        [QuestionsPerPage] int NULL,
        [IsTimeRestricted] bit NOT NULL,
        [TimeLimit] int NULL,
        [ShowCountdown] bit NOT NULL,
        [Instructions] nvarchar(1000) NULL,
        [Remarks] nvarchar(500) NULL,
        [TestPaperId] bigint NOT NULL,
        [QuestionCategoryId] bigint NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_PaperSection] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'试卷大题表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperSection', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[Quiz] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [Type] int NOT NULL,
        [PracticeType] int NULL,
        [ContentType] int NOT NULL,
        [Status] int NOT NULL,
        [CoverUrl] nvarchar(512) NULL,
        [EnableAutoOperationScore] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [StartTime] datetime2 NOT NULL,
        [EndTime] datetime2 NOT NULL,
        [Duration] int NOT NULL,
        [IsFlexibleTime] bit NOT NULL,
        [OnlyVisibleOnExamDay] bit NOT NULL,
        [PassScore] decimal(18,2) NOT NULL,
        [ShowScoreAfterSubmit] bit NOT NULL,
        [AllowViewWrongAnswers] bit NOT NULL,
        [MaxAttempts] int NOT NULL,
        [IsDifferentForEach] bit NOT NULL,
        [ShuffleQuestions] bit NOT NULL,
        [ShuffleOptions] bit NOT NULL,
        [MonitorWindowBlur] bit NOT NULL,
        [ShowHelp] bit NOT NULL,
        [AllowViewAnswer] bit NOT NULL,
        [AllowViewExplanation] bit NOT NULL,
        [Instructions] nvarchar(2000) NULL,
        [HasHalftime] bit NOT NULL,
        [HalftimeStartTime] datetime2 NULL,
        [HalftimeEndTime] datetime2 NULL,
        [IsJudgeTimeRestricted] bit NOT NULL,
        [JudgeStartTime] datetime2 NULL,
        [JudgeEndTime] datetime2 NULL,
        [IncludeAllTeachers] bit NOT NULL,
        [CourseId] bigint NULL,
        [TestPaperId] bigint NOT NULL,
        [TestPaperId1] bigint NOT NULL,
        [TestPaperId2] bigint NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_Quiz] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'测验(包括:考试/作业/练习/比赛等所有类型的测验)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Id';
    SET @description = N'测验名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Name';
    SET @description = N'测验编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Code';
    SET @description = N'测验描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Description';
    SET @description = N'测验类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Type';
    SET @description = N'练习类型，仅当测验类型=练习(Practice)时有效';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'PracticeType';
    SET @description = N'测验内容类型：理论/实操/混合';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'ContentType';
    SET @description = N'测验状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Status';
    SET @description = N'封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'CoverUrl';
    SET @description = N'启用自动实操评分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'EnableAutoOperationScore';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'IsActive';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'SortOrder';
    SET @description = N'开始时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'StartTime';
    SET @description = N'结束时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'EndTime';
    SET @description = N'时长';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Duration';
    SET @description = N'随到随考';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'IsFlexibleTime';
    SET @description = N'仅考试当天可见';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'OnlyVisibleOnExamDay';
    SET @description = N'及格分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'PassScore';
    SET @description = N'显示成绩';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'ShowScoreAfterSubmit';
    SET @description = N'允许查看错题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'AllowViewWrongAnswers';
    SET @description = N'最大考试次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'MaxAttempts';
    SET @description = N'每人题目不同';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'IsDifferentForEach';
    SET @description = N'打乱题目顺序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'ShuffleQuestions';
    SET @description = N'打乱选项顺序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'ShuffleOptions';
    SET @description = N'监控切屏';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'MonitorWindowBlur';
    SET @description = N'显示帮助';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'ShowHelp';
    SET @description = N'允许查看答案';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'AllowViewAnswer';
    SET @description = N'允许查看解析';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'AllowViewExplanation';
    SET @description = N'考试说明';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'Instructions';
    SET @description = N'中场休息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'HasHalftime';
    SET @description = N'中场休息开始时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'HalftimeStartTime';
    SET @description = N'中场休息结束时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'HalftimeEndTime';
    SET @description = N'限制评卷时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'IsJudgeTimeRestricted';
    SET @description = N'评卷开始时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'JudgeStartTime';
    SET @description = N'评卷结束时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'JudgeEndTime';
    SET @description = N'是否包含全校老师可以评卷';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'IncludeAllTeachers';
    SET @description = N'关联课程Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'CourseId';
    SET @description = N'关联试卷Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'TestPaperId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'Quiz', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[ManagerClass] (
        [Id] bigint NOT NULL IDENTITY,
        [ManagerId] bigint NOT NULL,
        [ClassId] bigint NOT NULL,
        [RoleId] bigint NOT NULL,
        [IsActive] bit NOT NULL,
        [AssignedTime] datetime2 NULL,
        [EffectiveTime] datetime2 NULL,
        [ExpiryTime] datetime2 NULL,
        [Remarks] nvarchar(500) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_ManagerClass] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'管理员班级关联';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'Id';
    SET @description = N'管理员ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'ManagerId';
    SET @description = N'班级ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'ClassId';
    SET @description = N'角色ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'RoleId';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'IsActive';
    SET @description = N'分配时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'AssignedTime';
    SET @description = N'生效时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'EffectiveTime';
    SET @description = N'失效时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'ExpiryTime';
    SET @description = N'备注';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'Remarks';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Article] (
        [Id] bigint NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [ChannelId] int NOT NULL,
        [CallIndex] nvarchar(128) NULL,
        [Title] nvarchar(512) NOT NULL,
        [Source] nvarchar(128) NULL,
        [Author] nvarchar(128) NULL,
        [LinkUrl] nvarchar(512) NULL,
        [ImgUrl] nvarchar(512) NULL,
        [VideoUrl] nvarchar(512) NULL,
        [SeoTitle] nvarchar(255) NULL,
        [SeoKeyword] nvarchar(512) NULL,
        [SeoDescription] nvarchar(512) NULL,
        [Zhaiyao] nvarchar(255) NULL,
        [Content] text NULL,
        [SortId] int NOT NULL,
        [Click] int NOT NULL,
        [Status] tinyint NOT NULL,
        [IsComment] tinyint NOT NULL,
        [CommentCount] int NOT NULL,
        [LikeCount] int NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        [UpdateBy] nvarchar(30) NULL,
        [UpdateTime] datetime2 NULL,
        CONSTRAINT [PK_Article] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章主表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'SiteId';
    SET @description = N'所属频道ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'ChannelId';
    SET @description = N'调用标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'CallIndex';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Title';
    SET @description = N'来源';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Source';
    SET @description = N'作者';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Author';
    SET @description = N'外部链接';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'LinkUrl';
    SET @description = N'图片地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'ImgUrl';
    SET @description = N'视频地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'VideoUrl';
    SET @description = N'SEO标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'SeoTitle';
    SET @description = N'SEO关健字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'SeoKeyword';
    SET @description = N'SEO描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'SeoDescription';
    SET @description = N'内容摘要';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Zhaiyao';
    SET @description = N'内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Content';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'SortId';
    SET @description = N'浏览总数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Click';
    SET @description = N'状态(0正常1待审2已删)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'Status';
    SET @description = N'是否评论(0禁止1允许)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'IsComment';
    SET @description = N'评论总数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'CommentCount';
    SET @description = N'点赞总数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'LikeCount';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'AddTime';
    SET @description = N'更新人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'UpdateBy';
    SET @description = N'更新时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Article', 'COLUMN', N'UpdateTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Contribute] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [ChannelId] int NOT NULL,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [Title] nvarchar(512) NULL,
        [Source] nvarchar(128) NULL,
        [Author] nvarchar(128) NULL,
        [ImgUrl] nvarchar(512) NULL,
        [FieldMeta] nvarchar(max) NULL,
        [AlbumMeta] nvarchar(max) NULL,
        [AttachMeta] nvarchar(max) NULL,
        [Zhaiyao] nvarchar(255) NULL,
        [Content] text NULL,
        [Status] tinyint NOT NULL,
        [AddTime] datetime2 NOT NULL,
        [UpdateBy] nvarchar(128) NULL,
        [UpdateTime] datetime2 NULL,
        CONSTRAINT [PK_Contribute] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章投稿';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'SiteId';
    SET @description = N'所属频道ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'ChannelId';
    SET @description = N'投稿用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'UserId';
    SET @description = N'用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'UserName';
    SET @description = N'文章标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'Title';
    SET @description = N'文章来源';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'Source';
    SET @description = N'文章作者';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'Author';
    SET @description = N'图片地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'ImgUrl';
    SET @description = N'扩展字段集合';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'FieldMeta';
    SET @description = N'相册扩展字段值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'AlbumMeta';
    SET @description = N'附件扩展字段值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'AttachMeta';
    SET @description = N'内容摘要';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'Zhaiyao';
    SET @description = N'文章内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'Content';
    SET @description = N'状态(0待审1通过2返回)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'Status';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'AddTime';
    SET @description = N'更新人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'UpdateBy';
    SET @description = N'更新时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Contribute', 'COLUMN', N'UpdateTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[SiteChannelField] (
        [Id] int NOT NULL IDENTITY,
        [ChannelId] int NOT NULL,
        [Name] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [ControlType] nvarchar(128) NULL,
        [ItemOption] nvarchar(max) NULL,
        [DefaultValue] nvarchar(512) NULL,
        [IsPassword] tinyint NOT NULL,
        [IsRequired] tinyint NOT NULL,
        [EditorType] tinyint NOT NULL,
        [ValidTipMsg] nvarchar(255) NULL,
        [ValidErrorMsg] nvarchar(255) NULL,
        [ValidPattern] nvarchar(255) NULL,
        [SortId] int NULL,
        CONSTRAINT [PK_SiteChannelField] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'频道扩展字段';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'Id';
    SET @description = N'所属频道ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'ChannelId';
    SET @description = N'字段名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'Name';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'Title';
    SET @description = N'控件类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'ControlType';
    SET @description = N'选项列表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'ItemOption';
    SET @description = N'默认值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'DefaultValue';
    SET @description = N'是否密码框';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'IsPassword';
    SET @description = N'是否必填';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'IsRequired';
    SET @description = N'编辑器';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'EditorType';
    SET @description = N'验证提示信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'ValidTipMsg';
    SET @description = N'验证失败提示信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'ValidErrorMsg';
    SET @description = N'验证正则表达式';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteChannelField', 'COLUMN', N'ValidPattern';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[SiteOAuthLogin] (
        [Id] int NOT NULL IDENTITY,
        [OAuthId] int NOT NULL,
        [UserId] int NOT NULL,
        [Provider] nvarchar(20) NULL,
        [OpenId] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_SiteOAuthLogin] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'开放平台授权';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuthLogin';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuthLogin', 'COLUMN', N'Id';
    SET @description = N'所属平台ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuthLogin', 'COLUMN', N'OAuthId';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuthLogin', 'COLUMN', N'UserId';
    SET @description = N'平台标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuthLogin', 'COLUMN', N'Provider';
    SET @description = N'OpenId';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuthLogin', 'COLUMN', N'OpenId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SiteOAuthLogin', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [order].[OrderPayments] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [RechargeId] int NULL,
        [TradeNo] nvarchar(128) NULL,
        [PaymentId] int NULL,
        [TradeType] tinyint NOT NULL,
        [PaymentType] tinyint NULL,
        [PaymentTitle] nvarchar(128) NULL,
        [PaymentAmount] decimal(18,2) NOT NULL,
        [Status] tinyint NOT NULL,
        [AddTime] datetime2 NOT NULL,
        [EndTime] datetime2 NULL,
        [CompleteTime] datetime2 NULL,
        CONSTRAINT [PK_OrderPayments] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'订单收款单';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'order', 'TABLE', N'OrderPayments';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[WorkSubmit] (
        [Id] bigint NOT NULL IDENTITY,
        [WorkId] bigint NOT NULL,
        [StudentId] bigint NOT NULL,
        [SubmissionCount] int NOT NULL,
        [SubmissionData] nvarchar(max) NOT NULL,
        [Attachments] nvarchar(max) NULL,
        [SubmissionTime] datetime2 NOT NULL,
        [IsLateSubmission] bit NOT NULL,
        [Status] int NOT NULL,
        [Score] decimal(18,2) NULL,
        [IsPassed] bit NULL,
        [StudentNote] nvarchar(1000) NULL,
        [SubmissionIp] nvarchar(50) NULL,
        [TimeSpent] int NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_WorkSubmit] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkSubmit', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[PaperStrategy] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [Description] nvarchar(500) NULL,
        [StrategyType] int NOT NULL,
        [DrawStrategy] int NOT NULL,
        [QuestionType] int NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [TestPaperId] bigint NOT NULL,
        [SectionId] bigint NULL,
        [QuestionCategoryId] bigint NULL,
        [UnlimitedDifficultyCount] int NOT NULL,
        [EasyCount] int NOT NULL,
        [MediumCount] int NOT NULL,
        [HardCount] int NOT NULL,
        [ScorePerQuestion] decimal(18,2) NOT NULL,
        [TotalScore] decimal(18,2) NULL,
        [ScoreByDifficulty] bit NOT NULL,
        [EasyScore] decimal(18,2) NULL,
        [MediumScore] decimal(18,2) NULL,
        [HardScore] decimal(18,2) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_PaperStrategy] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'组卷策略表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'Id';
    SET @description = N'策略名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'Name';
    SET @description = N'策略描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'Description';
    SET @description = N'策略类型 1=按题型组卷,2=按难度组卷,3=按分类比例,4=混合策略';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'StrategyType';
    SET @description = N'抽题策略 1=随机抽取,2=按难度比例抽取,3=按分类比例抽取,4=优先抽取高质量题目';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'DrawStrategy';
    SET @description = N'题型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'QuestionType';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'IsActive';
    SET @description = N'排序序号';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'SortOrder';
    SET @description = N'关联试卷Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'TestPaperId';
    SET @description = N'关联大题Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'SectionId';
    SET @description = N'关联题目分类Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'QuestionCategoryId';
    SET @description = N'不限难度数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'UnlimitedDifficultyCount';
    SET @description = N'简单题数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'EasyCount';
    SET @description = N'中等题数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'MediumCount';
    SET @description = N'困难题数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'HardCount';
    SET @description = N'每题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'ScorePerQuestion';
    SET @description = N'总分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'TotalScore';
    SET @description = N'按难度分配分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'ScoreByDifficulty';
    SET @description = N'简单题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'EasyScore';
    SET @description = N'中等题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'MediumScore';
    SET @description = N'困难题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'HardScore';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'PaperStrategy', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[AnswerSheet] (
        [Id] bigint NOT NULL IDENTITY,
        [MainTestPaperId] bigint NOT NULL,
        [TestPaperId] bigint NOT NULL,
        [QuizId] bigint NOT NULL,
        [MemberId] int NOT NULL,
        [IsSubmitted] bit NOT NULL,
        [SubmittedAt] datetime2 NULL,
        [IsPassed] bit NULL,
        [Status] int NOT NULL,
        [ClientIpAddress] nvarchar(50) NULL,
        [DeviceType] int NOT NULL,
        [MemberAgent] nvarchar(500) NULL,
        [QuizDurationSeconds] int NOT NULL,
        [ActualDurationSeconds] int NOT NULL,
        [StartedAt] datetime2 NULL,
        [LastActivityAt] datetime2 NULL,
        [WindowBlurCount] int NOT NULL,
        [CopyCount] int NOT NULL,
        [PasteCount] int NOT NULL,
        [AbnormalBehaviors] nvarchar(2000) NULL,
        [ObjectiveScore] decimal(18,2) NULL,
        [ObjectiveScoredAt] datetime2 NULL,
        [SubjectiveScore] decimal(18,2) NULL,
        [SubjectiveScoredAt] datetime2 NULL,
        [OperationAutoScore] decimal(18,2) NULL,
        [OperationAutoScoredAt] datetime2 NULL,
        [OperationManualScore] decimal(18,2) NULL,
        [OperationManualScoredAt] datetime2 NULL,
        [TotalScore] decimal(18,2) NULL,
        [FinalScoredAt] datetime2 NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        CONSTRAINT [PK_AnswerSheet] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'可审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'Id';
    SET @description = N'关联试卷Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'TestPaperId';
    SET @description = N'关联测验Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'QuizId';
    SET @description = N'关联会员Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'MemberId';
    SET @description = N'是否已交卷';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'IsSubmitted';
    SET @description = N'交卷时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'SubmittedAt';
    SET @description = N'是否及格';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'IsPassed';
    SET @description = N'答卷状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'Status';
    SET @description = N'客户端IP地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'ClientIpAddress';
    SET @description = N'设备类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'DeviceType';
    SET @description = N'会员代理信息';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'MemberAgent';
    SET @description = N'测验总时长';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'QuizDurationSeconds';
    SET @description = N'实际答题时长';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'ActualDurationSeconds';
    SET @description = N'开始答题时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'StartedAt';
    SET @description = N'最后活动时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'LastActivityAt';
    SET @description = N'切屏次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'WindowBlurCount';
    SET @description = N'复制次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'CopyCount';
    SET @description = N'粘贴次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'PasteCount';
    SET @description = N'异常行为记录';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'AbnormalBehaviors';
    SET @description = N'客观题得分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'ObjectiveScore';
    SET @description = N'客观题评分时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'ObjectiveScoredAt';
    SET @description = N'主观题得分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'SubjectiveScore';
    SET @description = N'主观题人工评分时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'SubjectiveScoredAt';
    SET @description = N'实操题自动评分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'OperationAutoScore';
    SET @description = N'实操题自动评分时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'OperationAutoScoredAt';
    SET @description = N'实操题人工评分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'OperationManualScore';
    SET @description = N'实操题人工评分时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'OperationManualScoredAt';
    SET @description = N'总成绩';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'TotalScore';
    SET @description = N'最终评分时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'FinalScoredAt';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheet', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Album] (
        [Id] bigint NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [ThumbPath] nvarchar(512) NULL,
        [OriginalPath] nvarchar(512) NULL,
        [Remark] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Album] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章相册';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album', 'COLUMN', N'Id';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album', 'COLUMN', N'ArticleId';
    SET @description = N'缩略图';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album', 'COLUMN', N'ThumbPath';
    SET @description = N'原图';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album', 'COLUMN', N'OriginalPath';
    SET @description = N'图片描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album', 'COLUMN', N'Remark';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album', 'COLUMN', N'SortId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Album', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Attach] (
        [Id] bigint NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [FileName] nvarchar(255) NULL,
        [FilePath] nvarchar(512) NULL,
        [FileSize] int NOT NULL,
        [FileExt] nvarchar(128) NULL,
        [Point] int NOT NULL,
        [DownCount] int NOT NULL,
        [SortId] int NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Attach] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章附件';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'Id';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'ArticleId';
    SET @description = N'文件名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'FileName';
    SET @description = N'文件路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'FilePath';
    SET @description = N'文件大小';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'FileSize';
    SET @description = N'扩展名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'FileExt';
    SET @description = N'下载所需积分';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'Point';
    SET @description = N'下载次数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'DownCount';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'SortId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Attach', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[CategoryRelation] (
        [Id] bigint NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [CategoryId] int NOT NULL,
        CONSTRAINT [PK_CategoryRelation] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章类别关联';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CategoryRelation';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CategoryRelation', 'COLUMN', N'Id';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CategoryRelation', 'COLUMN', N'ArticleId';
    SET @description = N'所属分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CategoryRelation', 'COLUMN', N'CategoryId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Comment] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [ChannelId] int NOT NULL,
        [ArticleId] bigint NOT NULL,
        [RootId] int NOT NULL,
        [ParentId] int NOT NULL,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [UserIp] nvarchar(128) NULL,
        [AtUserId] int NOT NULL,
        [AtUserName] nvarchar(128) NULL,
        [Content] nvarchar(512) NULL,
        [LikeCount] int NOT NULL,
        [Status] tinyint NOT NULL,
        [IsDelete] tinyint NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Comment] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章评论';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'SiteId';
    SET @description = N'所属频道ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'ChannelId';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'ArticleId';
    SET @description = N'首层主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'RootId';
    SET @description = N'所属父类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'ParentId';
    SET @description = N'评论用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'UserId';
    SET @description = N'用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'UserName';
    SET @description = N'用户IP';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'UserIp';
    SET @description = N'被评论人ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'AtUserId';
    SET @description = N'被评论人用户名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'AtUserName';
    SET @description = N'评论内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'Content';
    SET @description = N'点赞数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'LikeCount';
    SET @description = N'状态(0正常1隐藏)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'Status';
    SET @description = N'是否已删除(0否1是)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'IsDelete';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Comment', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[FieldValue] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [FieldId] int NOT NULL,
        [FieldName] nvarchar(128) NULL,
        [FieldValue] nvarchar(max) NULL,
        CONSTRAINT [PK_FieldValue] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章扩展字段值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'FieldValue';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'FieldValue', 'COLUMN', N'Id';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'FieldValue', 'COLUMN', N'ArticleId';
    SET @description = N'所属字段ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'FieldValue', 'COLUMN', N'FieldId';
    SET @description = N'字段名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'FieldValue', 'COLUMN', N'FieldName';
    SET @description = N'字段值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'FieldValue', 'COLUMN', N'FieldValue';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Group] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [GroupId] int NOT NULL,
        CONSTRAINT [PK_Group] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章会员组权限';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Group';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Group', 'COLUMN', N'Id';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Group', 'COLUMN', N'ArticleId';
    SET @description = N'所属会员组ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Group', 'COLUMN', N'GroupId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[LabelRelation] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [LabelId] int NOT NULL,
        CONSTRAINT [PK_LabelRelation] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章标签关联';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'LabelRelation';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'LabelRelation', 'COLUMN', N'Id';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'LabelRelation', 'COLUMN', N'ArticleId';
    SET @description = N'所属标签ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'LabelRelation', 'COLUMN', N'LabelId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Like] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [UserId] int NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Like] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'文章点赞';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Like';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Like', 'COLUMN', N'Id';
    SET @description = N'所属文章ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Like', 'COLUMN', N'ArticleId';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Like', 'COLUMN', N'UserId';
    SET @description = N'点赞时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'Like', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [learning].[WorkReview] (
        [Id] bigint NOT NULL IDENTITY,
        [SubmissionId] bigint NOT NULL,
        [TeacherId] bigint NOT NULL,
        [ScoreDetails] nvarchar(max) NULL,
        [TotalScore] decimal(18,2) NOT NULL,
        [Comments] nvarchar(max) NULL,
        [Status] int NOT NULL,
        [IsPassed] bit NOT NULL,
        [ReviewTime] datetime2 NOT NULL,
        [IsFinalReview] bit NOT NULL,
        [ReviewRound] int NOT NULL,
        [ReviewMinutes] int NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_WorkReview] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'WorkReview', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [testing].[AnswerSheetItem] (
        [Id] bigint NOT NULL IDENTITY,
        [AnswerSheetId] bigint NOT NULL,
        [TestPaperId] bigint NOT NULL,
        [TestPaperQuestionId] bigint NOT NULL,
        [QuestionId] bigint NOT NULL,
        [MemberAnswer] nvarchar(max) NULL,
        [AnswerType] int NOT NULL,
        [IsCorrect] bit NULL,
        [ObjectiveScore] decimal(18,2) NULL,
        [OperationScore] decimal(18,2) NULL,
        [OperationAutoScore] decimal(18,2) NULL,
        [OperationManualScore] decimal(18,2) NULL,
        [TotalScore] decimal(18,2) NULL,
        [ScoreStatus] int NOT NULL,
        [OperationTaskId] nvarchar(100) NULL,
        [OperationResultData] nvarchar(max) NULL,
        [LastSyncAt] datetime2 NULL,
        [SyncMessage] nvarchar(500) NULL,
        [SyncStatus] int NOT NULL,
        [TestPaperQuestionId1] bigint NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_AnswerSheetItem] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'Id';
    SET @description = N'关联答卷Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'AnswerSheetId';
    SET @description = N'关联试卷Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'TestPaperId';
    SET @description = N'关联试卷题目Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'TestPaperQuestionId';
    SET @description = N'关联题目Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'QuestionId';
    SET @description = N'会员答案';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'MemberAnswer';
    SET @description = N'答案类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'AnswerType';
    SET @description = N'是否正确';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'IsCorrect';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'AnswerSheetItem', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[CommentLike] (
        [Id] int NOT NULL IDENTITY,
        [CommentId] int NOT NULL,
        [UserId] int NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_CommentLike] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'评论点赞';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CommentLike';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CommentLike', 'COLUMN', N'Id';
    SET @description = N'所属评论ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CommentLike', 'COLUMN', N'CommentId';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CommentLike', 'COLUMN', N'UserId';
    SET @description = N'点赞时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'article', 'TABLE', N'CommentLike', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Advert_SiteId] ON [app].[Advert] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AdvertBanner_AdvertId] ON [app].[AdvertBanner] ([AdvertId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Album_ArticleId] ON [article].[Album] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Album_SortId] ON [article].[Album] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheet_MemberId] ON [testing].[AnswerSheet] ([MemberId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheet_QuizId] ON [testing].[AnswerSheet] ([QuizId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheet_TestPaperId] ON [testing].[AnswerSheet] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[AnswerSheet] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[AnswerSheet] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[AnswerSheet] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_AnswerSheetId] ON [testing].[AnswerSheetItem] ([AnswerSheetId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_QuestionId] ON [testing].[AnswerSheetItem] ([QuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_TestPaperId] ON [testing].[AnswerSheetItem] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_TestPaperQuestionId] ON [testing].[AnswerSheetItem] ([TestPaperQuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_TestPaperQuestionId1] ON [testing].[AnswerSheetItem] ([TestPaperQuestionId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[AnswerSheetItem] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[AnswerSheetItem] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [testing].[AnswerSheetItem] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[AnswerSheetItem] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Area_ParentId] ON [system].[Area] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Area_SortId] ON [system].[Area] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_CallIndex] ON [article].[Article] ([CallIndex]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_ChannelId] ON [article].[Article] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_Click] ON [article].[Article] ([Click]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_IsComment] ON [article].[Article] ([IsComment]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_SiteId] ON [article].[Article] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_SortId] ON [article].[Article] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_Status] ON [article].[Article] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attach_ArticleId] ON [article].[Attach] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attach_DownCount] ON [article].[Attach] ([DownCount]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attach_SortId] ON [article].[Attach] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AttachRecord_AttachId] ON [member].[AttachRecord] ([AttachId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AttachRecord_UserId] ON [member].[AttachRecord] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BalanceRecord_AddTime] ON [member].[BalanceRecord] ([AddTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BalanceRecord_UserId] ON [member].[BalanceRecord] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Category_CallIndex] ON [article].[Category] ([CallIndex]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Category_ChannelId] ON [article].[Category] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Category_ParentId] ON [article].[Category] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Category_SiteId] ON [article].[Category] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Category_SortId] ON [article].[Category] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Category_Status] ON [article].[Category] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CategoryRelation_ArticleId] ON [article].[CategoryRelation] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CategoryRelation_CategoryId] ON [article].[CategoryRelation] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Channel_Name] ON [system].[Channel] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Channel_SiteId] ON [system].[Channel] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Channel_SortId] ON [system].[Channel] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Channel_Status] ON [system].[Channel] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Chapter_ParentId] ON [learning].[Chapter] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Chapter] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Chapter] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Chapter] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Chapter] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassInfo_Code] ON [system].[ClassInfo] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassInfo_IsActive] ON [system].[ClassInfo] ([IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassInfo_SchoolId] ON [system].[ClassInfo] ([SchoolId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassInfo_Status] ON [system].[ClassInfo] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[ClassInfo] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[ClassInfo] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[ClassInfo] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[ClassInfo] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_ArticleId] ON [article].[Comment] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_ChannelId] ON [article].[Comment] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_IsDelete] ON [article].[Comment] ([IsDelete]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_ParentId] ON [article].[Comment] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_SiteId] ON [article].[Comment] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_Status] ON [article].[Comment] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_UserId] ON [article].[Comment] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CommentLike_CommentId] ON [article].[CommentLike] ([CommentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CommentLike_UserId] ON [article].[CommentLike] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Config_Type] ON [system].[Config] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Content_ChapterId] ON [learning].[Content] ([ChapterId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Content_SnowId] ON [learning].[Content] ([SnowId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Content] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Content] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Content] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contribute_ChannelId] ON [article].[Contribute] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contribute_SiteId] ON [article].[Contribute] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contribute_Status] ON [article].[Contribute] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contribute_UserId] ON [article].[Contribute] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_CategoryId] ON [learning].[Course] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Course_Code_Unique] ON [learning].[Course] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_CourseCategoryId] ON [learning].[Course] ([CourseCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_Status_IsActive] ON [learning].[Course] ([Status], [IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Course] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Course] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Course] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Course] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseCategory_IsActive_SortOrder] ON [learning].[CourseCategory] ([IsActive], [SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseCategory_ParentId] ON [learning].[CourseCategory] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[CourseCategory] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[CourseCategory] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[CourseCategory] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[CourseCategory] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseResourceMap_CourseId] ON [learning].[CourseResourceMap] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseResourceMap_ResourceId] ON [learning].[CourseResourceMap] ([ResourceId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[CourseResourceMap] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[CourseResourceMap] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[CourseResourceMap] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Feedback_SiteId] ON [app].[Feedback] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FieldValue_ArticleId] ON [article].[FieldValue] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FieldValue_FieldId] ON [article].[FieldValue] ([FieldId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[FileAsset] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[FileAsset] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FileAsset_OwnerUserId] ON [system].[FileAsset] ([OwnerUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FileAsset_Sha256] ON [system].[FileAsset] ([Sha256]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[FileAsset] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[FileAsset] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Group_ArticleId] ON [article].[Group] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Group_GroupId] ON [article].[Group] ([GroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Group_IsDefault] ON [member].[Group] ([IsDefault]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Group_Status] ON [member].[Group] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[Job] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[Job] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[Job] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Job_JobCategory] ON [system].[Job] ([JobCategory]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[Job] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[JobItem] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[JobItem] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[JobItem] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_JobItem_JobId] ON [system].[JobItem] ([JobId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[JobItem] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Label_SortId] ON [article].[Label] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Label_Status] ON [article].[Label] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LabelRelation_ArticleId] ON [article].[LabelRelation] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LabelRelation_LabelId] ON [article].[LabelRelation] ([LabelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Like_ArticleId] ON [article].[Like] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Like_UserId] ON [article].[Like] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[Manager] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[Manager] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[Manager] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Manager_IsAudit] ON [system].[Manager] ([IsAudit]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Manager_IsSuperAdmin] ON [system].[Manager] ([IsSuperAdmin]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Manager_UserId] ON [system].[Manager] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[Manager] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[ManagerClass] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[ManagerClass] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[ManagerClass] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerClass_ClassId] ON [system].[ManagerClass] ([ClassId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerClass_ManagerId] ON [system].[ManagerClass] ([ManagerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerClass_RoleId] ON [system].[ManagerClass] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[ManagerClass] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[ManagerLog] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[ManagerLog] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_ActionName] ON [system].[ManagerLog] ([ActionName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_ControllerName] ON [system].[ManagerLog] ([ControllerName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_CreatedTime] ON [system].[ManagerLog] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_Method] ON [system].[ManagerLog] ([Method]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[ManagerLog] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerMenu_ChannelId] ON [system].[ManagerMenu] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerMenu_Name] ON [system].[ManagerMenu] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerMenu_ParentId] ON [system].[ManagerMenu] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerMenu_Status] ON [system].[ManagerMenu] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerMenuModel_NavType] ON [system].[ManagerMenuModel] ([NavType]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerMenuModel_ParentId] ON [system].[ManagerMenuModel] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Member_GroupId] ON [member].[Member] ([GroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Member_ReferrerId] ON [member].[Member] ([ReferrerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Member_SiteId] ON [member].[Member] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Member_UserId] ON [member].[Member] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Menu_ParentId] ON [system].[Menu] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Menu_SortId] ON [system].[Menu] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Menu_Status] ON [system].[Menu] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Message_AddTime] ON [member].[Message] ([AddTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Message_IsRead] ON [member].[Message] ([IsRead]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Message_UserId] ON [member].[Message] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotifyTemplate_CallIndex] ON [system].[NotifyTemplate] ([CallIndex]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotifyTemplate_IsSystem] ON [system].[NotifyTemplate] ([IsSystem]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NotifyTemplate_Type] ON [system].[NotifyTemplate] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderPayments_PaymentId] ON [order].[OrderPayments] ([PaymentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderPayments_RechargeId] ON [order].[OrderPayments] ([RechargeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderPayments_UserId] ON [order].[OrderPayments] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[Paper] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[Paper] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[Paper] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Paper_Code] ON [testing].[Paper] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Paper_QuestionBankId] ON [testing].[Paper] ([QuestionBankId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[PaperQuestion] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[PaperQuestion] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[PaperQuestion] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_QuestionCategoryId] ON [testing].[PaperQuestion] ([QuestionCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_QuestionId] ON [testing].[PaperQuestion] ([QuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_SectionId] ON [testing].[PaperQuestion] ([SectionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_TestPaperId] ON [testing].[PaperQuestion] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[PaperSection] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[PaperSection] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [testing].[PaperSection] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[PaperSection] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperSection_TestPaperId] ON [testing].[PaperSection] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[PaperStrategy] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[PaperStrategy] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[PaperStrategy] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperStrategy_QuestionCategoryId] ON [testing].[PaperStrategy] ([QuestionCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperStrategy_SectionId] ON [testing].[PaperStrategy] ([SectionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperStrategy_TestPaperId] ON [testing].[PaperStrategy] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payment_SortId] ON [system].[Payment] ([SortId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payment_Status] ON [system].[Payment] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payment_Type] ON [system].[Payment] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PointRecord_AddTime] ON [member].[PointRecord] ([AddTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PointRecord_UserId] ON [member].[PointRecord] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[Question] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[Question] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [testing].[Question] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[Question] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Question_CategoryId] ON [testing].[Question] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Question_CourseId] ON [testing].[Question] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Question_QuestionBankId] ON [testing].[Question] ([QuestionBankId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[QuestionBank] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[QuestionBank] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[QuestionBank] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionBank_CourseId] ON [testing].[QuestionBank] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[QuestionCategory] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[QuestionCategory] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [testing].[QuestionCategory] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[QuestionCategory] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionCategory_CourseId] ON [testing].[QuestionCategory] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionCategory_ParentId] ON [testing].[QuestionCategory] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionCategory_QuestionBankId] ON [testing].[QuestionCategory] ([QuestionBankId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[Quiz] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[Quiz] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[Quiz] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Quiz_Code] ON [testing].[Quiz] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Quiz_CourseId] ON [testing].[Quiz] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Quiz_TestPaperId] ON [testing].[Quiz] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Quiz_TestPaperId1] ON [testing].[Quiz] ([TestPaperId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Recharge_AddTime] ON [member].[Recharge] ([AddTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Recharge_Status] ON [member].[Recharge] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Recharge_UserId] ON [member].[Recharge] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Resource] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Resource] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Resource] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Resource] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Role_IsSystem] ON [system].[Role] ([IsSystem]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Role_RoleType] ON [system].[Role] ([RoleType]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [system].[Role] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoleClaim_RoleId] ON [system].[RoleClaim] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[School] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[School] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[School] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[School] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_School_Code] ON [system].[School] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_School_IsActive] ON [system].[School] ([IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_School_Status] ON [system].[School] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Site_IsDefault] ON [system].[Site] ([IsDefault]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Site_Name] ON [system].[Site] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Site_Status] ON [system].[Site] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteChannelField_ChannelId] ON [system].[SiteChannelField] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteChannelField_Name] ON [system].[SiteChannelField] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteDomain_Domain] ON [system].[SiteDomain] ([Domain]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteDomain_SiteId] ON [system].[SiteDomain] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuth_Provider] ON [system].[SiteOAuth] ([Provider]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuth_SiteId] ON [system].[SiteOAuth] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuth_Status] ON [system].[SiteOAuth] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuth_Type] ON [system].[SiteOAuth] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuthLogin_OAuthId] ON [system].[SiteOAuthLogin] ([OAuthId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuthLogin_OpenId] ON [system].[SiteOAuthLogin] ([OpenId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuthLogin_UserId] ON [system].[SiteOAuthLogin] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SitePayment_PaymentId] ON [system].[SitePayment] ([PaymentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SitePayment_SiteId] ON [system].[SitePayment] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SitePayment_Type] ON [system].[SitePayment] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [system].[User] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_User_LoginCount] ON [system].[User] ([LoginCount]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_User_Status] ON [system].[User] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [system].[User] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserClaim_UserId] ON [system].[UserClaim] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLogin_UserId] ON [system].[UserLogin] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRole_RoleId] ON [system].[UserRole] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Work] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Work] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Work] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Work] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Work_ChapterId] ON [learning].[Work] ([ChapterId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Work_CourseId] ON [learning].[Work] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Work_TemplateId] ON [learning].[Work] ([TemplateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[WorkReview] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[WorkReview] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[WorkReview] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[WorkReview] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WorkReview_SubmissionId] ON [learning].[WorkReview] ([SubmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[WorkSubmit] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[WorkSubmit] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[WorkSubmit] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[WorkSubmit] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WorkSubmit_WorkId] ON [learning].[WorkSubmit] ([WorkId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[WorkTemplate] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[WorkTemplate] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[WorkTemplate] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[WorkTemplate] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228072838_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251228072838_InitialCreate', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    IF SCHEMA_ID(N'dataorg') IS NULL EXEC(N'CREATE SCHEMA [dataorg];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE TABLE [dataorg].[RefineTemplateGroup] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(64) NOT NULL,
        [Description] nvarchar(256) NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_RefineTemplateGroup] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'智能精炼 - 模板分组';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'Id';
    SET @description = N'分组名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'Name';
    SET @description = N'分组描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'Description';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'IsActive';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'SortOrder';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplateGroup', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE TABLE [dataorg].[RefineTemplate] (
        [Id] bigint NOT NULL IDENTITY,
        [GroupId] bigint NULL,
        [TemplateFileId] bigint NULL,
        [Name] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        [PromptContent] nvarchar(max) NULL,
        [ExampleData] nvarchar(max) NULL,
        [ResultSchema] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] int NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_RefineTemplate] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'智能精炼 - 模板';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'Id';
    SET @description = N'分组ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'GroupId';
    SET @description = N'模板文件资产ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'TemplateFileId';
    SET @description = N'模板名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'Name';
    SET @description = N'模板描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'Description';
    SET @description = N'提示词内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'PromptContent';
    SET @description = N'示例数据';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'ExampleData';
    SET @description = N'结果结构定义(JSON Schema)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'ResultSchema';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'IsActive';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'SortOrder';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'dataorg', 'TABLE', N'RefineTemplate', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [dataorg].[RefineTemplate] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [dataorg].[RefineTemplate] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [dataorg].[RefineTemplate] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [dataorg].[RefineTemplate] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_RefineTemplate_GroupId] ON [dataorg].[RefineTemplate] ([GroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_RefineTemplate_SortOrder] ON [dataorg].[RefineTemplate] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_RefineTemplate_TemplateFileId] ON [dataorg].[RefineTemplate] ([TemplateFileId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [dataorg].[RefineTemplateGroup] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [dataorg].[RefineTemplateGroup] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [dataorg].[RefineTemplateGroup] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [dataorg].[RefineTemplateGroup] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    CREATE INDEX [IX_RefineTemplateGroup_SortOrder] ON [dataorg].[RefineTemplateGroup] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106132233_AddRefineTemplates'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260106132233_AddRefineTemplates', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106144356_AddRefineTemplateAndFileAssetFields'
)
BEGIN
    ALTER TABLE [system].[FileAsset] ADD [FileExtension] nvarchar(32) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'文件扩展名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'FileExtension';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106144356_AddRefineTemplateAndFileAssetFields'
)
BEGIN
    ALTER TABLE [system].[FileAsset] ADD [OriginalName] nvarchar(256) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'原始文件名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'FileAsset', 'COLUMN', N'OriginalName';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260106144356_AddRefineTemplateAndFileAssetFields'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260106144356_AddRefineTemplateAndFileAssetFields', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[WorkTemplate];
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[WorkTemplate]') AND [c].[name] = N'OrgId');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [learning].[WorkTemplate] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [learning].[WorkTemplate] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[WorkTemplate] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[WorkSubmit];
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[WorkSubmit]') AND [c].[name] = N'OrgId');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [learning].[WorkSubmit] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [learning].[WorkSubmit] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[WorkSubmit] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[WorkReview];
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[WorkReview]') AND [c].[name] = N'OrgId');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [learning].[WorkReview] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [learning].[WorkReview] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[WorkReview] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[Work];
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[Work]') AND [c].[name] = N'OrgId');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [learning].[Work] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [learning].[Work] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[Work] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    ALTER TABLE [system].[User] ADD [DataScope] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'数据范围';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'DataScope';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    ALTER TABLE [system].[User] ADD [OrgId] bigint NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'主归属组织ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[School];
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[School]') AND [c].[name] = N'OrgId');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [system].[School] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [system].[School] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[School] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [DataScope] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'数据范围';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'DataScope';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[Resource];
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[Resource]') AND [c].[name] = N'OrgId');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [learning].[Resource] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [learning].[Resource] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[Resource] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [dataorg].[RefineTemplateGroup];
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dataorg].[RefineTemplateGroup]') AND [c].[name] = N'OrgId');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [dataorg].[RefineTemplateGroup] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [dataorg].[RefineTemplateGroup] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [dataorg].[RefineTemplateGroup] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [dataorg].[RefineTemplate];
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[dataorg].[RefineTemplate]') AND [c].[name] = N'OrgId');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [dataorg].[RefineTemplate] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [dataorg].[RefineTemplate] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [dataorg].[RefineTemplate] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[Quiz];
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[Quiz]') AND [c].[name] = N'OrgId');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [testing].[Quiz] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [testing].[Quiz] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[Quiz] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[QuestionCategory];
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[QuestionCategory]') AND [c].[name] = N'OrgId');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [testing].[QuestionCategory] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [testing].[QuestionCategory] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[QuestionCategory] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[QuestionBank];
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[QuestionBank]') AND [c].[name] = N'OrgId');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [testing].[QuestionBank] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [testing].[QuestionBank] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[QuestionBank] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[Question];
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[Question]') AND [c].[name] = N'OrgId');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [testing].[Question] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [testing].[Question] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[Question] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[PaperStrategy];
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[PaperStrategy]') AND [c].[name] = N'OrgId');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [testing].[PaperStrategy] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [testing].[PaperStrategy] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[PaperStrategy] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[PaperSection];
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[PaperSection]') AND [c].[name] = N'OrgId');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [testing].[PaperSection] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [testing].[PaperSection] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[PaperSection] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[PaperQuestion];
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[PaperQuestion]') AND [c].[name] = N'OrgId');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [testing].[PaperQuestion] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [testing].[PaperQuestion] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[PaperQuestion] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[Paper];
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[Paper]') AND [c].[name] = N'OrgId');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [testing].[Paper] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [testing].[Paper] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[Paper] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[ManagerLog];
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerLog]') AND [c].[name] = N'OrgId');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerLog] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [system].[ManagerLog] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[ManagerLog] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[ManagerClass];
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerClass]') AND [c].[name] = N'OrgId');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerClass] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [system].[ManagerClass] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[ManagerClass] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[Manager];
    DECLARE @var18 sysname;
    SELECT @var18 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Manager]') AND [c].[name] = N'OrgId');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [system].[Manager] DROP CONSTRAINT [' + @var18 + '];');
    ALTER TABLE [system].[Manager] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[Manager] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[JobItem];
    DECLARE @var19 sysname;
    SELECT @var19 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[JobItem]') AND [c].[name] = N'OrgId');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [system].[JobItem] DROP CONSTRAINT [' + @var19 + '];');
    ALTER TABLE [system].[JobItem] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[JobItem] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[Job];
    DECLARE @var20 sysname;
    SELECT @var20 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Job]') AND [c].[name] = N'OrgId');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [system].[Job] DROP CONSTRAINT [' + @var20 + '];');
    ALTER TABLE [system].[Job] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[Job] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[FileAsset];
    DECLARE @var21 sysname;
    SELECT @var21 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[FileAsset]') AND [c].[name] = N'OrgId');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [system].[FileAsset] DROP CONSTRAINT [' + @var21 + '];');
    ALTER TABLE [system].[FileAsset] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[FileAsset] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[CourseResourceMap];
    DECLARE @var22 sysname;
    SELECT @var22 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[CourseResourceMap]') AND [c].[name] = N'OrgId');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [learning].[CourseResourceMap] DROP CONSTRAINT [' + @var22 + '];');
    ALTER TABLE [learning].[CourseResourceMap] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[CourseResourceMap] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[CourseCategory];
    DECLARE @var23 sysname;
    SELECT @var23 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[CourseCategory]') AND [c].[name] = N'OrgId');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [learning].[CourseCategory] DROP CONSTRAINT [' + @var23 + '];');
    ALTER TABLE [learning].[CourseCategory] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[CourseCategory] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[Course];
    DECLARE @var24 sysname;
    SELECT @var24 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[Course]') AND [c].[name] = N'OrgId');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [learning].[Course] DROP CONSTRAINT [' + @var24 + '];');
    ALTER TABLE [learning].[Course] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[Course] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[Content];
    DECLARE @var25 sysname;
    SELECT @var25 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[Content]') AND [c].[name] = N'OrgId');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [learning].[Content] DROP CONSTRAINT [' + @var25 + '];');
    ALTER TABLE [learning].[Content] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[Content] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [system].[ClassInfo];
    DECLARE @var26 sysname;
    SELECT @var26 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ClassInfo]') AND [c].[name] = N'OrgId');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [system].[ClassInfo] DROP CONSTRAINT [' + @var26 + '];');
    ALTER TABLE [system].[ClassInfo] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [system].[ClassInfo] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [learning].[Chapter];
    DECLARE @var27 sysname;
    SELECT @var27 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[learning].[Chapter]') AND [c].[name] = N'OrgId');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [learning].[Chapter] DROP CONSTRAINT [' + @var27 + '];');
    ALTER TABLE [learning].[Chapter] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [learning].[Chapter] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[AnswerSheetItem];
    DECLARE @var28 sysname;
    SELECT @var28 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[AnswerSheetItem]') AND [c].[name] = N'OrgId');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [testing].[AnswerSheetItem] DROP CONSTRAINT [' + @var28 + '];');
    ALTER TABLE [testing].[AnswerSheetItem] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[AnswerSheetItem] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    DROP INDEX [IX_OrgId] ON [testing].[AnswerSheet];
    DECLARE @var29 sysname;
    SELECT @var29 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[AnswerSheet]') AND [c].[name] = N'OrgId');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [testing].[AnswerSheet] DROP CONSTRAINT [' + @var29 + '];');
    ALTER TABLE [testing].[AnswerSheet] ALTER COLUMN [OrgId] bigint NULL;
    CREATE INDEX [IX_OrgId] ON [testing].[AnswerSheet] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260110192109_UpdateSysOrgStructure'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260110192109_UpdateSysOrgStructure', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE TABLE [SysOrg] (
        [Id] bigint NOT NULL IDENTITY,
        [Type] int NOT NULL,
        [Leader] nvarchar(50) NULL,
        [Phone] nvarchar(20) NULL,
        [Address] nvarchar(200) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] bigint NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        [Name] nvarchar(100) NOT NULL,
        [Code] nvarchar(50) NULL,
        [Description] nvarchar(500) NULL,
        [ParentId] bigint NULL,
        [Level] int NOT NULL,
        [Path] nvarchar(500) NOT NULL,
        [Icon] nvarchar(100) NULL,
        [Cover] nvarchar(512) NULL,
        [Enable] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [SortOrder] int NOT NULL,
        [ExtendedProperties] text NULL,
        CONSTRAINT [PK_SysOrg] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织架构表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Id';
    SET @description = N'组织类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Type';
    SET @description = N'负责人姓名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Leader';
    SET @description = N'联系电话';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Phone';
    SET @description = N'详细地址';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Address';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'DeletedTime';
    SET @description = N'分类名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Name';
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Code';
    SET @description = N'分类描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Description';
    SET @description = N'父分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'ParentId';
    SET @description = N'分类层级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Level';
    SET @description = N'分类路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Path';
    SET @description = N'分类图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Icon';
    SET @description = N'分类封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Cover';
    SET @description = N'是否启用（已过时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'Enable';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'IsActive';
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'SortOrder';
    SET @description = N'扩展属性';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysOrg', 'COLUMN', N'ExtendedProperties';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE INDEX [IX_User_OrgId] ON [system].[User] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [SysOrg] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [SysOrg] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [SysOrg] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [SysOrg] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE INDEX [IX_SysOrg_Code] ON [SysOrg] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    CREATE INDEX [IX_SysOrg_Type] ON [SysOrg] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260111151632_UpdateOrgTypes'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260111151632_UpdateOrgTypes', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'Title';
    SET @description = N'角色名';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'Title';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [CreatedTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
    DECLARE @description AS sql_variant;
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'CreatedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [Description] nvarchar(256) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'IsActive';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Role', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    ALTER TABLE [system].[Role] ADD [SortOrder] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260112185930_UpdateRoleEntity'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260112185930_UpdateRoleEntity', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    CREATE TABLE [system].[SysApp] (
        [Id] bigint NOT NULL IDENTITY,
        [Name] nvarchar(200) NOT NULL,
        [AppKey] nvarchar(100) NOT NULL,
        [AppSecret] nvarchar(512) NOT NULL,
        [Permissions] nvarchar(500) NULL,
        [OwnerUserId] int NULL,
        [IsActive] bit NOT NULL,
        [RateLimitPerMinute] int NULL,
        [SortOrder] int NOT NULL,
        [Remark] nvarchar(500) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] bigint NULL,
        CONSTRAINT [PK_SysApp] PRIMARY KEY ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'三方应用配置';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'Id';
    SET @description = N'应用名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'Name';
    SET @description = N'应用Key';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'AppKey';
    SET @description = N'应用密钥（加密或哈希存储）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'AppSecret';
    SET @description = N'权限范围Scopes，JSON或空格分隔';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'Permissions';
    SET @description = N'拥有者用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'OwnerUserId';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'IsActive';
    SET @description = N'每分钟限流次数，null表示使用全局默认值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'RateLimitPerMinute';
    SET @description = N'排序';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'SortOrder';
    SET @description = N'备注';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'Remark';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'SysApp', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[SysApp] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[SysApp] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[SysApp] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SysApp_AppKey] ON [system].[SysApp] ([AppKey]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    CREATE INDEX [IX_SysApp_IsActive] ON [system].[SysApp] ([IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    CREATE INDEX [IX_SysApp_SortOrder] ON [system].[SysApp] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115143345_AddSysAppAndMenus'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260115143345_AddSysAppAndMenus', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    DROP INDEX [IX_Quiz_TestPaperId1] ON [testing].[Quiz];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    DROP INDEX [IX_AnswerSheetItem_TestPaperQuestionId1] ON [testing].[AnswerSheetItem];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    DECLARE @var30 sysname;
    SELECT @var30 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[Quiz]') AND [c].[name] = N'TestPaperId1');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [testing].[Quiz] DROP CONSTRAINT [' + @var30 + '];');
    ALTER TABLE [testing].[Quiz] DROP COLUMN [TestPaperId1];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    DECLARE @var31 sysname;
    SELECT @var31 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[Quiz]') AND [c].[name] = N'TestPaperId2');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [testing].[Quiz] DROP CONSTRAINT [' + @var31 + '];');
    ALTER TABLE [testing].[Quiz] DROP COLUMN [TestPaperId2];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    DECLARE @var32 sysname;
    SELECT @var32 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[testing].[AnswerSheetItem]') AND [c].[name] = N'TestPaperQuestionId1');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [testing].[AnswerSheetItem] DROP CONSTRAINT [' + @var32 + '];');
    ALTER TABLE [testing].[AnswerSheetItem] DROP COLUMN [TestPaperQuestionId1];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    ALTER TABLE [system].[User] ADD [RefreshTokenExpiredTime] datetime2 NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'刷新Token过期时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'RefreshTokenExpiredTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260115173023_AddRefreshTokenExpiredTime', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115175956_AddForceChangePassword'
)
BEGIN
    ALTER TABLE [system].[User] ADD [ForceChangePassword] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'强制修改密码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'ForceChangePassword';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115175956_AddForceChangePassword'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260115175956_AddForceChangePassword', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DROP INDEX [IX_Menu_ParentId] ON [system].[Menu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DROP INDEX [IX_Menu_SortId] ON [system].[Menu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DROP INDEX [IX_Menu_Status] ON [system].[Menu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DECLARE @var33 sysname;
    SELECT @var33 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Menu]') AND [c].[name] = N'AddBy');
    IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [system].[Menu] DROP CONSTRAINT [' + @var33 + '];');
    ALTER TABLE [system].[Menu] DROP COLUMN [AddBy];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DECLARE @var34 sysname;
    SELECT @var34 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Menu]') AND [c].[name] = N'SortId');
    IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [system].[Menu] DROP CONSTRAINT [' + @var34 + '];');
    ALTER TABLE [system].[Menu] DROP COLUMN [SortId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DECLARE @var35 sysname;
    SELECT @var35 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Menu]') AND [c].[name] = N'Status');
    IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [system].[Menu] DROP CONSTRAINT [' + @var35 + '];');
    ALTER TABLE [system].[Menu] DROP COLUMN [Status];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DECLARE @var36 sysname;
    SELECT @var36 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Menu]') AND [c].[name] = N'Title');
    IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [system].[Menu] DROP CONSTRAINT [' + @var36 + '];');
    ALTER TABLE [system].[Menu] DROP COLUMN [Title];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    EXEC sp_rename N'[system].[Menu].[AddTime]', N'CreatedTime', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] DROP CONSTRAINT [PK_Menu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DECLARE @var37 sysname;
    SELECT @var37 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Menu]') AND [c].[name] = N'ParentId');
    IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [system].[Menu] DROP CONSTRAINT [' + @var37 + '];');
    ALTER TABLE [system].[Menu] ALTER COLUMN [ParentId] bigint NULL;
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'ParentId';
    SET @description = N'父分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'ParentId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    DECLARE @var38 sysname;
    SELECT @var38 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[Menu]') AND [c].[name] = N'Id');
    IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [system].[Menu] DROP CONSTRAINT [' + @var38 + '];');
    ALTER TABLE [system].[Menu] ALTER COLUMN [Id] bigint NOT NULL;
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD CONSTRAINT [PK_Menu] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Code] nvarchar(50) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Code';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Cover] nvarchar(512) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'分类封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Cover';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [DeletedTime] datetime2 NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Description] nvarchar(500) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'分类描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Description';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Enable] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否启用（已过时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Enable';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [ExtendedProperties] text NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'扩展属性';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'ExtendedProperties';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Icon] nvarchar(100) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'分类图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Icon';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'IsActive';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'IsDeleted';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Level] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'分类层级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Level';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Name] nvarchar(100) NOT NULL DEFAULT N'';
    DECLARE @description AS sql_variant;
    SET @description = N'分类名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Name';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [OrgId] bigint NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [Path] nvarchar(500) NOT NULL DEFAULT N'';
    DECLARE @description AS sql_variant;
    SET @description = N'分类路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'Path';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    ALTER TABLE [system].[Menu] ADD [SortOrder] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Menu', 'COLUMN', N'SortOrder';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[Menu] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[Menu] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[Menu] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[Menu] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260116133751_UpdateMenuSeeder'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260116133751_UpdateMenuSeeder', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DROP INDEX [IX_ManagerMenu_Status] ON [system].[ManagerMenu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var39 sysname;
    SELECT @var39 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'AddBy');
    IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var39 + '];');
    ALTER TABLE [system].[ManagerMenu] DROP COLUMN [AddBy];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var40 sysname;
    SELECT @var40 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'AddTime');
    IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var40 + '];');
    ALTER TABLE [system].[ManagerMenu] DROP COLUMN [AddTime];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var41 sysname;
    SELECT @var41 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'Remark');
    IF @var41 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var41 + '];');
    ALTER TABLE [system].[ManagerMenu] DROP COLUMN [Remark];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var42 sysname;
    SELECT @var42 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'Title');
    IF @var42 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var42 + '];');
    ALTER TABLE [system].[ManagerMenu] ALTER COLUMN [Title] nvarchar(450) NULL;
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Title';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Status';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'SortId';
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'SortId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var43 sysname;
    SELECT @var43 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'Resource');
    IF @var43 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var43 + '];');
    ALTER TABLE [system].[ManagerMenu] ALTER COLUMN [Resource] nvarchar(128) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'资源';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Resource';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var44 sysname;
    SELECT @var44 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'ParentId');
    IF @var44 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var44 + '];');
    ALTER TABLE [system].[ManagerMenu] ALTER COLUMN [ParentId] int NULL;
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'ParentId';
    SET @description = N'父分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'ParentId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DROP INDEX [IX_ManagerMenu_Name] ON [system].[ManagerMenu];
    DECLARE @var45 sysname;
    SELECT @var45 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'Name');
    IF @var45 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var45 + '];');
    ALTER TABLE [system].[ManagerMenu] ALTER COLUMN [Name] nvarchar(50) NULL;
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Name';
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Name';
    CREATE INDEX [IX_ManagerMenu_Name] ON [system].[ManagerMenu] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var46 sysname;
    SELECT @var46 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'IsSystem');
    IF @var46 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var46 + '];');
    ALTER TABLE [system].[ManagerMenu] ALTER COLUMN [IsSystem] bit NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @var47 sysname;
    SELECT @var47 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'IconUrl');
    IF @var47 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var47 + '];');
    ALTER TABLE [system].[ManagerMenu] ALTER COLUMN [IconUrl] nvarchar(100) NULL;
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IconUrl';
    SET @description = N'分类图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IconUrl';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Controller';
    SET @description = N'控制器';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Controller';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Badge] nvarchar(20) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'徽标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Badge';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Component] nvarchar(256) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'组件路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Component';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Cover] nvarchar(512) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'分类封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Cover';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [CreatedTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
    DECLARE @description AS sql_variant;
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'CreatedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [DeletedTime] datetime2 NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Description] nvarchar(500) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'分类描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Description';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Enable] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否启用（已过时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Enable';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [ExtendedProperties] text NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'扩展属性';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'ExtendedProperties';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IsActive';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [IsAffix] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否固定';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IsAffix';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IsDeleted';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [IsKeepAlive] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否缓存';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IsKeepAlive';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Level] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'分类层级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Level';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [OrgId] bigint NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Path] nvarchar(500) NOT NULL DEFAULT N'';
    DECLARE @description AS sql_variant;
    SET @description = N'分类路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Path';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Permission] nvarchar(100) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'权限标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Permission';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Redirect] nvarchar(256) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'重定向路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Redirect';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [RouterPath] nvarchar(256) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'路由路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'RouterPath';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[ManagerMenu] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[ManagerMenu] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[ManagerMenu] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    CREATE INDEX [IX_ManagerMenu_IsActive] ON [system].[ManagerMenu] ([IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    CREATE INDEX [IX_ManagerMenu_Title] ON [system].[ManagerMenu] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[ManagerMenu] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117115735_UpdateManagerMenus_Phase1'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260117115735_UpdateManagerMenus_Phase1', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    DROP INDEX [IX_ManagerMenu_Title] ON [system].[ManagerMenu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    DECLARE @var48 sysname;
    SELECT @var48 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'Status');
    IF @var48 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var48 + '];');
    ALTER TABLE [system].[ManagerMenu] DROP COLUMN [Status];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    DECLARE @var49 sysname;
    SELECT @var49 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'Title');
    IF @var49 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var49 + '];');
    ALTER TABLE [system].[ManagerMenu] DROP COLUMN [Title];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    EXEC sp_rename N'[system].[ManagerMenu].[SortId]', N'SortOrder', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    EXEC sp_rename N'[system].[ManagerMenu].[IconUrl]', N'Icon', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    DROP INDEX [IX_ManagerMenu_Name] ON [system].[ManagerMenu];
    DECLARE @var50 sysname;
    SELECT @var50 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[system].[ManagerMenu]') AND [c].[name] = N'Name');
    IF @var50 IS NOT NULL EXEC(N'ALTER TABLE [system].[ManagerMenu] DROP CONSTRAINT [' + @var50 + '];');
    EXEC(N'UPDATE [system].[ManagerMenu] SET [Name] = N'''' WHERE [Name] IS NULL');
    ALTER TABLE [system].[ManagerMenu] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
    ALTER TABLE [system].[ManagerMenu] ADD DEFAULT N'' FOR [Name];
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Name';
    SET @description = N'分类名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Name';
    CREATE INDEX [IX_ManagerMenu_Name] ON [system].[ManagerMenu] ([Name]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [Code] nvarchar(50) NULL;
    DECLARE @description AS sql_variant;
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Code';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    CREATE INDEX [IX_ManagerMenu_Code] ON [system].[ManagerMenu] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141514_RefactorMenuSchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260117141514_RefactorMenuSchema', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117141947_UpdateMenuSchemaToEntityStandard'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260117141947_UpdateMenuSchemaToEntityStandard', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117143030_UpdateMenuEntitySchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260117143030_UpdateMenuEntitySchema', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117145759_AddIsHiddenToManagerMenus'
)
BEGIN
    ALTER TABLE [system].[ManagerMenu] ADD [IsHidden] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @description AS sql_variant;
    SET @description = N'是否隐藏';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'IsHidden';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260117145759_AddIsHiddenToManagerMenus'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260117145759_AddIsHiddenToManagerMenus', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119171907_RefactorDataPermission'
)
BEGIN
    ALTER TABLE [system].[User] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'User', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119171907_RefactorDataPermission'
)
BEGIN
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Resource';
    SET @description = N'资源(权限操作列表)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerMenu', 'COLUMN', N'Resource';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119171907_RefactorDataPermission'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260119171907_RefactorDataPermission', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[UserToken];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[UserRole];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[UserLogin];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[UserClaim];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[User];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[SitePayment];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[SiteOAuthLogin];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[SiteOAuth];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[SiteDomain];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[SiteChannelField];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Site];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[RoleClaim];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Role];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Payment];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[NotifyTemplate];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Menu];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[JobItem];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Job];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[FileAsset];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Config];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Channel];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Area];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119174559_RemoveSystemSchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260119174559_RemoveSystemSchema', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DROP TABLE [system].[ManagerClass];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DROP TABLE [system].[ClassInfo];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DROP TABLE [system].[School];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DROP INDEX [IX_ManagerMenu_ParentId] ON [system].[ManagerMenu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[ManagerMenuModel];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[ManagerMenu];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[ManagerLog];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[Manager];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260119180206_RemoveManagerSystemSchemaAndUnusedTables', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120122222_UpdateSchema'
)
BEGIN
    DECLARE @defaultSchema sysname = SCHEMA_NAME();
    EXEC(N'ALTER SCHEMA [' + @defaultSchema + N'] TRANSFER [system].[SysApp];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120122222_UpdateSchema'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260120122222_UpdateSchema', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    DECLARE @var51 sysname;
    SELECT @var51 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[article].[Like]') AND [c].[name] = N'UserId');
    IF @var51 IS NOT NULL EXEC(N'ALTER TABLE [article].[Like] DROP CONSTRAINT [' + @var51 + '];');
    ALTER TABLE [article].[Like] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    DECLARE @var52 sysname;
    SELECT @var52 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[article].[Comment]') AND [c].[name] = N'UserId');
    IF @var52 IS NOT NULL EXEC(N'ALTER TABLE [article].[Comment] DROP CONSTRAINT [' + @var52 + '];');
    ALTER TABLE [article].[Comment] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    DECLARE @var53 sysname;
    SELECT @var53 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[member].[BalanceRecord]') AND [c].[name] = N'UserId');
    IF @var53 IS NOT NULL EXEC(N'ALTER TABLE [member].[BalanceRecord] DROP CONSTRAINT [' + @var53 + '];');
    ALTER TABLE [member].[BalanceRecord] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    DECLARE @var54 sysname;
    SELECT @var54 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[member].[AttachRecord]') AND [c].[name] = N'UserId');
    IF @var54 IS NOT NULL EXEC(N'ALTER TABLE [member].[AttachRecord] DROP CONSTRAINT [' + @var54 + '];');
    ALTER TABLE [member].[AttachRecord] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260120142020_FixUserRelationshipWarnings', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    DROP INDEX [IX_Member_UserId] ON [member].[Member];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    DECLARE @var55 sysname;
    SELECT @var55 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SiteOAuthLogin]') AND [c].[name] = N'UserId');
    IF @var55 IS NOT NULL EXEC(N'ALTER TABLE [SiteOAuthLogin] DROP CONSTRAINT [' + @var55 + '];');
    ALTER TABLE [SiteOAuthLogin] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    DECLARE @var56 sysname;
    SELECT @var56 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[member].[Recharge]') AND [c].[name] = N'UserId');
    IF @var56 IS NOT NULL EXEC(N'ALTER TABLE [member].[Recharge] DROP CONSTRAINT [' + @var56 + '];');
    ALTER TABLE [member].[Recharge] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    DECLARE @var57 sysname;
    SELECT @var57 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[member].[PointRecord]') AND [c].[name] = N'UserId');
    IF @var57 IS NOT NULL EXEC(N'ALTER TABLE [member].[PointRecord] DROP CONSTRAINT [' + @var57 + '];');
    ALTER TABLE [member].[PointRecord] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    DECLARE @var58 sysname;
    SELECT @var58 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[order].[OrderPayments]') AND [c].[name] = N'UserId');
    IF @var58 IS NOT NULL EXEC(N'ALTER TABLE [order].[OrderPayments] DROP CONSTRAINT [' + @var58 + '];');
    ALTER TABLE [order].[OrderPayments] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    DECLARE @var59 sysname;
    SELECT @var59 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[member].[Message]') AND [c].[name] = N'UserId');
    IF @var59 IS NOT NULL EXEC(N'ALTER TABLE [member].[Message] DROP CONSTRAINT [' + @var59 + '];');
    ALTER TABLE [member].[Message] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    DECLARE @var60 sysname;
    SELECT @var60 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[member].[Member]') AND [c].[name] = N'UserId');
    IF @var60 IS NOT NULL EXEC(N'ALTER TABLE [member].[Member] DROP CONSTRAINT [' + @var60 + '];');
    ALTER TABLE [member].[Member] ALTER COLUMN [UserId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Member_UserId] ON [member].[Member] ([UserId]) WHERE [UserId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260120142917_FixUserIdNullable', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    DROP TABLE [ManagerMenuModel];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', N'learning', 'TABLE', N'Work';
    SET @description = N'作业';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'learning', 'TABLE', N'Work';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE TABLE [Announcement] (
        [Id] bigint NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [Scope] int NOT NULL,
        [ScopeValue] nvarchar(500) NULL,
        [Status] int NOT NULL,
        [PubTime] datetime2 NULL,
        [ExpireTime] datetime2 NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] bigint NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_Announcement] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'系统公告表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'Id';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'Title';
    SET @description = N'内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'Content';
    SET @description = N'发布范围';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'Scope';
    SET @description = N'范围值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'ScopeValue';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'Status';
    SET @description = N'发布时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'PubTime';
    SET @description = N'过期时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'ExpireTime';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Announcement', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE TABLE [AnnouncementRead] (
        [Id] bigint NOT NULL IDENTITY,
        [AnnouncementId] bigint NOT NULL,
        [UserId] int NOT NULL,
        [ReadTime] datetime2 NOT NULL,
        CONSTRAINT [PK_AnnouncementRead] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'公告已读记录表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnnouncementRead';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnnouncementRead', 'COLUMN', N'Id';
    SET @description = N'公告ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnnouncementRead', 'COLUMN', N'AnnouncementId';
    SET @description = N'用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnnouncementRead', 'COLUMN', N'UserId';
    SET @description = N'阅读时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnnouncementRead', 'COLUMN', N'ReadTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE TABLE [UserMessage] (
        [Id] bigint NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Content] nvarchar(max) NOT NULL,
        [Type] int NOT NULL,
        [Priority] int NOT NULL,
        [IsRead] bit NOT NULL,
        [ReadTime] datetime2 NULL,
        [BizType] nvarchar(50) NULL,
        [BizId] nvarchar(50) NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] bigint NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedTime] datetime2 NULL,
        CONSTRAINT [PK_UserMessage] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'站内信表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'Id';
    SET @description = N'接收人ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'UserId';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'Title';
    SET @description = N'内容';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'Content';
    SET @description = N'类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'Type';
    SET @description = N'优先级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'Priority';
    SET @description = N'是否已读';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'IsRead';
    SET @description = N'阅读时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'ReadTime';
    SET @description = N'业务类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'BizType';
    SET @description = N'业务ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'BizId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'UserMessage', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [Announcement] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [Announcement] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [Announcement] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [Announcement] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AnnouncementRead_AnnouncementId_UserId] ON [AnnouncementRead] ([AnnouncementId], [UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [UserMessage] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [UserMessage] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [UserMessage] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [UserMessage] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    CREATE INDEX [IX_UserMessage_UserId] ON [UserMessage] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124081850_RemoveManagerMenuModels'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260124081850_RemoveManagerMenuModels', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124082126_FixSiteMenusTable'
)
BEGIN
    ALTER TABLE [Menu] DROP CONSTRAINT [PK_Menu];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124082126_FixSiteMenusTable'
)
BEGIN
    EXEC sp_rename N'[Menu]', N'SiteMenus';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124082126_FixSiteMenusTable'
)
BEGIN
    ALTER TABLE [SiteMenus] ADD CONSTRAINT [PK_SiteMenus] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124082126_FixSiteMenusTable'
)
BEGIN
    TRUNCATE TABLE [SiteMenus]
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260124082126_FixSiteMenusTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260124082126_FixSiteMenusTable', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    DROP TABLE [SiteOAuthLogin];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    DROP TABLE [SiteOAuth];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE TABLE [OAuthProvider] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Provider] nvarchar(128) NULL,
        [Type] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [ImgUrl] nvarchar(512) NULL,
        [ClientId] nvarchar(512) NULL,
        [ClientSecret] nvarchar(512) NULL,
        [SortId] int NOT NULL,
        [Status] tinyint NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_OAuthProvider] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'第三方开放平台配置';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'Id';
    SET @description = N'所属站点ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'SiteId';
    SET @description = N'平台标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'Provider';
    SET @description = N'接口类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'Type';
    SET @description = N'标题';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'Title';
    SET @description = N'显示图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'ImgUrl';
    SET @description = N'AppId';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'ClientId';
    SET @description = N'AppKey';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'ClientSecret';
    SET @description = N'排序数字';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'SortId';
    SET @description = N'状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'Status';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'AddBy';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthProvider', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE TABLE [OAuthLoginRecord] (
        [Id] int NOT NULL IDENTITY,
        [OAuthId] int NOT NULL,
        [UserId] int NULL,
        [Provider] nvarchar(20) NULL,
        [OpenId] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_OAuthLoginRecord] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'开放平台授权记录';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthLoginRecord';
    SET @description = N'自增ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthLoginRecord', 'COLUMN', N'Id';
    SET @description = N'所属平台ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthLoginRecord', 'COLUMN', N'OAuthId';
    SET @description = N'所属用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthLoginRecord', 'COLUMN', N'UserId';
    SET @description = N'平台标识';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthLoginRecord', 'COLUMN', N'Provider';
    SET @description = N'OpenId';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthLoginRecord', 'COLUMN', N'OpenId';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'OAuthLoginRecord', 'COLUMN', N'AddTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE INDEX [IX_OAuthLoginRecord_OAuthId] ON [OAuthLoginRecord] ([OAuthId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE INDEX [IX_OAuthLoginRecord_OpenId] ON [OAuthLoginRecord] ([OpenId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE INDEX [IX_OAuthLoginRecord_UserId] ON [OAuthLoginRecord] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE INDEX [IX_OAuthProvider_Provider] ON [OAuthProvider] ([Provider]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE INDEX [IX_OAuthProvider_SiteId] ON [OAuthProvider] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE INDEX [IX_OAuthProvider_Status] ON [OAuthProvider] ([Status]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    CREATE INDEX [IX_OAuthProvider_Type] ON [OAuthProvider] ([Type]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003120943_RefactorOAuthProviderModel'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261003120943_RefactorOAuthProviderModel', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    CREATE TABLE [RolePermission] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [EntityName] nvarchar(100) NOT NULL,
        [DataScope] int NOT NULL,
        [CustomCondition] nvarchar(max) NULL,
        [Operations] int NOT NULL,
        [FieldPermissions] nvarchar(max) NULL,
        [IsEnabled] bit NOT NULL,
        [CreatedTime] datetime2 NOT NULL,
        [CreatedBy] nvarchar(max) NULL,
        [CreateId] int NOT NULL,
        [ModifiedTime] datetime2 NULL,
        [ModifiedBy] nvarchar(max) NULL,
        [OrgId] bigint NULL,
        CONSTRAINT [PK_RolePermission] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'角色数据权限配置';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'Id';
    SET @description = N'角色ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'RoleId';
    SET @description = N'实体名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'EntityName';
    SET @description = N'数据范围';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'DataScope';
    SET @description = N'自定义条件';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'CustomCondition';
    SET @description = N'操作权限';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'Operations';
    SET @description = N'字段权限';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'FieldPermissions';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'IsEnabled';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'RolePermission', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    CREATE TABLE [SysUserOrg] (
        [UserId] int NOT NULL,
        [OrgId] bigint NOT NULL,
        CONSTRAINT [PK_SysUserOrg] PRIMARY KEY ([UserId], [OrgId])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'用户与组织关联表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysUserOrg';
    SET @description = N'用户ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysUserOrg', 'COLUMN', N'UserId';
    SET @description = N'组织ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SysUserOrg', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [RolePermission] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [RolePermission] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [RolePermission] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    CREATE INDEX [IX_RolePermission_EntityName] ON [RolePermission] ([EntityName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    CREATE INDEX [IX_RolePermission_RoleId] ON [RolePermission] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003121154_RegisterSysUserOrgAndRolePermission'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261003121154_RegisterSysUserOrgAndRolePermission', N'8.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DROP INDEX [IX_Payment_SortId] ON [Payment];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DROP INDEX [IX_Channel_SortId] ON [Channel];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DROP INDEX [IX_Area_SortId] ON [Area];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var61 sysname;
    SELECT @var61 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SitePayment]') AND [c].[name] = N'AddBy');
    IF @var61 IS NOT NULL EXEC(N'ALTER TABLE [SitePayment] DROP CONSTRAINT [' + @var61 + '];');
    ALTER TABLE [SitePayment] DROP COLUMN [AddBy];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var62 sysname;
    SELECT @var62 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SitePayment]') AND [c].[name] = N'SortId');
    IF @var62 IS NOT NULL EXEC(N'ALTER TABLE [SitePayment] DROP CONSTRAINT [' + @var62 + '];');
    ALTER TABLE [SitePayment] DROP COLUMN [SortId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var63 sysname;
    SELECT @var63 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SiteChannelField]') AND [c].[name] = N'SortId');
    IF @var63 IS NOT NULL EXEC(N'ALTER TABLE [SiteChannelField] DROP CONSTRAINT [' + @var63 + '];');
    ALTER TABLE [SiteChannelField] DROP COLUMN [SortId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var64 sysname;
    SELECT @var64 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Site]') AND [c].[name] = N'AddBy');
    IF @var64 IS NOT NULL EXEC(N'ALTER TABLE [Site] DROP CONSTRAINT [' + @var64 + '];');
    ALTER TABLE [Site] DROP COLUMN [AddBy];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var65 sysname;
    SELECT @var65 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Site]') AND [c].[name] = N'AddTime');
    IF @var65 IS NOT NULL EXEC(N'ALTER TABLE [Site] DROP CONSTRAINT [' + @var65 + '];');
    ALTER TABLE [Site] DROP COLUMN [AddTime];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var66 sysname;
    SELECT @var66 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Site]') AND [c].[name] = N'SortId');
    IF @var66 IS NOT NULL EXEC(N'ALTER TABLE [Site] DROP CONSTRAINT [' + @var66 + '];');
    ALTER TABLE [Site] DROP COLUMN [SortId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var67 sysname;
    SELECT @var67 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Payment]') AND [c].[name] = N'SortId');
    IF @var67 IS NOT NULL EXEC(N'ALTER TABLE [Payment] DROP CONSTRAINT [' + @var67 + '];');
    ALTER TABLE [Payment] DROP COLUMN [SortId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var68 sysname;
    SELECT @var68 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Channel]') AND [c].[name] = N'AddBy');
    IF @var68 IS NOT NULL EXEC(N'ALTER TABLE [Channel] DROP CONSTRAINT [' + @var68 + '];');
    ALTER TABLE [Channel] DROP COLUMN [AddBy];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var69 sysname;
    SELECT @var69 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Channel]') AND [c].[name] = N'SortId');
    IF @var69 IS NOT NULL EXEC(N'ALTER TABLE [Channel] DROP CONSTRAINT [' + @var69 + '];');
    ALTER TABLE [Channel] DROP COLUMN [SortId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var70 sysname;
    SELECT @var70 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Area]') AND [c].[name] = N'SortId');
    IF @var70 IS NOT NULL EXEC(N'ALTER TABLE [Area] DROP CONSTRAINT [' + @var70 + '];');
    ALTER TABLE [Area] DROP COLUMN [SortId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var71 sysname;
    SELECT @var71 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Area]') AND [c].[name] = N'Title');
    IF @var71 IS NOT NULL EXEC(N'ALTER TABLE [Area] DROP CONSTRAINT [' + @var71 + '];');
    ALTER TABLE [Area] DROP COLUMN [Title];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    EXEC sp_rename N'[SitePayment].[AddTime]', N'CreatedTime', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    EXEC sp_rename N'[Site].[Crod]', N'IcpRecord', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    EXEC sp_rename N'[Channel].[AddTime]', N'CreatedTime', N'COLUMN';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SitePayment] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SitePayment] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SitePayment] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SitePayment] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SitePayment] ADD [OrgId] bigint NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SitePayment] ADD [SortOrder] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SitePayment', 'COLUMN', N'SortOrder';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteDomain] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteDomain] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteDomain] ADD [CreatedTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'CreatedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteDomain] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteDomain] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteDomain] ADD [OrgId] bigint NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteDomain', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var72 sysname;
    SELECT @var72 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SiteChannelField]') AND [c].[name] = N'IsRequired');
    IF @var72 IS NOT NULL EXEC(N'ALTER TABLE [SiteChannelField] DROP CONSTRAINT [' + @var72 + '];');
    ALTER TABLE [SiteChannelField] ALTER COLUMN [IsRequired] bit NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var73 sysname;
    SELECT @var73 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[SiteChannelField]') AND [c].[name] = N'IsPassword');
    IF @var73 IS NOT NULL EXEC(N'ALTER TABLE [SiteChannelField] DROP CONSTRAINT [' + @var73 + '];');
    ALTER TABLE [SiteChannelField] ALTER COLUMN [IsPassword] bit NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'EditorType';
    SET @description = N'编辑器类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'EditorType';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteChannelField] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteChannelField] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteChannelField] ADD [CreatedTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'CreatedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteChannelField] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteChannelField] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteChannelField] ADD [OrgId] bigint NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [SiteChannelField] ADD [SortOrder] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'SiteChannelField', 'COLUMN', N'SortOrder';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'Status';
    SET @description = N'启用状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'Status';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DROP INDEX [IX_Site_IsDefault] ON [Site];
    DECLARE @var74 sysname;
    SELECT @var74 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Site]') AND [c].[name] = N'IsDefault');
    IF @var74 IS NOT NULL EXEC(N'ALTER TABLE [Site] DROP CONSTRAINT [' + @var74 + '];');
    ALTER TABLE [Site] ALTER COLUMN [IsDefault] bit NOT NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'IsDefault';
    SET @description = N'是否默认站点';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'IsDefault';
    CREATE INDEX [IX_Site_IsDefault] ON [Site] ([IsDefault]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Site] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Site] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Site] ADD [CreatedTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'CreatedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Site] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Site] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Site] ADD [OrgId] bigint NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Site] ADD [SortOrder] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Site', 'COLUMN', N'SortOrder';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'Status';
    SET @description = N'启用状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'Status';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Payment] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Payment] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Payment] ADD [CreatedTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'CreatedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Payment] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Payment] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Payment] ADD [OrgId] bigint NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Payment] ADD [SortOrder] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Payment', 'COLUMN', N'SortOrder';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'Status';
    SET @description = N'启用状态';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'Status';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var75 sysname;
    SELECT @var75 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Channel]') AND [c].[name] = N'IsContribute');
    IF @var75 IS NOT NULL EXEC(N'ALTER TABLE [Channel] DROP CONSTRAINT [' + @var75 + '];');
    ALTER TABLE [Channel] ALTER COLUMN [IsContribute] bit NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var76 sysname;
    SELECT @var76 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Channel]') AND [c].[name] = N'IsComment');
    IF @var76 IS NOT NULL EXEC(N'ALTER TABLE [Channel] DROP CONSTRAINT [' + @var76 + '];');
    ALTER TABLE [Channel] ALTER COLUMN [IsComment] bit NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var77 sysname;
    SELECT @var77 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Channel]') AND [c].[name] = N'IsAttach');
    IF @var77 IS NOT NULL EXEC(N'ALTER TABLE [Channel] DROP CONSTRAINT [' + @var77 + '];');
    ALTER TABLE [Channel] ALTER COLUMN [IsAttach] bit NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var78 sysname;
    SELECT @var78 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Channel]') AND [c].[name] = N'IsAlbum');
    IF @var78 IS NOT NULL EXEC(N'ALTER TABLE [Channel] DROP CONSTRAINT [' + @var78 + '];');
    ALTER TABLE [Channel] ALTER COLUMN [IsAlbum] bit NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Channel] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Channel] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Channel] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Channel] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Channel] ADD [OrgId] bigint NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Channel] ADD [SortOrder] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Channel', 'COLUMN', N'SortOrder';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @var79 sysname;
    SELECT @var79 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Area]') AND [c].[name] = N'ParentId');
    IF @var79 IS NOT NULL EXEC(N'ALTER TABLE [Area] DROP CONSTRAINT [' + @var79 + '];');
    ALTER TABLE [Area] ALTER COLUMN [ParentId] int NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'ParentId';
    SET @description = N'父分类ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'ParentId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    EXEC sp_dropextendedproperty 'MS_Description', 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Id';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Id';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Code] nvarchar(50) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'分类编码';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Code';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Cover] nvarchar(512) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'分类封面图片';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Cover';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [CreateId] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'CreateId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [CreatedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'CreatedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [CreatedTime] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'CreatedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [DeletedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Description] nvarchar(500) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'分类描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Description';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Enable] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'是否启用（已过时）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Enable';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [ExtendedProperties] text NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'扩展属性';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'ExtendedProperties';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Icon] nvarchar(100) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'分类图标';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Icon';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [IsActive] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'IsActive';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'IsDeleted';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Level] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'分类层级';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Level';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [ModifiedBy] nvarchar(max) NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'ModifiedBy';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [ModifiedTime] datetime2 NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'ModifiedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Name] nvarchar(100) NOT NULL DEFAULT N'';
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'分类名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Name';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [OrgId] bigint NULL;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [Path] nvarchar(500) NOT NULL DEFAULT N'';
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'分类路径';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'Path';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    ALTER TABLE [Area] ADD [SortOrder] int NOT NULL DEFAULT 0;
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'排序值';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Area', 'COLUMN', N'SortOrder';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [SitePayment] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [SitePayment] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [SitePayment] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [SiteDomain] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [SiteDomain] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [SiteDomain] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [SiteChannelField] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [SiteChannelField] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [SiteChannelField] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [Site] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [Site] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [Site] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [Payment] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [Payment] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [Payment] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_Payment_SortOrder] ON [Payment] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_Channel_SortOrder] ON [Channel] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [Channel] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [Channel] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [Channel] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_Area_SortOrder] ON [Area] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [Area] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [Area] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [Area] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [Area] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003123934_PurifySystemKernelModel'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261003123934_PurifySystemKernelModel', N'8.0.0');
END;
GO

COMMIT;
GO

