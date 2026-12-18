using Infrastructure.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace API.Health;

/// <summary>
/// Says whether the database can be reached, which is the one dependency the API
/// cannot work without. Written by hand so it needs no extra package.
/// </summary>
public class DatabaseHealthCheck(Taw3nyContext context) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext healthCheckContext, CancellationToken cancellationToken = default)
    {
        try
        {
            return await context.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("The database is reachable.")
                : HealthCheckResult.Unhealthy("The database refused the connection.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("The database could not be reached.", exception);
        }
    }
}
