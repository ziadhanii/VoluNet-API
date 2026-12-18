using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AttendanceVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmedAt",
                table: "Attendances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ConfirmedHours",
                table: "Attendances",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OpportunityId",
                table: "Attendances",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "Attendances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VerificationStatus",
                table: "Attendances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_OpportunityId",
                table: "Attendances",
                column: "OpportunityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_Opportunities_OpportunityId",
                table: "Attendances",
                column: "OpportunityId",
                principalTable: "Opportunities",
                principalColumn: "Id");

            // Attendance recorded before this change was accepted as it stood, so
            // the existing rows start as confirmed rather than pending.
            migrationBuilder.Sql("UPDATE [Attendances] SET [VerificationStatus] = 1 WHERE [VerificationStatus] = 0;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_Opportunities_OpportunityId",
                table: "Attendances");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_OpportunityId",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "ConfirmedAt",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "ConfirmedHours",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "OpportunityId",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "VerificationStatus",
                table: "Attendances");
        }
    }
}
