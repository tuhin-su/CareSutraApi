using System.Text;
using BabyQueen.Infrastructure;
using BabyQueen.CAL;
using BabyQueen.CAL.Interfaces;
using BabyQueen.BAL;
using BabyQueen.BAL.Interfaces;
using BabyQueen.DAL;
using BabyQueen.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuration (Industrial Pattern: IOptions)
builder.Services.Configure<BabyQueenSettings>(builder.Configuration);
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

// 2. Add Infrastructure Services
builder.Services.AddLogging(options => options.AddConsole());
builder.Services.AddSignalR(options =>
{
    options.AddFilter<BabyQueenHubFilter>();
});
builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "BabyQueen_";
});

// 3. Add Persistence Layer (DAL)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, PostgresUserRepository>();
builder.Services.AddScoped<ICacheService, RedisCacheService>();

// 4. Add Application Layer (BAL)
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPermissionService, PermissionService>();

// 5. Configure JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(secretKey)
    };

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/ws", System.StringComparison.OrdinalIgnoreCase))
            {
                context.Token = accessToken;
            }
            return Task.CompletedTask;
        }
    };
});

// 6. Core convention-based handler registration
builder.Services.AddHandlers();

var app = builder.Build();

// 7. Global Resilience Pipeline
app.UseMiddleware<GlobalExceptionHandler>();

// 8. Industrial DB Initialization (Auto-Migration)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // For Production: db.Database.Migrate();
    // For this context: EnsureCreated is kept but logic is prepared for Migration transitions.
    db.Database.EnsureCreated(); 
}

app.UseHttpsRedirection();
app.UseAuthentication(); 
app.UseAuthorization();

// 9. Core convention-based handler mapping
app.MapHandlers();

app.Run();
