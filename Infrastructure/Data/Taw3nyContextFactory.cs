using System.Text.Json;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data;

public class Taw3nyContextFactory : IDesignTimeDbContextFactory<Taw3nyContext>
{
    private const string EnvironmentVariable = "ConnectionStrings__DefaultConnection";

    public Taw3nyContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable(EnvironmentVariable)
                               ?? FromAppSettings()
                               ?? throw new InvalidOperationException(
                                   $"No connection string. Set {EnvironmentVariable} or run from the repository root so API/appsettings.json can be read.");

        var options = new DbContextOptionsBuilder<Taw3nyContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new Taw3nyContext(options);
    }

    private static string? FromAppSettings()
    {
        foreach (var candidate in Candidates())
        {
            if (!File.Exists(candidate))
                continue;

            using var document = JsonDocument.Parse(File.ReadAllText(candidate));

            if (document.RootElement.TryGetProperty("ConnectionStrings", out var section) &&
                section.TryGetProperty("DefaultConnection", out var value))
                return value.GetString();
        }

        return null;
    }

    private static IEnumerable<string> Candidates()
    {
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

        while (directory is not null)
        {
            yield return Path.Combine(directory.FullName, "API", "appsettings.json");
            yield return Path.Combine(directory.FullName, "appsettings.json");
            directory = directory.Parent;
        }
    }
}
