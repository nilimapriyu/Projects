using FinDavos.Identity.API.HealthChecks;
using FinDavos.Identity.API.Middleware;
using FinDavos.Identity.Application.Interfaces;
using FinDavos.Identity.Application.Mappings;
using FinDavos.Identity.Application.Services;
using FinDavos.Identity.Application.Validators;
using FinDavos.Identity.Domain.Interfaces;
using FinDavos.Identity.Infrastructure.Persistence;
using FinDavos.Identity.Infrastructure.Repositories;
using FinDavos.Shared.Security;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .WriteTo.Console());

var identityDbConnectionString = builder.Configuration.GetConnectionString("IdentityDb");
if (string.IsNullOrWhiteSpace(identityDbConnectionString))
{
    throw new InvalidOperationException("ConnectionStrings:IdentityDb must be configured.");
}

builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseSqlServer(identityDbConnectionString));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IUserAccessGrantRepository, UserAccessGrantRepository>();
builder.Services.AddScoped<IIdentityService, IdentityService>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<IdentityMappingProfile>());
builder.Services.AddValidatorsFromAssemblyContaining<UpdateProfileDtoValidator>();

builder.Services.AddFinDavosSecurity(builder.Configuration, builder.Environment);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services
    .AddHealthChecks()
    .AddCheck<IdentityDatabaseHealthCheck>("identity-database", tags: ["ready"]);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    await db.Database.MigrateAsync();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});
app.MapControllers();

app.Run();
