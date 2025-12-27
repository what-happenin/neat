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
GO

CREATE TABLE [Areas] (
    [Id] int NOT NULL IDENTITY,
    [ParentId] int NOT NULL,
    [Title] nvarchar(128) NULL,
    [SortId] int NOT NULL,
    CONSTRAINT [PK_Areas] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [ArticleCategorys] (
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
    CONSTRAINT [PK_ArticleCategorys] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [ArticleLabels] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(128) NULL,
    [SortId] int NOT NULL,
    [Status] tinyint NOT NULL,
    [AddBy] nvarchar(30) NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_ArticleLabels] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Chapters] (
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
    CONSTRAINT [PK_Chapters] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Chapters_Chapters_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [Chapters] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'分类实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'DeletedTime';
SET @description = N'分类名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Name';
SET @description = N'分类编码';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Code';
SET @description = N'分类描述';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Description';
SET @description = N'父分类ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'ParentId';
SET @description = N'分类层级';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Level';
SET @description = N'分类路径';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Path';
SET @description = N'分类图标';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Icon';
SET @description = N'分类封面图片';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Cover';
SET @description = N'是否启用（已过时）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'Enable';
SET @description = N'是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'IsActive';
SET @description = N'排序值';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'SortOrder';
SET @description = N'扩展属性';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Chapters', 'COLUMN', N'ExtendedProperties';
GO

CREATE TABLE [CourseCategories] (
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
    CONSTRAINT [PK_CourseCategories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CourseCategories_CourseCategories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [CourseCategories] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'课程分类表';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Id';
SET @description = N'分类颜色';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Color';
SET @description = N'是否显示在导航中';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'ShowInNav';
SET @description = N'分类下的课程数量';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'CourseCount';
SET @description = N'分类备注';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Remark';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'DeletedTime';
SET @description = N'分类名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Name';
SET @description = N'分类编码';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Code';
SET @description = N'分类描述';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Description';
SET @description = N'父分类ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'ParentId';
SET @description = N'分类层级';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Level';
SET @description = N'分类路径';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Path';
SET @description = N'分类图标';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Icon';
SET @description = N'分类封面图片';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Cover';
SET @description = N'是否启用（已过时）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'Enable';
SET @description = N'是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'IsActive';
SET @description = N'排序值';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'SortOrder';
SET @description = N'扩展属性';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseCategories', 'COLUMN', N'ExtendedProperties';
GO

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
GO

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
GO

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
GO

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
GO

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
GO

CREATE TABLE [ManagerLogs] (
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
    CONSTRAINT [PK_ManagerLogs] PRIMARY KEY ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'可审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs';
SET @description = N'控制器名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'ControllerName';
SET @description = N'Action名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'ActionName';
SET @description = N'请求方法(GET/POST/PUT/DELETE)';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'Method';
SET @description = N'请求路径';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'Path';
SET @description = N'请求URL参数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'Query';
SET @description = N'响应状态码';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'StatusCode';
SET @description = N'客户端IP';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'IP';
SET @description = N'耗时(毫秒)';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'Duration';
SET @description = N'浏览器信息';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'BrowserInfo';
SET @description = N'操作系统信息';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'OsInfo';
SET @description = N'请求头信息';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'RequestHeaders';
SET @description = N'请求体(JSON)';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'Body';
SET @description = N'响应体(JSON)';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'ResponseBody';
SET @description = N'异常信息';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'ErrorMessage';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerLogs', 'COLUMN', N'OrgId';
GO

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
GO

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
GO

CREATE TABLE [MemberGroups] (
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
    CONSTRAINT [PK_MemberGroups] PRIMARY KEY ([Id])
);
GO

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
GO

CREATE TABLE [Payments] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(128) NOT NULL,
    [ImgUrl] nvarchar(512) NULL,
    [Remark] nvarchar(512) NULL,
    [Type] tinyint NOT NULL,
    [PayUrl] nvarchar(512) NULL,
    [NotifyUrl] nvarchar(512) NULL,
    [SortId] int NOT NULL,
    [Status] tinyint NOT NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [QuestionBanks] (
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
    CONSTRAINT [PK_QuestionBanks] PRIMARY KEY ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'可审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'Id';
SET @description = N'题库名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'Name';
SET @description = N'题库描述';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'Description';
SET @description = N'所属课程ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'CourseId';
SET @description = N'是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'IsActive';
SET @description = N'排序';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'SortOrder';
SET @description = N'题库封面图片';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'Cover';
SET @description = N'题库标签';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'Tags';
SET @description = N'题目总数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'QuestionCount';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionBanks', 'COLUMN', N'OrgId';
GO

CREATE TABLE [QuestionCategories] (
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
    CONSTRAINT [PK_QuestionCategories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_QuestionCategories_QuestionCategories_ParentId] FOREIGN KEY ([ParentId]) REFERENCES [QuestionCategories] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'分类实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'DeletedTime';
SET @description = N'分类名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Name';
SET @description = N'分类编码';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Code';
SET @description = N'分类描述';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Description';
SET @description = N'父分类ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'ParentId';
SET @description = N'分类层级';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Level';
SET @description = N'分类路径';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Path';
SET @description = N'分类图标';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Icon';
SET @description = N'分类封面图片';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Cover';
SET @description = N'是否启用（已过时）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'Enable';
SET @description = N'是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'IsActive';
SET @description = N'排序值';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'SortOrder';
SET @description = N'扩展属性';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'QuestionCategories', 'COLUMN', N'ExtendedProperties';
GO

CREATE TABLE [Questions] (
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
    CONSTRAINT [PK_Questions] PRIMARY KEY ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'题目表';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Id';
SET @description = N'题目类型';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Type';
SET @description = N'题目标题';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Title';
SET @description = N'题目内容';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Content';
SET @description = N'选项内容（JSON）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Options';
SET @description = N'正确答案';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Answer';
SET @description = N'答案解析';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Explanation';
SET @description = N'题目难度';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Difficulty';
SET @description = N'题目分值';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Score';
SET @description = N'所属题库ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'QuestionBankId';
SET @description = N'题目分类ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'CategoryId';
SET @description = N'所属课程ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'CourseId';
SET @description = N'是否显示';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'IsVisible';
SET @description = N'是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'IsActive';
SET @description = N'排序';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'SortOrder';
SET @description = N'题目标签';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'Tags';
SET @description = N'使用次数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'UsageCount';
SET @description = N'正确率';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'CorrectRate';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Questions', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [Resources] (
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
    CONSTRAINT [PK_Resources] PRIMARY KEY ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Resources', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [Roles] (
    [Id] int NOT NULL IDENTITY,
    [RoleType] tinyint NOT NULL,
    [Title] nvarchar(128) NOT NULL,
    [IsSystem] tinyint NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Schools] (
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
    CONSTRAINT [PK_Schools] PRIMARY KEY ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Schools', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [SiteMenus] (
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
    CONSTRAINT [PK_SiteMenus] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Sites] (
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
    CONSTRAINT [PK_Sites] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [SysConfigs] (
    [Id] int NOT NULL IDENTITY,
    [Type] nvarchar(30) NULL,
    [JsonData] nvarchar(max) NULL,
    CONSTRAINT [PK_SysConfigs] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Users] (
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
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [WorkTemplates] (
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
    CONSTRAINT [PK_WorkTemplates] PRIMARY KEY ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkTemplates', 'COLUMN', N'DeletedTime';
GO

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
GO

CREATE TABLE [Contents] (
    [Id] bigint NOT NULL IDENTITY,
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
    CONSTRAINT [PK_Contents] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Contents_Chapters_ChapterId] FOREIGN KEY ([ChapterId]) REFERENCES [Chapters] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'可审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'OrgId';
GO

CREATE TABLE [Courses] (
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
    CONSTRAINT [PK_Courses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Courses_CourseCategories_CourseCategoryId] FOREIGN KEY ([CourseCategoryId]) REFERENCES [CourseCategories] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'课程表';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Id';
SET @description = N'课程名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Name';
SET @description = N'课程编码 - 唯一标识';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Code';
SET @description = N'课程描述';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Description';
SET @description = N'课程简介';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Summary';
SET @description = N'课程封面图片URL';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Cover';
SET @description = N'课程标签（JSON格式）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Tags';
SET @description = N'课程类型 1=公开 2=私有';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Type';
SET @description = N'课程难度级别 1=初级 2=中级 3=高级 4=专家级';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Level';
SET @description = N'课程状态 0=草稿 1=已发布 2=已归档 3=已暂停';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Status';
SET @description = N'课程是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'IsActive';
SET @description = N'课程排序';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'SortOrder';
SET @description = N'课程是否推荐';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'IsRecommended';
SET @description = N'课程是否热门';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'IsHot';
SET @description = N'课程价格';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Price';
SET @description = N'课程原价';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'OriginalPrice';
SET @description = N'课程是否免费';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'IsFree';
SET @description = N'课程最大学员数量';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'MaxStudents';
SET @description = N'课程当前学员数量';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'CurrentStudents';
SET @description = N'课程预计学习时长（小时）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'EstimatedHours';
SET @description = N'课程开始时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'StartTime';
SET @description = N'课程结束时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'EndTime';
SET @description = N'课程报名截止时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'RegistrationDeadline';
SET @description = N'课程评分';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'Rating';
SET @description = N'课程评价数量';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'ReviewCount';
SET @description = N'课程浏览次数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'ViewCount';
SET @description = N'课程收藏次数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'FavoriteCount';
SET @description = N'课程主讲师ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'InstructorId';
SET @description = N'课程分类ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'CategoryId';
SET @description = N'课程所属机构ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'OrganizationId';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Courses', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [TestPapers] (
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
    CONSTRAINT [PK_TestPapers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TestPapers_QuestionBanks_QuestionBankId] FOREIGN KEY ([QuestionBankId]) REFERENCES [QuestionBanks] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'可审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Id';
SET @description = N'试卷名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Name';
SET @description = N'试卷编码';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Code';
SET @description = N'试卷描述';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Description';
SET @description = N'试卷类型';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Type';
SET @description = N'试卷状态';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Status';
SET @description = N'难度级别';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Difficulty';
SET @description = N'适用范围';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Scope';
SET @description = N'是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'IsActive';
SET @description = N'是否已组卷';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'IsComposed';
SET @description = N'排序';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'SortOrder';
SET @description = N'总分';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'TotalScore';
SET @description = N'及格分数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'PassScore';
SET @description = N'题目总数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'QuestionCount';
SET @description = N'试卷标签';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'Tags';
SET @description = N'关联题库ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'QuestionBankId';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPapers', 'COLUMN', N'OrgId';
GO

CREATE TABLE [RoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] int NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ClassInfos] (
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
    CONSTRAINT [PK_ClassInfos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ClassInfos_Schools_SchoolId] FOREIGN KEY ([SchoolId]) REFERENCES [Schools] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ClassInfos', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [SiteChannels] (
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
    CONSTRAINT [PK_SiteChannels] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SiteChannels_Sites_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [Sites] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [SiteDomains] (
    [Id] int NOT NULL IDENTITY,
    [SiteId] int NOT NULL,
    [Domain] nvarchar(128) NOT NULL,
    [Remark] nvarchar(512) NULL,
    CONSTRAINT [PK_SiteDomains] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SiteDomains_Sites_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [Sites] ([Id]) ON DELETE CASCADE
);
GO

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
    CONSTRAINT [FK_SiteOAuths_Sites_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [Sites] ([Id]) ON DELETE CASCADE
);
GO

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
    CONSTRAINT [FK_SitePayments_Payments_PaymentId] FOREIGN KEY ([PaymentId]) REFERENCES [Payments] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_SitePayments_Sites_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [Sites] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Managers] (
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
    CONSTRAINT [PK_Managers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Managers_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Managers', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [MemberAttachRecords] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [UserName] nvarchar(128) NULL,
    [AttachId] bigint NOT NULL,
    [FileName] nvarchar(512) NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_MemberAttachRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MemberAttachRecords_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [MemberBalanceRecords] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [UserName] nvarchar(128) NULL,
    [CurrAmount] decimal(18,2) NOT NULL,
    [Value] decimal(18,2) NOT NULL,
    [Description] nvarchar(512) NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_MemberBalanceRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MemberBalanceRecords_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [MemberMessages] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Title] nvarchar(128) NULL,
    [Content] text NULL,
    [AddTime] datetime2 NOT NULL,
    [IsRead] tinyint NOT NULL,
    [ReadTime] datetime2 NULL,
    CONSTRAINT [PK_MemberMessages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MemberMessages_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [MemberPointRecords] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [UserName] nvarchar(128) NULL,
    [CurrPoint] int NOT NULL,
    [Value] int NOT NULL,
    [Description] nvarchar(512) NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_MemberPointRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MemberPointRecords_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [MemberRecharges] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [UserName] nvarchar(128) NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Status] tinyint NOT NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_MemberRecharges] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MemberRecharges_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Members] (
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
    CONSTRAINT [PK_Members] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Members_MemberGroups_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [MemberGroups] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Members_Sites_SiteId] FOREIGN KEY ([SiteId]) REFERENCES [Sites] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Members_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [UserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [UserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] int NOT NULL,
    CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [UserRoles] (
    [UserId] int NOT NULL,
    [RoleId] int NOT NULL,
    CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [UserTokens] (
    [UserId] int NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [CourseResourceMaps] (
    [Id] bigint NOT NULL IDENTITY,
    [CourseId] bigint NOT NULL,
    [ResourceId] bigint NOT NULL,
    [CreatedTime] datetime2 NOT NULL,
    [CreatedBy] nvarchar(max) NULL,
    [CreateId] int NOT NULL,
    [ModifiedTime] datetime2 NULL,
    [ModifiedBy] nvarchar(max) NULL,
    [OrgId] int NULL,
    CONSTRAINT [PK_CourseResourceMaps] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CourseResourceMaps_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CourseResourceMaps_Resources_ResourceId] FOREIGN KEY ([ResourceId]) REFERENCES [Resources] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'可审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'CourseResourceMaps', 'COLUMN', N'OrgId';
GO

CREATE TABLE [Works] (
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
    CONSTRAINT [PK_Works] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Works_Chapters_ChapterId] FOREIGN KEY ([ChapterId]) REFERENCES [Chapters] ([Id]),
    CONSTRAINT [FK_Works_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Works_WorkTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [WorkTemplates] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Works', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [Quizzes] (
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
    CONSTRAINT [PK_Quizzes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Quizzes_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [Courses] ([Id]),
    CONSTRAINT [FK_Quizzes_TestPapers_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [TestPapers] ([Id]),
    CONSTRAINT [FK_Quizzes_TestPapers_TestPaperId1] FOREIGN KEY ([TestPaperId1]) REFERENCES [TestPapers] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'测验(包括:考试/作业/练习/比赛等所有类型的测验)';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Id';
SET @description = N'测验名称';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Name';
SET @description = N'测验编码';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Code';
SET @description = N'测验描述';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Description';
SET @description = N'测验类型';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Type';
SET @description = N'练习类型，仅当测验类型=练习(Practice)时有效';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'PracticeType';
SET @description = N'测验内容类型：理论/实操/混合';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'ContentType';
SET @description = N'测验状态';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Status';
SET @description = N'封面图片';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'CoverUrl';
SET @description = N'启用自动实操评分';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'EnableAutoOperationScore';
SET @description = N'是否启用';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'IsActive';
SET @description = N'排序';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'SortOrder';
SET @description = N'开始时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'StartTime';
SET @description = N'结束时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'EndTime';
SET @description = N'时长';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Duration';
SET @description = N'随到随考';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'IsFlexibleTime';
SET @description = N'仅考试当天可见';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'OnlyVisibleOnExamDay';
SET @description = N'及格分数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'PassScore';
SET @description = N'显示成绩';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'ShowScoreAfterSubmit';
SET @description = N'允许查看错题';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'AllowViewWrongAnswers';
SET @description = N'最大考试次数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'MaxAttempts';
SET @description = N'每人题目不同';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'IsDifferentForEach';
SET @description = N'打乱题目顺序';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'ShuffleQuestions';
SET @description = N'打乱选项顺序';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'ShuffleOptions';
SET @description = N'监控切屏';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'MonitorWindowBlur';
SET @description = N'显示帮助';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'ShowHelp';
SET @description = N'允许查看答案';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'AllowViewAnswer';
SET @description = N'允许查看解析';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'AllowViewExplanation';
SET @description = N'考试说明';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'Instructions';
SET @description = N'中场休息';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'HasHalftime';
SET @description = N'中场休息开始时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'HalftimeStartTime';
SET @description = N'中场休息结束时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'HalftimeEndTime';
SET @description = N'限制评卷时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'IsJudgeTimeRestricted';
SET @description = N'评卷开始时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'JudgeStartTime';
SET @description = N'评卷结束时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'JudgeEndTime';
SET @description = N'是否包含全校老师可以评卷';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'IncludeAllTeachers';
SET @description = N'关联课程Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'CourseId';
SET @description = N'关联试卷Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'TestPaperId';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Quizzes', 'COLUMN', N'OrgId';
GO

CREATE TABLE [TestPaperQuestions] (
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
    CONSTRAINT [PK_TestPaperQuestions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_TestPaperQuestions_Questions_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [Questions] ([Id]),
    CONSTRAINT [FK_TestPaperQuestions_TestPapers_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [TestPapers] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'可审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'TestPaperQuestions', 'COLUMN', N'OrgId';
GO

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
    CONSTRAINT [FK_TestPaperSection_TestPapers_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [TestPapers] ([Id]) ON DELETE CASCADE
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
GO

CREATE TABLE [ManagerClasses] (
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
    CONSTRAINT [PK_ManagerClasses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ManagerClasses_ClassInfos_ClassId] FOREIGN KEY ([ClassId]) REFERENCES [ClassInfos] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'ManagerClasses', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [ArticleContributes] (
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
    CONSTRAINT [PK_ArticleContributes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleContributes_SiteChannels_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [SiteChannels] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Articles] (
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
    CONSTRAINT [PK_Articles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Articles_SiteChannels_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [SiteChannels] ([Id]) ON DELETE CASCADE
);
GO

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
    CONSTRAINT [FK_SiteChannelFields_SiteChannels_ChannelId] FOREIGN KEY ([ChannelId]) REFERENCES [SiteChannels] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [SiteOAuthLogins] (
    [Id] int NOT NULL IDENTITY,
    [OAuthId] int NOT NULL,
    [UserId] int NOT NULL,
    [Provider] nvarchar(20) NULL,
    [OpenId] nvarchar(512) NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_SiteOAuthLogins] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SiteOAuthLogins_SiteOAuths_OAuthId] FOREIGN KEY ([OAuthId]) REFERENCES [SiteOAuths] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_SiteOAuthLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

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
    CONSTRAINT [FK_OrderPayments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [WorkSubmits] (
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
    CONSTRAINT [PK_WorkSubmits] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WorkSubmits_Works_WorkId] FOREIGN KEY ([WorkId]) REFERENCES [Works] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkSubmits', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [AnswerSheets] (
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
    CONSTRAINT [PK_AnswerSheets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AnswerSheets_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [Members] ([Id]),
    CONSTRAINT [FK_AnswerSheets_Quizzes_QuizId] FOREIGN KEY ([QuizId]) REFERENCES [Quizzes] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'可审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'Id';
SET @description = N'关联试卷Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'TestPaperId';
SET @description = N'关联测验Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'QuizId';
SET @description = N'关联会员Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'MemberId';
SET @description = N'是否已交卷';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'IsSubmitted';
SET @description = N'交卷时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'SubmittedAt';
SET @description = N'是否及格';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'IsPassed';
SET @description = N'答卷状态';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'Status';
SET @description = N'客户端IP地址';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'ClientIpAddress';
SET @description = N'设备类型';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'DeviceType';
SET @description = N'会员代理信息';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'MemberAgent';
SET @description = N'测验总时长';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'QuizDurationSeconds';
SET @description = N'实际答题时长';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'ActualDurationSeconds';
SET @description = N'开始答题时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'StartedAt';
SET @description = N'最后活动时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'LastActivityAt';
SET @description = N'切屏次数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'WindowBlurCount';
SET @description = N'复制次数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'CopyCount';
SET @description = N'粘贴次数';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'PasteCount';
SET @description = N'异常行为记录';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'AbnormalBehaviors';
SET @description = N'客观题得分';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'ObjectiveScore';
SET @description = N'客观题评分时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'ObjectiveScoredAt';
SET @description = N'主观题得分';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'SubjectiveScore';
SET @description = N'主观题人工评分时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'SubjectiveScoredAt';
SET @description = N'实操题自动评分';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'OperationAutoScore';
SET @description = N'实操题自动评分时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'OperationAutoScoredAt';
SET @description = N'实操题人工评分';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'OperationManualScore';
SET @description = N'实操题人工评分时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'OperationManualScoredAt';
SET @description = N'总成绩';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'TotalScore';
SET @description = N'最终评分时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'FinalScoredAt';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheets', 'COLUMN', N'OrgId';
GO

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
    CONSTRAINT [FK_TestPaperStrategies_QuestionCategories_QuestionCategoryId] FOREIGN KEY ([QuestionCategoryId]) REFERENCES [QuestionCategories] ([Id]),
    CONSTRAINT [FK_TestPaperStrategies_TestPaperSection_SectionId] FOREIGN KEY ([SectionId]) REFERENCES [TestPaperSection] ([Id]),
    CONSTRAINT [FK_TestPaperStrategies_TestPapers_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [TestPapers] ([Id]) ON DELETE CASCADE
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
GO

CREATE TABLE [ArticleAlbums] (
    [Id] bigint NOT NULL IDENTITY,
    [ArticleId] bigint NOT NULL,
    [ThumbPath] nvarchar(512) NULL,
    [OriginalPath] nvarchar(512) NULL,
    [Remark] nvarchar(512) NULL,
    [SortId] int NOT NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_ArticleAlbums] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleAlbums_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ArticleAttachs] (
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
    CONSTRAINT [PK_ArticleAttachs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleAttachs_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ArticleCategoryRelations] (
    [Id] bigint NOT NULL IDENTITY,
    [ArticleId] bigint NOT NULL,
    [CategoryId] int NOT NULL,
    CONSTRAINT [PK_ArticleCategoryRelations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleCategoryRelations_ArticleCategorys_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [ArticleCategorys] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ArticleCategoryRelations_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ArticleComments] (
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
    CONSTRAINT [PK_ArticleComments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleComments_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ArticleComments_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ArticleFieldValues] (
    [Id] int NOT NULL IDENTITY,
    [ArticleId] bigint NOT NULL,
    [FieldId] int NOT NULL,
    [FieldName] nvarchar(128) NULL,
    [FieldValue] nvarchar(max) NULL,
    CONSTRAINT [PK_ArticleFieldValues] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleFieldValues_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ArticleGroups] (
    [Id] int NOT NULL IDENTITY,
    [ArticleId] bigint NOT NULL,
    [GroupId] int NOT NULL,
    CONSTRAINT [PK_ArticleGroups] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleGroups_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ArticleGroups_MemberGroups_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [MemberGroups] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ArticleLabelRelations] (
    [Id] int NOT NULL IDENTITY,
    [ArticleId] bigint NOT NULL,
    [LabelId] int NOT NULL,
    CONSTRAINT [PK_ArticleLabelRelations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleLabelRelations_ArticleLabels_LabelId] FOREIGN KEY ([LabelId]) REFERENCES [ArticleLabels] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ArticleLabelRelations_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ArticleLikes] (
    [Id] int NOT NULL IDENTITY,
    [ArticleId] bigint NOT NULL,
    [UserId] int NOT NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_ArticleLikes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleLikes_Articles_ArticleId] FOREIGN KEY ([ArticleId]) REFERENCES [Articles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ArticleLikes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [WorkReviews] (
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
    CONSTRAINT [PK_WorkReviews] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WorkReviews_WorkSubmits_SubmissionId] FOREIGN KEY ([SubmissionId]) REFERENCES [WorkSubmits] ([Id]) ON DELETE CASCADE
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'Id';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'WorkReviews', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [AnswerSheetItems] (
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
    CONSTRAINT [PK_AnswerSheetItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AnswerSheetItems_AnswerSheets_AnswerSheetId] FOREIGN KEY ([AnswerSheetId]) REFERENCES [AnswerSheets] ([Id]),
    CONSTRAINT [FK_AnswerSheetItems_Questions_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [Questions] ([Id]),
    CONSTRAINT [FK_AnswerSheetItems_TestPaperQuestions_TestPaperQuestionId] FOREIGN KEY ([TestPaperQuestionId]) REFERENCES [TestPaperQuestions] ([Id]),
    CONSTRAINT [FK_AnswerSheetItems_TestPaperQuestions_TestPaperQuestionId1] FOREIGN KEY ([TestPaperQuestionId1]) REFERENCES [TestPaperQuestions] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AnswerSheetItems_TestPapers_TestPaperId] FOREIGN KEY ([TestPaperId]) REFERENCES [TestPapers] ([Id])
);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'完整审计实体基类';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems';
SET @description = N'主键ID';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'Id';
SET @description = N'关联答卷Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'AnswerSheetId';
SET @description = N'关联试卷Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'TestPaperId';
SET @description = N'关联试卷题目Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'TestPaperQuestionId';
SET @description = N'关联题目Id';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'QuestionId';
SET @description = N'会员答案';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'MemberAnswer';
SET @description = N'答案类型';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'AnswerType';
SET @description = N'是否正确';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'IsCorrect';
SET @description = N'创建时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'CreatedTime';
SET @description = N'创建人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'CreatedBy';
SET @description = N'创建人ID（数据拥有者）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'CreateId';
SET @description = N'最后修改时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'ModifiedTime';
SET @description = N'最后修改人';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'ModifiedBy';
SET @description = N'组织ID（预留）';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'OrgId';
SET @description = N'是否已删除';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'IsDeleted';
SET @description = N'删除时间';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'AnswerSheetItems', 'COLUMN', N'DeletedTime';
GO

CREATE TABLE [ArticleCommentLikes] (
    [Id] int NOT NULL IDENTITY,
    [CommentId] int NOT NULL,
    [UserId] int NOT NULL,
    [AddTime] datetime2 NOT NULL,
    CONSTRAINT [PK_ArticleCommentLikes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ArticleCommentLikes_ArticleComments_CommentId] FOREIGN KEY ([CommentId]) REFERENCES [ArticleComments] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AdvertBanners_AdvertId] ON [AdvertBanners] ([AdvertId]);
GO

CREATE INDEX [IX_AnswerSheetItems_AnswerSheetId] ON [AnswerSheetItems] ([AnswerSheetId]);
GO

CREATE INDEX [IX_AnswerSheetItems_QuestionId] ON [AnswerSheetItems] ([QuestionId]);
GO

CREATE INDEX [IX_AnswerSheetItems_TestPaperId] ON [AnswerSheetItems] ([TestPaperId]);
GO

CREATE INDEX [IX_AnswerSheetItems_TestPaperQuestionId] ON [AnswerSheetItems] ([TestPaperQuestionId]);
GO

CREATE INDEX [IX_AnswerSheetItems_TestPaperQuestionId1] ON [AnswerSheetItems] ([TestPaperQuestionId1]);
GO

CREATE INDEX [IX_CreatedTime] ON [AnswerSheetItems] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [AnswerSheetItems] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [AnswerSheetItems] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [AnswerSheetItems] ([OrgId]);
GO

CREATE INDEX [IX_AnswerSheets_MemberId] ON [AnswerSheets] ([MemberId]);
GO

CREATE INDEX [IX_AnswerSheets_QuizId] ON [AnswerSheets] ([QuizId]);
GO

CREATE INDEX [IX_AnswerSheets_TestPaperId] ON [AnswerSheets] ([TestPaperId]);
GO

CREATE INDEX [IX_CreatedTime] ON [AnswerSheets] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [AnswerSheets] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [AnswerSheets] ([OrgId]);
GO

CREATE INDEX [IX_ArticleAlbums_ArticleId] ON [ArticleAlbums] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleAttachs_ArticleId] ON [ArticleAttachs] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleCategoryRelations_ArticleId] ON [ArticleCategoryRelations] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleCategoryRelations_CategoryId] ON [ArticleCategoryRelations] ([CategoryId]);
GO

CREATE INDEX [IX_ArticleCommentLikes_CommentId] ON [ArticleCommentLikes] ([CommentId]);
GO

CREATE INDEX [IX_ArticleComments_ArticleId] ON [ArticleComments] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleComments_UserId] ON [ArticleComments] ([UserId]);
GO

CREATE INDEX [IX_ArticleContributes_ChannelId] ON [ArticleContributes] ([ChannelId]);
GO

CREATE INDEX [IX_ArticleFieldValues_ArticleId] ON [ArticleFieldValues] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleGroups_ArticleId] ON [ArticleGroups] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleGroups_GroupId] ON [ArticleGroups] ([GroupId]);
GO

CREATE INDEX [IX_ArticleLabelRelations_ArticleId] ON [ArticleLabelRelations] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleLabelRelations_LabelId] ON [ArticleLabelRelations] ([LabelId]);
GO

CREATE INDEX [IX_ArticleLikes_ArticleId] ON [ArticleLikes] ([ArticleId]);
GO

CREATE INDEX [IX_ArticleLikes_UserId] ON [ArticleLikes] ([UserId]);
GO

CREATE INDEX [IX_Articles_ChannelId] ON [Articles] ([ChannelId]);
GO

CREATE INDEX [IX_Chapters_ParentId] ON [Chapters] ([ParentId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Chapters] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Chapters] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Chapters] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [Chapters] ([OrgId]);
GO

CREATE INDEX [IX_ClassInfos_SchoolId] ON [ClassInfos] ([SchoolId]);
GO

CREATE INDEX [IX_CreatedTime] ON [ClassInfos] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [ClassInfos] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [ClassInfos] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [ClassInfos] ([OrgId]);
GO

CREATE INDEX [IX_Contents_ChapterId] ON [Contents] ([ChapterId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Contents] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Contents] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [Contents] ([OrgId]);
GO

CREATE INDEX [IX_CourseCategory_IsActive_SortOrder] ON [CourseCategories] ([IsActive], [SortOrder]);
GO

CREATE INDEX [IX_CourseCategory_ParentId] ON [CourseCategories] ([ParentId]);
GO

CREATE INDEX [IX_CreatedTime] ON [CourseCategories] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [CourseCategories] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [CourseCategories] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [CourseCategories] ([OrgId]);
GO

CREATE INDEX [IX_CourseResourceMaps_CourseId] ON [CourseResourceMaps] ([CourseId]);
GO

CREATE INDEX [IX_CourseResourceMaps_ResourceId] ON [CourseResourceMaps] ([ResourceId]);
GO

CREATE INDEX [IX_CreatedTime] ON [CourseResourceMaps] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [CourseResourceMaps] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [CourseResourceMaps] ([OrgId]);
GO

CREATE INDEX [IX_Course_CategoryId] ON [Courses] ([CategoryId]);
GO

CREATE UNIQUE INDEX [IX_Course_Code_Unique] ON [Courses] ([Code]);
GO

CREATE INDEX [IX_Course_Status_IsActive] ON [Courses] ([Status], [IsActive]);
GO

CREATE INDEX [IX_Courses_CourseCategoryId] ON [Courses] ([CourseCategoryId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Courses] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Courses] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Courses] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [Courses] ([OrgId]);
GO

CREATE INDEX [IX_CreatedTime] ON [FileAssets] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [FileAssets] ([CreateId]);
GO

CREATE INDEX [IX_FileAsset_OwnerUserId] ON [FileAssets] ([OwnerUserId]);
GO

CREATE INDEX [IX_FileAsset_Sha256] ON [FileAssets] ([Sha256]);
GO

CREATE INDEX [IX_IsDeleted] ON [FileAssets] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [FileAssets] ([OrgId]);
GO

CREATE INDEX [IX_CreatedTime] ON [JobItems] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [JobItems] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [JobItems] ([IsDeleted]);
GO

CREATE INDEX [IX_JobItem_JobId] ON [JobItems] ([JobId]);
GO

CREATE INDEX [IX_OrgId] ON [JobItems] ([OrgId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Jobs] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Jobs] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Jobs] ([IsDeleted]);
GO

CREATE INDEX [IX_Job_JobCategory] ON [Jobs] ([JobCategory]);
GO

CREATE INDEX [IX_OrgId] ON [Jobs] ([OrgId]);
GO

CREATE INDEX [IX_CreatedTime] ON [ManagerClasses] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [ManagerClasses] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [ManagerClasses] ([IsDeleted]);
GO

CREATE INDEX [IX_ManagerClasses_ClassId] ON [ManagerClasses] ([ClassId]);
GO

CREATE INDEX [IX_OrgId] ON [ManagerClasses] ([OrgId]);
GO

CREATE INDEX [IX_CreatedTime] ON [ManagerLogs] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [ManagerLogs] ([CreateId]);
GO

CREATE INDEX [IX_ManagerLogs_ActionName] ON [ManagerLogs] ([ActionName]);
GO

CREATE INDEX [IX_ManagerLogs_ControllerName] ON [ManagerLogs] ([ControllerName]);
GO

CREATE INDEX [IX_ManagerLogs_CreatedTime] ON [ManagerLogs] ([CreatedTime]);
GO

CREATE INDEX [IX_ManagerLogs_Method] ON [ManagerLogs] ([Method]);
GO

CREATE INDEX [IX_OrgId] ON [ManagerLogs] ([OrgId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Managers] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Managers] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Managers] ([IsDeleted]);
GO

CREATE UNIQUE INDEX [IX_Managers_UserId] ON [Managers] ([UserId]);
GO

CREATE INDEX [IX_OrgId] ON [Managers] ([OrgId]);
GO

CREATE INDEX [IX_MemberAttachRecords_UserId] ON [MemberAttachRecords] ([UserId]);
GO

CREATE INDEX [IX_MemberBalanceRecords_UserId] ON [MemberBalanceRecords] ([UserId]);
GO

CREATE INDEX [IX_MemberMessages_UserId] ON [MemberMessages] ([UserId]);
GO

CREATE INDEX [IX_MemberPointRecords_UserId] ON [MemberPointRecords] ([UserId]);
GO

CREATE INDEX [IX_MemberRecharges_UserId] ON [MemberRecharges] ([UserId]);
GO

CREATE INDEX [IX_Members_GroupId] ON [Members] ([GroupId]);
GO

CREATE INDEX [IX_Members_SiteId] ON [Members] ([SiteId]);
GO

CREATE UNIQUE INDEX [IX_Members_UserId] ON [Members] ([UserId]);
GO

CREATE INDEX [IX_OrderPayments_PaymentId] ON [OrderPayments] ([PaymentId]);
GO

CREATE INDEX [IX_OrderPayments_RechargeId] ON [OrderPayments] ([RechargeId]);
GO

CREATE INDEX [IX_OrderPayments_UserId] ON [OrderPayments] ([UserId]);
GO

CREATE INDEX [IX_CreatedTime] ON [QuestionBanks] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [QuestionBanks] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [QuestionBanks] ([OrgId]);
GO

CREATE INDEX [IX_QuestionBanks_CourseId] ON [QuestionBanks] ([CourseId]);
GO

CREATE INDEX [IX_CreatedTime] ON [QuestionCategories] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [QuestionCategories] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [QuestionCategories] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [QuestionCategories] ([OrgId]);
GO

CREATE INDEX [IX_QuestionCategories_CourseId] ON [QuestionCategories] ([CourseId]);
GO

CREATE INDEX [IX_QuestionCategories_ParentId] ON [QuestionCategories] ([ParentId]);
GO

CREATE INDEX [IX_QuestionCategories_QuestionBankId] ON [QuestionCategories] ([QuestionBankId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Questions] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Questions] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Questions] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [Questions] ([OrgId]);
GO

CREATE INDEX [IX_Questions_CategoryId] ON [Questions] ([CategoryId]);
GO

CREATE INDEX [IX_Questions_CourseId] ON [Questions] ([CourseId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Quizzes] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Quizzes] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [Quizzes] ([OrgId]);
GO

CREATE UNIQUE INDEX [IX_Quizzes_Code] ON [Quizzes] ([Code]);
GO

CREATE INDEX [IX_Quizzes_CourseId] ON [Quizzes] ([CourseId]);
GO

CREATE INDEX [IX_Quizzes_TestPaperId] ON [Quizzes] ([TestPaperId]);
GO

CREATE INDEX [IX_Quizzes_TestPaperId1] ON [Quizzes] ([TestPaperId1]);
GO

CREATE INDEX [IX_CreatedTime] ON [Resources] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Resources] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Resources] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [Resources] ([OrgId]);
GO

CREATE INDEX [IX_RoleClaims_RoleId] ON [RoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [Roles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_CreatedTime] ON [Schools] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Schools] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Schools] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [Schools] ([OrgId]);
GO

CREATE INDEX [IX_SiteChannelFields_ChannelId] ON [SiteChannelFields] ([ChannelId]);
GO

CREATE INDEX [IX_SiteChannels_SiteId] ON [SiteChannels] ([SiteId]);
GO

CREATE INDEX [IX_SiteDomains_SiteId] ON [SiteDomains] ([SiteId]);
GO

CREATE INDEX [IX_SiteOAuthLogins_OAuthId] ON [SiteOAuthLogins] ([OAuthId]);
GO

CREATE INDEX [IX_SiteOAuthLogins_UserId] ON [SiteOAuthLogins] ([UserId]);
GO

CREATE INDEX [IX_SiteOAuths_SiteId] ON [SiteOAuths] ([SiteId]);
GO

CREATE INDEX [IX_SitePayments_PaymentId] ON [SitePayments] ([PaymentId]);
GO

CREATE INDEX [IX_SitePayments_SiteId] ON [SitePayments] ([SiteId]);
GO

CREATE INDEX [IX_CreatedTime] ON [TestPaperQuestions] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [TestPaperQuestions] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [TestPaperQuestions] ([OrgId]);
GO

CREATE INDEX [IX_TestPaperQuestions_QuestionCategoryId] ON [TestPaperQuestions] ([QuestionCategoryId]);
GO

CREATE INDEX [IX_TestPaperQuestions_QuestionId] ON [TestPaperQuestions] ([QuestionId]);
GO

CREATE INDEX [IX_TestPaperQuestions_SectionId] ON [TestPaperQuestions] ([SectionId]);
GO

CREATE INDEX [IX_TestPaperQuestions_TestPaperId] ON [TestPaperQuestions] ([TestPaperId]);
GO

CREATE INDEX [IX_CreatedTime] ON [TestPapers] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [TestPapers] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [TestPapers] ([OrgId]);
GO

CREATE INDEX [IX_TestPapers_Code] ON [TestPapers] ([Code]);
GO

CREATE INDEX [IX_TestPapers_QuestionBankId] ON [TestPapers] ([QuestionBankId]);
GO

CREATE INDEX [IX_CreatedTime] ON [TestPaperSection] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [TestPaperSection] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [TestPaperSection] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [TestPaperSection] ([OrgId]);
GO

CREATE INDEX [IX_TestPaperSection_TestPaperId] ON [TestPaperSection] ([TestPaperId]);
GO

CREATE INDEX [IX_CreatedTime] ON [TestPaperStrategies] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [TestPaperStrategies] ([CreateId]);
GO

CREATE INDEX [IX_OrgId] ON [TestPaperStrategies] ([OrgId]);
GO

CREATE INDEX [IX_TestPaperStrategies_QuestionCategoryId] ON [TestPaperStrategies] ([QuestionCategoryId]);
GO

CREATE INDEX [IX_TestPaperStrategies_SectionId] ON [TestPaperStrategies] ([SectionId]);
GO

CREATE INDEX [IX_TestPaperStrategies_TestPaperId] ON [TestPaperStrategies] ([TestPaperId]);
GO

CREATE INDEX [IX_UserClaims_UserId] ON [UserClaims] ([UserId]);
GO

CREATE INDEX [IX_UserLogins_UserId] ON [UserLogins] ([UserId]);
GO

CREATE INDEX [IX_UserRoles_RoleId] ON [UserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [Users] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [Users] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_CreatedTime] ON [WorkReviews] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [WorkReviews] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [WorkReviews] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [WorkReviews] ([OrgId]);
GO

CREATE INDEX [IX_WorkReviews_SubmissionId] ON [WorkReviews] ([SubmissionId]);
GO

CREATE INDEX [IX_CreatedTime] ON [Works] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [Works] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [Works] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [Works] ([OrgId]);
GO

CREATE INDEX [IX_Works_ChapterId] ON [Works] ([ChapterId]);
GO

CREATE INDEX [IX_Works_CourseId] ON [Works] ([CourseId]);
GO

CREATE INDEX [IX_Works_TemplateId] ON [Works] ([TemplateId]);
GO

CREATE INDEX [IX_CreatedTime] ON [WorkSubmits] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [WorkSubmits] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [WorkSubmits] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [WorkSubmits] ([OrgId]);
GO

CREATE INDEX [IX_WorkSubmits_WorkId] ON [WorkSubmits] ([WorkId]);
GO

CREATE INDEX [IX_CreatedTime] ON [WorkTemplates] ([CreatedTime]);
GO

CREATE INDEX [IX_CreateId] ON [WorkTemplates] ([CreateId]);
GO

CREATE INDEX [IX_IsDeleted] ON [WorkTemplates] ([IsDeleted]);
GO

CREATE INDEX [IX_OrgId] ON [WorkTemplates] ([OrgId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251227044717_Initial', N'8.0.0');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Contents] ADD [SnowId] bigint NOT NULL DEFAULT CAST(0 AS bigint);
DECLARE @defaultSchema AS sysname;
SET @defaultSchema = SCHEMA_NAME();
DECLARE @description AS sql_variant;
SET @description = N'业务唯一ID (Snowflake)';
EXEC sp_addextendedproperty 'MS_Description', @description, 'SCHEMA', @defaultSchema, 'TABLE', N'Contents', 'COLUMN', N'SnowId';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251227091205_AddSnowflakeIdToContent', N'8.0.0');
GO

COMMIT;
GO

