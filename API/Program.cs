using API.Identity;
using API.Filters;
using Microsoft.AspNetCore.SignalR;
using FluentValidation;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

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

// Identity Configuration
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

// JWT Authentication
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
                // Browsers cannot set an Authorization header on a WebSocket handshake,
                // so SignalR passes the token in the query string instead.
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
builder.Services.AddHealthChecks()
    .AddCheck<API.Health.DatabaseHealthCheck>("database");

builder.Services.AddHttpContextAccessor();

builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
builder.Services.Configure<OtpSettings>(builder.Configuration.GetSection("OTPSettings"));

builder.Services.AddMemoryCache();

builder.Services.AddSingleton<IOTPService, OtpService>();
builder.Services.AddSingleton<ICacheService, CacheService>();


builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<INotificationDispatcher, NotificationDispatcher>();
builder.Services.AddSingleton<IRealTimeNotifier, SignalRRealTimeNotifier>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IAttendanceQrService, AttendanceQrService>();
builder.Services.AddScoped<IAdminService, AdminService>();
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

// Controllers and Swagger Configuration
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddGeminiClient(config => { config.ApiKey = "AIzaSyDNO3-xhg4L4jTjM5r9gDFUFmJxZ71kl-4"; });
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


    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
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

// API Behavior Configuration for Invalid Model State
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

// Liveness and readiness in one place: the process is up and the database answers.
app.MapHealthChecks("/health");

// Database Migration and Seeding
using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
var dbContext = services.GetRequiredService<Taw3nyContext>();
var loggerFactory = services.GetRequiredService<ILoggerFactory>();
var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
var userManager = services.GetRequiredService<UserManager<AppUser>>();
try
{
    await dbContext.Database.MigrateAsync();
    await Taw3nyContextSeed.SeedRolesAsync(roleManager);
    await Taw3nyContextSeed.SeedDataAsync(dbContext, userManager);
    await Taw3nyContextSeed.SeedDailyTasksData(dbContext);
    await Taw3nyContextSeed.SeedOpportunitiesAsync(dbContext);
    await Taw3nyContextSeed.SeedAdminAsync(userManager, roleManager);
}
catch (Exception e)
{
    var logger = loggerFactory.CreateLogger<Program>();
    logger.LogError(e, "An error occurred while migrating the database.");
    throw;
}

// Middleware Configuration
app.UseMiddleware<ExceptionMiddleware>();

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