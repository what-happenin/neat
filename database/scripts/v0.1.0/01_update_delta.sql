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
        CONSTRAINT [PK_RefineTemplate] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RefineTemplate_FileAsset_TemplateFileId] FOREIGN KEY ([TemplateFileId]) REFERENCES [system].[FileAsset] ([Id]),
        CONSTRAINT [FK_RefineTemplate_RefineTemplateGroup_GroupId] FOREIGN KEY ([GroupId]) REFERENCES [dataorg].[RefineTemplateGroup] ([Id])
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
    ALTER TABLE [system].[User] ADD CONSTRAINT [FK_User_SysOrg_OrgId] FOREIGN KEY ([OrgId]) REFERENCES [SysOrg] ([Id]);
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

