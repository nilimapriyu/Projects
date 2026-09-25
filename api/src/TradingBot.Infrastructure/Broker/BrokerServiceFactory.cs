using TradingBot.Core.Enums;
using TradingBot.Core.Interfaces.Services;
using TradingBot.Infrastructure.Broker.AngelOne;
using TradingBot.Infrastructure.Broker.PaperTrading;

namespace TradingBot.Infrastructure.Broker;

public class BrokerServiceFactory
{
    private readonly PaperBrokerService _paperBroker;
    private readonly AngelOneClient _angelBroker;

    public BrokerServiceFactory(PaperBrokerService paperBroker, AngelOneClient angelBroker)
    {
        _paperBroker = paperBroker;
        _angelBroker = angelBroker;
    }

    public IBrokerService GetBrokerService(TradingMode mode)
    {
        return mode switch
        {
            TradingMode.AngelOne => _angelBroker,
            _ => _paperBroker
        };
    }
}
