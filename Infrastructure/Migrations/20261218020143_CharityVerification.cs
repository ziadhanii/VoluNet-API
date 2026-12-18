using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CharityVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "VerificationDecidedAt",
                table: "Charities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationDocumentUrl",
                table: "Charities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationReason",
                table: "Charities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VerificationStatus",
                table: "Charities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerificationSubmittedAt",
                table: "Charities",
                type: "datetime2",
                nullable: true);

            // Charities that are already publishing were treated as legitimate
            // before this rule existed, so they start approved instead of being
            // locked out of their own opportunities.
            migrationBuilder.Sql(@"UPDATE [Charities]
SET [VerificationStatus] = 2
WHERE [VerificationStatus] = 0
  AND EXISTS (SELECT 1 FROM [Opportunities] o WHERE o.[CharityId] = [Charities].[Id]);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerificationDecidedAt",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "VerificationDocumentUrl",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "VerificationReason",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "VerificationStatus",
                table: "Charities");

            migrationBuilder.DropColumn(
                name: "VerificationSubmittedAt",
                table: "Charities");
        }
    }
}
