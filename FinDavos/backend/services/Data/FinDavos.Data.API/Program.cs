using FinDavos.Data.API.Middleware;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Application.Mappings;
using FinDavos.Data.Application.Services;
using FinDavos.Data.Application.Services.TransformEngine;
using FinDavos.Data.Domain.Interfaces;
using FinDavos.Data.Infrastructure.Persistence;
using FinDavos.Data.Infrastructure.Repositories;
using FinDavos.Data.Infrastructure.Storage;
using FinDavos.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .WriteTo.Console());

builder.Services.AddDbContext<DataDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DataDb")));

builder.Services.AddScoped<IDatasetRepository, DatasetRepository>();
builder.Services.AddScoped<ITransformationRepository, TransformationRepository>();
builder.Services.AddScoped<IDatasetParser, CsvExcelDatasetParser>();
builder.Services.AddSingleton<IFileStorageService>(_ =>
    new LocalFileStorageService(builder.Configuration["Storage:RootPath"]));
builder.Services.AddScoped<IDatasetService, DatasetService>();

builder.Services.AddSingleton<ITransformationOperator, PivotOperator>();
builder.Services.AddSingleton<ITransformationOperator, UnpivotOperator>();
builder.Services.AddSingleton<ITransformationOperator, GroupOperator>();
builder.Services.AddSingleton<ITransformationOperator, RankOperator>();
builder.Services.AddSingleton<ITransformationOperator, FilterOperator>();
builder.Services.AddSingleton<ITransformationOperator, SortOperator>();
builder.Services.AddSingleton<ITransformationOperator, AggregateOperator>();
builder.Services.AddSingleton<ITransformationOperator, MultiJoinOperator>();
builder.Services.AddSingleton<ITransformationOperator, CalculatedColumnOperator>();
builder.Services.AddSingleton<ITransformationOperator, DataMappingOperator>();
builder.Services.AddScoped<ITransformationEngine, TransformationEngine>();
builder.Services.AddScoped<ITransformationService, TransformationService>();

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<DataMappingProfile>());

builder.Services.AddFinDavosSecurity(builder.Configuration, builder.Environment);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataDbContext>();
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

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
