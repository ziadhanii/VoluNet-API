using Microsoft.EntityFrameworkCore.Design;

using Microsoft.EntityFrameworkCore.Design;
namespace Infrastructure.Data;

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
