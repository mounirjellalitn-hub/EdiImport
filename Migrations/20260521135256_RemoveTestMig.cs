using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EDIImportSOR.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTestMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TestMig",
                table: "TranscoSiretStart");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TestMig",
                table: "TranscoSiretStart",
                type: "varchar(20)",
                maxLength: 20,
                nullable: true);
        }
    }
}
