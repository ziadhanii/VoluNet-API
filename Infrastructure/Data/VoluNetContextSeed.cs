using Core;
using Core.Entities;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using System.Text.Json;
using System.IO;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Infrastructure.Data;

public static class VoluNetContextSeed
{
    public static async Task SeedDataAsync(VoluNetContext context)
    {
        try
        {
            if (!context.VolunteerOpportunities.Any())
            {
                if (!context.VolunteerOpportunities.Any())
                {
                    var VolunteerOpportunityData =
                        await File.ReadAllTextAsync("../Infrastructure/Data/DataSeed/VolunteerOpportunity.json");
                    var VolunteerOpportunity =
                        JsonSerializer.Deserialize<List<VolunteerOpportunity>>(VolunteerOpportunityData);

                    if (VolunteerOpportunity != null && VolunteerOpportunity.Count > 0)
                    {
                        await context.VolunteerOpportunities.AddRangeAsync(VolunteerOpportunity);
                        await context.SaveChangesAsync();
                    }
                }
                else
                {
                    Console.WriteLine("VolunteerOpportunity.json file not found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while seeding the database: {ex.Message}");
        }
    }

    public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        var roles = new List<string> { Roles.Admin, Roles.Volunteer, Roles.Charity };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    public static async Task SeedAdminAsync(UserManager<Account> userManager, RoleManager<IdentityRole> roleManager)
    {
        const string adminEmail = "admin@gmail.com";
        const string adminPassword = "Admin@123";

        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new Account
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Admin User",
                Description = "I am the admin of the platform.",
                PhoneNumber = "1234567890",
                PictureImageUrl = "https://example.com/admin.png",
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
}