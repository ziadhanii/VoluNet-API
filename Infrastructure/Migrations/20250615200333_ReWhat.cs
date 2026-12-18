using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    
    public partial class ReWhat : Migration
    {
        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WhatsAppGroupId",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "WhatsAppGroupInviteLink",
                table: "VolunteersInOpportunities");
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WhatsAppGroupId",
                table: "VolunteersInOpportunities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppGroupInviteLink",
                table: "VolunteersInOpportunities",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
