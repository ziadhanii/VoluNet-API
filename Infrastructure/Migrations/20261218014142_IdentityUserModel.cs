using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IdentityUserModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Charities_Accounts_Id",
                table: "Charities");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_Accounts_AccountId",
                schema: "security",
                table: "RefreshTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerReward_Reward_RewardId",
                table: "VolunteerReward");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerReward_Volunteers_VolunteerId",
                table: "VolunteerReward");

            migrationBuilder.DropForeignKey(
                name: "FK_Volunteers_Accounts_Id",
                table: "Volunteers");




            migrationBuilder.DropIndex(
                name: "IX_Attendances_VolunteerId",
                table: "Attendances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VolunteerReward",
                table: "VolunteerReward");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reward",
                table: "Reward");


            migrationBuilder.RenameTable(
                name: "VolunteerReward",
                newName: "VolunteerRewards");

            migrationBuilder.RenameTable(
                name: "Reward",
                newName: "Rewards");

            migrationBuilder.RenameColumn(
                name: "AccountId",
                schema: "security",
                table: "RefreshTokens",
                newName: "AppUserId");

            migrationBuilder.RenameIndex(
                name: "IX_VolunteerReward_VolunteerId",
                table: "VolunteerRewards",
                newName: "IX_VolunteerRewards_VolunteerId");

            migrationBuilder.RenameIndex(
                name: "IX_VolunteerReward_RewardId",
                table: "VolunteerRewards",
                newName: "IX_VolunteerRewards_RewardId");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "VolunteersInOpportunities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VolunteersInOpportunities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "VolunteerInCharities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VolunteerInCharities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "VolunteerDailyTasks",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VolunteerDailyTasks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "security",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedUserName",
                schema: "security",
                table: "Users",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedEmail",
                schema: "security",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "security",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "security",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "security",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "security",
                table: "Users",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                schema: "security",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "HasAcceptedTerms",
                schema: "security",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                schema: "security",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PictureUrl",
                schema: "security",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Opportunities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Opportunities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Notifications",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SenderPictureUrl",
                table: "Notifications",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SenderName",
                table: "Notifications",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReceiverName",
                table: "Notifications",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReceiverId",
                table: "Notifications",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Notifications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Notifications",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "DailyTask",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "DailyTask",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Attendances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Attendances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "VolunteerRewards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "VolunteerRewards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "PictureUrl",
                table: "Rewards",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Rewards",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Rewards",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Rewards",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Rewards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_VolunteerRewards",
                table: "VolunteerRewards",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Rewards",
                table: "Rewards",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ReceiverId",
                table: "Notifications",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_VolunteerId_CharityId",
                table: "Attendances",
                columns: new[] { "VolunteerId", "CharityId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Charities_Users_Id",
                table: "Charities",
                column: "Id",
                principalSchema: "security",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_Users_AppUserId",
                schema: "security",
                table: "RefreshTokens",
                column: "AppUserId",
                principalSchema: "security",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerRewards_Rewards_RewardId",
                table: "VolunteerRewards",
                column: "RewardId",
                principalTable: "Rewards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerRewards_Volunteers_VolunteerId",
                table: "VolunteerRewards",
                column: "VolunteerId",
                principalTable: "Volunteers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Volunteers_Users_Id",
                table: "Volunteers",
                column: "Id",
                principalSchema: "security",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            // The account columns move onto the user row. Every account row has a
            // user row with the same key (the two used to be one record), so the
            // copy joins on that key and no account loses its name, picture or
            // contact details.
            migrationBuilder.Sql(@"
UPDATE u
SET u.FullName = a.FullName,
    u.PictureUrl = a.PictureUrl,
    u.Description = a.Description,
    u.Address = a.Address,
    u.HasAcceptedTerms = a.HasAcceptedTerms
FROM [security].[Users] AS u
INNER JOIN [security].[Accounts] AS a ON a.Id = u.Id;");

            migrationBuilder.DropTable(
                name: "Accounts",
                schema: "security");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The account table comes back with the values the user rows are still
            // holding, so the reverse of this migration keeps the data too.
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[security].[Accounts]', N'U') IS NULL
BEGIN
    CREATE TABLE [security].[Accounts] (
        [Id] nvarchar(450) NOT NULL,
        [Address] nvarchar(100) NULL,
        [Description] nvarchar(500) NULL,
        [FullName] nvarchar(100) NOT NULL,
        [HasAcceptedTerms] bit NOT NULL,
        [PictureUrl] nvarchar(max) NULL,
        CONSTRAINT [PK_Accounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Accounts_Users_Id] FOREIGN KEY ([Id]) REFERENCES [security].[Users] ([Id]) ON DELETE CASCADE
    );

    INSERT INTO [security].[Accounts] ([Id], [Address], [Description], [FullName], [HasAcceptedTerms], [PictureUrl])
    SELECT [Id], [Address], [Description], [FullName], [HasAcceptedTerms], [PictureUrl] FROM [security].[Users];
END");

            migrationBuilder.DropForeignKey(
                name: "FK_Charities_Users_Id",
                table: "Charities");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_Users_AppUserId",
                schema: "security",
                table: "RefreshTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerRewards_Rewards_RewardId",
                table: "VolunteerRewards");

            migrationBuilder.DropForeignKey(
                name: "FK_VolunteerRewards_Volunteers_VolunteerId",
                table: "VolunteerRewards");

            migrationBuilder.DropForeignKey(
                name: "FK_Volunteers_Users_Id",
                table: "Volunteers");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_ReceiverId",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Attendances_VolunteerId_CharityId",
                table: "Attendances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_VolunteerRewards",
                table: "VolunteerRewards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Rewards",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VolunteersInOpportunities");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "VolunteerInCharities");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VolunteerInCharities");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "VolunteerDailyTasks");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VolunteerDailyTasks");

            migrationBuilder.DropColumn(
                name: "Address",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FullName",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "HasAcceptedTerms",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PictureUrl",
                schema: "security",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Opportunities");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "DailyTask");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "DailyTask");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "VolunteerRewards");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "VolunteerRewards");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Rewards");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Rewards");

            migrationBuilder.RenameTable(
                name: "VolunteerRewards",
                newName: "VolunteerReward");

            migrationBuilder.RenameTable(
                name: "Rewards",
                newName: "Reward");

            migrationBuilder.RenameColumn(
                name: "AppUserId",
                schema: "security",
                table: "RefreshTokens",
                newName: "AccountId");

            migrationBuilder.RenameIndex(
                name: "IX_VolunteerRewards_VolunteerId",
                table: "VolunteerReward",
                newName: "IX_VolunteerReward_VolunteerId");

            migrationBuilder.RenameIndex(
                name: "IX_VolunteerRewards_RewardId",
                table: "VolunteerReward",
                newName: "IX_VolunteerReward_RewardId");


            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "security",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedUserName",
                schema: "security",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NormalizedEmail",
                schema: "security",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                schema: "security",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SenderPictureUrl",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SenderName",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReceiverName",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ReceiverId",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PictureUrl",
                table: "Reward",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Reward",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Reward",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddPrimaryKey(
                name: "PK_VolunteerReward",
                table: "VolunteerReward",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reward",
                table: "Reward",
                column: "Id");









            migrationBuilder.CreateIndex(
                name: "IX_Attendances_VolunteerId",
                table: "Attendances",
                column: "VolunteerId");











            migrationBuilder.AddForeignKey(
                name: "FK_Charities_Accounts_Id",
                table: "Charities",
                column: "Id",
                principalSchema: "security",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_Accounts_AccountId",
                schema: "security",
                table: "RefreshTokens",
                column: "AccountId",
                principalSchema: "security",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerReward_Reward_RewardId",
                table: "VolunteerReward",
                column: "RewardId",
                principalTable: "Reward",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VolunteerReward_Volunteers_VolunteerId",
                table: "VolunteerReward",
                column: "VolunteerId",
                principalTable: "Volunteers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Volunteers_Accounts_Id",
                table: "Volunteers",
                column: "Id",
                principalSchema: "security",
                principalTable: "Accounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
