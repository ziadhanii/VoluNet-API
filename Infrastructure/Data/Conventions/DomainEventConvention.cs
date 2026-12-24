namespace Infrastructure.Data.Conventions;

public static class DomainEventConvention
{
    public static void Apply(ModelBuilder builder)
    {
        var entityTypes = builder.Model.GetEntityTypes()
            .Select(entityType => entityType.ClrType)
            .Where(clrType => typeof(IHasDomainEvents).IsAssignableFrom(clrType))
            .ToList();

        foreach (var clrType in entityTypes)
            builder.Entity(clrType).Ignore(nameof(IHasDomainEvents.DomainEvents));
    }
}
