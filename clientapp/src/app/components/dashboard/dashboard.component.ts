import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { SignalRService } from '../../core/services/signalr.service';
import { BacktestRequest, BacktestResult, BotConfig, BotStatus, Candle, MarketQuote, Order, Position, TradingMode, TradingSignal, WatchlistItem } from '../../core/models/trading.models';
import { HeaderComponent } from '../header/header.component';
import { ChartComponent } from '../chart/chart.component';
import { WatchlistComponent } from '../watchlist/watchlist.component';
import { SignalsComponent } from '../signals/signals.component';
import { PositionsComponent } from '../positions/positions.component';
import { OrdersComponent } from '../orders/orders.component';
import { SettingsModalComponent } from '../settings-modal/settings-modal.component';
import { TransactionsComponent } from '../transactions/transactions.component';
import { FnoDeskComponent } from '../fno-desk/fno-desk.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    HeaderComponent,
    ChartComponent,
    WatchlistComponent,
    SignalsComponent,
    PositionsComponent,
    OrdersComponent,
    SettingsModalComponent,
    TransactionsComponent,
    FnoDeskComponent
  ],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit, OnDestroy {
  @ViewChild(ChartComponent) chartComponent?: ChartComponent;

  // Bot State
  status?: BotStatus;
  config: BotConfig = {
    id: 1,
    isBotActive: true,
    mode: TradingMode.Paper,
    maxTotalCapitalLimit: 100000,
    virtualStartingBalance: 100000,
    currentBalance: 100000,
    maxCapitalPerTrade: 25000,
    maxDailyLossLimit: 2000,
    maxOpenPositions: 3,
    defaultStopLossPercent: 1.0,
    defaultTargetPercent: 2.0,
    lastUpdated: new Date().toISOString()
  };

  // Real-time Data
  selectedSymbol: string = 'RELIANCE';
  watchlist: WatchlistItem[] = [];
  quotes: Map<string, MarketQuote> = new Map();
  signals: TradingSignal[] = [];
  orders: Order[] = [];
  positions: Position[] = [];
  chartCandles: Candle[] = [];

  // Active Navigation Tab: 'live' | 'testing' | 'fno' | 'transactions'
  activeTab: 'live' | 'testing' | 'fno' | 'transactions' = 'testing';
  TradingMode = TradingMode;

  // Historical Date Range & Backtest Controls
  testAssetType: 'FNO' | 'EQUITY' = 'FNO';
  fnoUnderlying: string = 'NIFTY';
  testStartDate: string = '';
  testEndDate: string = '';
  testInterval: string = '5m';
  testCapital: number = 100000;
  backtestResult?: BacktestResult;
  isRunningBacktest: boolean = false;
  isBacktestMode: boolean = false;

  // UI Flags
  isConnected: boolean = false;
  isSettingsOpen: boolean = false;

  private subs = new Subscription();

  constructor(
    private api: ApiService,
    private signalR: SignalRService
  ) {}

  ngOnInit(): void {
    this.setDefaultBacktestDates();
    this.loadInitialData();
    this.initSignalR();
  }

  private setDefaultBacktestDates(): void {
    const today = new Date();
    // Default to 25th of last month to 5th of this month
    let prevMonth = today.getMonth() - 1;
    let year = today.getFullYear();
    if (prevMonth < 0) {
      prevMonth = 11;
      year -= 1;
    }
    const start = new Date(year, prevMonth, 25);
    const end = today;
    this.testStartDate = start.toISOString().split('T')[0];
    this.testEndDate = end.toISOString().split('T')[0];
  }

  public setPresetDateRange(preset: 'LAST_MONTH_25' | 'LAST_7_DAYS' | 'LAST_30_DAYS'): void {
    const today = new Date();
    if (preset === 'LAST_MONTH_25') {
      let prevMonth = today.getMonth() - 1;
      let year = today.getFullYear();
      if (prevMonth < 0) {
        prevMonth = 11;
        year -= 1;
      }
      const start = new Date(year, prevMonth, 25);
      const end = new Date(year, prevMonth + 1, 5);
      this.testStartDate = start.toISOString().split('T')[0];
      this.testEndDate = end.toISOString().split('T')[0];
    } else if (preset === 'LAST_7_DAYS') {
      const start = new Date(today.getTime() - 7 * 24 * 60 * 60 * 1000);
      this.testStartDate = start.toISOString().split('T')[0];
      this.testEndDate = today.toISOString().split('T')[0];
    } else if (preset === 'LAST_30_DAYS') {
      const start = new Date(today.getTime() - 30 * 24 * 60 * 60 * 1000);
      this.testStartDate = start.toISOString().split('T')[0];
      this.testEndDate = today.toISOString().split('T')[0];
    }
  }

  public runHistoricalTest(): void {
    if (!this.testStartDate) {
      this.setDefaultBacktestDates();
    }
    this.isRunningBacktest = true;

    if (this.testAssetType === 'FNO') {
      const fnoReq = {
        underlying: this.fnoUnderlying,
        interval: this.testInterval,
        startDate: this.testStartDate ? new Date(this.testStartDate).toISOString() : undefined,
        endDate: this.testEndDate ? new Date(this.testEndDate).toISOString() : undefined,
        capitalLimit: this.testCapital || this.config.maxTotalCapitalLimit || 100000
      };

      this.api.runFnoBacktest(fnoReq).subscribe({
        next: (res) => {
          this.backtestResult = res;
          this.isRunningBacktest = false;
          this.isBacktestMode = true;
          if (res.candles && res.candles.length > 0) {
            this.chartCandles = res.candles;
          }
        },
        error: (err) => {
          console.error('F&O Historical Backtest failed', err);
          this.isRunningBacktest = false;
        }
      });
    } else {
      const req: BacktestRequest = {
        symbol: this.selectedSymbol,
        interval: this.testInterval,
        startDate: this.testStartDate ? new Date(this.testStartDate).toISOString() : undefined,
        endDate: this.testEndDate ? new Date(this.testEndDate).toISOString() : undefined,
        initialCapital: this.testCapital || this.config.maxTotalCapitalLimit || 100000
      };

      this.api.runBacktest(req).subscribe({
        next: (res) => {
          this.backtestResult = res;
          this.isRunningBacktest = false;
          this.isBacktestMode = true;
          if (res.candles && res.candles.length > 0) {
            this.chartCandles = res.candles;
          }
        },
        error: (err) => {
          console.error('Historical Backtest failed', err);
          this.isRunningBacktest = false;
        }
      });
    }
  }

  public resetToLiveMarketFeed(): void {
    this.isBacktestMode = false;
    this.backtestResult = undefined;
    this.loadCandles(this.selectedSymbol, this.selectedInterval);
  }

  private loadInitialData(): void {
    this.loadCandles(this.selectedSymbol);

    this.api.getBotStatus().subscribe({
      next: (s) => {
        this.status = s;
        if (s.mode === TradingMode.AngelOne) {
          this.activeTab = 'live';
        } else if (this.activeTab !== 'transactions' && this.activeTab !== 'fno') {
          this.activeTab = 'testing';
        }
      },
      error: () => {}
    });

    this.api.getBotConfig().subscribe({
      next: (c) => {
        this.config = c;
        if (c.maxTotalCapitalLimit) {
          this.testCapital = c.maxTotalCapitalLimit;
        }
      },
      error: () => {}
    });

    this.api.getWatchlist().subscribe({
      next: (list) => {
        this.watchlist = list;
        if (list.length > 0 && !this.selectedSymbol) {
          this.selectedSymbol = list[0].symbol;
        }
        if (this.selectedSymbol) {
          this.loadCandles(this.selectedSymbol);
        }
      },
      error: () => {}
    });

    this.api.getSignals(30).subscribe({
      next: (sigs) => this.signals = sigs,
      error: () => {}
    });

    this.api.getPositions().subscribe({
      next: (pos) => this.positions = pos,
      error: () => {}
    });

    this.api.getOrders(50).subscribe({
      next: (ords) => this.orders = ords,
      error: () => {}
    });
  }

  private initSignalR(): void {
    this.signalR.startConnection();

    this.subs.add(
      this.signalR.connectionStatus$.subscribe(connected => this.isConnected = connected)
    );

    this.subs.add(
      this.signalR.quote$.subscribe(quote => {
        this.quotes.set(quote.symbol, quote);
      })
    );

    this.subs.add(
      this.signalR.candle$.subscribe(({ candle, symbol }) => {
        if (!this.isBacktestMode && symbol === this.selectedSymbol && this.chartComponent) {
          this.chartComponent.updateLiveCandle(candle);
        }
      })
    );

    this.subs.add(
      this.signalR.signal$.subscribe(sig => {
        this.signals = [sig, ...this.signals.slice(0, 49)];
      })
    );

    this.subs.add(
      this.signalR.position$.subscribe(pos => {
        const idx = this.positions.findIndex(p => p.id === pos.id);
        if (idx !== -1) {
          if (!pos.isOpen) {
            this.positions.splice(idx, 1);
          } else {
            this.positions[idx] = pos;
          }
        } else if (pos.isOpen) {
          this.positions.unshift(pos);
        }
      })
    );

    this.subs.add(
      this.signalR.order$.subscribe(ord => {
        this.orders = [ord, ...this.orders.slice(0, 49)];
      })
    );

    this.subs.add(
      this.signalR.botStatus$.subscribe(s => this.status = s)
    );
  }

  selectedInterval: string = '5m';

  public onSelectSymbol(symbol: string): void {
    this.selectedSymbol = symbol;
    if (this.isBacktestMode) {
      this.runHistoricalTest();
    } else {
      this.loadCandles(symbol, this.selectedInterval);
    }
  }

  public onIntervalChange(interval: string): void {
    this.selectedInterval = interval;
    this.testInterval = interval;
    if (this.isBacktestMode) {
      this.runHistoricalTest();
    } else {
      this.loadCandles(this.selectedSymbol, interval);
    }
  }

  public loadCandles(symbol: string, interval: string = this.selectedInterval): void {
    this.api.getCandles(symbol, interval, 100).subscribe({
      next: (candles) => {
        this.chartCandles = candles;
      },
      error: () => {}
    });
  }

  public selectTab(tab: 'live' | 'testing' | 'fno' | 'transactions'): void {
    this.activeTab = tab;
    if (tab === 'live' && this.status?.mode !== TradingMode.AngelOne) {
      this.onToggleMode(TradingMode.AngelOne);
    } else if (tab === 'testing' && this.status?.mode !== TradingMode.Paper) {
      this.onToggleMode(TradingMode.Paper);
    }
  }

  public onAddStock(stock: { symbol: string; token: string }): void {
    this.api.addWatchlistStock({
      symbol: stock.symbol,
      exchange: 'NSE',
      instrumentToken: stock.token
    }).subscribe({
      next: (item) => {
        if (!this.watchlist.some(w => w.symbol === item.symbol)) {
          this.watchlist.push(item);
        }
      }
    });
  }

  public onToggleBot(): void {
    if (!this.status) return;
    const newState = !this.status.isActive;
    this.api.updateBotConfig({ isBotActive: newState }).subscribe({
      next: () => {
        if (this.status) this.status.isActive = newState;
      }
    });
  }

  public onToggleMode(mode: TradingMode): void {
    this.api.updateBotConfig({ mode }).subscribe({
      next: () => {
        if (this.status) this.status.mode = mode;
      }
    });
  }

  public onSquareOffAll(): void {
    if (confirm('Are you sure you want to SQUARE OFF ALL open positions immediately?')) {
      this.api.squareOffAll().subscribe({
        next: () => this.positions = []
      });
    }
  }

  public onClosePosition(id: number): void {
    this.api.closePosition(id).subscribe({
      next: () => {
        this.positions = this.positions.filter(p => p.id !== id);
      }
    });
  }

  public onSaveConfig(config: Partial<BotConfig>): void {
    this.api.updateBotConfig(config).subscribe({
      next: () => {
        this.isSettingsOpen = false;
      }
    });
  }

  public exportHistoricalCandlesToExcel(): void {
    if (!this.chartCandles || this.chartCandles.length === 0) {
      alert('No historical candle data available to export.');
      return;
    }

    const headers = ['Symbol', 'Interval', 'Date & Time (UTC)', 'Date & Time (IST)', 'Open (INR)', 'High (INR)', 'Low (INR)', 'Close (INR)', 'Volume'];
    const rows = this.chartCandles.map(c => {
      const dateUtc = c.timestamp ? new Date(c.timestamp) : (typeof c.time === 'number' ? new Date(c.time * 1000) : new Date());
      const istString = dateUtc.toLocaleString('en-IN', { timeZone: 'Asia/Kolkata' });
      const utcString = dateUtc.toISOString();
      return [
        `"${this.selectedSymbol}"`,
        `"${this.testInterval}"`,
        `"${utcString}"`,
        `"${istString}"`,
        c.open,
        c.high,
        c.low,
        c.close,
        c.volume
      ].join(',');
    });

    const csvContent = '\uFEFF' + [headers.join(','), ...rows].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', `${this.selectedSymbol}_Historical_Candles_${this.testInterval}_${this.testStartDate || 'recent'}_to_${this.testEndDate || 'now'}.csv`);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  }

  public exportBacktestTradesToExcel(): void {
    if (!this.backtestResult || !this.backtestResult.trades || this.backtestResult.trades.length === 0) {
      alert('No backtest trade records available to export.');
      return;
    }

    const headers = [
      'Trade #',
      'Asset Class',
      'Contract / Symbol',
      'Action (CE / PE / STOCK)',
      'Suitable Buy Time (Entry)',
      'Buy Trigger Rationale',
      'Suitable Sell Time (Exit)',
      'Exit Trigger / Sell Reason',
      'Hold Duration',
      'Entry Price (INR)',
      'Exit Price (INR)',
      'Quantity',
      'Net P&L (INR)',
      'Return (%)',
      'Strategy'
    ];

    const targetName = this.testAssetType === 'FNO' ? this.fnoUnderlying : this.selectedSymbol;

    const rows = this.backtestResult.trades.map((t, idx) => {
      const assetType = t.instrumentType || (this.testAssetType === 'FNO' ? 'FNO_OPTION' : 'EQUITY');
      const actionName = t.action || t.side;
      const contract = t.contractOrSymbol || targetName;
      const buyTime = t.suitableBuyTime || new Date(t.entryTime).toLocaleTimeString();
      const sellTime = t.suitableSellTime || new Date(t.exitTime).toLocaleTimeString();
      const duration = t.durationFormatted || `${t.durationMinutes || 0}m`;
      const buyRationale = (t.buyTriggerRationale || 'Technical Trend Crossover').replace(/"/g, '""');
      const exitReason = (t.exitReason || 'Exit Signal').replace(/"/g, '""');
      const strategy = (t.strategy || 'TradePulse Strategy').replace(/"/g, '""');

      return [
        idx + 1,
        `"${assetType}"`,
        `"${contract}"`,
        `"${actionName}"`,
        `"${new Date(t.entryTime).toISOString()} [${buyTime}]"`,
        `"${buyRationale}"`,
        `"${new Date(t.exitTime).toISOString()} [${sellTime}]"`,
        `"${exitReason}"`,
        `"${duration}"`,
        t.entryPrice,
        t.exitPrice,
        t.quantity,
        t.profitLoss,
        t.profitLossPercent,
        `"${strategy}"`
      ].join(',');
    });

    const summaryRows = [
      '',
      '--- PERFORMANCE & OPTIMAL TIMING SUMMARY ---',
      `"Asset Class","${this.testAssetType === 'FNO' ? 'F&O Options' : 'Equity Stock'}"`,
      `"Instrument","${targetName}"`,
      `"Interval","${this.testInterval}"`,
      `"Start Date","${this.testStartDate}"`,
      `"End Date","${this.testEndDate}"`,
      `"Initial Capital (INR)",${this.backtestResult.initialCapital}`,
      `"Final Capital (INR)",${this.backtestResult.finalCapital}`,
      `"Net Profit/Loss (INR)",${this.backtestResult.netProfitLoss}`,
      `"Return (%)",${this.backtestResult.netProfitLossPercent}%`,
      `"Win Rate (%)",${this.backtestResult.winRate}%`,
      `"Total Trades",${this.backtestResult.totalTrades}`,
      `"Winning Trades",${this.backtestResult.winningTrades}`,
      `"Losing Trades",${this.backtestResult.losingTrades}`,
      `"Max Drawdown (%)",${this.backtestResult.maxDrawdownPercent}%`,
      `"Optimal Buy Time Window","${(this.backtestResult.timingAnalytics?.bestBuyTimeWindow || '').replace(/"/g, '""')}"`,
      `"Optimal Sell Guidance","${(this.backtestResult.timingAnalytics?.bestSellTimeGuidance || '').replace(/"/g, '""')}"`,
      `"Recommended Action Stance","${(this.backtestResult.timingAnalytics?.recommendedActionStance || '').replace(/"/g, '""')}"`,
      `"Avg Winning Hold Duration","${this.backtestResult.timingAnalytics?.averageHoldDurationFormatted || '30m'}"`
    ];

    const csvContent = '\uFEFF' + [headers.join(','), ...rows, ...summaryRows].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.setAttribute('download', `${targetName}_Historical_Trades_Report_${this.testStartDate}_to_${this.testEndDate}.csv`);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  }

  ngOnDestroy(): void {
    this.subs.unsubscribe();
    this.signalR.stopConnection();
  }
}
