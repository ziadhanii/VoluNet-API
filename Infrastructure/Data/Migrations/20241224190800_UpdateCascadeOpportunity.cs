using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCascadeOpportunity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerOpportunities_Opportunities_OpportunityId",
                table: "VolunteerOpportunities");

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerOpportunities_Opportunities_OpportunityId",
                table: "VolunteerOpportunities",
                column: "OpportunityId",
                principalTable: "Opportunities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerOpportunities_Opportunities_OpportunityId",
                table: "VolunteerOpportunities");

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerOpportunities_Opportunities_OpportunityId",
                table: "VolunteerOpportunities",
                column: "OpportunityId",
                principalTable: "Opportunities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
