BEGIN TRANSACTION;
GO

CREATE TABLE [EDI_SUIVI_FICHIER] (
    [Id] int NOT NULL IDENTITY,
    [IdExecution] uniqueidentifier NOT NULL,
    [DateAnalyse] datetime2 NOT NULL,
    [Ett] nvarchar(max) NULL,
    [CheminActif] bit NULL,
    [NomFichier] nvarchar(max) NOT NULL,
    [NombreDossiersAf] int NOT NULL,
    [NombreDossiersPro] int NOT NULL,
    [NombreDossiersImportes] int NOT NULL,
    [IndFichierTraite] bit NOT NULL,
    [TailleFichier] bigint NULL,
    [DateModificationFichier] datetime2 NULL,
    [IndErreurLecture] bit NOT NULL,
    [MessageErreur] nvarchar(max) NULL,
    CONSTRAINT [PK_EDI_SUIVI_FICHIER] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261127102958_AddSuiviFichier', N'7.0.20');
GO

COMMIT;
GO

