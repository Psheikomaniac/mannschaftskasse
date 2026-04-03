using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mannschaftskasse.Migrations
{
    /// <inheritdoc />
    public partial class AddPlayerReminder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastReminderDate",
                table: "Players",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastReminderChannel",
                table: "Players",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastReminderDate",
                table: "Players");

            migrationBuilder.DropColumn(
                name: "LastReminderChannel",
                table: "Players");
        }
    }
}
