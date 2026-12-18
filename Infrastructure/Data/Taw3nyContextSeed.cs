using Bogus;
using Core.Enums;

namespace Infrastructure.Data;

public static class Taw3nyContextSeed
{
    private static readonly AppUser ResalaUser = new()
    {
        Id = "6c1f0b0e-0000-4000-8000-000000000001",
        FullName = "رسالة",
        Email = "resala@resala.org",
        NormalizedEmail = "RESALA@RESALA.ORG",
        UserName = "resala",
        NormalizedUserName = "RESALA",
        Description = "جمعية خيرية تهدف إلى مساعدة المحتاجين في جميع أنحاء مصر",
        PhoneNumber = "01012345678",
        PictureUrl = "https://example.com/resala.png",
        Address = "شارع التحرير - القاهرة",
        HasAcceptedTerms = true
    };

    private static readonly Charity Charity1 = new()
    {
        Id = ResalaUser.Id,
        User = ResalaUser,
        FacebookLink = "https://www.facebook.com/resala.org",
        RegistrationNumber = "1234567890",
        InstagramLink = "https://www.instagram.com/resala.org",
        WebsiteUrl = "https://www.resala.org"
    };

    private static readonly AppUser MisrElKheirUser = new()
    {
        Id = "6c1f0b0e-0000-4000-8000-000000000002",
        FullName = "مصر الخير",
        Email = "misrelkheir@misrelkheir.org",
        NormalizedEmail = "MISRELKHEIR@MISRELKHEIR.ORG",
        UserName = "misrelkheir",
        NormalizedUserName = "MISRELKHEIR",
        PhoneNumber = "01198765432",
        Description = "مؤسسة تعمل على توفير التعليم والصحة والمساعدات الإنسانية",
        PictureUrl = "https://example.com/misrelkheir.png",
        Address = "القاهرة - مدينة نصر",
        HasAcceptedTerms = true
    };

    private static readonly Charity Charity2 = new()
    {
        Id = MisrElKheirUser.Id,
        User = MisrElKheirUser,
        FacebookLink = "https://www.facebook.com/MisrElKheir.Org/",
        RegistrationNumber = "222004",
        InstagramLink = "https://www.instagram.com/misrelkheirorg/",
        WebsiteUrl = "https://mekeg.org/ar"
    };

    #region Seed Data

    public static async Task SeedDataAsync(Taw3nyContext context, UserManager<AppUser> userManager)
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

    private static async Task SeedCharitiesAsync(UserManager<AppUser> userManager)
    {
        var charities = new[] { ResalaUser, MisrElKheirUser };

        foreach (var charityUser in charities)
        {
            var result = await userManager.CreateAsync(charityUser, "123456");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(charityUser, Roles.Charity);
            }
        }
    }

    #endregion

    #region Seed Daily Tasks

    public static async Task SeedDailyTasksData(Taw3nyContext context)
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
            .RuleFor(t => t.PictureUrl, f => f.Image.PicsumUrl());

        return faker.Generate(100);
    }

    #endregion

    #region Seed Opportunities

    public static async Task SeedOpportunitiesAsync(Taw3nyContext context)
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

    public static async Task SeedAdminAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        const string adminEmail = "admin@taw3ny.com";
        const string adminPassword = "Admin@2024";

        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new AppUser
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