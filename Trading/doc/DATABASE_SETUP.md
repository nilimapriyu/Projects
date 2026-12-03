# Database Configuration & Automatic Migrations

### SQL Server Connection String
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=TradingBotDb;User Id=sa;Password=Makm922001@!;TrustServerCertificate=True;"
}
```

---

### Automatic Migration & Initial Database Application

The backend includes `DbInitializer` in `TradingBot.Infrastructure.Data` which runs on startup (`Program.cs`) and automatically handles database provisioning:

1. **EF Core Migrations Detection (`MigrateAsync()`)**:
   - If compiled migrations are present in the project (such as `20260926000000_InitialCreate`), it checks for pending migrations.
   - If pending migrations exist or the database does not exist, `context.Database.MigrateAsync()` creates the database and executes all pending schema migrations.
2. **Fallback for New / Initial Database without Migrations (`EnsureCreatedAsync()`)**:
   - If no EF Core migrations exist in the assembly, it automatically executes `context.Database.EnsureCreatedAsync()`, generating the database and tables directly from the EF Core model metadata.
3. **Resilience & Startup Retries**:
   - Includes 3 automated retry attempts with backoff if SQL Server is currently starting up (e.g., inside Docker container).
4. **Automatic Baseline Seeding**:
   - Automatically seeds the default watchlist items if the table is empty:
     - `RELIANCE` (Token: 2885, Interval: 5m)
     - `TCS` (Token: 11536, Interval: 5m)
     - `INFY` (Token: 1594, Interval: 5m)
     - `HDFCBANK` (Token: 1333, Interval: 5m)
   - Automatically seeds the default `BotConfiguration` (Paper Trading mode, ₹100,000 virtual balance, 1% Stop Loss, 2% Target).
