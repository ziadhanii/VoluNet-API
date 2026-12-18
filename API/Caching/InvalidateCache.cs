using Core.Caching;
using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Caching;

/// <summary>
/// Drops every cached entry for a resource after the action succeeded. Placed on
/// the actions that change the resource, so the cache cannot outlive the data.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class InvalidateCacheAttribute(CacheResource resource) : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executedContext = await next();

        if (executedContext.Exception is not null && !executedContext.ExceptionHandled)
            return;

        var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
        await cacheService.RemoveByPrefixAsync(CacheKeys.Prefix(resource));
    }
}
