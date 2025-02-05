namespace API.Helpers.Swagger;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class SwaggerGroupsAttribute : Attribute
{
    public string[] GroupNames { get; }

    public SwaggerGroupsAttribute(params string[] groupNames)
    {
        GroupNames = groupNames;
    }
}
