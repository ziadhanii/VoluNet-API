using Scalar.AspNetCore;

namespace API.Extensions;

public static class OpenApiExtensions
{
    public static IServiceCollection AddOpenApiDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(SwaggerDocsConstant.Volunteer, Document("Volunteer API", "API for Volunteer functionalities"));
            options.SwaggerDoc(SwaggerDocsConstant.Charity, Document("Charity API", "API for Charity functionalities"));
            options.SwaggerDoc(SwaggerDocsConstant.Admin, Document("Admin API", "API for Admin functionalities"));

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter JWT token."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            options.EnableAnnotations();
        });

        return services;
    }

    public static WebApplication UseOpenApiDocumentation(this WebApplication app)
    {
        app.UseSwagger();

        app.MapScalarApiReference(options => options
            .WithTitle("Taw3ny API")
            .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json")
            .AddDocument(SwaggerDocsConstant.Charity, "Charity API V1")
            .AddDocument(SwaggerDocsConstant.Volunteer, "Volunteer API V1")
            .AddDocument(SwaggerDocsConstant.Admin, "Admin API V1"));

        return app;
    }

    private static OpenApiInfo Document(string title, string description) => new()
    {
        Title = title,
        Version = "v1",
        Description = description,
        Contact = new OpenApiContact
        {
            Name = "Taw3ny Team",
            Email = "ziadhani64@gmail.com",
            Url = new Uri("https://www.linkedin.com/in/ziad-hani")
        }
    };
}
