using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    /// <inheritdoc />
    public partial class AddIdIndividuEtablissement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdIndividuAdhEtablissement",
                table: "EDI_STAGIAIRE",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdIndividuAdhEtablissement",
                table: "EDI_STAGIAIRE");
        }
    }
}
