# Angular 18 Modular Components

The frontend avoids monolithic component design by breaking the trading cockpit into isolated, single-responsibility components:

| Component | Responsibility |
| :--- | :--- |
| `HeaderComponent` | Master Bot Switch, P&L badge, Mode toggle (Paper / Live), Square-Off-All trigger. |
| `ChartComponent` | Interactive candlestick chart using TradingView Lightweight Charts with live price ticks. |
| `WatchlistComponent` | Monitored stock list with real-time LTP, % change, and add symbol functionality. |
| `SignalsComponent` | Live AI signals feed (Bullish/Bearish Engulfing, EMA 9/21 cross, Hammer reversals). |
| `PositionsComponent` | Open positions with unrealized P&L, stop-loss, target, and manual exit action. |
| `OrdersComponent` | Order history execution log with broker IDs. |
| `SettingsModalComponent` | Risk guardrail configuration and Angel One credentials dialog. |
| `DashboardComponent` | Container component orchestrating child components and SignalR subscriptions. |
