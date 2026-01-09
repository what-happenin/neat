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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'article') IS NULL EXEC(N'CREATE SCHEMA [article];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'testing') IS NULL EXEC(N'CREATE SCHEMA [testing];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'system') IS NULL EXEC(N'CREATE SCHEMA [system];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'learning') IS NULL EXEC(N'CREATE SCHEMA [learning];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'member') IS NULL EXEC(N'CREATE SCHEMA [member];');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [Adverts] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [CallIndex] nvarchar(128) NULL,
        [Title] nvarchar(128) NULL,
        [SortId] int NOT NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Adverts] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Area] (
        [Id] int NOT NULL IDENTITY,
        [ParentId] int NOT NULL,
        [Title] nvarchar(128) NULL,
        [SortId] int NOT NULL,
        CONSTRAINT [PK_Area] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Chapter] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Chapter_Chapter_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [learning].[Chapter] ([Id])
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[Config] (
        [Id] int NOT NULL IDENTITY,
        [Type] nvarchar(30) NULL,
        [JsonData] nvarchar(max) NULL,
        CONSTRAINT [PK_Config] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_CourseCategory] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CourseCategory_CourseCategory_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [learning].[CourseCategory] ([Id])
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [Feedbacks] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Content] nvarchar(max) NULL,
        [AddBy] nvarchar(30) NULL,
        [AddTime] datetime2 NOT NULL,
        [ReplyContent] nvarchar(max) NULL,
        [ReplyBy] nvarchar(30) NULL,
        [ReplyTime] datetime2 NULL,
        [Status] tinyint NOT NULL,
        CONSTRAINT [PK_Feedbacks] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [FileAssets] (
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
        CONSTRAINT [PK_FileAssets] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'通用文件资产';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'Id';
    SET @description = N'所有者用户ID（冗余以便查询）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'OwnerUserId';
    SET @description = N'存储提供者(Local/Oss等)';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'StorageProvider';
    SET @description = N'文件路径（相对/绝对）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'Path';
    SET @description = N'文件哈希（SHA256）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'Sha256';
    SET @description = N'字节大小';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'Size';
    SET @description = N'内容类型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'ContentType';
    SET @description = N'扩展元数据（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'MetaJson';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'FileAssets', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [JobItems] (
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
        CONSTRAINT [PK_JobItems] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'通用任务明细表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'Id';
    SET @description = N'所属任务ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'JobId';
    SET @description = N'明细状态（Pending:待处理；Running:进行中；Succeeded:成功；Failed:失败；Skipped:跳过；Canceled:已取消）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'Status';
    SET @description = N'原始负载（JSON，如文件/段落信息）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'PayloadJson';
    SET @description = N'处理结果（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'ResultJson';
    SET @description = N'问题列表（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'IssuesJson';
    SET @description = N'完成时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'FinishedTime';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'JobItems', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [Jobs] (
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
        CONSTRAINT [PK_Jobs] PRIMARY KEY ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'通用任务表';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'Id';
    SET @description = N'任务类别（如：QO）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'JobCategory';
    SET @description = N'任务状态（Pending:待处理；Running:进行中；Succeeded:全部成功；Failed:全部失败；PartiallySucceeded:部分成功；Canceled:已取消）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'Status';
    SET @description = N'总项数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'Total';
    SET @description = N'成功项数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'Succeeded';
    SET @description = N'失败项数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'Failed';
    SET @description = N'进度百分比 0-100';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'Progress';
    SET @description = N'开始时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'StartedAt';
    SET @description = N'完成时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'FinishedAt';
    SET @description = N'任务元数据（JSON）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'MetaJson';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Jobs', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [Links] (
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
    SET @description = N'可审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerLog';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [ManagerMenuModels] (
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
        CONSTRAINT [PK_ManagerMenuModels] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [ManagerMenus] (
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
        CONSTRAINT [PK_ManagerMenus] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [NotifyTemplates] (
        [Id] int NOT NULL IDENTITY,
        [Type] tinyint NOT NULL,
        [CallIndex] nvarchar(128) NULL,
        [Title] nvarchar(512) NULL,
        [TemplateId] nvarchar(128) NULL,
        [Content] nvarchar(max) NULL,
        [IsSystem] tinyint NOT NULL,
        [UpdateTime] datetime2 NULL,
        CONSTRAINT [PK_NotifyTemplates] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
    SET @description = N'可审计实体基类';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_QuestionCategory] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_QuestionCategory_QuestionCategory_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [testing].[QuestionCategory] ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'分类实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'testing', 'TABLE', N'QuestionCategory', 'COLUMN', N'Id';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'School', 'COLUMN', N'Id';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [AdvertBanners] (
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
        CONSTRAINT [PK_AdvertBanners] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AdvertBanners_Adverts_AdvertId] FOREIGN KEY ([AdvertId]) REFERENCES [Adverts] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Content] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Content_Chapter_ChapterId] FOREIGN KEY ([ChapterId]) REFERENCES [learning].[Chapter] ([Id]) ON DELETE CASCADE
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Course] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Course_CourseCategory_CourseCategoryId] FOREIGN KEY ([CourseCategoryId]) REFERENCES [learning].[CourseCategory] ([Id])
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Paper] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Paper_QuestionBank_QuestionBankId] FOREIGN KEY ([QuestionBankId]) REFERENCES [testing].[QuestionBank] ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'可审计实体基类';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[RoleClaim] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaim] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaim_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [system].[Role] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_ClassInfo] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ClassInfo_School_SchoolId] FOREIGN KEY ([SchoolId]) REFERENCES [system].[School] ([Id]) ON DELETE CASCADE
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ClassInfo', 'COLUMN', N'Id';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Channel] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Channel_Site_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [system].[Site] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [SiteDomains] (
        [Id] int NOT NULL IDENTITY,
        [SiteId] int NOT NULL,
        [Domain] nvarchar(128) NOT NULL,
        [Remark] nvarchar(512) NULL,
        CONSTRAINT [PK_SiteDomains] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SiteDomains_Site_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [system].[Site] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [SiteOAuths] (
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
        CONSTRAINT [PK_SiteOAuths] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SiteOAuths_Site_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [system].[Site] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [SitePayments] (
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
        CONSTRAINT [PK_SitePayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SitePayments_Payment_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [system].[Payment] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SitePayments_Site_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [system].[Site] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Manager] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Manager_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'Manager', 'COLUMN', N'Id';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Member] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Member_Group_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [member].[Group] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Member_Site_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [system].[Site] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Member_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [MemberAttachRecords] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [AttachId] bigint NOT NULL,
        [FileName] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_MemberAttachRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberAttachRecords_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [MemberBalanceRecords] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [CurrAmount] decimal(18,2) NOT NULL,
        [Value] decimal(18,2) NOT NULL,
        [Description] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_MemberBalanceRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberBalanceRecords_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [MemberMessages] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [Title] nvarchar(128) NULL,
        [Content] text NULL,
        [AddTime] datetime2 NOT NULL,
        [IsRead] tinyint NOT NULL,
        [ReadTime] datetime2 NULL,
        CONSTRAINT [PK_MemberMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberMessages_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [MemberPointRecords] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [CurrPoint] int NOT NULL,
        [Value] int NOT NULL,
        [Description] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_MemberPointRecords] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberPointRecords_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [MemberRecharges] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [UserName] nvarchar(128) NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Status] tinyint NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_MemberRecharges] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberRecharges_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserClaim] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaim] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaim_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserLogin] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] int NOT NULL,
        CONSTRAINT [PK_UserLogin] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogin_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserRole] (
        [UserId] int NOT NULL,
        [RoleId] int NOT NULL,
        CONSTRAINT [PK_UserRole] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRole_Role_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [system].[Role] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRole_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [system].[UserToken] (
        [UserId] int NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserToken] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserToken_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_CourseResourceMap] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CourseResourceMap_Course_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [learning].[Course] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CourseResourceMap_Resource_ResourceId] FOREIGN KEY ([ResourceId]) REFERENCES [learning].[Resource] ([Id]) ON DELETE CASCADE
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Work] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Work_Chapter_ChapterId] FOREIGN KEY ([ChapterId]) REFERENCES [learning].[Chapter] ([Id]),
        CONSTRAINT [FK_Work_Course_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [learning].[Course] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Work_WorkTemplate_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [learning].[WorkTemplate] ([Id]) ON DELETE CASCADE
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_PaperQuestion] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaperQuestion_Paper_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [testing].[Paper] ([Id]),
        CONSTRAINT [FK_PaperQuestion_Question_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [testing].[Question] ([Id])
    );
    DECLARE @description AS sql_variant;
    SET @description = N'可审计实体基类';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Quiz] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Quiz_Course_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [learning].[Course] ([Id]),
        CONSTRAINT [FK_Quiz_Paper_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [testing].[Paper] ([Id]),
        CONSTRAINT [FK_Quiz_Paper_TestPaperId1] FOREIGN KEY ([TestPaperId1]) REFERENCES [testing].[Paper] ([Id]) ON DELETE CASCADE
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [TestPaperSection] (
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
        CONSTRAINT [PK_TestPaperSection] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TestPaperSection_Paper_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [testing].[Paper] ([Id]) ON DELETE CASCADE
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'Id';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'OrgId';
    SET @description = N'是否已删除';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'IsDeleted';
    SET @description = N'删除时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperSection', 'COLUMN', N'DeletedTime';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_ManagerClass] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ManagerClass_ClassInfo_ClassId] FOREIGN KEY ([ClassId]) REFERENCES [system].[ClassInfo] ([Id]) ON DELETE CASCADE
    );
    DECLARE @description AS sql_variant;
    SET @description = N'完整审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', N'system', 'TABLE', N'ManagerClass', 'COLUMN', N'Id';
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Article] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Article_Channel_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [system].[Channel] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Contribute] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Contribute_Channel_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [system].[Channel] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [SiteChannelFields] (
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
        CONSTRAINT [PK_SiteChannelFields] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SiteChannelFields_Channel_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [system].[Channel] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [SiteOAuthLogins] (
        [Id] int NOT NULL IDENTITY,
        [OAuthId] int NOT NULL,
        [UserId] int NOT NULL,
        [Provider] nvarchar(20) NULL,
        [OpenId] nvarchar(512) NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_SiteOAuthLogins] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SiteOAuthLogins_SiteOAuths_OAuthId] FOREIGN KEY ([OAuthId]) REFERENCES [SiteOAuths] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_SiteOAuthLogins_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [OrderPayments] (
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
        CONSTRAINT [PK_OrderPayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OrderPayments_MemberRecharges_RechargeId] FOREIGN KEY ([RechargeId]) REFERENCES [MemberRecharges] ([Id]),
        CONSTRAINT [FK_OrderPayments_SitePayments_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [SitePayments] ([Id]),
        CONSTRAINT [FK_OrderPayments_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_WorkSubmit] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WorkSubmit_Work_WorkId] FOREIGN KEY ([WorkId]) REFERENCES [learning].[Work] ([Id]) ON DELETE CASCADE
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_AnswerSheet] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AnswerSheet_Member_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [member].[Member] ([Id]),
        CONSTRAINT [FK_AnswerSheet_Quiz_QuizId] FOREIGN KEY ([QuizId]) REFERENCES [testing].[Quiz] ([Id])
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [TestPaperStrategies] (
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
        CONSTRAINT [PK_TestPaperStrategies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TestPaperStrategies_Paper_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [testing].[Paper] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_TestPaperStrategies_QuestionCategory_QuestionCategoryId] FOREIGN KEY ([QuestionCategoryId]) REFERENCES [testing].[QuestionCategory] ([Id]),
        CONSTRAINT [FK_TestPaperStrategies_TestPaperSection_SectionId] FOREIGN KEY ([SectionId]) REFERENCES [TestPaperSection] ([Id])
    );
    DECLARE @defaultSchema AS sysname;
    SET @defaultSchema = SCHEMA_NAME();
    DECLARE @description AS sql_variant;
    SET @description = N'可审计实体基类';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies';
    SET @description = N'主键ID';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'Id';
    SET @description = N'策略名称';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'Name';
    SET @description = N'策略描述';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'Description';
    SET @description = N'策略类型 1=按题型组卷,2=按难度组卷,3=按分类比例,4=混合策略';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'StrategyType';
    SET @description = N'抽题策略 1=随机抽取,2=按难度比例抽取,3=按分类比例抽取,4=优先抽取高质量题目';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'DrawStrategy';
    SET @description = N'题型';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'QuestionType';
    SET @description = N'是否启用';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'IsActive';
    SET @description = N'排序序号';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'SortOrder';
    SET @description = N'关联试卷Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'TestPaperId';
    SET @description = N'关联大题Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'SectionId';
    SET @description = N'关联题目分类Id';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'QuestionCategoryId';
    SET @description = N'不限难度数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'UnlimitedDifficultyCount';
    SET @description = N'简单题数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'EasyCount';
    SET @description = N'中等题数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'MediumCount';
    SET @description = N'困难题数量';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'HardCount';
    SET @description = N'每题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'ScorePerQuestion';
    SET @description = N'总分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'TotalScore';
    SET @description = N'按难度分配分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'ScoreByDifficulty';
    SET @description = N'简单题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'EasyScore';
    SET @description = N'中等题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'MediumScore';
    SET @description = N'困难题分数';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'HardScore';
    SET @description = N'创建时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'CreatedTime';
    SET @description = N'创建人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'CreatedBy';
    SET @description = N'创建人ID（数据拥有者）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'CreateId';
    SET @description = N'最后修改时间';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'ModifiedTime';
    SET @description = N'最后修改人';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'ModifiedBy';
    SET @description = N'组织ID（预留）';
    EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperStrategies', 'COLUMN', N'OrgId';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Album] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Album_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Attach] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Attach_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[CategoryRelation] (
        [Id] bigint NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [CategoryId] int NOT NULL,
        CONSTRAINT [PK_CategoryRelation] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CategoryRelation_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_CategoryRelation_Category_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [article].[Category] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_Comment] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Comment_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Comment_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[FieldValue] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [FieldId] int NOT NULL,
        [FieldName] nvarchar(128) NULL,
        [FieldValue] nvarchar(max) NULL,
        CONSTRAINT [PK_FieldValue] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FieldValue_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Group] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [GroupId] int NOT NULL,
        CONSTRAINT [PK_Group] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Group_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Group_Group_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [member].[Group] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[LabelRelation] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [LabelId] int NOT NULL,
        CONSTRAINT [PK_LabelRelation] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LabelRelation_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_LabelRelation_Label_LabelId] FOREIGN KEY ([LabelId]) REFERENCES [article].[Label] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[Like] (
        [Id] int NOT NULL IDENTITY,
        [ArticleId] bigint NOT NULL,
        [UserId] int NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_Like] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Like_Article_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [article].[Article] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Like_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [system].[User] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_WorkReview] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_WorkReview_WorkSubmit_SubmissionId] FOREIGN KEY ([SubmissionId]) REFERENCES [learning].[WorkSubmit] ([Id]) ON DELETE CASCADE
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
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
        CONSTRAINT [PK_AnswerSheetItem] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AnswerSheetItem_AnswerSheet_AnswerSheetId] FOREIGN KEY ([AnswerSheetId]) REFERENCES [testing].[AnswerSheet] ([Id]),
        CONSTRAINT [FK_AnswerSheetItem_PaperQuestion_TestPaperQuestionId] FOREIGN KEY ([TestPaperQuestionId]) REFERENCES [testing].[PaperQuestion] ([Id]),
        CONSTRAINT [FK_AnswerSheetItem_PaperQuestion_TestPaperQuestionId1] FOREIGN KEY ([TestPaperQuestionId1]) REFERENCES [testing].[PaperQuestion] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AnswerSheetItem_Paper_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [testing].[Paper] ([Id]),
        CONSTRAINT [FK_AnswerSheetItem_Question_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [testing].[Question] ([Id])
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
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE TABLE [article].[CommentLike] (
        [Id] int NOT NULL IDENTITY,
        [CommentId] int NOT NULL,
        [UserId] int NOT NULL,
        [AddTime] datetime2 NOT NULL,
        CONSTRAINT [PK_CommentLike] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CommentLike_Comment_CommentId] FOREIGN KEY ([CommentId]) REFERENCES [article].[Comment] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AdvertBanners_AdvertId] ON [AdvertBanners] ([AdvertId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Album_ArticleId] ON [article].[Album] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheet_MemberId] ON [testing].[AnswerSheet] ([MemberId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheet_QuizId] ON [testing].[AnswerSheet] ([QuizId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheet_TestPaperId] ON [testing].[AnswerSheet] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[AnswerSheet] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[AnswerSheet] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[AnswerSheet] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_AnswerSheetId] ON [testing].[AnswerSheetItem] ([AnswerSheetId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_QuestionId] ON [testing].[AnswerSheetItem] ([QuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_TestPaperId] ON [testing].[AnswerSheetItem] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_TestPaperQuestionId] ON [testing].[AnswerSheetItem] ([TestPaperQuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AnswerSheetItem_TestPaperQuestionId1] ON [testing].[AnswerSheetItem] ([TestPaperQuestionId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[AnswerSheetItem] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[AnswerSheetItem] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [testing].[AnswerSheetItem] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[AnswerSheetItem] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Article_ChannelId] ON [article].[Article] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Attach_ArticleId] ON [article].[Attach] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CategoryRelation_ArticleId] ON [article].[CategoryRelation] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CategoryRelation_CategoryId] ON [article].[CategoryRelation] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Channel_SiteId] ON [system].[Channel] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Chapter_ParentId] ON [learning].[Chapter] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Chapter] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Chapter] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Chapter] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Chapter] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ClassInfo_SchoolId] ON [system].[ClassInfo] ([SchoolId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[ClassInfo] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[ClassInfo] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[ClassInfo] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[ClassInfo] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_ArticleId] ON [article].[Comment] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comment_UserId] ON [article].[Comment] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CommentLike_CommentId] ON [article].[CommentLike] ([CommentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Content_ChapterId] ON [learning].[Content] ([ChapterId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Content_SnowId] ON [learning].[Content] ([SnowId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Content] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Content] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Content] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contribute_ChannelId] ON [article].[Contribute] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_CategoryId] ON [learning].[Course] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Course_Code_Unique] ON [learning].[Course] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_CourseCategoryId] ON [learning].[Course] ([CourseCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Course_Status_IsActive] ON [learning].[Course] ([Status], [IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Course] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Course] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Course] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Course] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseCategory_IsActive_SortOrder] ON [learning].[CourseCategory] ([IsActive], [SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseCategory_ParentId] ON [learning].[CourseCategory] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[CourseCategory] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[CourseCategory] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[CourseCategory] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[CourseCategory] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseResourceMap_CourseId] ON [learning].[CourseResourceMap] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CourseResourceMap_ResourceId] ON [learning].[CourseResourceMap] ([ResourceId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[CourseResourceMap] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[CourseResourceMap] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[CourseResourceMap] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FieldValue_ArticleId] ON [article].[FieldValue] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [FileAssets] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [FileAssets] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FileAsset_OwnerUserId] ON [FileAssets] ([OwnerUserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_FileAsset_Sha256] ON [FileAssets] ([Sha256]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [FileAssets] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [FileAssets] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Group_ArticleId] ON [article].[Group] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Group_GroupId] ON [article].[Group] ([GroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [JobItems] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [JobItems] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [JobItems] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_JobItem_JobId] ON [JobItems] ([JobId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [JobItems] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [Jobs] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [Jobs] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [Jobs] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Job_JobCategory] ON [Jobs] ([JobCategory]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [Jobs] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LabelRelation_ArticleId] ON [article].[LabelRelation] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LabelRelation_LabelId] ON [article].[LabelRelation] ([LabelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Like_ArticleId] ON [article].[Like] ([ArticleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Like_UserId] ON [article].[Like] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[Manager] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[Manager] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[Manager] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Manager_UserId] ON [system].[Manager] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[Manager] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[ManagerClass] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[ManagerClass] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[ManagerClass] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerClass_ClassId] ON [system].[ManagerClass] ([ClassId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[ManagerClass] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[ManagerLog] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[ManagerLog] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_ActionName] ON [system].[ManagerLog] ([ActionName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_ControllerName] ON [system].[ManagerLog] ([ControllerName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_CreatedTime] ON [system].[ManagerLog] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ManagerLog_Method] ON [system].[ManagerLog] ([Method]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[ManagerLog] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Member_GroupId] ON [member].[Member] ([GroupId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Member_SiteId] ON [member].[Member] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Member_UserId] ON [member].[Member] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberAttachRecords_UserId] ON [MemberAttachRecords] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberBalanceRecords_UserId] ON [MemberBalanceRecords] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberMessages_UserId] ON [MemberMessages] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberPointRecords_UserId] ON [MemberPointRecords] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberRecharges_UserId] ON [MemberRecharges] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Menu_ParentId] ON [system].[Menu] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderPayments_PaymentId] ON [OrderPayments] ([PaymentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderPayments_RechargeId] ON [OrderPayments] ([RechargeId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrderPayments_UserId] ON [OrderPayments] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[Paper] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[Paper] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[Paper] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Paper_Code] ON [testing].[Paper] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Paper_QuestionBankId] ON [testing].[Paper] ([QuestionBankId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[PaperQuestion] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[PaperQuestion] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[PaperQuestion] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_QuestionCategoryId] ON [testing].[PaperQuestion] ([QuestionCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_QuestionId] ON [testing].[PaperQuestion] ([QuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_SectionId] ON [testing].[PaperQuestion] ([SectionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_PaperQuestion_TestPaperId] ON [testing].[PaperQuestion] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[Question] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[Question] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [testing].[Question] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[Question] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Question_CategoryId] ON [testing].[Question] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Question_CourseId] ON [testing].[Question] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[QuestionBank] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[QuestionBank] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[QuestionBank] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionBank_CourseId] ON [testing].[QuestionBank] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[QuestionCategory] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[QuestionCategory] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [testing].[QuestionCategory] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[QuestionCategory] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionCategory_CourseId] ON [testing].[QuestionCategory] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionCategory_ParentId] ON [testing].[QuestionCategory] ([ParentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuestionCategory_QuestionBankId] ON [testing].[QuestionCategory] ([QuestionBankId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [testing].[Quiz] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [testing].[Quiz] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [testing].[Quiz] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Quiz_Code] ON [testing].[Quiz] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Quiz_CourseId] ON [testing].[Quiz] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Quiz_TestPaperId] ON [testing].[Quiz] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Quiz_TestPaperId1] ON [testing].[Quiz] ([TestPaperId1]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Resource] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Resource] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Resource] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Resource] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [system].[Role] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RoleClaim_RoleId] ON [system].[RoleClaim] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [system].[School] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [system].[School] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [system].[School] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [system].[School] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteChannelFields_ChannelId] ON [SiteChannelFields] ([ChannelId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteDomains_SiteId] ON [SiteDomains] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuthLogins_OAuthId] ON [SiteOAuthLogins] ([OAuthId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuthLogins_UserId] ON [SiteOAuthLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SiteOAuths_SiteId] ON [SiteOAuths] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SitePayments_PaymentId] ON [SitePayments] ([PaymentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SitePayments_SiteId] ON [SitePayments] ([SiteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [TestPaperSection] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [TestPaperSection] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [TestPaperSection] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [TestPaperSection] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TestPaperSection_TestPaperId] ON [TestPaperSection] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [TestPaperStrategies] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [TestPaperStrategies] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [TestPaperStrategies] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TestPaperStrategies_QuestionCategoryId] ON [TestPaperStrategies] ([QuestionCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TestPaperStrategies_SectionId] ON [TestPaperStrategies] ([SectionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TestPaperStrategies_TestPaperId] ON [TestPaperStrategies] ([TestPaperId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [system].[User] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [system].[User] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserClaim_UserId] ON [system].[UserClaim] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserLogin_UserId] ON [system].[UserLogin] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_UserRole_RoleId] ON [system].[UserRole] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[Work] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[Work] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[Work] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[Work] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Work_ChapterId] ON [learning].[Work] ([ChapterId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Work_CourseId] ON [learning].[Work] ([CourseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Work_TemplateId] ON [learning].[Work] ([TemplateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[WorkReview] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[WorkReview] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[WorkReview] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[WorkReview] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WorkReview_SubmissionId] ON [learning].[WorkReview] ([SubmissionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[WorkSubmit] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[WorkSubmit] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[WorkSubmit] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[WorkSubmit] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WorkSubmit_WorkId] ON [learning].[WorkSubmit] ([WorkId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreatedTime] ON [learning].[WorkTemplate] ([CreatedTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CreateId] ON [learning].[WorkTemplate] ([CreateId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_IsDeleted] ON [learning].[WorkTemplate] ([IsDeleted]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_OrgId] ON [learning].[WorkTemplate] ([OrgId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20251228061540_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251228061540_InitialCreate', N'8.0.0');
END;
GO

COMMIT;
GO

