using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SoftDeleteVolunteersAndCharities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VolunteersInOpportunities_VolunteerId_OpportunityId",
                table: "VolunteersInOpportunities");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Volunteers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Volunteers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Charities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Charities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_VolunteersInOpportunities_VolunteerId_OpportunityId",
                table: "VolunteersInOpportunities",
                columns: new[] { "VolunteerId", "OpportunityId" },
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VolunteersInOpportunities_VolunteerId_OpportunityId",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Volunteers");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Charities");

            migrationBuilder.CreateIndex(
                name: "IX_VolunteersInOpportunities_VolunteerId_OpportunityId",
                table: "VolunteersInOpportunities",
                columns: new[] { "VolunteerId", "OpportunityId" },
                unique: true);
        }
    }
}
