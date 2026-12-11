using FinDavos.Reporting.API.Middleware;
using FinDavos.Reporting.API.Services;
using FinDavos.Reporting.Application.Interfaces;
using FinDavos.Reporting.Application.Mappings;
using FinDavos.Reporting.Application.Services;
using FinDavos.Reporting.Application.Validators;
using FinDavos.Reporting.Domain.Interfaces;
using FinDavos.Reporting.Infrastructure.Clients;
using FinDavos.Reporting.Infrastructure.Export;
using FinDavos.Reporting.Infrastructure.Persistence;
using FinDavos.Reporting.Infrastructure.Repositories;
using FinDavos.Shared.Security;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .WriteTo.Console());

builder.Services.AddDbContext<ReportingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ReportingDb")));

builder.Services.AddScoped<IFolderRepository, FolderRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IHospitalRecordsRepository, HospitalRecordsRepository>();
builder.Services.AddScoped<IFolderService, FolderService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IHospitalRecordsService, HospitalRecordsService>();
builder.Services.AddSingleton<IReportExportService, ReportExportService>();
builder.Services.AddHostedService<ScheduledReportBackgroundService>();

builder.Services.AddHttpClient<IDataServiceClient, DataServiceClient>(client =>
{
    var baseUrl = builder.Configuration["Services:DataServiceUrl"] ?? "http://localhost:5103";
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<ReportingMappingProfile>());
builder.Services.AddValidatorsFromAssemblyContaining<CreateFolderDtoValidator>();

builder.Services.AddFinDavosSecurity(builder.Configuration, builder.Environment);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
    await db.Database.MigrateAsync();

    var hospitalService = scope.ServiceProvider.GetRequiredService<IHospitalRecordsService>();
    await hospitalService.SeedSampleHospitalDataAsync();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
