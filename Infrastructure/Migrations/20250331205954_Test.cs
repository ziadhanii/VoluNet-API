using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IdentityVerification_Volunteers_VolunteerId",
                table: "IdentityVerification");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IdentityVerification",
                table: "IdentityVerification");

            migrationBuilder.DropIndex(
                name: "IX_IdentityVerification_VolunteerId",
                table: "IdentityVerification");

            migrationBuilder.RenameTable(
                name: "IdentityVerification",
                newName: "IdentityVerifications");

            migrationBuilder.AddColumn<string>(
                name: "VolunteerId1",
                table: "IdentityVerifications",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_IdentityVerifications",
                table: "IdentityVerifications",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityVerifications_VolunteerId",
                table: "IdentityVerifications",
                column: "VolunteerId");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityVerifications_VolunteerId1",
                table: "IdentityVerifications",
                column: "VolunteerId1",
                unique: true,
                filter: "[VolunteerId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityVerifications_Volunteers_VolunteerId",
                table: "IdentityVerifications",
                column: "VolunteerId",
                principalTable: "Volunteers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityVerifications_Volunteers_VolunteerId1",
                table: "IdentityVerifications",
                column: "VolunteerId1",
                principalTable: "Volunteers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IdentityVerifications_Volunteers_VolunteerId",
                table: "IdentityVerifications");

            migrationBuilder.DropForeignKey(
                name: "FK_IdentityVerifications_Volunteers_VolunteerId1",
                table: "IdentityVerifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IdentityVerifications",
                table: "IdentityVerifications");

            migrationBuilder.DropIndex(
                name: "IX_IdentityVerifications_VolunteerId",
                table: "IdentityVerifications");

            migrationBuilder.DropIndex(
                name: "IX_IdentityVerifications_VolunteerId1",
                table: "IdentityVerifications");

            migrationBuilder.DropColumn(
                name: "VolunteerId1",
                table: "IdentityVerifications");

            migrationBuilder.RenameTable(
                name: "IdentityVerifications",
                newName: "IdentityVerification");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IdentityVerification",
                table: "IdentityVerification",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_IdentityVerification_VolunteerId",
                table: "IdentityVerification",
                column: "VolunteerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_IdentityVerification_Volunteers_VolunteerId",
                table: "IdentityVerification",
                column: "VolunteerId",
                principalTable: "Volunteers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
