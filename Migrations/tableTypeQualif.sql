BEGIN TRANSACTION;
GO

DROP TABLE [TranscoSiretStart];
GO

CREATE TABLE [TRANSCODAGE_TYPEQUALIFICATION] (
    [Id] int NOT NULL IDENTITY,
    [IdEnum] int NULL,
    [LibelleEnum] varchar(80) NULL,
    [IdTT] int NULL,
    [LibelleTT] varchar(80) NULL,
    CONSTRAINT [PK_TRANSCODAGE_TYPEQUALIFICATION] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260604160820_AddTypeQualification', N'7.0.20');
GO

COMMIT;
GO

