using Microsoft.EntityFrameworkCore;
using TradingBot.Api.Hubs;
using TradingBot.Api.Workers;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Core.Interfaces.Services;
using TradingBot.Engine.Risk;
using TradingBot.Engine.Services;
using TradingBot.Engine.Strategies;
using TradingBot.Infrastructure.Broker;
using TradingBot.Infrastructure.Broker.AngelOne;
using TradingBot.Infrastructure.Broker.PaperTrading;
using TradingBot.Infrastructure.Data;
using TradingBot.Infrastructure.Repositories;
using TradingBot.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost,1433;Database=TradingBotDb;User Id=sa;Password=Makm922001@!;TrustServerCertificate=True;";

builder.Services.AddDbContext<TradingDbContext>(options =>
{
    options.UseSqlServer(connectionString, sqlServerOptions =>
    {
        sqlServerOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(5),
            errorNumbersToAdd: null);
    });
});

// Register Repositories & Unit of Work (Repository Pattern)
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IPositionRepository, PositionRepository>();
builder.Services.AddScoped<ISignalRepository, SignalRepository>();
builder.Services.AddScoped<IWatchlistRepository, WatchlistRepository>();
builder.Services.AddScoped<ICandleRepository, CandleRepository>();
builder.Services.AddScoped<IBotConfigRepository, BotConfigRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register Broker & Real-Time Market Data Services
builder.Services.AddHttpClient<IMarketDataService, RealMarketDataService>();
builder.Services.AddHttpClient<AngelOneClient>();
builder.Services.AddSingleton<AngelOneAuthService>();
builder.Services.AddScoped<PaperBrokerService>();
builder.Services.AddScoped<BrokerServiceFactory>();

// Register Strategies & Risk Engine
builder.Services.AddScoped<IRiskManagerService, RiskManagerService>();
builder.Services.AddScoped<IStrategy, PatternScannerStrategy>();
builder.Services.AddScoped<IStrategy, EmaCrossoverStrategy>();
builder.Services.AddScoped<IStrategy, BreakoutStrategy>();
builder.Services.AddScoped<ITradingEngineService, TradingEngineService>();

// Register Background Worker & SignalR Hub
builder.Services.AddSignalR();
builder.Services.AddHostedService<MarketScannerWorker>();

// Controllers & CORS
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Automatic Database Migration & Schema Initialization
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TradingDbContext>();
    await DbInitializer.InitializeAsync(db, app.Logger);
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.MapHub<TradingHub>("/hubs/trading");

app.Run();
