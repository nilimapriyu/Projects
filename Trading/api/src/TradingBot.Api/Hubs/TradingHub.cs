using Microsoft.AspNetCore.SignalR;
using TradingBot.Core.DTOs;
using TradingBot.Core.Interfaces.Services;

namespace TradingBot.Api.Hubs;

public class TradingHub : Hub<ITradingHubClient>
{
    private readonly ITradingEngineService _engine;

    public TradingHub(ITradingEngineService engine)
    {
        _engine = engine;
    }

    public async Task<BotStatusDto> GetStatus()
    {
        return await _engine.GetBotStatusAsync();
    }
}
