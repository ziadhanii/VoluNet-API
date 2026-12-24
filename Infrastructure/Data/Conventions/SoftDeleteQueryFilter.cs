namespace Infrastructure.Data.Conventions;

public static class SoftDeleteQueryFilter
{
    public static void Apply(ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (entityType.BaseType is not null || !typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
                continue;

            var parameter = Expression.Parameter(entityType.ClrType, "entity");
            var deleted = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
            var filter = Expression.Lambda(Expression.Equal(deleted, Expression.Constant(false)), parameter);

            builder.Entity(entityType.ClrType).HasQueryFilter(filter);
        }
    }
}
