using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mannschaftskasse.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Players",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Players");
        }
    }
}
