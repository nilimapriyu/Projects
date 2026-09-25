# REST & SignalR Endpoints

### REST Endpoints
- `GET /api/bot/status` - Live bot health, P&L, open position count.
- `GET /api/bot/config` - Active risk and broker configuration.
- `POST /api/bot/config` - Update risk limits and credentials.
- `POST /api/bot/square-off-all` - Emergency liquidator.
- `GET /api/watchlist` - List active tracked stocks.
- `POST /api/watchlist` - Add a stock ticker to track.
- `GET /api/orders` - Retrieve order execution book.
- `POST /api/orders` - Place manual order.
- `GET /api/positions` - Retrieve active open positions.
- `POST /api/positions/{id}/close` - Exit a specific position.
- `GET /api/signals` - Fetch recent strategy signals.

### SignalR WebSocket Hub
- URL: `http://localhost:5000/hubs/trading`
- Events: `ReceiveQuote`, `ReceiveSignal`, `ReceiveOrderUpdate`, `ReceivePositionUpdate`, `ReceiveBotStatus`, `ReceiveCandle`.
