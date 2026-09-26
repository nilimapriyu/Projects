import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { SignalRService } from '../../core/services/signalr.service';
import { BotConfig, BotStatus, Candle, MarketQuote, Order, Position, TradingMode, TradingSignal, WatchlistItem } from '../../core/models/trading.models';
import { HeaderComponent } from '../header/header.component';
import { ChartComponent } from '../chart/chart.component';
import { WatchlistComponent } from '../watchlist/watchlist.component';
import { SignalsComponent } from '../signals/signals.component';
import { PositionsComponent } from '../positions/positions.component';
import { OrdersComponent } from '../orders/orders.component';
import { SettingsModalComponent } from '../settings-modal/settings-modal.component';
import { TransactionsComponent } from '../transactions/transactions.component';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    HeaderComponent,
    ChartComponent,
    WatchlistComponent,
    SignalsComponent,
    PositionsComponent,
    OrdersComponent,
    SettingsModalComponent,
    TransactionsComponent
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

  // Active Navigation Tab: 'live' | 'testing' | 'transactions'
  activeTab: 'live' | 'testing' | 'transactions' = 'testing';
  TradingMode = TradingMode;

  // UI Flags
  isConnected: boolean = false;
  isSettingsOpen: boolean = false;

  private subs = new Subscription();

  constructor(
    private api: ApiService,
    private signalR: SignalRService
  ) {}

  ngOnInit(): void {
    this.loadInitialData();
    this.initSignalR();
  }

  private loadInitialData(): void {
    // Immediately load candles for initial symbol
    this.loadCandles(this.selectedSymbol);

    this.api.getBotStatus().subscribe({
      next: (s) => {
        this.status = s;
        if (s.mode === TradingMode.AngelOne) {
          this.activeTab = 'live';
        } else if (this.activeTab !== 'transactions') {
          this.activeTab = 'testing';
        }
      },
      error: () => {}
    });

    this.api.getBotConfig().subscribe({
      next: (c) => this.config = c,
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
        if (symbol === this.selectedSymbol && this.chartComponent) {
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
    this.loadCandles(symbol, this.selectedInterval);
  }

  public onIntervalChange(interval: string): void {
    this.selectedInterval = interval;
    this.loadCandles(this.selectedSymbol, interval);
  }

  public loadCandles(symbol: string, interval: string = this.selectedInterval): void {
    this.api.getCandles(symbol, interval, 100).subscribe({
      next: (candles) => {
        this.chartCandles = candles;
      },
      error: () => {}
    });
  }

  public selectTab(tab: 'live' | 'testing' | 'transactions'): void {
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
      next: (item) => this.watchlist.push(item)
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

  ngOnDestroy(): void {
    this.subs.unsubscribe();
    this.signalR.stopConnection();
  }
}
