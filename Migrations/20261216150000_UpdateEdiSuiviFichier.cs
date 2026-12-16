using EDIImportSOR.Model.Contexts.EdiImport;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations;

[DbContext(typeof(ImportEdiContext))]
[Migration("20261216150000_UpdateEdiSuiviFichier")]
public partial class UpdateEdiSuiviFichier : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            WITH SuiviFichierClasse AS
            (
                SELECT Id,
                       ROW_NUMBER() OVER (
                           PARTITION BY IdImportFichier
                           ORDER BY DateAnalyse DESC, Id DESC) AS NumeroLigne
                FROM EDI_SUIVI_FICHIER
            )
            DELETE FROM SuiviFichierClasse
            WHERE NumeroLigne > 1;
            """);

        migrationBuilder.DropColumn(
            name: "Ett",
            table: "EDI_SUIVI_FICHIER");

        migrationBuilder.DropColumn(
            name: "CheminActif",
            table: "EDI_SUIVI_FICHIER");

        migrationBuilder.DropColumn(
            name: "NombreDossiersImportes",
            table: "EDI_SUIVI_FICHIER");

        migrationBuilder.RenameColumn(
            name: "IndFichierTraite",
            table: "EDI_SUIVI_FICHIER",
            newName: "IndFichierImporte");

        migrationBuilder.DropIndex(
            name: "IX_EDI_SUIVI_FICHIER_IdImportFichier",
            table: "EDI_SUIVI_FICHIER");

        migrationBuilder.CreateIndex(
            name: "IX_EDI_SUIVI_FICHIER_IdImportFichier",
            table: "EDI_SUIVI_FICHIER",
            column: "IdImportFichier",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_EDI_SUIVI_FICHIER_IdImportFichier",
            table: "EDI_SUIVI_FICHIER");

        migrationBuilder.RenameColumn(
            name: "IndFichierImporte",
            table: "EDI_SUIVI_FICHIER",
            newName: "IndFichierTraite");

        migrationBuilder.AddColumn<string>(
            name: "Ett",
            table: "EDI_SUIVI_FICHIER",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "CheminActif",
            table: "EDI_SUIVI_FICHIER",
            type: "bit",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "NombreDossiersImportes",
            table: "EDI_SUIVI_FICHIER",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateIndex(
            name: "IX_EDI_SUIVI_FICHIER_IdImportFichier",
            table: "EDI_SUIVI_FICHIER",
            column: "IdImportFichier");
    }
}
