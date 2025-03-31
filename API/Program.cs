using Core.Entities.Auth;
using Core.Interfaces.Services;
using DotnetGeminiSDK;
using Infrastructure.Services;

namespace API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSignalR();

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddDbContext<VoluNetContext>(options => options.UseSqlServer(connectionString));

        // Identity Configuration
        builder.Services.AddIdentity<Account, IdentityRole>(options =>
            {
                options.Password.RequiredUniqueChars = 0;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequiredLength = 6;
                options.Tokens.ProviderMap.Add("Default",
                    new TokenProviderDescriptor(typeof(DataProtectorTokenProvider<Account>)));
            })
            .AddEntityFrameworkStores<VoluNetContext>()
            .AddDefaultTokenProviders();

        builder.Services.AddIdentityCore<Volunteer>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<VoluNetContext>()
            .AddDefaultTokenProviders();

        builder.Services.AddIdentityCore<Charity>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<VoluNetContext>()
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
                        new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"])),
                    ClockSkew = TimeSpan.Zero
                };
            });
        builder.Services.AddHttpClient();
        builder.Services.AddHttpContextAccessor();

        // Authentication with Google and Facebook
        builder.Services.AddAuthentication()
            .AddGoogle(options =>
            {
                options.ClientId = builder.Configuration["Authentication:Google:ClientId"];
                options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
                options.Scope.Add("profile");
                options.Scope.Add("email");
                options.SaveTokens = true;
            })
            .AddFacebook(options =>
            {
                options.AppId = builder.Configuration["Authentication:Facebook:AppId"];
                options.AppSecret = builder.Configuration["Authentication:Facebook:AppSecret"];
            }).AddTwitter(twitterOptions =>
            {
                twitterOptions.ConsumerKey = builder.Configuration["Authentication:Twitter:ConsumerKey"];
                twitterOptions.ConsumerSecret = builder.Configuration["Authentication:Twitter:ConsumerSecret"];
            });

        builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
        builder.Services.Configure<OtpSettings>(builder.Configuration.GetSection("OTPSettings"));

        builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
            ConnectionMultiplexer.Connect(builder.Configuration.GetSection("RedisSettings:ConnectionString").Value));

        builder.Services.AddSingleton<IOTPService, OtpService>();
        builder.Services.AddSingleton<ICacheService, CacheService>();


        builder.Services.AddScoped<IPictureService, PictureService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<INotificationService, NotificationService>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<IAttendanceService, AttendanceService>();
        builder.Services.AddScoped<IQRCodeService, QRCodeService>();
        // builder.Services.AddScoped<IPostService, PostService>();
        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
        builder.Services.AddScoped<IIdentityVerificationService, IdentityVerificationService>();
        
        
        builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowReactApp", policy =>
            {
                //WithOrigins(builder.Configuration["Cors:AllowReactApp"].Split(',')) 
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        // Controllers and Swagger Configuration
        builder.Services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
        builder.Services.AddGeminiClient(config => { config.ApiKey = "AIzaSyDNO3-xhg4L4jTjM5r9gDFUFmJxZ71kl-4";  });
        builder.Services.AddEndpointsApiExplorer();


        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc(SwaggerDocsConstant.Volunteer, new OpenApiInfo 
            {
                Title = "Volunteer API", Version = "v1" ,
                Description = "API for Volunteer functionalities",
                Contact = new OpenApiContact
                {
                    Name = "VoluNet Team",
                    Email = "ziadhani64@gmail.com",
                    Url = new Uri("https://www.linkedin.com/in/ziad-hani")
                }
            });
            c.SwaggerDoc(SwaggerDocsConstant.Charity, new OpenApiInfo
            {
                Title = "Charity API", Version = "v1" , Description = "API for Charity functionalities",
                Contact = new OpenApiContact
                {
                    Name = "VoluNet Team",
                    Email = "ziadhani64@gmail.com",
                    Url = new Uri("https://www.linkedin.com/in/ziad-hani")
                }
            });
            
            c.SwaggerDoc(SwaggerDocsConstant.Admin, new OpenApiInfo
            {
                Title = "Admin API", Version = "v1" , Description = "API for Admin functionalities",
                Contact = new OpenApiContact
                {
                    Name = "VoluNet Team",
                    Email = "ziadhani64@gmail.com",
                    Url = new Uri("https://www.linkedin.com/in/ziad-hani")
                }
            });
            
            c.OperationFilter<MultipleGroupOperationFilter>();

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
                    .Where(p => p.Value.Errors.Count > 0)
                    .SelectMany(p => p.Value.Errors)
                    .Select(x => x.ErrorMessage)
                    .ToArray();

                var validationErrorResponse = new ApiValidationErrorResponse
                {
                    Errors = errors
                };

                return new BadRequestObjectResult(validationErrorResponse);
            };
        });

        var app = builder.Build();

        app.MapHub<NotificationHub>("/notificationHub");

        // Database Migration and Seeding
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var dbContext = services.GetRequiredService<VoluNetContext>();
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<Account>>();
        var userManagerCharity = services.GetRequiredService<UserManager<Charity>>();
        try
        {
            await dbContext.Database.MigrateAsync();
            await VoluNetContextSeed.SeedRolesAsync(roleManager);
            await VoluNetContextSeed.SeedDataAsync(dbContext, userManagerCharity);
            await VoluNetContextSeed.SeedDailyTasksData(dbContext);
            await VoluNetContextSeed.SeedOpportunitiesAsync(dbContext);
            await VoluNetContextSeed.SeedAdminAsync(userManager, roleManager);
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
        
        
        app.UseStatusCodePagesWithReExecute("/errors/{0}");
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseCors("AllowReactApp");
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}