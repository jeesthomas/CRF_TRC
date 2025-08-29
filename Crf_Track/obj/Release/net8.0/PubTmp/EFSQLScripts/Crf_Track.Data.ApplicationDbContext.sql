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
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250204064750_Initialcreate'
)
BEGIN
    CREATE TABLE [CRF_ADDCRF] (
        [CRF_ID] int NOT NULL IDENTITY,
        [CRF_NAME] nvarchar(255) NOT NULL,
        [CRF_DESCRIPTION] nvarchar(max) NOT NULL,
        [CRF_REQUESTED_DATE] datetime2 NOT NULL,
        [CRF_TARGET_DATE] datetime2 NOT NULL,
        [CRF_LASTDATE] datetime2 NULL,
        [DEPARTMENT] nvarchar(255) NOT NULL,
        CONSTRAINT [PK_CRF_ADDCRF] PRIMARY KEY ([CRF_ID])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250204064750_Initialcreate'
)
BEGIN
    CREATE TABLE [CRF_USERLOGIN] (
        [emp_code] int NOT NULL IDENTITY,
        [emp_name] nvarchar(100) NOT NULL,
        [emp_role] nvarchar(50) NOT NULL,
        [emp_password] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_CRF_USERLOGIN] PRIMARY KEY ([emp_code])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250204064750_Initialcreate'
)
BEGIN
    CREATE TABLE [CRF_SUMMARY] (
        [SUMMARY_ID] int NOT NULL IDENTITY,
        [CRF_ID] int NOT NULL,
        [CRF_ITCSTATUS] nvarchar(15) NOT NULL,
        [CRF_CTOSTATUS] nvarchar(15) NULL,
        [CRF_CEOSTATUS] nvarchar(15) NULL,
        [CRF_ASSIGNEDDEV] nvarchar(100) NULL,
        [CRF_DEVSTATUS] nvarchar(50) NULL,
        [CRF_DEVREPORT] nvarchar(max) NULL,
        CONSTRAINT [PK_CRF_SUMMARY] PRIMARY KEY ([SUMMARY_ID]),
        CONSTRAINT [FK_CRF_SUMMARY_CRF_ADDCRF_CRF_ID] FOREIGN KEY ([CRF_ID]) REFERENCES [CRF_ADDCRF] ([CRF_ID]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250204064750_Initialcreate'
)
BEGIN
    CREATE INDEX [IX_CRF_SUMMARY_CRF_ID] ON [CRF_SUMMARY] ([CRF_ID]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250204064750_Initialcreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250204064750_Initialcreate', N'9.0.1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250207060838_AddStatusToCRF_ADDCRF'
)
BEGIN
    ALTER TABLE [CRF_ADDCRF] ADD [STATUS] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250207060838_AddStatusToCRF_ADDCRF'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250207060838_AddStatusToCRF_ADDCRF', N'9.0.1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250208042708_newvalues'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250208042708_newvalues', N'9.0.1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250208060623_AddCrfSummaryTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250208060623_AddCrfSummaryTable', N'9.0.1');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    DROP TABLE [CRF_SUMMARY];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    EXEC sp_rename N'[CRF_USERLOGIN].[emp_role]', N'EMP_ROLE', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    EXEC sp_rename N'[CRF_USERLOGIN].[emp_password]', N'EMP_PASSWORD', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    EXEC sp_rename N'[CRF_USERLOGIN].[emp_name]', N'EMP_NAME', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    EXEC sp_rename N'[CRF_USERLOGIN].[emp_code]', N'EMP_CODE', 'COLUMN';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    ALTER TABLE [CRF_ADDCRF] ADD [CRF_ASSIGNEDDEV] nvarchar(100) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    ALTER TABLE [CRF_ADDCRF] ADD [CRF_CEOSTATUS] nvarchar(15) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    ALTER TABLE [CRF_ADDCRF] ADD [CRF_CTOSTATUS] nvarchar(15) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    ALTER TABLE [CRF_ADDCRF] ADD [CRF_DEVREPORT] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    ALTER TABLE [CRF_ADDCRF] ADD [CRF_DEVSTATUS] nvarchar(50) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    ALTER TABLE [CRF_ADDCRF] ADD [CRF_ITCSTATUS] nvarchar(15) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20250213062507_UpdateCRF_ADDCRF_RemoveSummary', N'9.0.1');
END;

COMMIT;
GO

