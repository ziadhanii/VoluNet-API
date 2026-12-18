using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    
    
    
    
    
    
    
    
    
    public partial class StoreFullImagePaths : Migration
    {
        private const string Prefix = "https://wezaa.runasp.net/assets/images/profiles/";

        
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            PrefixRelativeValues(migrationBuilder);
        }

        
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
