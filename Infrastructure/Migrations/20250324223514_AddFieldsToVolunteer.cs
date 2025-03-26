using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFieldsToVolunteer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvailableVolunteeringHours",
                table: "Volunteers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateOfBirth",
                table: "Volunteers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Education",
                table: "Volunteers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FacebookProfile",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "Volunteers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Governorate",
                table: "Volunteers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HoursForDailyTasks",
                table: "Volunteers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HoursForOpportunities",
                table: "Volunteers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Interests",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Skills",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalYearsOfExperienceInVolunteering",
                table: "Volunteers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppNumber",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableVolunteeringHours",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Bio",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Education",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "FacebookProfile",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Governorate",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "HoursForDailyTasks",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "HoursForOpportunities",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Interests",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "Skills",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "TotalYearsOfExperienceInVolunteering",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "WhatsAppNumber",
                table: "Volunteers");
        }
    }
}
