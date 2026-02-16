using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesktopApp.Migrations
{
    /// <inheritdoc />
    public partial class AddEcnRequestInfoFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateNeeded",
                table: "EcnRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LaborCode",
                table: "EcnRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Project",
                table: "EcnRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateNeeded",
                table: "DevRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LaborCode",
                table: "DevRequests",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Project",
                table: "DevRequests",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateNeeded",
                table: "EcnRequests");

            migrationBuilder.DropColumn(
                name: "LaborCode",
                table: "EcnRequests");

            migrationBuilder.DropColumn(
                name: "Project",
                table: "EcnRequests");

            migrationBuilder.DropColumn(
                name: "DateNeeded",
                table: "DevRequests");

            migrationBuilder.DropColumn(
                name: "LaborCode",
                table: "DevRequests");

            migrationBuilder.DropColumn(
                name: "Project",
                table: "DevRequests");
        }
    }
}
