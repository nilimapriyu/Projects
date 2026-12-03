# .NET Core Repository & Unit of Work Pattern

The persistence layer separates business domain entities from Entity Framework Core using the **Repository Pattern** and **Unit of Work Pattern**:

### 1. Generic Repository (`IRepository<T>`)
Provides standardized asynchronous CRUD operations:
- `GetByIdAsync(long id)`
- `GetAllAsync()`
- `FindAsync(Expression<Func<T, bool>> predicate)`
- `AddAsync(T entity)`
- `Update(T entity)`
- `Remove(T entity)`

### 2. Specialized Repositories
- `IOrderRepository`: Fetches today's orders, execution logs, pending orders.
- `IPositionRepository`: Real-time querying of open positions and symbol lookups.
- `ISignalRepository`: Signal history and trigger analytics.
- `IWatchlistRepository`: Monitored stock symbols with exchange tokens.
- `ICandleRepository`: Historical and intraday candlestick persistence.
- `IBotConfigRepository`: Global risk settings and broker credential management.

### 3. Unit of Work (`IUnitOfWork`)
Encapsulates all repositories into a single transaction boundary:
```csharp
public interface IUnitOfWork : IDisposable
{
    IOrderRepository Orders { get; }
    IPositionRepository Positions { get; }
    ISignalRepository Signals { get; }
    IWatchlistRepository Watchlist { get; }
    ICandleRepository Candles { get; }
    IBotConfigRepository BotConfig { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
```
