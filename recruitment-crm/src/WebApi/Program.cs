using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RecruitmentCrm.Application.Common;
using RecruitmentCrm.Application.Services;
using RecruitmentCrm.Infrastructure.Data;
using RecruitmentCrm.Infrastructure.Services;
using RecruitmentCrm.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Configuration (SQL Server / SQLite)
var sqlConnectionString = builder.Configuration.GetConnectionString("SqlServerConnection");
var sqliteConnectionString = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=recruitment_crm.db";

builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    if (!string.IsNullOrEmpty(sqlConnectionString) && !sqlConnectionString.Contains("YOUR_SERVER"))
    {
        options.UseSqlServer(sqlConnectionString);
    }
    else
    {
        // Out-of-the-box portable SQLite engine with full relational capabilities
        options.UseSqlite(sqliteConnectionString);
    }
});

// 2. Dependency Injection
builder.Services.AddScoped<ICurrentTenantService, CurrentTenantService>();
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<ICandidateMatchingService, CandidateMatchingService>();
builder.Services.AddScoped<IResumeParsingService, ResumeParsingService>();
builder.Services.AddScoped<IResumeOptimizerService, ResumeOptimizerService>();
builder.Services.AddScoped<IRecruiterCopilotService, RecruiterCopilotService>();

// 3. JWT Bearer Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "MultiCountryRecruitmentCrmSecretJwtKey2026!SecureKeyMustBeLongEnough";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "RecruitmentCrmApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "RecruitmentCrmApp";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// 4. CORS Policy for Angular Frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.SetIsOriginAllowed(origin => true)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 5. Swagger / OpenAPI Documentation
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Multi-Country Recruitment CRM API",
        Version = "v1",
        Description = "Enterprise multi-country recruitment workflow API with candidate matching engine, multi-tenant isolation, and recruiter copilot."
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer"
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
});

var app = builder.Build();

// 6. Database Initialization & Seeding
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    await DbInitializer.InitializeAsync(context, hasher);
}

// 7. HTTP Request Pipeline
if (app.Environment.IsDevelopment() || true)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Recruitment CRM API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowAngularApp");

app.UseAuthentication();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
