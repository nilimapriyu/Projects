import { Component, OnInit, OnDestroy, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { SignalRService } from '../../core/services/signalr.service';
import { BacktestRequest, BacktestResult, BacktestTrade, BotConfig, BotStatus, Candle, ChartAiSuggestion, EmulatorActiveTrade, EmulatorAlert, MarketQuote, Order, OrderSide, OrderType, Position, TradingMode, TradingSignal, WatchlistItem, AiContextTradeAlert } from '../../core/models/trading.models';
import { HeaderComponent } from '../header/header.component';
import { ChartComponent } from '../chart/chart.component';
import { WatchlistComponent } from '../watchlist/watchlist.component';
import { SignalsComponent } from '../signals/signals.component';
import { PositionsComponent } from '../positions/positions.component';
import { OrdersComponent } from '../orders/orders.component';
import { SettingsModalComponent } from '../settings-modal/settings-modal.component';
import { TransactionsComponent } from '../transactions/transactions.component';
import { FnoDeskComponent } from '../fno-desk/fno-desk.component';
import { AiCopilotComponent } from '../ai-copilot/ai-copilot.component';
import { DocumentationModalComponent } from '../documentation-modal/documentation-modal.component';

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
    FnoDeskComponent,
    AiCopilotComponent,
    DocumentationModalComponent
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

  // Active Navigation Tab: 4 Clean Tabs ('stocks' | 'fno' | 'emulator' | 'historical') + 'transactions'
  activeTab: 'stocks' | 'fno' | 'emulator' | 'historical' | 'transactions' = 'stocks';
  TradingMode = TradingMode;
  stocksTradingMode: 'TEST' | 'LIVE' = 'TEST';
  isDarkMode: boolean = true;
  selectedExchange: 'NSE' | 'BSE' = 'NSE';
  quickStockSymbols: string[] = ['RELIANCE', 'TCS', 'INFY', 'HDFCBANK', 'ICICIBANK', 'SBIN', 'TATAMOTORS', 'BHARTIARTL'];

  // Historical Hover Details State
  hoveredTrade: BacktestTrade | null = null;
  hoverPos = { x: 0, y: 0 };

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

  // Real-Time Candle Replay Emulator State
  testingModeTab: 'EMULATOR' | 'BACKTEST' = 'EMULATOR';
  isEmulatorMode: boolean = false;
  isEmulating: boolean = false;
  isEmulatorLoading: boolean = false;
  emulatorSpeedMs: number = 800; // 1x = 1200ms, 2x = 800ms, 5x = 300ms, 10x = 100ms
  emulatorFullCandles: Candle[] = [];
  emulatorCurrentIndex: number = 0;
  private emulatorTimer: any = null;

  // Emulator Settings & Defaults
  emulatorTradingMode: 'TEST' | 'LIVE' = 'TEST'; // switch to test mode or live money
  requireUserApproval: boolean = true; // when user allow it its automatic buy and sell
  defaultStopLossPercent: number = 5.0; // bydefault use 5% stoploss
  defaultTargetProfitPercent: number = 15.0;

  // Real-time Notification Alert & Active Trade
  pendingAlert?: EmulatorAlert;
  activeTrade?: EmulatorActiveTrade;
  emulatorTrades: BacktestTrade[] = [];
  emulatorRealizedPnl: number = 0;
  emulatorNotification: string = '';
  private emulatorToastTimer: any = null;

  // UI Flags
  isConnected: boolean = false;
  isSettingsOpen: boolean = false;
  isAiCopilotOpen: boolean = false;
  isDocsOpen: boolean = false;

  get currentAiSymbol(): string {
    if (this.activeTab === 'fno') {
      return this.fnoUnderlying || 'NIFTY';
    }
    return this.selectedSymbol || 'RELIANCE';
  }

  get currentSelectedPrice(): number {
    const sym = this.currentAiSymbol;
    return this.quotes.get(sym)?.lastPrice || this.chartCandles[this.chartCandles.length - 1]?.close || 0;
  }

  get currentActiveMode(): 'TEST' | 'LIVE' {
    return this.status?.mode === TradingMode.AngelOne ? 'LIVE' : 'TEST';
  }

  private subs = new Subscription();

  constructor(
    private api: ApiService,
    private signalR: SignalRService
  ) {}

  ngOnInit(): void {
    const savedTheme = localStorage.getItem('tradepulse_theme');
    if (savedTheme) {
      this.isDarkMode = savedTheme === 'dark';
    } else {
      this.isDarkMode = true;
    }
    document.body.className = this.isDarkMode ? 'theme-dark' : 'theme-light';

    this.setDefaultBacktestDates();
    this.loadInitialData();
    this.initSignalR();
  }

  private setDefaultBacktestDates(): void {
    const today = new Date();
    let prevMonth = today.getMonth() - 1;
    let year = today.getFullYear();
    if (prevMonth < 0) {
      prevMonth = 11;
      year -= 1;
    }
    const start = new Date(year, prevMonth, 20);
    const end = new Date(year, prevMonth, 21);
    this.testStartDate = start.toISOString().split('T')[0];
    this.testEndDate = end.toISOString().split('T')[0];
  }

  public setPresetDateRange(preset: 'LAST_MONTH_25' | 'LAST_7_DAYS' | 'LAST_30_DAYS' | 'DATE_20'): void {
    const today = new Date();
    if (preset === 'DATE_20') {
      let prevMonth = today.getMonth() - 1;
      let year = today.getFullYear();
      if (prevMonth < 0) {
        prevMonth = 11;
        year -= 1;
      }
      const start = new Date(year, prevMonth, 20);
      const end = new Date(year, prevMonth, 21);
      this.testStartDate = start.toISOString().split('T')[0];
      this.testEndDate = end.toISOString().split('T')[0];
    } else if (preset === 'LAST_MONTH_25') {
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

  // --- REAL-TIME CANDLE REPLAY EMULATOR METHODS ---

  public showEmulatorToast(msg: string): void {
    this.emulatorNotification = msg;
    if (this.emulatorToastTimer) clearTimeout(this.emulatorToastTimer);
    this.emulatorToastTimer = setTimeout(() => {
      this.emulatorNotification = '';
    }, 6000);
  }

  public setEmulatorSpeed(ms: number): void {
    this.emulatorSpeedMs = ms;
    if (this.isEmulating) {
      this.pauseEmulator();
      this.resumeEmulator();
    }
  }

  public toggleEmulatorTradingMode(mode: 'TEST' | 'LIVE'): void {
    this.emulatorTradingMode = mode;
    if (mode === 'LIVE') {
      this.showEmulatorToast('⚠️ LIVE MONEY ACTIVATED: Approved orders in the emulator will place real orders on Angel One!');
    } else {
      this.showEmulatorToast('🧪 TEST MODE ACTIVATED: Orders are executed virtually with zero financial risk.');
    }
  }

  public startEmulator(): void {
    if (!this.testStartDate) {
      this.setDefaultBacktestDates();
    }

    const symbolToFetch = this.testAssetType === 'FNO' ? this.fnoUnderlying : this.selectedSymbol;
    this.isEmulatorLoading = true;
    this.isEmulatorMode = true;
    this.isBacktestMode = false;
    this.backtestResult = undefined;
    this.pendingAlert = undefined;
    this.activeTrade = undefined;
    this.emulatorTrades = [];
    this.emulatorRealizedPnl = 0;

    const startIso = new Date(this.testStartDate).toISOString();
    let endDateObj = new Date(this.testEndDate || this.testStartDate);
    if (this.testStartDate === this.testEndDate) {
      endDateObj.setDate(endDateObj.getDate() + 1);
    }
    const endIso = endDateObj.toISOString();

    this.api.getCandlesDateRange(symbolToFetch, this.testInterval, startIso, endIso).subscribe({
      next: (candles) => {
        this.isEmulatorLoading = false;
        if (!candles || candles.length < 5) {
          this.showEmulatorToast(`Sparse data returned for ${this.testStartDate}. Loading recent standard session candles for emulator.`);
          this.api.getCandles(symbolToFetch, this.testInterval, 60).subscribe({
            next: (recent) => {
              this.initializeEmulatorWithCandles(recent);
            },
            error: () => {
              this.isEmulatorLoading = false;
            }
          });
          return;
        }

        this.initializeEmulatorWithCandles(candles);
      },
      error: (err) => {
        console.error('Failed to load emulator candles', err);
        this.isEmulatorLoading = false;
        this.showEmulatorToast('Failed to fetch historical candles for emulator date.');
      }
    });
  }

  private initializeEmulatorWithCandles(candles: Candle[]): void {
    this.emulatorFullCandles = candles;
    this.emulatorCurrentIndex = Math.min(15, candles.length - 1);
    this.chartCandles = this.emulatorFullCandles.slice(0, this.emulatorCurrentIndex);
    this.isEmulating = true;
    this.runEmulatorLoop();
    this.showEmulatorToast(`▶️ Emulator Started: Replaying ${this.emulatorFullCandles.length} candles for ${this.testStartDate} (${this.testInterval})`);
  }

  public runEmulatorLoop(): void {
    if (this.emulatorTimer) clearInterval(this.emulatorTimer);
    this.emulatorTimer = setInterval(() => {
      this.stepEmulator();
    }, this.emulatorSpeedMs);
  }

  public pauseEmulator(): void {
    this.isEmulating = false;
    if (this.emulatorTimer) {
      clearInterval(this.emulatorTimer);
      this.emulatorTimer = null;
    }
  }

  public resumeEmulator(): void {
    if (this.emulatorCurrentIndex >= this.emulatorFullCandles.length) {
      this.showEmulatorToast('Replay already reached the end of the day. Click Reset to start again.');
      return;
    }
    this.isEmulating = true;
    this.runEmulatorLoop();
  }

  public resetEmulator(): void {
    this.pauseEmulator();
    this.isEmulatorMode = false;
    this.emulatorCurrentIndex = 0;
    this.emulatorFullCandles = [];
    this.pendingAlert = undefined;
    this.activeTrade = undefined;
    this.emulatorTrades = [];
    this.emulatorRealizedPnl = 0;
    this.resetToLiveMarketFeed();
    this.showEmulatorToast('↺ Emulator Reset to Live Market Feed');
  }

  public stepEmulator(): void {
    if (this.emulatorCurrentIndex >= this.emulatorFullCandles.length) {
      this.pauseEmulator();
      if (this.activeTrade) {
        this.autoSellActiveTrade('End of Replay Session (Automatic EOD Square-off)');
      }
      this.showEmulatorToast('🏁 Replay Complete: Reached end of historical dataset.');
      return;
    }

    this.emulatorCurrentIndex++;
    const currentWindow = this.emulatorFullCandles.slice(0, this.emulatorCurrentIndex);
    this.chartCandles = currentWindow;

    const currentCandle = this.emulatorFullCandles[this.emulatorCurrentIndex - 1];
    const prevCandle = this.emulatorFullCandles[this.emulatorCurrentIndex - 2];

    if (this.activeTrade) {
      this.monitorActiveTrade(currentCandle);
    }

    if (!this.activeTrade && !this.pendingAlert && currentWindow.length >= 21) {
      this.evaluateSignalTriggers(currentWindow, currentCandle, prevCandle);
    }
  }

  private monitorActiveTrade(candle: Candle): void {
    if (!this.activeTrade) return;

    let currentPrice = candle.close;
    if (this.activeTrade.isFno) {
      const spotDelta = candle.close - this.activeTrade.spotEntryPrice;
      const effectiveDelta = this.activeTrade.action === 'BUY_PE' ? -spotDelta : spotDelta;
      currentPrice = Math.max(5, Math.round((this.activeTrade.entryPrice + effectiveDelta * 0.52 - 0.2) * 100) / 100);
    }

    const pnlPercent = ((currentPrice - this.activeTrade.entryPrice) / this.activeTrade.entryPrice) * 100;
    this.activeTrade.currentPrice = currentPrice;
    this.activeTrade.currentPnl = Math.round((currentPrice - this.activeTrade.entryPrice) * this.activeTrade.quantity * 100) / 100;
    this.activeTrade.currentPnlPercent = Math.round(pnlPercent * 100) / 100;

    // Strict 5% Stop-Loss (as required: "bydefault use 5% stoploss")
    if (pnlPercent <= -this.defaultStopLossPercent) {
      this.autoSellActiveTrade(`🛡️ Strict 5% Stop-Loss Hit: Auto-sold at ₹${currentPrice} to prevent further drawdown.`);
      return;
    }

    // Good Time: Target Profit Achieved
    if (pnlPercent >= this.defaultTargetProfitPercent) {
      this.autoSellActiveTrade(`🎯 Target Profit (+${this.defaultTargetProfitPercent}%) Achieved: Auto-sold at optimal profit point!`);
      return;
    }

    // Bad Time: Intraday Trend Reversal
    if (this.chartCandles.length >= 22) {
      const closes = this.chartCandles.map(c => c.close);
      const ema9 = this.calcEma(closes, 9);
      const ema21 = this.calcEma(closes, 21);
      const idx = closes.length - 1;
      const bearCross = ema9[idx - 1] >= ema21[idx - 1] && ema9[idx] < ema21[idx];
      const bullCross = ema9[idx - 1] <= ema21[idx - 1] && ema9[idx] > ema21[idx];

      if ((this.activeTrade.action === 'BUY_CE' || this.activeTrade.action === 'BUY_STOCK') && bearCross) {
        this.autoSellActiveTrade('⚠️ Trend Reversal Cross (Bearish Shift): Looks bad time to hold, auto-sold to exit.');
        return;
      }
      if (this.activeTrade.action === 'BUY_PE' && bullCross) {
        this.autoSellActiveTrade('⚠️ Trend Reversal Cross (Bullish Shift): Looks bad time to hold PE, auto-sold to exit.');
        return;
      }
    }

    // Session Close at 15:15 IST
    const candleDate = new Date(candle.timestamp || candle.time || Date.now());
    if (candleDate.getHours() === 15 && candleDate.getMinutes() >= 15) {
      this.autoSellActiveTrade('⏰ 03:15 PM Intraday Close: Session ended, auto squared off.');
    }
  }

  private evaluateSignalTriggers(window: Candle[], candle: Candle, prevCandle: Candle): void {
    const closes = window.map(c => c.close);
    const ema9 = this.calcEma(closes, 9);
    const ema21 = this.calcEma(closes, 21);
    const idx = closes.length - 1;

    const bullCross = ema9[idx - 1] <= ema21[idx - 1] && ema9[idx] > ema21[idx];
    const bearCross = ema9[idx - 1] >= ema21[idx - 1] && ema9[idx] < ema21[idx];

    if (!bullCross && !bearCross) return;

    const isFno = this.testAssetType === 'FNO';
    const underlyingOrStock = isFno ? this.fnoUnderlying : this.selectedSymbol;
    let action: 'BUY_CE' | 'BUY_PE' | 'BUY_STOCK' = 'BUY_STOCK';
    let contractOrSymbol = underlyingOrStock;
    let entryPrice = candle.close;
    let lotSize = 1;
    let lots = 1;
    let quantity = 1;

    if (isFno) {
      action = bullCross ? 'BUY_CE' : 'BUY_PE';
      lotSize = underlyingOrStock === 'BANKNIFTY' ? 15 : 25;
      const step = underlyingOrStock === 'BANKNIFTY' ? 100 : 50;
      const strike = Math.round(candle.close / step) * step;
      contractOrSymbol = `${underlyingOrStock} ${strike} ${action === 'BUY_CE' ? 'CE' : 'PE'}`;

      entryPrice = Math.max(70, Math.round(candle.close * 0.0075 * 100) / 100);
      const oneLotCost = entryPrice * lotSize;
      const maxAlloc = (this.testCapital || 100000) * 0.35;
      lots = Math.max(1, Math.floor(maxAlloc / oneLotCost));
      quantity = lots * lotSize;
    } else {
      action = 'BUY_STOCK';
      contractOrSymbol = underlyingOrStock;
      const maxAlloc = (this.testCapital || 100000) * 0.30;
      quantity = Math.max(1, Math.floor(maxAlloc / entryPrice));
    }

    const stopLossPrice = Math.round(entryPrice * (1 - this.defaultStopLossPercent / 100) * 100) / 100;
    const targetPrice = Math.round(entryPrice * (1 + this.defaultTargetProfitPercent / 100) * 100) / 100;
    const expectedLossAmount = Math.round((entryPrice - stopLossPrice) * quantity * 100) / 100;
    const expectedProfitAmount = Math.round((targetPrice - entryPrice) * quantity * 100) / 100;

    const candleTimeStr = new Date(candle.timestamp || candle.time || Date.now()).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    const rationale = isFno 
      ? (bullCross 
          ? 'Spot Bullish Breakout (EMA 9 crossed above EMA 21). Prime time for CALL (CE) buying momentum.'
          : 'Spot Bearish Breakdown (EMA 9 crossed below EMA 21). Prime time for PUT (PE) buying momentum.')
      : 'EMA 9 crossed above EMA 21 with positive volume flow. Suitable time to BUY stock.';

    this.pendingAlert = {
      action,
      contractOrSymbol,
      underlyingOrStock,
      isFno,
      entryPrice,
      stopLossPrice,
      targetPrice,
      stopLossPercent: this.defaultStopLossPercent,
      targetProfitPercent: this.defaultTargetProfitPercent,
      expectedLossAmount,
      expectedProfitAmount,
      quantity,
      lots,
      lotSize,
      candleTime: candleTimeStr,
      rationale,
      timestamp: new Date(candle.timestamp || candle.time || Date.now()).toISOString()
    };

    this.playAlertChime();

    if (!this.requireUserApproval) {
      this.approveAlert(this.pendingAlert);
    } else {
      this.pauseEmulator();
    }
  }

  public approveAlert(alert: EmulatorAlert): void {
    const spotEntry = this.chartCandles[this.chartCandles.length - 1]?.close || alert.entryPrice;

    if (this.emulatorTradingMode === 'LIVE') {
      const orderPayload = {
        symbol: alert.contractOrSymbol,
        exchange: alert.isFno ? 'NFO' : 'NSE',
        side: OrderSide.Buy,
        type: OrderType.Market,
        quantity: alert.quantity,
        price: alert.entryPrice,
        stopLossPrice: alert.stopLossPrice,
        targetPrice: alert.targetPrice,
        mode: TradingMode.AngelOne
      };
      this.api.placeOrder(orderPayload).subscribe({
        next: () => {
          this.showEmulatorToast(`🚨 LIVE ANGEL ONE ORDER PLACED: BUY ${alert.contractOrSymbol} Qty: ${alert.quantity} @ ₹${alert.entryPrice}`);
        },
        error: (err) => {
          this.showEmulatorToast(`❌ Live Order Error: ${err?.error?.message || err?.message || 'Failed'}`);
        }
      });
    } else {
      this.showEmulatorToast(`🎯 TEST TRADE ENTERED: Bought ${alert.contractOrSymbol} (${alert.quantity} Qty) @ ₹${alert.entryPrice} with 5% Stop-Loss (₹${alert.stopLossPrice})`);
    }

    this.activeTrade = {
      action: alert.action,
      contractOrSymbol: alert.contractOrSymbol,
      underlyingOrStock: alert.underlyingOrStock,
      isFno: alert.isFno,
      entryPrice: alert.entryPrice,
      spotEntryPrice: spotEntry,
      currentPrice: alert.entryPrice,
      stopLossPrice: alert.stopLossPrice,
      targetPrice: alert.targetPrice,
      quantity: alert.quantity,
      lots: alert.lots,
      entryTime: alert.candleTime,
      currentPnl: 0,
      currentPnlPercent: 0,
      mode: this.emulatorTradingMode
    };

    this.pendingAlert = undefined;
    this.resumeEmulator();
  }

  public dismissAlert(): void {
    this.showEmulatorToast('Trade Recommendation Skipped by User.');
    this.pendingAlert = undefined;
    this.resumeEmulator();
  }

  public autoSellActiveTrade(reason: string): void {
    if (!this.activeTrade) return;

    const exitPrice = this.activeTrade.currentPrice;
    const pnl = this.activeTrade.currentPnl;
    const pnlPercent = this.activeTrade.currentPnlPercent;
    const currentCandle = this.chartCandles[this.chartCandles.length - 1];
    const exitTimeStr = currentCandle ? new Date(currentCandle.timestamp || currentCandle.time || Date.now()).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }) : 'Exit';

    if (this.emulatorTradingMode === 'LIVE') {
      const orderPayload = {
        symbol: this.activeTrade.contractOrSymbol,
        exchange: this.activeTrade.isFno ? 'NFO' : 'NSE',
        side: OrderSide.Sell,
        type: OrderType.Market,
        quantity: this.activeTrade.quantity,
        price: exitPrice,
        mode: TradingMode.AngelOne
      };
      this.api.placeOrder(orderPayload).subscribe({
        next: () => {
          this.showEmulatorToast(`🚨 LIVE ORDER EXITED: SOLD ${this.activeTrade?.contractOrSymbol} @ ₹${exitPrice}. P&L: ₹${pnl}`);
        },
        error: () => {}
      });
    }

    const trade: BacktestTrade = {
      entryTime: this.activeTrade.entryTime,
      exitTime: exitTimeStr,
      suitableBuyTime: `${this.activeTrade.entryTime} (Signal Trigger)`,
      suitableSellTime: `${exitTimeStr} (${pnl >= 0 ? 'Target Gain' : '5% Risk Stop'})`,
      durationFormatted: 'Intraday',
      side: this.activeTrade.action,
      action: this.activeTrade.action,
      instrumentType: this.activeTrade.isFno ? 'FNO_OPTION' : 'EQUITY',
      contractOrSymbol: this.activeTrade.contractOrSymbol,
      entryPrice: this.activeTrade.entryPrice,
      exitPrice: exitPrice,
      quantity: this.activeTrade.quantity,
      profitLoss: pnl,
      profitLossPercent: pnlPercent,
      strategy: 'Real-Time Emulator Strategy Flow',
      exitReason: reason
    };

    this.emulatorTrades.unshift(trade);
    this.emulatorRealizedPnl = Math.round((this.emulatorRealizedPnl + pnl) * 100) / 100;
    this.showEmulatorToast(`💰 Trade Closed: ${trade.contractOrSymbol} | P&L: ${pnl >= 0 ? '+' : ''}₹${pnl} (${pnlPercent}%) - ${reason}`);

    this.activeTrade = undefined;
  }

  private calcEma(prices: number[], period: number): number[] {
    const k = 2 / (period + 1);
    const emaArray: number[] = [];
    if (prices.length === 0) return emaArray;

    let ema = prices[0];
    emaArray.push(ema);
    for (let i = 1; i < prices.length; i++) {
      ema = prices[i] * k + ema * (1 - k);
      emaArray.push(ema);
    }
    return emaArray;
  }

  private playAlertChime(): void {
    try {
      const AudioContext = window.AudioContext || (window as any).webkitAudioContext;
      if (!AudioContext) return;
      const ctx = new AudioContext();

      const osc = ctx.createOscillator();
      const gain = ctx.createGain();

      osc.type = 'sine';
      osc.frequency.setValueAtTime(880, ctx.currentTime);
      osc.frequency.setValueAtTime(1320, ctx.currentTime + 0.12);

      gain.gain.setValueAtTime(0.15, ctx.currentTime);
      gain.gain.exponentialRampToValueAtTime(0.01, ctx.currentTime + 0.35);

      osc.connect(gain);
      gain.connect(ctx.destination);

      osc.start();
      osc.stop(ctx.currentTime + 0.36);
    } catch (e) {}
  }

  private loadInitialData(): void {
    this.loadCandles(this.selectedSymbol);

    this.api.getBotStatus().subscribe({
      next: (s) => {
        this.status = s;
        const isLive = s.mode === TradingMode.AngelOne;
        this.stocksTradingMode = isLive ? 'LIVE' : 'TEST';
        this.emulatorTradingMode = isLive ? 'LIVE' : 'TEST';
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
      this.signalR.botStatus$.subscribe(s => {
        this.status = s;
        const isLive = s.mode === TradingMode.AngelOne;
        this.stocksTradingMode = isLive ? 'LIVE' : 'TEST';
        this.emulatorTradingMode = isLive ? 'LIVE' : 'TEST';
      })
    );
  }

  selectedInterval: string = '5m';

  public toggleExchange(): void {
    this.setExchange(this.selectedExchange === 'NSE' ? 'BSE' : 'NSE');
  }

  public setExchange(ex: 'NSE' | 'BSE'): void {
    if (this.selectedExchange === ex) return;
    this.selectedExchange = ex;
    this.showEmulatorToast(`🏛️ Switched to ${ex} (${ex === 'NSE' ? 'National Stock Exchange' : 'Bombay Stock Exchange'})`);
    this.loadQuote(this.selectedSymbol);
    this.loadCandles(this.selectedSymbol, this.selectedInterval);
  }

  public loadQuote(symbol: string): void {
    this.api.getQuote(symbol, this.selectedExchange).subscribe({
      next: (q) => {
        if (q && q.lastPrice > 0) {
          this.quotes.set(symbol, q);
        }
      },
      error: () => {}
    });
  }

  public onSelectSymbol(symbol: string): void {
    this.selectedSymbol = symbol;
    this.loadQuote(symbol);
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

  isLoadingOlderCandles: boolean = false;

  public loadCandles(symbol: string, interval: string = this.selectedInterval): void {
    // Default load 1 month data for any stock and any segment (up to 2000 candles)
    this.api.getCandles(symbol, interval, 2000, this.selectedExchange).subscribe({
      next: (candles) => {
        this.chartCandles = candles;
      },
      error: () => {}
    });
  }

  public onScrollLeftReached(event: { earliestTimestamp: number; earliestDate: string }): void {
    if (this.isLoadingOlderCandles || this.isBacktestMode || this.isEmulatorMode) return;
    this.isLoadingOlderCandles = true;

    this.api.getOlderCandles(this.selectedSymbol, this.selectedInterval, event.earliestTimestamp, 500, this.selectedExchange).subscribe({
      next: (older) => {
        this.isLoadingOlderCandles = false;
        if (older && older.length > 0) {
          const existingTimes = new Set(this.chartCandles.map(c => {
            const t = c.timestamp || c.time;
            return typeof t === 'number' ? (t > 1e11 ? Math.floor(t / 1000) : t) : Math.floor(new Date(t || Date.now()).getTime() / 1000);
          }));

          const freshOlder = older.filter(c => {
            const t = c.timestamp || c.time;
            const sec = typeof t === 'number' ? (t > 1e11 ? Math.floor(t / 1000) : t) : Math.floor(new Date(t || Date.now()).getTime() / 1000);
            return !existingTimes.has(sec);
          });

          if (freshOlder.length > 0) {
            // Prepend older candles chronologically
            this.chartCandles = [...freshOlder, ...this.chartCandles];
          }
        }
      },
      error: (err) => {
        console.warn('Failed to load older candles', err);
        this.isLoadingOlderCandles = false;
      }
    });
  }

  public selectTab(tab: 'stocks' | 'fno' | 'emulator' | 'historical' | 'transactions'): void {
    this.activeTab = tab;
  }

  public toggleStocksTradingMode(mode?: 'TEST' | 'LIVE'): void {
    if (mode) {
      this.stocksTradingMode = mode;
    } else {
      this.stocksTradingMode = this.stocksTradingMode === 'TEST' ? 'LIVE' : 'TEST';
    }
    const targetMode = this.stocksTradingMode === 'LIVE' ? TradingMode.AngelOne : TradingMode.Paper;
    this.onToggleMode(targetMode);
  }

  public onThemeChange(isDark: boolean): void {
    this.isDarkMode = isDark;
    localStorage.setItem('tradepulse_theme', isDark ? 'dark' : 'light');
    document.body.className = isDark ? 'theme-dark' : 'theme-light';
    if (this.chartComponent) {
      this.chartComponent.applyChartTheme();
    }
  }

  public onTradeHover(trade: BacktestTrade, event: MouseEvent): void {
    this.hoveredTrade = trade;
    this.hoverPos = {
      x: event.clientX,
      y: event.clientY
    };
  }

  public onTradeMouseMove(event: MouseEvent): void {
    if (this.hoveredTrade) {
      this.hoverPos = {
        x: event.clientX,
        y: event.clientY
      };
    }
  }

  public onTradeLeave(): void {
    this.hoveredTrade = null;
  }

  public onAddStock(stock: { symbol: string; token: string }): void {
    this.api.addWatchlistStock({
      symbol: stock.symbol,
      exchange: this.selectedExchange,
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
    const isLive = mode === TradingMode.AngelOne;
    if (isLive) {
      const confirmLive = confirm('⚠️ SWITCH TO LIVE REAL MONEY ENVIRONMENT?\n\nReal orders will be placed with real funds through Angel One API with your configured capital limits.\n\nProceed to trade with LIVE MONEY?');
      if (!confirmLive) return;
    }

    this.api.updateBotConfig({ mode }).subscribe({
      next: () => {
        if (this.status) this.status.mode = mode;
        this.stocksTradingMode = isLive ? 'LIVE' : 'TEST';
        this.emulatorTradingMode = isLive ? 'LIVE' : 'TEST';
        const modeLabel = isLive ? '🔴 LIVE REAL MONEY (Angel One)' : '🧪 TEST VIRTUAL ENV (Paper Trading)';
        this.showEmulatorToast(`🌐 GLOBAL ENVIRONMENT SWITCHED: All features, tabs, orders, emulator, and AI trades are now operating in ${modeLabel}!`);
      },
      error: (err) => {
        this.showEmulatorToast(`❌ Failed to switch global environment: ${err?.error?.message || err?.message || 'Error'}`);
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

  public exportHistoricalTradesToExcel(): void {
    const tradesToExport = (this.backtestResult?.trades && this.backtestResult.trades.length > 0) 
      ? this.backtestResult.trades 
      : this.emulatorTrades;

    if (!tradesToExport || tradesToExport.length === 0) {
      alert('No historical trade records available to export. Run a historical test or emulator first.');
      return;
    }

    const headers = [
      'Trade #',
      'Segment',
      'Contract / Symbol',
      'Action Signal',
      'Entry Date (IST)',
      'Entry Time (IST)',
      'Exit Date (IST)',
      'Exit Time (IST)',
      'Holding Duration',
      'Quantity',
      'Entry Price (INR)',
      'Exit Price (INR)',
      'Target Price (INR)',
      'Stop Loss Price (INR)',
      'Expected Profit (INR)',
      'Expected Loss (INR)',
      'Realized P&L (INR)',
      'Return (%)',
      'Trade Outcome',
      'Entry Technical Rationale',
      'Exit Trigger Reason',
      'Strategy Used'
    ];

    const rows = tradesToExport.map((t, idx) => {
      const isFno = t.instrumentType === 'FNO_OPTION' || (t.contractOrSymbol && (t.contractOrSymbol.includes('CE') || t.contractOrSymbol.includes('PE')));
      const segment = isFno ? 'F&O Options' : 'Equity Stock';
      
      let actionLabel = t.action || t.side || 'BUY';
      if (actionLabel === 'BUY_CE' || (actionLabel === 'BUY' && t.contractOrSymbol?.includes('CE'))) actionLabel = 'BUY CALL (CE)';
      else if (actionLabel === 'BUY_PE' || (actionLabel === 'BUY' && t.contractOrSymbol?.includes('PE'))) actionLabel = 'BUY PUT (PE)';
      else if (actionLabel === 'SELL_CE' || (actionLabel === 'SELL' && t.contractOrSymbol?.includes('CE'))) actionLabel = 'SELL CALL (CE)';
      else if (actionLabel === 'SELL_PE' || (actionLabel === 'SELL' && t.contractOrSymbol?.includes('PE'))) actionLabel = 'SELL PUT (PE)';
      else if (actionLabel === 'BUY_STOCK' || actionLabel === 'BUY') actionLabel = 'BUY STOCK';
      else if (actionLabel === 'SELL_STOCK' || actionLabel === 'SELL') actionLabel = 'SELL STOCK';

      const entryDateObj = t.entryTime ? new Date(t.entryTime) : new Date();
      const exitDateObj = t.exitTime ? new Date(t.exitTime) : new Date();

      const entryDateStr = entryDateObj.toLocaleDateString('en-GB');
      const entryTimeStr = entryDateObj.toLocaleTimeString('en-IN', { hour: '2-digit', minute: '2-digit', second: '2-digit' });
      const exitDateStr = exitDateObj.toLocaleDateString('en-GB');
      const exitTimeStr = exitDateObj.toLocaleTimeString('en-IN', { hour: '2-digit', minute: '2-digit', second: '2-digit' });

      const durationStr = t.durationFormatted || `${t.durationMinutes || 0} mins`;
      const entryPrice = Math.round((t.entryPrice || 0) * 100) / 100;
      const exitPrice = Math.round((t.exitPrice || 0) * 100) / 100;
      const stopLossPrice = Math.round((t.stopLossPrice || entryPrice * 0.95) * 100) / 100;
      const targetPrice = Math.round((t.targetPrice || entryPrice * 1.15) * 100) / 100;
      const quantity = t.quantity || 1;

      const expectedLoss = Math.round((entryPrice - stopLossPrice) * quantity * 100) / 100;
      const expectedProfit = Math.round((targetPrice - entryPrice) * quantity * 100) / 100;
      const pnl = Math.round((t.profitLoss || 0) * 100) / 100;
      const pnlPercent = Math.round((t.profitLossPercent || 0) * 100) / 100;
      const outcome = pnl >= 0 ? 'PROFIT' : 'LOSS';

      const rationale = (t.buyTriggerRationale || 'Technical Trend Momentum Breakout').replace(/"/g, '""');
      const exitReason = (t.exitReason || 'Signal Target/Reversal').replace(/"/g, '""');
      const strategy = (t.strategy || 'TradePulse SuperTrend & EMA Strategy').replace(/"/g, '""');
      const contract = (t.contractOrSymbol || (this.testAssetType === 'FNO' ? this.fnoUnderlying : this.selectedSymbol)).replace(/"/g, '""');

      return [
        idx + 1,
        `"${segment}"`,
        `"${contract}"`,
        `"${actionLabel}"`,
        `"${entryDateStr}"`,
        `"${entryTimeStr}"`,
        `"${exitDateStr}"`,
        `"${exitTimeStr}"`,
        `"${durationStr}"`,
        quantity,
        entryPrice.toFixed(2),
        exitPrice.toFixed(2),
        targetPrice.toFixed(2),
        stopLossPrice.toFixed(2),
        expectedProfit.toFixed(2),
        expectedLoss.toFixed(2),
        pnl.toFixed(2),
        pnlPercent.toFixed(2) + '%',
        `"${outcome}"`,
        `"${rationale}"`,
        `"${exitReason}"`,
        `"${strategy}"`
      ].join(',');
    });

    const totalTrades = tradesToExport.length;
    const wins = tradesToExport.filter(t => t.profitLoss > 0).length;
    const losses = tradesToExport.filter(t => t.profitLoss <= 0).length;
    const totalPnl = Math.round(tradesToExport.reduce((acc, t) => acc + (t.profitLoss || 0), 0) * 100) / 100;
    const winRate = totalTrades > 0 ? Math.round((wins / totalTrades) * 10000) / 100 : 0;
    const initialCap = this.backtestResult?.initialCapital || this.testCapital || 100000;
    const finalCap = Math.round((initialCap + totalPnl) * 100) / 100;
    const retPercent = Math.round((totalPnl / initialCap) * 10000) / 100;

    const summarySection = [
      '',
      '--- PERFORMANCE & RISK SUMMARY REPORT ---',
      `"Report Generated","${new Date().toLocaleString('en-IN', { timeZone: 'Asia/Kolkata' })} (IST)"`,
      `"Analysis Segment","${this.testAssetType === 'FNO' ? 'F&O Options Desk' : 'Equity Stock'}"`,
      `"Target Instrument","${this.testAssetType === 'FNO' ? this.fnoUnderlying : this.selectedSymbol}"`,
      `"Timeframe Interval","${this.testInterval}"`,
      `"Historical Period","${this.testStartDate} to ${this.testEndDate}"`,
      `"Initial Allocated Capital (INR)",${initialCap.toFixed(2)}`,
      `"Final Ending Capital (INR)",${finalCap.toFixed(2)}`,
      `"Total Net Profit / Loss (INR)",${totalPnl.toFixed(2)}`,
      `"Overall Return On Investment (%)",${retPercent.toFixed(2)}%`,
      `"Total Executed Trades",${totalTrades}`,
      `"Profitable Trades (Wins)",${wins}`,
      `"Losing Trades",${losses}`,
      `"Win Rate (%)",${winRate.toFixed(2)}%`,
      `"Strict Stop Loss Rule","5.0% Stop Loss Enforced"`,
      `"Profit Target Rule","15.0% Target Profit"`
    ];

    const csvContent = '\uFEFF' + [headers.join(','), ...rows, ...summarySection].join('\r\n');
    const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    const targetSymbol = this.testAssetType === 'FNO' ? this.fnoUnderlying : this.selectedSymbol;
    link.setAttribute('download', `TradePulse_${targetSymbol}_Historical_Report_${this.testStartDate || 'export'}_to_${this.testEndDate || 'recent'}.csv`);
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
    URL.revokeObjectURL(url);
  }

  public exportBacktestTradesToExcel(): void {
    this.exportHistoricalTradesToExcel();
  }

  public onChartBuyExecuted(suggestion: ChartAiSuggestion): void {
    const capitalLimit = this.config?.maxCapitalPerTrade || this.testCapital || 25000;
    const qty = Math.max(1, Math.floor(capitalLimit / Math.max(1, suggestion.entryPrice)));
    const isFno = suggestion.contractOrSymbol.includes('CE') || suggestion.contractOrSymbol.includes('PE') || suggestion.contractOrSymbol.includes('NIFTY');
    const isLive = this.status?.mode === TradingMode.AngelOne || (this.activeTab === 'stocks' && this.stocksTradingMode === 'LIVE') || (this.activeTab === 'emulator' && this.emulatorTradingMode === 'LIVE');

    this.api.placeOrder({
      symbol: suggestion.contractOrSymbol,
      exchange: isFno ? 'NFO' : this.selectedExchange,
      side: OrderSide.Buy,
      type: OrderType.Market,
      quantity: qty,
      price: suggestion.entryPrice,
      stopLossPrice: suggestion.stopLossPrice,
      targetPrice: suggestion.targetPrice,
      mode: isLive ? TradingMode.AngelOne : TradingMode.Paper
    }).subscribe({
      next: () => {
        this.showEmulatorToast(`🎯 Chart Order Executed: BUY ${suggestion.contractOrSymbol} Qty: ${qty} @ ₹${suggestion.entryPrice} with 5% Stop-loss`);
      },
      error: (err) => {
        this.showEmulatorToast(`❌ Chart Order Failed: ${err?.error?.message || err?.message || 'Failed'}`);
      }
    });
  }

  public onChartSellExecuted(suggestion: ChartAiSuggestion): void {
    const capitalLimit = this.config?.maxCapitalPerTrade || this.testCapital || 25000;
    const qty = Math.max(1, Math.floor(capitalLimit / Math.max(1, suggestion.entryPrice)));
    const isFno = suggestion.contractOrSymbol.includes('CE') || suggestion.contractOrSymbol.includes('PE') || suggestion.contractOrSymbol.includes('NIFTY');
    const isLive = this.status?.mode === TradingMode.AngelOne || (this.activeTab === 'stocks' && this.stocksTradingMode === 'LIVE') || (this.activeTab === 'emulator' && this.emulatorTradingMode === 'LIVE');

    this.api.placeOrder({
      symbol: suggestion.contractOrSymbol,
      exchange: isFno ? 'NFO' : this.selectedExchange,
      side: OrderSide.Sell,
      type: OrderType.Market,
      quantity: qty,
      price: suggestion.entryPrice,
      mode: isLive ? TradingMode.AngelOne : TradingMode.Paper
    }).subscribe({
      next: () => {
        this.showEmulatorToast(`🔻 Chart Order Executed: SELL / EXIT ${suggestion.contractOrSymbol} Qty: ${qty} @ ₹${suggestion.entryPrice}`);
      },
      error: (err) => {
        this.showEmulatorToast(`❌ Chart Exit Failed: ${err?.error?.message || err?.message || 'Failed'}`);
      }
    });
  }

  public handleAiExecuteTrade(alert: AiContextTradeAlert): void {
    const isLive = this.currentActiveMode === 'LIVE' || this.status?.mode === TradingMode.AngelOne;
    const isFno = alert.contextType === 'FNO' || alert.symbolOrContract.includes('CE') || alert.symbolOrContract.includes('PE') || alert.symbolOrContract.includes('NIFTY');
    const exchange = isFno ? 'NFO' : this.selectedExchange;
    const side = (alert.action === 'BUY_CE' || alert.action === 'BUY_PE' || alert.action === 'BUY_STOCK') 
                 ? OrderSide.Buy 
                 : OrderSide.Sell;

    const orderPayload = {
      symbol: alert.symbolOrContract,
      exchange: exchange,
      side: side,
      type: OrderType.Market,
      quantity: alert.recommendedQuantity || 1,
      price: alert.entryPrice,
      stopLossPrice: alert.stopLossPrice,
      targetPrice: alert.targetPrice,
      mode: isLive ? TradingMode.AngelOne : TradingMode.Paper
    };

    this.api.placeOrder(orderPayload).subscribe({
      next: () => {
        this.showEmulatorToast(`🚀 AI Trade Placed: ${alert.actionLabel} ${alert.symbolOrContract} Qty: ${alert.recommendedQuantity} @ ₹${alert.entryPrice}. 5% SL (₹${alert.stopLossPrice}) & Auto-Sell Guardian active!`);
        this.loadInitialData();
      },
      error: (err) => {
        this.showEmulatorToast(`❌ AI Trade Order Failed: ${err?.error?.message || err?.message || 'Error executing order'}`);
      }
    });
  }

  ngOnDestroy(): void {
    if (this.emulatorTimer) clearInterval(this.emulatorTimer);
    if (this.emulatorToastTimer) clearTimeout(this.emulatorToastTimer);
    this.subs.unsubscribe();
    this.signalR.stopConnection();
  }
}
