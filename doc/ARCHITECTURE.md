# Architecture Overview

TradePulse AI is designed around a decoupled, event-driven trading micro-architecture:

```
┌────────────────────────────────────────────────────────────────────────┐
│                   Angular 18 Modular Trading Desk                      │
│  [Header] ── [Watchlist] ── [TradingView Chart] ── [Signals Feed]      │
│  [Positions Table] ── [Order Book] ── [Risk Settings Modal]           │
└───────────────────────────────────▲────────────────────────────────────┘
                                    │ HTTP REST + SignalR WebSockets
┌───────────────────────────────────▼────────────────────────────────────┐
│                  ASP.NET Core Web API & SignalR Hub                    │
│  Controllers ◄──► Services Layer ◄──► Unit of Work ◄──► Repositories   │
│  SignalR Hub: Sub-second live quote & pattern broadcast                │
└───────────────────────────────────▲────────────────────────────────────┘
                                    │
┌───────────────────────────────────▼────────────────────────────────────┐
│                    Market Scanner Background Worker                    │
│  ┌────────────────────────┐      ┌──────────────────────────────────┐  │
│  │   Live Quote Stream    │ ───► │  Analysis & Strategy Engine      │  │
│  │   (Angel One / Paper)  │      │  (Patterns, EMA Crossover, Break)│  │
│  └────────────────────────┘      └────────────────┬─────────────────┘  │
│                                                   │ Signal Triggered   │
│  ┌────────────────────────┐      ┌────────────────▼─────────────────┐  │
│  │   Execution Router     │ ◄─── │      Risk Management Guardrail   │  │
│  │ (Angel SmartAPI/Paper) │      │ (Max Loss Circuit Breaker, SL/TP)│  │
│  └────────────────────────┘      └──────────────────────────────────┘  │
└───────────────────────────────────┬────────────────────────────────────┘
                                    ▼
                         SQL Server (TradingBotDb)
```
