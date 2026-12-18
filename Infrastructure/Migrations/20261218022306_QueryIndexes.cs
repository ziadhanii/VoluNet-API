using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class QueryIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Attendances_OpportunityId",
                table: "Attendances");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Opportunities",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_Category_StartDate",
                table: "Opportunities",
                columns: new[] { "Category", "StartDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Opportunities_EndDate",
                table: "Opportunities",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ReceiverId_IsRead",
                table: "Notifications",
                columns: new[] { "ReceiverId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_OpportunityId_VerificationStatus",
                table: "Attendances",
                columns: new[] { "OpportunityId", "VerificationStatus" });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_VolunteerId",
                table: "Attendances",
                column: "VolunteerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Opportunities_Category_StartDate",
                table: "Opportunities");

            migrationBuilder.DropIndex(
                name: "IX_Opportunities_EndDate",
                table: "Opportunities");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ReceiverId_IsRead",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_OpportunityId_VerificationStatus",
                table: "Attendances");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_VolunteerId",
                table: "Attendances");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Opportunities",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_OpportunityId",
                table: "Attendances",
                column: "OpportunityId");
        }
    }
}
