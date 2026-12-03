BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EDI_SUIVI_FICHIER]') AND [c].[name] = N'NomFichier');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [EDI_SUIVI_FICHIER] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [EDI_SUIVI_FICHIER] DROP COLUMN [NomFichier];
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EDI_DOSSIER]') AND [c].[name] = N'NomFichier');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [EDI_DOSSIER] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [EDI_DOSSIER] DROP COLUMN [NomFichier];
GO

ALTER TABLE [EDI_SUIVI_FICHIER] ADD [IdImportFichier] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [EDI_DOSSIER] ADD [IdImportFichier] int NULL;
GO

CREATE INDEX [IX_EDI_SUIVI_FICHIER_IdImportFichier] ON [EDI_SUIVI_FICHIER] ([IdImportFichier]);
GO

CREATE INDEX [IX_EDI_DOSSIER_IdImportFichier] ON [EDI_DOSSIER] ([IdImportFichier]);
GO

ALTER TABLE [EDI_DOSSIER] ADD CONSTRAINT [FK_EDI_DOSSIER_LOG_EDI_IMPORT_FICHIER_IdImportFichier] FOREIGN KEY ([IdImportFichier]) REFERENCES [LOG_EDI_IMPORT_FICHIER] ([Id]);
GO

ALTER TABLE [EDI_SUIVI_FICHIER] ADD CONSTRAINT [FK_EDI_SUIVI_FICHIER_LOG_EDI_IMPORT_FICHIER_IdImportFichier] FOREIGN KEY ([IdImportFichier]) REFERENCES [LOG_EDI_IMPORT_FICHIER] ([Id]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261127151922_ModifyNomFichier', N'7.0.20');
GO

COMMIT;
GO

