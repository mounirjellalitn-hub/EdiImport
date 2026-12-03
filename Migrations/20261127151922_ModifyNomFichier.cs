using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    /// <inheritdoc />
    public partial class ModifyNomFichier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NomFichier",
                table: "EDI_SUIVI_FICHIER");

            migrationBuilder.DropColumn(
                name: "NomFichier",
                table: "EDI_DOSSIER");

            migrationBuilder.AddColumn<int>(
                name: "IdImportFichier",
                table: "EDI_SUIVI_FICHIER",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdImportFichier",
                table: "EDI_DOSSIER",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EDI_SUIVI_FICHIER_IdImportFichier",
                table: "EDI_SUIVI_FICHIER",
                column: "IdImportFichier");

            migrationBuilder.CreateIndex(
                name: "IX_EDI_DOSSIER_IdImportFichier",
                table: "EDI_DOSSIER",
                column: "IdImportFichier");

            migrationBuilder.AddForeignKey(
                name: "FK_EDI_DOSSIER_LOG_EDI_IMPORT_FICHIER_IdImportFichier",
                table: "EDI_DOSSIER",
                column: "IdImportFichier",
                principalTable: "LOG_EDI_IMPORT_FICHIER",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EDI_SUIVI_FICHIER_LOG_EDI_IMPORT_FICHIER_IdImportFichier",
                table: "EDI_SUIVI_FICHIER",
                column: "IdImportFichier",
                principalTable: "LOG_EDI_IMPORT_FICHIER",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDI_DOSSIER_LOG_EDI_IMPORT_FICHIER_IdImportFichier",
                table: "EDI_DOSSIER");

            migrationBuilder.DropForeignKey(
                name: "FK_EDI_SUIVI_FICHIER_LOG_EDI_IMPORT_FICHIER_IdImportFichier",
                table: "EDI_SUIVI_FICHIER");

            migrationBuilder.DropIndex(
                name: "IX_EDI_SUIVI_FICHIER_IdImportFichier",
                table: "EDI_SUIVI_FICHIER");

            migrationBuilder.DropIndex(
                name: "IX_EDI_DOSSIER_IdImportFichier",
                table: "EDI_DOSSIER");

            migrationBuilder.DropColumn(
                name: "IdImportFichier",
                table: "EDI_SUIVI_FICHIER");

            migrationBuilder.DropColumn(
                name: "IdImportFichier",
                table: "EDI_DOSSIER");

            migrationBuilder.AddColumn<string>(
                name: "NomFichier",
                table: "EDI_SUIVI_FICHIER",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NomFichier",
                table: "EDI_DOSSIER",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);
        }
    }
}
