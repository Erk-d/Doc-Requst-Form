using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DesktopApp.Migrations
{
    /// <inheritdoc />
    public partial class AccessImportFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "DescriptionOfChange",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AdditionalTaskNotes",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedTo",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CopyToOriginator",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateCompleted",
                table: "Requests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EcnNumber",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAeroOemGroup",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsComplete",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSpecialsGroup",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsStandardsGroup",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Project",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ShipDate",
                table: "Requests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StatusNotes",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdditionalTaskNotes",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "AssignedTo",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "CopyToOriginator",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "DateCompleted",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "EcnNumber",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "IsAeroOemGroup",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "IsComplete",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "IsSpecialsGroup",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "IsStandardsGroup",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "Project",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "ShipDate",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "StatusNotes",
                table: "Requests");

            migrationBuilder.AlterColumn<string>(
                name: "DescriptionOfChange",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
