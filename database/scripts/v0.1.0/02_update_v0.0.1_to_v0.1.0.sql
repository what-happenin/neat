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
    ALTER TABLE [testing].[AnswerSheetItem] DROP CONSTRAINT [FK_AnswerSheetItem_PaperQuestion_TestPaperQuestionId1];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260115173023_AddRefreshTokenExpiredTime'
)
BEGIN
    ALTER TABLE [testing].[Quiz] DROP CONSTRAINT [FK_Quiz_Paper_TestPaperId1];
END;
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
    ALTER TABLE [member].[AttachRecord] DROP CONSTRAINT [FK_AttachRecord_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    ALTER TABLE [member].[BalanceRecord] DROP CONSTRAINT [FK_BalanceRecord_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    ALTER TABLE [article].[Comment] DROP CONSTRAINT [FK_Comment_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    ALTER TABLE [article].[Like] DROP CONSTRAINT [FK_Like_User_UserId];
END;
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
    ALTER TABLE [member].[AttachRecord] ADD CONSTRAINT [FK_AttachRecord_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    ALTER TABLE [member].[BalanceRecord] ADD CONSTRAINT [FK_BalanceRecord_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    ALTER TABLE [article].[Comment] ADD CONSTRAINT [FK_Comment_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142020_FixUserRelationshipWarnings'
)
BEGIN
    ALTER TABLE [article].[Like] ADD CONSTRAINT [FK_Like_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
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
    ALTER TABLE [member].[Member] DROP CONSTRAINT [FK_Member_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [member].[Message] DROP CONSTRAINT [FK_Message_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [order].[OrderPayments] DROP CONSTRAINT [FK_OrderPayments_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [member].[PointRecord] DROP CONSTRAINT [FK_PointRecord_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [member].[Recharge] DROP CONSTRAINT [FK_Recharge_User_UserId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [SiteOAuthLogin] DROP CONSTRAINT [FK_SiteOAuthLogin_User_UserId];
END;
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
    ALTER TABLE [member].[Member] ADD CONSTRAINT [FK_Member_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [member].[Message] ADD CONSTRAINT [FK_Message_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [order].[OrderPayments] ADD CONSTRAINT [FK_OrderPayments_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [member].[PointRecord] ADD CONSTRAINT [FK_PointRecord_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [member].[Recharge] ADD CONSTRAINT [FK_Recharge_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260120142917_FixUserIdNullable'
)
BEGIN
    ALTER TABLE [SiteOAuthLogin] ADD CONSTRAINT [FK_SiteOAuthLogin_User_UserId] FOREIGN KEY ([UserId]) REFERENCES [User] ([Id]);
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

