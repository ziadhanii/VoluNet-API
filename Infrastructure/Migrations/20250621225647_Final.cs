using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    
    public partial class Final : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WhatsAppGroupId",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "WhatsAppGroupInviteLink",
                table: "Opportunities");
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WhatsAppGroupId",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppGroupInviteLink",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
