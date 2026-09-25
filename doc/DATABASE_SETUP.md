# Database Configuration

### SQL Server Connection String
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=TradingBotDb;User Id=sa;Password=Makm922001@!;TrustServerCertificate=True;"
}
```

The system automatically initializes `TradingBotDb` on startup with seed data for major NSE stocks:
- `RELIANCE` (Token: 2885)
- `TCS` (Token: 11536)
- `INFY` (Token: 1594)
- `HDFCBANK` (Token: 1333)
