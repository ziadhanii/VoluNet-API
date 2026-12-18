using Infrastructure.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

using Infrastructure.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;
namespace API.Health;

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
