QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging();

builder.Services
    .AddPersistence(builder.Configuration)
    .AddIdentityAndAuthentication(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddMapping()
    .AddValidation()
    .AddApiControllers()
    .AddRealTime()
    .AddOpenApiDocumentation();

var app = builder.Build();

await app.InitializeDatabaseAsync();

app.UseApiPipeline();

app.Run();
