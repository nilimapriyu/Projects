using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;

namespace TradingBot.Core.Interfaces.Services;

public interface ITradingHubClient
{
    Task ReceiveQuote(MarketQuoteDto quote);
    Task ReceiveSignal(TradingSignal signal);
    Task ReceiveOrderUpdate(Order order);
    Task ReceivePositionUpdate(Position position);
    Task ReceiveBotStatus(BotStatusDto status);
    Task ReceiveCandle(CandleDto candle, string symbol);
}
