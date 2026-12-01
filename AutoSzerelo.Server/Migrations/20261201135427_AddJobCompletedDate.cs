using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoSzerelo.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddJobCompletedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "Jobs",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "Jobs");
        }
    }
}
