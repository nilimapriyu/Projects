using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Services;

public interface ITradingEngineService
{
    Task ProcessQuoteTickAsync(MarketQuoteDto quote);
    Task<BotStatusDto> GetBotStatusAsync();
    Task<bool> SquareOffAllPositionsAsync(string reason);
    Task ClosePositionAsync(long positionId);
    Task<Order> ExecuteManualOrderAsync(PlaceOrderDto dto);
    Task UpdateConfigurationAsync(UpdateConfigDto dto);
}
