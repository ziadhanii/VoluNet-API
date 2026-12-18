using System.Text;
using Core.Caching;
using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Caching;

[AttributeUsage(AttributeTargets.Method)]
public class CacheAttribute(CacheResource resource, int timeToLiveSeconds) : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

        var cacheKey = BuildKey(resource, context.HttpContext.Request);

        var cachedResponse = await cacheService.GetAsync<string>(cacheKey);

        if (!string.IsNullOrEmpty(cachedResponse))
        {
            context.Result = new ContentResult
            {
                Content = cachedResponse,
                ContentType = "application/json",
                StatusCode = 200
            };

            return;
        }

        var executedContext = await next();

        if (executedContext.Result is OkObjectResult { Value: not null } okObjectResult)
        {
            await cacheService.SetAsync(cacheKey, okObjectResult.Value,
                TimeSpan.FromSeconds(timeToLiveSeconds));
        }
    }

    private static string BuildKey(CacheResource resource, HttpRequest request)
    {
        var parts = new List<string> { request.Path.ToString().ToLowerInvariant() };

        parts.AddRange(request.Query
            .OrderBy(query => query.Key, StringComparer.Ordinal)
            .Select(query => $"{query.Key.ToLowerInvariant()}-{query.Value}"));

        return CacheKeys.For(resource, parts.ToArray());
    }
}
