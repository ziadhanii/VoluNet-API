using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    
    public partial class EditIdentityVerificationEntitiy : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                table: "IdentityVerifications");

            migrationBuilder.RenameColumn(
                name: "IdentityDocumentUrl",
                table: "IdentityVerifications",
                newName: "PictureUrl");
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PictureUrl",
                table: "IdentityVerifications",
                newName: "IdentityDocumentUrl");

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                table: "IdentityVerifications",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
