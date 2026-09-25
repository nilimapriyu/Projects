# TradePulse AI - Automated Algorithmic Trading System

An enterprise-grade, real-time automated stock trading bot built with **.NET Core** (Repository & Unit of Work pattern), **Angular 18** (modular feature components), and **Microsoft SQL Server (`TradingBotDb`)**, featuring **Angel One SmartAPI** and **Paper Trading** simulation.

---

## 📂 Repository Structure

```
├── doc/                        # Comprehensive documentation & architecture guides
│   ├── ARCHITECTURE.md
│   ├── REPOSITORY_PATTERN.md
│   ├── ANGULAR_COMPONENTS.md
│   ├── DATABASE_SETUP.md
│   ├── ANGEL_ONE_SETUP.md
│   └── API_ENDPOINTS.md
│
├── api/                        # .NET Core 9 Clean Architecture Backend
│   ├── TradingBot.sln
│   └── src/
│       ├── TradingBot.Core/            # Entities, Enums, DTOs, Repository & Service Interfaces
│       ├── TradingBot.Infrastructure/  # EF Core DbContext, Repositories, Unit of Work, Angel One / Paper Broker
│       ├── TradingBot.Engine/          # Technical Indicators, Pattern Recognition, Risk Manager
│       └── TradingBot.Api/             # Controllers, SignalR Hub, Background Scanner Worker
│
└── clientapp/                  # Angular 18 Modular Trading Cockpit
    └── src/app/
        ├── core/                       # Models & SignalR / REST API Services
        └── components/                 # Distinct Modular Feature Components
            ├── header/                 # P&L, Status, Mode Toggle, Panic Square-Off
            ├── chart/                  # TradingView Candlestick Chart
            ├── watchlist/              # Monitored Stocks & Add Symbol
            ├── signals/                # AI Pattern & Strategy Signals Feed
            ├── positions/              # Active Open Positions & Exit
            ├── orders/                 # Order Execution Book
            ├── settings-modal/         # Risk Parameters & API Credentials
            └── dashboard/              # Master Cockpit Layout
```

---

## 🚀 How to Run

1. **Start the .NET Core Backend**:
   ```bash
   ./run-backend.sh
   ```
   *Runs at `http://localhost:5000`*

2. **Start the Angular Frontend**:
   ```bash
   ./run-frontend.sh
   ```
   *Runs at `http://localhost:4200`*

