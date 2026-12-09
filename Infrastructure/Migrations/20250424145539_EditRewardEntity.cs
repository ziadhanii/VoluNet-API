using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditRewardEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "Reward");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Reward");

            migrationBuilder.DropColumn(
                name: "IsBadge",
                table: "Reward");

            migrationBuilder.DropColumn(
                name: "IsDigitalCertificate",
                table: "Reward");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "Reward",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Reward",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsBadge",
                table: "Reward",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDigitalCertificate",
                table: "Reward",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
