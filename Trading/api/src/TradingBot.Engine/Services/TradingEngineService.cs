using TradingBot.Core.DTOs;
using TradingBot.Core.Entities;
using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Repositories;
using TradingBot.Core.Interfaces.Services;
using TradingBot.Engine.Strategies;
using TradingBot.Infrastructure.Broker;

namespace TradingBot.Engine.Services;

public class TradingEngineService : ITradingEngineService
{
    private readonly IUnitOfWork _uow;
    private readonly BrokerServiceFactory _brokerFactory;
    private readonly IRiskManagerService _riskManager;
    private readonly IEnumerable<IStrategy> _strategies;
    private readonly IMarketDataService _marketData;

    public TradingEngineService(
        IUnitOfWork uow,
        BrokerServiceFactory brokerFactory,
        IRiskManagerService riskManager,
        IEnumerable<IStrategy> strategies,
        IMarketDataService marketData)
    {
        _uow = uow;
        _brokerFactory = brokerFactory;
        _riskManager = riskManager;
        _strategies = strategies;
        _marketData = marketData;
    }

    public async Task ProcessQuoteTickAsync(MarketQuoteDto quote)
    {
        var config = await _uow.BotConfig.GetActiveConfigAsync();
        var openPositions = (await _uow.Positions.GetOpenPositionsAsync()).ToList();

        // 1. Update live price & P&L for open position
        var position = openPositions.FirstOrDefault(p => p.Symbol.Equals(quote.Symbol, StringComparison.OrdinalIgnoreCase));
        if (position != null)
        {
            position.CurrentPrice = quote.LastPrice;
            decimal diff = position.Side == OrderSide.Buy
                ? quote.LastPrice - position.AverageEntryPrice
                : position.AverageEntryPrice - quote.LastPrice;

            position.UnrealizedPnL = Math.Round(diff * position.Quantity, 2);
            _uow.Positions.Update(position);

            // Auto Exit: Stop-Loss or Target Hit
            bool hitStopLoss = position.StopLossPrice.HasValue &&
                (position.Side == OrderSide.Buy ? quote.LastPrice <= position.StopLossPrice.Value : quote.LastPrice >= position.StopLossPrice.Value);

            bool hitTarget = position.TargetPrice.HasValue &&
                (position.Side == OrderSide.Buy ? quote.LastPrice >= position.TargetPrice.Value : quote.LastPrice <= position.TargetPrice.Value);

            if (hitStopLoss || hitTarget)
            {
                await ClosePositionInternalAsync(position, hitStopLoss ? "Stop-Loss Hit" : "Target Profit Hit", config.Mode);
            }

            await _uow.SaveChangesAsync();
            return;
        }

        // 2. If bot is active, evaluate strategies for new trade signal
        if (!config.IsBotActive) return;

        var candles = (await _uow.Candles.GetRecentCandlesAsync(quote.Symbol, 30)).ToList();
        if (candles.Count < 5) return;

        foreach (var strategy in _strategies)
        {
            var signal = strategy.Evaluate(quote.Symbol, candles);
            if (signal != null)
            {
                await _uow.Signals.AddAsync(signal);
                await _uow.SaveChangesAsync();

                // Evaluate Risk & Execute Order
                var todayOrders = await _uow.Orders.GetTodayOrdersAsync();
                decimal todayPnL = todayOrders.Where(o => o.Status == OrderStatus.Executed).Sum(o => 0m); // Simulated PnL

                var side = signal.SignalType == SignalType.Buy ? OrderSide.Buy : OrderSide.Sell;
                int qty = _riskManager.CalculatePositionSize(config.CurrentBalance, config.MaxCapitalPerTrade, quote.LastPrice);
                var (sl, tp) = _riskManager.CalculateLevels(quote.LastPrice, side, config.DefaultStopLossPercent, config.DefaultTargetPercent);

                var order = new Order
                {
                    Symbol = quote.Symbol,
                    Side = side,
                    Type = OrderType.Market,
                    Quantity = qty,
                    Price = quote.LastPrice,
                    StopLossPrice = sl,
                    TargetPrice = tp,
                    Mode = config.Mode,
                    CreatedAt = DateTime.UtcNow
                };

                var (isAllowed, reason) = await _riskManager.ValidateOrderRiskAsync(order, config, openPositions, todayPnL);
                if (isAllowed)
                {
                    var broker = _brokerFactory.GetBrokerService(config.Mode);
                    var executedOrder = await broker.PlaceOrderAsync(order);
                    await _uow.Orders.AddAsync(executedOrder);

                    // Create open position
                    var newPosition = new Position
                    {
                        Symbol = quote.Symbol,
                        Side = side,
                        Quantity = qty,
                        AverageEntryPrice = quote.LastPrice,
                        CurrentPrice = quote.LastPrice,
                        UnrealizedPnL = 0m,
                        StopLossPrice = sl,
                        TargetPrice = tp,
                        Mode = config.Mode,
                        OpenedAt = DateTime.UtcNow,
                        IsOpen = true
                    };
                    await _uow.Positions.AddAsync(newPosition);

                    signal.IsExecuted = true;
                    signal.ExecutedOrderId = executedOrder.Id;
                    _uow.Signals.Update(signal);

                    await _uow.SaveChangesAsync();
                }
                break;
            }
        }
    }

    public async Task<BotStatusDto> GetBotStatusAsync()
    {
        var config = await _uow.BotConfig.GetActiveConfigAsync();
        var openPositions = await _uow.Positions.GetOpenPositionsAsync();
        var todayOrders = await _uow.Orders.GetTodayOrdersAsync();

        decimal dayPnL = openPositions.Sum(p => p.UnrealizedPnL) + openPositions.Sum(p => p.RealizedPnL);
        int totalTrades = todayOrders.Count;
        int winTrades = todayOrders.Count(o => o.Status == OrderStatus.Executed);
        double winRate = totalTrades > 0 ? Math.Round((double)winTrades / totalTrades * 100, 1) : 0.0;

        decimal maxLimit = config.MaxTotalCapitalLimit > 0 ? config.MaxTotalCapitalLimit : config.VirtualStartingBalance;
        decimal deployedCapital = openPositions.Sum(p => p.Quantity * p.AverageEntryPrice);
        decimal availableCapital = Math.Max(0m, maxLimit - deployedCapital);

        return new BotStatusDto
        {
            IsActive = config.IsBotActive,
            Mode = config.Mode,
            TotalBalance = config.CurrentBalance,
            MaxTotalCapitalLimit = maxLimit,
            DeployedCapital = Math.Round(deployedCapital, 2),
            AvailableCapital = Math.Round(availableCapital, 2),
            DayPnL = Math.Round(dayPnL, 2),
            ActivePositionsCount = openPositions.Count,
            TotalTradesToday = totalTrades,
            WinRate = winRate,
            MaxDailyLossLimit = config.MaxDailyLossLimit,
            CircuitBreakerTriggered = dayPnL <= -config.MaxDailyLossLimit,
            IsMarketOpen = _marketData.IsMarketOpen(),
            MarketStatusText = _marketData.GetMarketStatusText(),
            LastUpdated = DateTime.UtcNow
        };
    }

    public async Task<bool> SquareOffAllPositionsAsync(string reason)
    {
        var config = await _uow.BotConfig.GetActiveConfigAsync();
        var openPositions = (await _uow.Positions.GetOpenPositionsAsync()).ToList();

        foreach (var pos in openPositions)
        {
            await ClosePositionInternalAsync(pos, $"Square Off All: {reason}", config.Mode);
        }

        await _uow.SaveChangesAsync();
        return true;
    }

    public async Task ClosePositionAsync(long positionId)
    {
        var pos = await _uow.Positions.GetByIdAsync(positionId);
        if (pos != null && pos.IsOpen)
        {
            var config = await _uow.BotConfig.GetActiveConfigAsync();
            await ClosePositionInternalAsync(pos, "Manual User Exit", config.Mode);
            await _uow.SaveChangesAsync();
        }
    }

    public async Task<Order> ExecuteManualOrderAsync(PlaceOrderDto dto)
    {
        var config = await _uow.BotConfig.GetActiveConfigAsync();
        var broker = _brokerFactory.GetBrokerService(dto.Mode);

        var (sl, tp) = _riskManager.CalculateLevels(
            dto.Price,
            dto.Side,
            config.DefaultStopLossPercent,
            config.DefaultTargetPercent);

        var order = new Order
        {
            Symbol = dto.Symbol,
            Exchange = dto.Exchange,
            Side = dto.Side,
            Type = dto.Type,
            Quantity = dto.Quantity,
            Price = dto.Price,
            StopLossPrice = dto.StopLossPrice ?? sl,
            TargetPrice = dto.TargetPrice ?? tp,
            Mode = dto.Mode,
            CreatedAt = DateTime.UtcNow
        };

        var placedOrder = await broker.PlaceOrderAsync(order);
        await _uow.Orders.AddAsync(placedOrder);

        var position = new Position
        {
            Symbol = dto.Symbol,
            Side = dto.Side,
            Quantity = dto.Quantity,
            AverageEntryPrice = dto.Price,
            CurrentPrice = dto.Price,
            UnrealizedPnL = 0m,
            StopLossPrice = order.StopLossPrice,
            TargetPrice = order.TargetPrice,
            Mode = dto.Mode,
            OpenedAt = DateTime.UtcNow,
            IsOpen = true
        };
        await _uow.Positions.AddAsync(position);
        await _uow.SaveChangesAsync();

        return placedOrder;
    }

    public async Task UpdateConfigurationAsync(UpdateConfigDto dto)
    {
        var config = await _uow.BotConfig.GetActiveConfigAsync();
        config.IsBotActive = dto.IsBotActive;
        config.Mode = dto.Mode;
        config.MaxCapitalPerTrade = dto.MaxCapitalPerTrade;
        config.MaxDailyLossLimit = dto.MaxDailyLossLimit;
        config.MaxOpenPositions = dto.MaxOpenPositions;
        config.DefaultStopLossPercent = dto.DefaultStopLossPercent;
        config.DefaultTargetPercent = dto.DefaultTargetPercent;

        if (dto.MaxTotalCapitalLimit.HasValue && dto.MaxTotalCapitalLimit.Value > 0)
        {
            config.MaxTotalCapitalLimit = dto.MaxTotalCapitalLimit.Value;
        }

        if (dto.VirtualStartingBalance.HasValue && dto.VirtualStartingBalance.Value > 0)
        {
            config.VirtualStartingBalance = dto.VirtualStartingBalance.Value;
            config.CurrentBalance = dto.VirtualStartingBalance.Value;
        }

        if (!string.IsNullOrEmpty(dto.AngelOneApiKey)) config.AngelOneApiKey = dto.AngelOneApiKey;
        if (!string.IsNullOrEmpty(dto.AngelOneClientCode)) config.AngelOneClientCode = dto.AngelOneClientCode;
        if (!string.IsNullOrEmpty(dto.AngelOnePin)) config.AngelOnePin = dto.AngelOnePin;
        if (!string.IsNullOrEmpty(dto.AngelOneTotpSecret)) config.AngelOneTotpSecret = dto.AngelOneTotpSecret;

        await _uow.BotConfig.UpdateConfigAsync(config);
    }

    private async Task ClosePositionInternalAsync(Position pos, string reason, TradingMode mode)
    {
        pos.IsOpen = false;
        pos.ClosedAt = DateTime.UtcNow;
        pos.RealizedPnL = pos.UnrealizedPnL;

        var exitOrder = new Order
        {
            Symbol = pos.Symbol,
            Side = pos.Side == OrderSide.Buy ? OrderSide.Sell : OrderSide.Buy,
            Type = OrderType.Market,
            Quantity = pos.Quantity,
            Price = pos.CurrentPrice,
            Status = OrderStatus.Executed,
            Mode = mode,
            CreatedAt = DateTime.UtcNow,
            ExecutedAt = DateTime.UtcNow,
            BrokerOrderId = $"EXIT_{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
            RejectReason = reason
        };

        await _uow.Orders.AddAsync(exitOrder);
        _uow.Positions.Update(pos);
    }
}
