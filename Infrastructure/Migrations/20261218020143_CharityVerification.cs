using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    
    public partial class CharityVerification : Migration
    {
        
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

            
            
            
            migrationBuilder.Sql(@"UPDATE [Charities]
SET [VerificationStatus] = 2
WHERE [VerificationStatus] = 0
  AND EXISTS (SELECT 1 FROM [Opportunities] o WHERE o.[CharityId] = [Charities].[Id]);");
        }

        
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
