using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AuditColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "VolunteersInOpportunities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "VolunteersInOpportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "VolunteersInOpportunities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "VolunteersInOpportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Volunteers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Volunteers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Volunteers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "VolunteerRewards",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "VolunteerRewards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "VolunteerRewards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "VolunteerRewards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "VolunteerInCharities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "VolunteerInCharities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "VolunteerInCharities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "VolunteerInCharities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "VolunteerDailyTasks",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "VolunteerDailyTasks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "VolunteerDailyTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "VolunteerDailyTasks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "security",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "security",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "security",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "security",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Rewards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Rewards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Rewards",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Opportunities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Notifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "DailyTask",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "DailyTask",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "DailyTask",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "DailyTask",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Charities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Charities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Charities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Charities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Attendances",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Attendances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Attendances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "Attendances",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "VolunteerRewards");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VolunteerRewards");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "VolunteerRewards");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VolunteerRewards");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "VolunteerInCharities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VolunteerInCharities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "VolunteerInCharities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VolunteerInCharities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "VolunteerDailyTasks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "VolunteerDailyTasks");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "VolunteerDailyTasks");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "VolunteerDailyTasks");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "DailyTask");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "DailyTask");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "DailyTask");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "DailyTask");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "Attendances");
        }
    }
}
