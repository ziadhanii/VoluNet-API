using Bogus;
using Core.Constants;

namespace Infrastructure.Data;

public static class VoluNetContextSeed
{
    private static readonly Charity Charity1 = new Charity
    {
        FullName = "رسالة",
        Email = "resala@resala.org",
        NormalizedEmail = "resala@resala.org".ToUpper(),
        UserName = "resala@resala.org".Split('@')[0],
        NormalizedUserName = "resala@resala.org".Split('@')[0].ToUpper(),
        Description = "جمعية خيرية تهدف إلى مساعدة المحتاجين في جميع أنحاء مصر",
        PhoneNumber = "01012345678",
        PictureUrl = "https://example.com/resala.png",
        Address = "شارع التحرير - القاهرة",
        FacebookLink = "https://www.facebook.com/resala.org",
        RegistrationNumber = "1234567890",
        InstagramLink = "https://www.instagram.com/resala.org",
        WebsiteUrl = "https://www.resala.org",
        HasAcceptedTerms = true
    };

    private static readonly Charity Charity2 = new Charity
    {
        FullName = "مصر الخير",
        Email = "misrelkheir@misrelkheir.org",
        NormalizedEmail = "misrelkheir@misrelkheir.org".ToUpper(),
        UserName = "misrelkheir@misrelkheir.org".Split('@')[0],
        NormalizedUserName = "misrelkheir@misrelkheir.org".Split('@')[0].ToUpper(),
        PhoneNumber = "01198765432",
        Description = "مؤسسة تعمل على توفير التعليم والصحة والمساعدات الإنسانية",
        PictureUrl = "https://example.com/misrelkheir.png",
        Address = "القاهرة - مدينة نصر",
        FacebookLink = "https://www.facebook.com/MisrElKheir.Org/",
        RegistrationNumber = "222004",
        InstagramLink = "https://www.instagram.com/misrelkheirorg/",
        WebsiteUrl = "https://mekeg.org/ar",
        HasAcceptedTerms = true
    };

    #region Seed Data

    public static async Task SeedDataAsync(VoluNetContext context, UserManager<Charity> userManager)
    {
        if (!context.Charities.Any())
        {
            context.Charities.AddRange(Charity1, Charity2);

            if (userManager != null)
            {
                await SeedCharitiesAsync(userManager);
            }

            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedCharitiesAsync(UserManager<Charity> userManager)
    {
        var charities = new[] { Charity1, Charity2 };

        foreach (var charity in charities)
        {
            var result = await userManager.CreateAsync(charity, "123456");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(charity, Roles.Charity);
            }
        }
    }

    #endregion

    #region Seed Daily Tasks

    public static async Task SeedDailyTasksData(VoluNetContext context)
    {
        if (await context.DailyTasks.AnyAsync()) return;

        var tasks = GenerateFakeDailyTasks();
        await context.DailyTasks.AddRangeAsync(tasks);
        await context.SaveChangesAsync();
    }

    private static List<DailyTask> GenerateFakeDailyTasks()
    {
        var faker = new Faker<DailyTask>()
            .RuleFor(t => t.Title, f => f.Lorem.Sentence(3))
            .RuleFor(t => t.Description, f => f.Lorem.Paragraph())
            .RuleFor(t => t.Hours, f => f.Random.Int(1, 8))
            .RuleFor(t => t.Instructions, f => f.Lorem.Sentence(5))
            .RuleFor(t => t.Benefits, f => f.Lorem.Sentence(3))
            .RuleFor(t => t.Location, f => f.Address.FullAddress())
            .RuleFor(t => t.PictureUrl, f => f.Image.PicsumUrl())
            .RuleFor(t => t.IsCompleted, _ => false)
            .RuleFor(t => t.VolunteerId, _ => null);

        return faker.Generate(100);
    }

    #endregion

    #region Seed Opportunities

    public static async Task SeedOpportunitiesAsync(VoluNetContext context)
    {
        if (await context.Opportunities.AnyAsync()) return;

        var charities = await context.Charities.ToListAsync();
        if (charities.Count == 0) return;

        var opportunities = GenerateFakeOpportunities(charities);
        await context.Opportunities.AddRangeAsync(opportunities);
        await context.SaveChangesAsync();
    }

    private static List<Opportunity> GenerateFakeOpportunities(List<Charity> charities)
    {
        var faker = new Faker<Opportunity>()
            .RuleFor(o => o.CharityId, f => f.PickRandom(charities).Id)
            .RuleFor(o => o.Title, f => f.Lorem.Sentence(3))
            .RuleFor(o => o.Description, f => f.Lorem.Paragraph())
            .RuleFor(o => o.Location, f => f.Address.City())
            .RuleFor(o => o.StartDate, f => DateOnly.FromDateTime(f.Date.Future(1)))
            .RuleFor(o => o.EndDate, (f, o) => DateOnly.FromDateTime(f.Date.Between(
                o.StartDate.ToDateTime(TimeOnly.MinValue),
                o.StartDate.ToDateTime(TimeOnly.MinValue).AddDays(30))))
            .RuleFor(o => o.Requirements, f => f.Lorem.Sentence(5))
            .RuleFor(o => o.PictureUrl, f => f.Image.PicsumUrl())
            .RuleFor(o => o.Category, f => f.PickRandom<CategoryTypeEnum>())
            .RuleFor(o => o.MaxVolunteers, f => f.Random.Int(5, 50))
            .RuleFor(o => o.TotalHours, f => f.Random.Int(10, 100))
            .RuleFor(o => o.CreatedAt, _ => DateTime.Now);

        return faker.Generate(50);
    }

    #endregion

    #region Seed Roles

    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new[] { Roles.Admin, Roles.Volunteer, Roles.Charity };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    #endregion

    #region Seed Admin

    public static async Task SeedAdminAsync(UserManager<Account> userManager, RoleManager<IdentityRole> roleManager)
    {
        const string adminEmail = "admin@volunet.com";
        const string adminPassword = "Admin@2024";

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new Account
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "مدير النظام",
                Description = "المسؤول عن إدارة المنصة",
                PhoneNumber = "01234567890",
                PictureUrl = "https://example.com/admin.png",
                HasAcceptedTerms = true
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, Roles.Admin);
            }
            else
            {
                Console.WriteLine(
                    $"Failed to create admin user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }
    }

    #endregion
}