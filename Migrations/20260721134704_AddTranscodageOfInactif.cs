using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    /// <inheritdoc />
    public partial class AddTranscodageOfInactif : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {           
            migrationBuilder.CreateTable(
                name: "TRANSCODAGE_OF_INACTIF",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfInactif = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OfRemplacement = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TRANSCODAGE_OF_INACTIF", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TRANSCODAGE_OF_INACTIF");           
        }
    }
}
