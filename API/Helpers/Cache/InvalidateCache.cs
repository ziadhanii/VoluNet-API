using Microsoft.AspNetCore.Mvc.Filters;

namespace API.Helpers.Cache;

[AttributeUsage(AttributeTargets.Method)]
public class InvalidateCacheAttribute : Attribute, IAsyncActionFilter
{
    private readonly string _pattern;

    public InvalidateCacheAttribute(string pattern)
    {
        _pattern = pattern;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var resultContext = await next();

        if (resultContext.Exception == null || resultContext.ExceptionHandled)
        {
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            var datePattern = $"{_pattern}_{DateTime.UtcNow.Date:yyyyMMdd}";
            await cacheService.RemoveCacheByPattern(datePattern);
        }
    }
}