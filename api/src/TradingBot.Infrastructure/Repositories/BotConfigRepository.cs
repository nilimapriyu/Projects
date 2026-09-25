using Microsoft.EntityFrameworkCore;
using TradingBot.Core.Entities;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Infrastructure.Data;

namespace TradingBot.Infrastructure.Repositories;

public class BotConfigRepository : IBotConfigRepository
{
    private readonly TradingDbContext _context;

    public BotConfigRepository(TradingDbContext context)
    {
        _context = context;
    }

    public async Task<BotConfiguration> GetActiveConfigAsync(CancellationToken ct = default)
    {
        var config = await _context.Configurations.OrderBy(c => c.Id).FirstOrDefaultAsync(ct);
        if (config == null)
        {
            config = new BotConfiguration();
            await _context.Configurations.AddAsync(config, ct);
            await _context.SaveChangesAsync(ct);
        }
        return config;
    }

    public async Task UpdateConfigAsync(BotConfiguration config, CancellationToken ct = default)
    {
        config.LastUpdated = DateTime.UtcNow;
        _context.Configurations.Update(config);
        await _context.SaveChangesAsync(ct);
    }
}
