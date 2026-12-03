using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    /// <inheritdoc />
    public partial class AddTypeQualification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TranscoSiretStart");

            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_TYPEQUALIFICATION",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEnum = table.Column<int>(type: "int", nullable: true),
                    LibelleEnum = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true),
                    IdTT = table.Column<int>(type: "int", nullable: true),
                    LibelleTT = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_TYPEQUALIFICATION", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TRANSCODAGE_TYPEQUALIFICATION");

            migrationBuilder.CreateTable(
                name: "TranscoSiretStart",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AncienSiret = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    NouveauSiret = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TranscoSiretStart", x => x.Id);
                });
        }
    }
}
