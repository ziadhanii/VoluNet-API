using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <summary>
    /// Images used to be stored as a bare file name and turned into a URL when a
    /// response was mapped. The full path is now stored, so this rewrites the rows
    /// that already exist. The prefix is the baseUrl in appsettings.json today
    /// (https://wezaa.runasp.net) plus the images folder; a deployment with a
    /// different baseUrl runs the same five UPDATE statements with its own value.
    /// Values that already look absolute are left alone, so the script can run
    /// twice without doubling the prefix.
    /// </summary>
    public partial class StoreFullImagePaths : Migration
    {
        private const string Prefix = "https://wezaa.runasp.net/assets/images/profiles/";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            PrefixRelativeValues(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            StripPrefix(migrationBuilder);
        }

        private static void PrefixRelativeValues(MigrationBuilder migrationBuilder)
        {
            foreach (var target in Targets)
            {
                migrationBuilder.Sql($@"
UPDATE {target.Table}
SET [{target.Column}] = N'{Prefix}' + [{target.Column}]
WHERE [{target.Column}] IS NOT NULL
  AND [{target.Column}] <> N''
  AND [{target.Column}] NOT LIKE N'http%'
  AND [{target.Column}] NOT LIKE N'/assets/images/profiles/%';");
            }
        }

        private static void StripPrefix(MigrationBuilder migrationBuilder)
        {
            foreach (var target in Targets)
            {
                migrationBuilder.Sql($@"
UPDATE {target.Table}
SET [{target.Column}] = REPLACE([{target.Column}], N'{Prefix}', N'')
WHERE [{target.Column}] LIKE N'{Prefix}%';");
            }
        }

        private static readonly (string Table, string Column)[] Targets =
        {
            ("[security].[Users]", "PictureUrl"),
            ("[Opportunities]", "PictureUrl"),
            ("[DailyTask]", "PictureUrl"),
            ("[Rewards]", "PictureUrl"),
            ("[Notifications]", "SenderPictureUrl")
        };
    }
}
