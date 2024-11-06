using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVolunteerOpportunityEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VolunteerOpportunities",
                table: "VolunteerOpportunities");

            migrationBuilder.DropColumn(
                name: "OpportunityId",
                table: "VolunteerOpportunities");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "VolunteerOpportunities",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VolunteerOpportunities",
                table: "VolunteerOpportunities",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_VolunteerOpportunities",
                table: "VolunteerOpportunities");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "VolunteerOpportunities");

            migrationBuilder.AddColumn<string>(
                name: "OpportunityId",
                table: "VolunteerOpportunities",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_VolunteerOpportunities",
                table: "VolunteerOpportunities",
                column: "OpportunityId");
        }
    }
}
