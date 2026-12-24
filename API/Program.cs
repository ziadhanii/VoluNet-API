using StackExchange.Redis;
using Serilog;
using Infrastructure.Data.Seed;
using API.Middleware;
using API.Identity;
using API.Filters;
using Scalar.AspNetCore;

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
});
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddHealthChecks()
    .AddCheck<API.Health.DatabaseHealthCheck>("database");

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<AuditingSaveChangesInterceptor>();

builder.Services.AddDbContext<Taw3nyContext>((serviceProvider, options) => options
    .UseSqlServer(connectionString)
    .AddInterceptors(serviceProvider.GetRequiredService<AuditingSaveChangesInterceptor>()));

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredUniqueChars = 0;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequiredLength = 6;
        options.Tokens.ProviderMap.Add("Default",
            new TokenProviderDescriptor(typeof(DataProtectorTokenProvider<AppUser>)));
    })
    .AddEntityFrameworkStores<Taw3nyContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JWT"));
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(o =>
    {
        o.RequireHttpsMetadata = false;
        o.SaveToken = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidAudience = builder.Configuration["JWT:Audience"],
            IssuerSigningKey =
                new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"] ?? string.Empty)),
            ClockSkew = TimeSpan.Zero
        };
        o.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                
                
                var accessToken = context.Request.Query["access_token"];

                if (!string.IsNullOrEmpty(accessToken) &&
                    context.HttpContext.Request.Path.StartsWithSegments("/hubs/notification"))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddSingleton<IUserIdProvider, UidUserIdProvider>();

builder.Services.AddHttpClient();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<OtpSettings>(builder.Configuration.GetSection("OTPSettings"));

builder.Services.AddMemoryCache();

var redisConnection = builder.Configuration["RedisSettings:ConnectionString"]
                        ?? builder.Configuration["Redis:Configuration"];
if (string.IsNullOrWhiteSpace(redisConnection))
{
    builder.Services.AddSingleton<IOtpStore, InMemoryOtpStore>();
}
else
{
    builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
    {
        var options = ConfigurationOptions.Parse(redisConnection);
        options.AbortOnConnectFail = false;

        return ConnectionMultiplexer.Connect(options);
    });
    builder.Services.AddSingleton<IOtpStore, RedisOtpStore>();
}

builder.Services.AddSingleton<IOTPService, OtpService>();
builder.Services.AddSingleton<ICacheService, CacheService>();

builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IEmailTransport, SmtpEmailTransport>();
builder.Services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<INotificationDispatcher, NotificationDispatcher>();
builder.Services.AddSingleton<IRealTimeNotifier, SignalRRealTimeNotifier>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAccountDeletionService, AccountDeletionService>();
builder.Services.AddScoped<IAttendanceCheckInService, AttendanceCheckInService>();
builder.Services.AddScoped<IAttendanceVerificationService, AttendanceVerificationService>();
builder.Services.AddScoped<IAttendanceRecordService, AttendanceRecordService>();
builder.Services.AddScoped<IAttendanceQrService, AttendanceQrService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IVolunteerHoursCalculator, ConfirmedHoursCalculator>();
builder.Services.AddScoped<ICertificateService, CertificateService>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddScoped<IQRCodeService, QrCodeService>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IRewardService, RewardService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IVolunteerHoursService, VolunteerHoursService>();
builder.Services.AddScoped<IEnumService, EnumService>();
builder.Services.AddScoped<IChatbotService, ChatbotService>();
builder.Services.AddScoped<IDailyTaskService, DailyTaskService>();
builder.Services.AddScoped<ICharityService, CharityService>();
builder.Services.AddScoped<IOpportunityService, OpportunityService>();
builder.Services.AddScoped<IVolunteerService, VolunteerService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IVolunteerApplicationService, VolunteerApplicationService>();

var typeAdapterConfig = TypeAdapterConfig.GlobalSettings;
MappingConfig.Configure(typeAdapterConfig);
builder.Services.AddSingleton(typeAdapterConfig);
builder.Services.AddScoped<IMapper, ServiceMapper>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddGeminiClient(config =>
{
    config.ApiKey = builder.Configuration["Chatbot:GeminiApiKey"] ?? string.Empty;
});
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(SwaggerDocsConstant.Volunteer, new OpenApiInfo
    {
        Title = "Volunteer API",
        Version = "v1",
        Description = "API for Volunteer functionalities",
        Contact = new OpenApiContact
        {
            Name = "Taw3ny Team",
            Email = "ziadhani64@gmail.com",
            Url = new Uri("https://www.linkedin.com/in/ziad-hani")
        }
    });
    c.SwaggerDoc(SwaggerDocsConstant.Charity, new OpenApiInfo
    {
        Title = "Charity API",
        Version = "v1",
        Description = "API for Charity functionalities",
        Contact = new OpenApiContact
        {
            Name = "Taw3ny Team",
            Email = "ziadhani64@gmail.com",
            Url = new Uri("https://www.linkedin.com/in/ziad-hani")
        }
    });

    c.SwaggerDoc(SwaggerDocsConstant.Admin, new OpenApiInfo
    {
        Title = "Admin API",
        Version = "v1",
        Description = "API for Admin functionalities",
        Contact = new OpenApiContact
        {
            Name = "Taw3ny Team",
            Email = "ziadhani64@gmail.com",
            Url = new Uri("https://www.linkedin.com/in/ziad-hani")
        }
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token."
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
    c.EnableAnnotations();
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = actionContext =>
    {
        var errors = actionContext.ModelState
            .Where(p => p.Value?.Errors.Count > 0)
            .ToDictionary(
                p => p.Key,
                p => p.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        return new BadRequestObjectResult(new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Validation Failed"
        });
    };
});

var app = builder.Build();

app.MapHub<NotificationHub>("/hubs/notification").RequireAuthorization();

app.MapHealthChecks("/health");

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var dbContext = services.GetRequiredService<Taw3nyContext>();
var loggerFactory = services.GetRequiredService<ILoggerFactory>();
var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
var userManager = services.GetRequiredService<UserManager<AppUser>>();
try
{
    await dbContext.Database.MigrateAsync();

    var seedEnabled = app.Configuration.GetValue("SeedData", app.Environment.IsDevelopment());
    if (seedEnabled)
        await DatabaseSeeder.SeedAsync(dbContext, userManager, roleManager, app.Configuration,
            loggerFactory.CreateLogger(nameof(DatabaseSeeder)));
}
catch (Exception e)
{
    var logger = loggerFactory.CreateLogger<Program>();
    logger.LogError(e, "An error occurred while migrating the database.");
    throw;
}

app.UseSerilogRequestLogging(options =>
{
    options.MessageTemplate =
        "{RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0} ms";
});

app.UseExceptionHandler();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/charity/swagger.json", "Charity API V1");
    c.SwaggerEndpoint("/swagger/volunteer/swagger.json", "Volunteer API V1");
    c.SwaggerEndpoint("/swagger/admin/swagger.json", "Admin API V1");

    c.RoutePrefix = string.Empty;
    c.DisplayRequestDuration();
});

app.MapScalarApiReference(options =>
{
    options.WithTitle("Taw3ny API")
        .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json")
        .AddDocument("charity", "Charity API V1")
        .AddDocument("volunteer", "Volunteer API V1")
        .AddDocument("admin", "Admin API V1");
});

app.UseStatusCodePagesWithReExecute("/errors/{0}");
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();