using Swashbuckle.AspNetCore.SwaggerGen;

namespace API.Helpers.Swagger;

public class MultipleGroupOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var groupAttribute = context.MethodInfo
            .GetCustomAttributes(typeof(SwaggerGroupsAttribute), false)
            .FirstOrDefault() as SwaggerGroupsAttribute;

        if (groupAttribute != null)
        {
            context.ApiDescription.GroupName = string.Join(",", groupAttribute.GroupNames);
        }
    }
}
