using FinDavos.AI.API.Middleware;
using FinDavos.AI.Application.Interfaces;
using FinDavos.AI.Application.Services;
using FinDavos.AI.Domain.Interfaces;
using FinDavos.AI.Infrastructure.Persistence;
using FinDavos.AI.Infrastructure.Repositories;
using FinDavos.AI.Infrastructure.Services;
using FinDavos.Shared.Security;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .WriteTo.Console());

builder.Services.AddDbContext<AIDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AIDb")));

builder.Services.AddScoped<IAIConversationRepository, AIConversationRepository>();
builder.Services.AddHttpClient<IOpenAIClientService, OpenAIClientService>();
builder.Services.AddHttpClient<IAuthorizedDataContextClient, AuthorizedDataContextClient>(client =>
{
    var baseUrl = builder.Configuration["Services:DataServiceUrl"] ?? "http://localhost:5103";
    client.BaseAddress = new Uri(baseUrl);
});
builder.Services.AddScoped<IReadOnlySqlExecutor, ReadOnlySqlExecutor>();
builder.Services.AddScoped<IAIOrchestrationService, AIOrchestrationService>();

builder.Services.AddFinDavosSecurity(builder.Configuration, builder.Environment);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AIDbContext>();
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
