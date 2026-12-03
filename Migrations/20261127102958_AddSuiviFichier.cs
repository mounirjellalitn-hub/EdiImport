using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    /// <inheritdoc />
    public partial class AddSuiviFichier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EDI_SUIVI_FICHIER",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdExecution = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateAnalyse = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ett = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheminActif = table.Column<bool>(type: "bit", nullable: true),
                    NomFichier = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreDossiersAf = table.Column<int>(type: "int", nullable: false),
                    NombreDossiersPro = table.Column<int>(type: "int", nullable: false),
                    NombreDossiersImportes = table.Column<int>(type: "int", nullable: false),
                    IndFichierTraite = table.Column<bool>(type: "bit", nullable: false),
                    TailleFichier = table.Column<long>(type: "bigint", nullable: true),
                    DateModificationFichier = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IndErreurLecture = table.Column<bool>(type: "bit", nullable: false),
                    MessageErreur = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDI_SUIVI_FICHIER", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EDI_SUIVI_FICHIER");
        }
    }
}
