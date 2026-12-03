using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    public partial class AddCheminSftpToLogEdiImportFichier : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdCheminSftp",
                table: "LOG_EDI_IMPORT_FICHIER",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LOG_EDI_IMPORT_FICHIER_IdCheminSftp",
                table: "LOG_EDI_IMPORT_FICHIER",
                column: "IdCheminSftp");

            migrationBuilder.AddForeignKey(
                name: "FK_LOG_EDI_IMPORT_FICHIER_CHEMIN_SFTP_IdCheminSftp",
                table: "LOG_EDI_IMPORT_FICHIER",
                column: "IdCheminSftp",
                principalTable: "CHEMIN_SFTP",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LOG_EDI_IMPORT_FICHIER_CHEMIN_SFTP_IdCheminSftp",
                table: "LOG_EDI_IMPORT_FICHIER");

            migrationBuilder.DropIndex(
                name: "IX_LOG_EDI_IMPORT_FICHIER_IdCheminSftp",
                table: "LOG_EDI_IMPORT_FICHIER");

            migrationBuilder.DropColumn(
                name: "IdCheminSftp",
                table: "LOG_EDI_IMPORT_FICHIER");
        }
    }
}
