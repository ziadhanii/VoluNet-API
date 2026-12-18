using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Data;

/// <summary>
/// Lets the EF tools build the model without starting the API, which needs a
/// Redis connection and a live SQL Server to come up. The connection string here
/// is never opened; it only satisfies the options the context is built with.
/// </summary>
public class Taw3nyContextFactory : IDesignTimeDbContextFactory<Taw3nyContext>
{
    public Taw3nyContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<Taw3nyContext>()
            .UseSqlServer("Server=(localdb)\\design-time;Database=Taw3ny;Trusted_Connection=True")
            .Options;

        return new Taw3nyContext(options);
    }
}
