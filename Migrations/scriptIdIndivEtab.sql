BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TranscoSiretStart]') AND [c].[name] = N'TestMig');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [TranscoSiretStart] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [TranscoSiretStart] DROP COLUMN [TestMig];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260521135256_RemoveTestMig', N'7.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [TYPE_COUT] (
    [Id] int NOT NULL IDENTITY,
    [IdTypeCoutSor] int NOT NULL,
    [TypeCoutGlobal] varchar(30) NULL,
    CONSTRAINT [PK_TYPE_COUT] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260522144401_AddTableTypeCout', N'7.0.20');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [EDI_STAGIAIRE] ADD [IdIndividuAdhEtablissement] int NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260526131534_AddIdIndividuEtablissement', N'7.0.20');
GO

COMMIT;
GO

