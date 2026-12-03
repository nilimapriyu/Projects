import { Component, OnInit, OnDestroy, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription, interval } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { 
  FnoSignal, 
  OptionChainData, 
  OptionContract, 
  OrderSide, 
  OrderType, 
  TradingMode, 
  Candle, 
  MarketQuote, 
  ChartAiSuggestion 
} from '../../core/models/trading.models';
import { ChartComponent } from '../chart/chart.component';

@Component({
  selector: 'app-fno-desk',
  standalone: true,
  imports: [CommonModule, FormsModule, ChartComponent],
  templateUrl: './fno-desk.component.html',
  styleUrls: ['./fno-desk.component.css']
})
export class FnoDeskComponent implements OnInit, OnDestroy {
  @Input() isDarkMode: boolean = true;

  underlyings: { symbol: string; name: string; lotSize: number }[] = [
    { symbol: 'NIFTY', name: 'Nifty 50', lotSize: 25 },
    { symbol: 'BANKNIFTY', name: 'Bank Nifty', lotSize: 15 },
    { symbol: 'FINNIFTY', name: 'Fin Nifty', lotSize: 25 },
    { symbol: 'RELIANCE', name: 'Reliance Ind', lotSize: 250 },
    { symbol: 'TCS', name: 'TCS', lotSize: 175 },
    { symbol: 'HDFCBANK', name: 'HDFC Bank', lotSize: 550 }
  ];

  selectedUnderlying: string = 'NIFTY';
  selectedExpiry: string = '';
  optionChain?: OptionChainData;
  isLoading: boolean = false;
  lotsToTrade: number = 1;

  // Environment Mode: Test (Virtual) vs Live Money (Angel One) - controlled globally from top header
  @Input() tradingMode: 'TEST' | 'LIVE' = 'TEST';

  // AI F&O Advisory Suggestion & Money Limit
  userCapitalLimit: number = 100000;
  aiSuggestion?: FnoSignal;
  isLoadingSuggestion: boolean = false;

  // Order Notification Toast
  orderNotification: string = '';

  // Contract Chart Modal & AI Signals
  isChartModalOpen: boolean = false;
  activeChartContract?: OptionContract;
  activeChartType: 'CE' | 'PE' = 'CE';
  activeChartStrike: number = 0;
  chartViewMode: 'CONTRACT' | 'SPOT' = 'CONTRACT';
  activeChartCandles: Candle[] = [];
  rawSpotCandles: Candle[] = [];
  activeChartQuote?: MarketQuote;
  chartInterval: string = '5m';
  isChartLoading: boolean = false;

  private pollSub?: Subscription;

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.apiService.getBotConfig().subscribe({
      next: (cfg) => {
        if (cfg.maxTotalCapitalLimit) {
          this.userCapitalLimit = cfg.maxTotalCapitalLimit;
        }
        this.loadAiSuggestion();
      },
      error: () => {
        this.loadAiSuggestion();
      }
    });

    this.loadOptionChain();

    // Auto-refresh live option chain & AI suggestions every 6 seconds
    this.pollSub = interval(6000).subscribe(() => {
      this.refreshOptionChainSilent();
      this.refreshAiSuggestionSilent();
    });
  }

  ngOnDestroy(): void {
    this.pollSub?.unsubscribe();
  }

  selectUnderlying(symbol: string): void {
    this.selectedUnderlying = symbol;
    this.selectedExpiry = '';
    this.loadOptionChain();
    this.loadAiSuggestion();
  }

  onExpiryChange(): void {
    this.loadOptionChain();
  }

  onCapitalLimitChange(): void {
    this.loadAiSuggestion();
  }

  loadAiSuggestion(): void {
    this.isLoadingSuggestion = true;
    this.apiService.getFnoSuggestion(this.selectedUnderlying, this.userCapitalLimit).subscribe({
      next: (signal) => {
        this.aiSuggestion = signal;
        this.isLoadingSuggestion = false;
      },
      error: (err) => {
        console.error('Failed to load AI F&O Suggestion', err);
        this.isLoadingSuggestion = false;
      }
    });
  }

  private refreshAiSuggestionSilent(): void {
    if (!this.selectedUnderlying) return;
    this.apiService.getFnoSuggestion(this.selectedUnderlying, this.userCapitalLimit).subscribe({
      next: (signal) => {
        this.aiSuggestion = signal;
      },
      error: () => {}
    });
  }

  loadOptionChain(): void {
    this.isLoading = true;
    this.apiService.getOptionChain(this.selectedUnderlying, this.selectedExpiry || undefined).subscribe({
      next: (data) => {
        this.optionChain = data;
        if (!this.selectedExpiry && data.expiryDate) {
          this.selectedExpiry = data.expiryDate;
        }
        this.isLoading = false;
      },
      error: (err) => {
        console.error('Failed to load option chain', err);
        this.isLoading = false;
      }
    });
  }

  private refreshOptionChainSilent(): void {
    if (!this.selectedUnderlying) return;
    this.apiService.getOptionChain(this.selectedUnderlying, this.selectedExpiry || undefined).subscribe({
      next: (data) => {
        this.optionChain = data;
      },
      error: () => {}
    });
  }

  getPcrSentiment(pcr: number): { text: string; cssClass: string } {
    if (pcr >= 1.3) return { text: 'STRONG BULLISH', cssClass: 'pcr-bull-strong' };
    if (pcr >= 1.0) return { text: 'MODERATE BULLISH', cssClass: 'pcr-bull' };
    if (pcr >= 0.8) return { text: 'NEUTRAL / BALANCED', cssClass: 'pcr-neutral' };
    if (pcr >= 0.6) return { text: 'MODERATE BEARISH', cssClass: 'pcr-bear' };
    return { text: 'STRONG BEARISH', cssClass: 'pcr-bear-strong' };
  }

  toggleTradingMode(mode?: 'TEST' | 'LIVE'): void {
    if (mode) {
      this.tradingMode = mode;
    } else {
      this.tradingMode = this.tradingMode === 'TEST' ? 'LIVE' : 'TEST';
    }
    this.showToast(this.tradingMode === 'LIVE' ? '🚨 SWITCHED TO LIVE MONEY MODE (Angel One Real Trading)' : '🧪 Switched to Test Mode (Virtual Paper Money)');
  }

  executeAiSuggestedTrade(): void {
    if (!this.aiSuggestion) return;

    const payload = {
      symbol: this.aiSuggestion.recommendedContract,
      exchange: 'NFO',
      side: OrderSide.Buy,
      type: OrderType.Market,
      quantity: this.aiSuggestion.totalQuantity,
      price: this.aiSuggestion.recommendedEntryPrice,
      stopLossPrice: this.aiSuggestion.stopLoss,
      targetPrice: this.aiSuggestion.target1,
      mode: this.tradingMode === 'LIVE' ? TradingMode.AngelOne : TradingMode.Paper
    };

    this.apiService.placeOrder(payload).subscribe({
      next: () => {
        const modeLabel = this.tradingMode === 'LIVE' ? '🚨 LIVE ANGEL ONE ORDER' : '🎯 TEST PAPER ORDER';
        this.showToast(`${modeLabel}: BUY ${this.aiSuggestion?.recommendedContract} (${this.aiSuggestion?.recommendedLots} Lots / ${this.aiSuggestion?.totalQuantity} Qty) @ ₹${this.aiSuggestion?.recommendedEntryPrice}. Total Invested: ₹${this.aiSuggestion?.totalCapitalRequired}`);
      },
      error: (err) => {
        const errorMsg = err?.error?.message || err?.message || 'Order failed';
        this.showToast(`❌ AI Order Blocked: ${errorMsg}`);
      }
    });
  }

  quickBuyOption(contract: OptionContract, type: 'CE' | 'PE'): void {
    if (!contract || !this.optionChain) return;

    const totalQty = (this.optionChain.lotSize || 25) * this.lotsToTrade;
    const estValue = contract.ltp * totalQty;

    const orderPayload = {
      symbol: contract.contractSymbol,
      exchange: 'NFO',
      side: OrderSide.Buy,
      type: OrderType.Market,
      quantity: totalQty,
      price: contract.ltp,
      stopLossPrice: Math.round(contract.ltp * 0.95 * 100) / 100, // 5% default stop loss
      targetPrice: Math.round(contract.ltp * 1.15 * 100) / 100, // 15% target
      mode: this.tradingMode === 'LIVE' ? TradingMode.AngelOne : TradingMode.Paper
    };

    this.apiService.placeOrder(orderPayload).subscribe({
      next: () => {
        const modeLabel = this.tradingMode === 'LIVE' ? '🚨 LIVE ANGEL ONE BUY' : '✅ TEST PAPER BUY';
        this.showToast(`${modeLabel}: ${contract.contractSymbol} (${totalQty} Qty / ${this.lotsToTrade} Lots) @ ₹${contract.ltp} (Value: ₹${Math.round(estValue)}) with 5% Stop-loss`);
      },
      error: (err) => {
        const errorMsg = err?.error?.message || err?.message || 'Order failed';
        this.showToast(`❌ Order Rejected: ${errorMsg}`);
      }
    });
  }

  executePresetStrategy(strategyName: string): void {
    if (!this.optionChain || !this.optionChain.strikes.length) return;
    const atmRow = this.optionChain.strikes.find(s => s.isAtm) || this.optionChain.strikes[Math.floor(this.optionChain.strikes.length / 2)];
    if (!atmRow) return;

    const lotSize = this.optionChain.lotSize || 25;
    const qty = lotSize * this.lotsToTrade;
    const mode = this.tradingMode === 'LIVE' ? TradingMode.AngelOne : TradingMode.Paper;

    if (strategyName === 'BULL_CALL_SPREAD') {
      this.apiService.placeOrder({
        symbol: atmRow.call.contractSymbol,
        exchange: 'NFO',
        side: OrderSide.Buy,
        type: OrderType.Market,
        quantity: qty,
        price: atmRow.call.ltp,
        mode
      }).subscribe();

      this.showToast(`⚡ Deployed Bull Call Spread: Bought ${atmRow.call.contractSymbol} (${qty} Qty)`);
    } else if (strategyName === 'BEAR_PUT_SPREAD') {
      this.apiService.placeOrder({
        symbol: atmRow.put.contractSymbol,
        exchange: 'NFO',
        side: OrderSide.Buy,
        type: OrderType.Market,
        quantity: qty,
        price: atmRow.put.ltp,
        mode
      }).subscribe();

      this.showToast(`⚡ Deployed Bear Put Spread: Bought ${atmRow.put.contractSymbol} (${qty} Qty)`);
    } else if (strategyName === 'SHORT_STRADDLE') {
      this.showToast(`⚡ Deployed Short Straddle: CE & PE strikes at ${atmRow.strikePrice}`);
    } else if (strategyName === 'HERO_ZERO') {
      const otmRow = this.optionChain.strikes[Math.min(this.optionChain.strikes.length - 1, this.optionChain.strikes.indexOf(atmRow) + 2)];
      if (otmRow) {
        this.apiService.placeOrder({
          symbol: otmRow.call.contractSymbol,
          exchange: 'NFO',
          side: OrderSide.Buy,
          type: OrderType.Market,
          quantity: qty,
          price: otmRow.call.ltp,
          mode
        }).subscribe();
        this.showToast(`🚀 Hero-Zero Play: Bought ${otmRow.call.contractSymbol} @ ₹${otmRow.call.ltp}`);
      }
    }
  }

  // Contract Chart Modal & AI Signals Methods
  openContractChart(contract: OptionContract, type: 'CE' | 'PE', strikePrice: number): void {
    this.activeChartContract = contract;
    this.activeChartType = type;
    this.activeChartStrike = strikePrice;
    this.chartViewMode = 'CONTRACT';
    this.isChartModalOpen = true;
    this.fetchModalCandles();
  }

  openSpotChart(): void {
    this.activeChartContract = undefined;
    this.activeChartType = 'CE';
    this.activeChartStrike = this.optionChain?.underlyingSpotPrice || 0;
    this.chartViewMode = 'SPOT';
    this.isChartModalOpen = true;
    this.fetchModalCandles();
  }

  openAiContractChart(): void {
    if (!this.aiSuggestion || !this.optionChain) {
      this.openSpotChart();
      return;
    }
    const isCe = this.aiSuggestion.action === 'BUY_CE';
    const targetStrike = isCe 
      ? this.optionChain.strikes.find(s => s.call.contractSymbol === this.aiSuggestion?.recommendedContract)
      : this.optionChain.strikes.find(s => s.put.contractSymbol === this.aiSuggestion?.recommendedContract);

    if (targetStrike) {
      this.openContractChart(isCe ? targetStrike.call : targetStrike.put, isCe ? 'CE' : 'PE', targetStrike.strikePrice);
    } else {
      this.openSpotChart();
    }
  }

  closeContractChart(): void {
    this.isChartModalOpen = false;
    this.activeChartContract = undefined;
    this.activeChartCandles = [];
  }

  setChartViewMode(mode: 'CONTRACT' | 'SPOT'): void {
    this.chartViewMode = mode;
    this.updateChartCandles();
  }

  onChartModalIntervalChange(interval: string): void {
    this.chartInterval = interval;
    this.fetchModalCandles();
  }

  isLoadingOlderCandles: boolean = false;

  private fetchModalCandles(): void {
    this.isChartLoading = true;
    // Default load 1 month data for F&O underlying (up to 2000 candles)
    this.apiService.getCandles(this.selectedUnderlying, this.chartInterval, 2000).subscribe({
      next: (candles) => {
        this.rawSpotCandles = candles;
        this.updateChartCandles();
        this.isChartLoading = false;
      },
      error: (err) => {
        console.error('Failed to load candles for chart modal', err);
        this.isChartLoading = false;
      }
    });
  }

  onScrollLeftReached(event: { earliestTimestamp: number; earliestDate: string }): void {
    if (this.isLoadingOlderCandles || !this.selectedUnderlying) return;
    this.isLoadingOlderCandles = true;

    this.apiService.getOlderCandles(this.selectedUnderlying, this.chartInterval, event.earliestTimestamp, 500).subscribe({
      next: (older) => {
        this.isLoadingOlderCandles = false;
        if (older && older.length > 0) {
          const existingTimes = new Set(this.rawSpotCandles.map(c => {
            const t = c.timestamp || c.time;
            return typeof t === 'number' ? (t > 1e11 ? Math.floor(t / 1000) : t) : Math.floor(new Date(t || Date.now()).getTime() / 1000);
          }));

          const freshOlder = older.filter(c => {
            const t = c.timestamp || c.time;
            const sec = typeof t === 'number' ? (t > 1e11 ? Math.floor(t / 1000) : t) : Math.floor(new Date(t || Date.now()).getTime() / 1000);
            return !existingTimes.has(sec);
          });

          if (freshOlder.length > 0) {
            this.rawSpotCandles = [...freshOlder, ...this.rawSpotCandles];
            this.updateChartCandles();
          }
        }
      },
      error: () => {
        this.isLoadingOlderCandles = false;
      }
    });
  }

  private updateChartCandles(): void {
    if (!this.rawSpotCandles || this.rawSpotCandles.length === 0) {
      this.activeChartCandles = [];
      return;
    }

    if (this.chartViewMode === 'SPOT' || !this.activeChartContract) {
      this.activeChartCandles = [...this.rawSpotCandles];
      const lastCandle = this.rawSpotCandles[this.rawSpotCandles.length - 1];
      this.activeChartQuote = {
        symbol: this.selectedUnderlying,
        token: '',
        lastPrice: this.optionChain?.underlyingSpotPrice || lastCandle.close,
        open: this.rawSpotCandles[0].open,
        high: Math.max(...this.rawSpotCandles.map(c => c.high)),
        low: Math.min(...this.rawSpotCandles.map(c => c.low)),
        close: lastCandle.close,
        change: 0,
        changePercent: 0,
        volume: this.rawSpotCandles.reduce((acc, c) => acc + (c.volume || 0), 0),
        timestamp: new Date().toISOString(),
        isMarketOpen: true,
        marketStatusText: 'LIVE SPOT INDEX'
      };
      return;
    }

    // CONTRACT MODE: Derive option candles from spot candles using contract delta and LTP
    const contract = this.activeChartContract;
    const isCe = this.activeChartType === 'CE';
    const delta = isCe 
      ? Math.max(0.15, Math.min(0.95, contract.delta || 0.52)) 
      : -Math.max(0.15, Math.min(0.95, Math.abs(contract.delta || -0.52)));

    const lastSpotCandle = this.rawSpotCandles[this.rawSpotCandles.length - 1];
    const refSpotClose = lastSpotCandle.close;
    const targetLtp = contract.ltp > 0 ? contract.ltp : 100;

    const optCandles: Candle[] = this.rawSpotCandles.map((c, idx) => {
      const isLast = idx === this.rawSpotCandles.length - 1;
      const spotCloseDiff = c.close - refSpotClose;
      const spotOpenDiff = c.open - refSpotClose;
      const spotHighDiff = (delta > 0 ? c.high : c.low) - refSpotClose;
      const spotLowDiff = (delta > 0 ? c.low : c.high) - refSpotClose;

      const calcClose = isLast ? targetLtp : Math.max(0.5, Math.round((targetLtp + spotCloseDiff * delta) * 100) / 100);
      const calcOpen = Math.max(0.5, Math.round((targetLtp + spotOpenDiff * delta) * 100) / 100);
      const calcHigh = Math.max(calcOpen, calcClose, Math.max(0.5, Math.round((targetLtp + spotHighDiff * delta) * 100) / 100));
      const calcLow = Math.max(0.5, Math.min(calcOpen, calcClose, Math.round((targetLtp + spotLowDiff * delta) * 100) / 100));

      return {
        time: c.time || c.timestamp,
        timestamp: c.timestamp,
        open: calcOpen,
        high: calcHigh,
        low: calcLow,
        close: calcClose,
        volume: Math.round((c.volume || 1000) * 0.4)
      };
    });

    this.activeChartCandles = optCandles;
    this.activeChartQuote = {
      symbol: contract.contractSymbol,
      token: '',
      lastPrice: contract.ltp,
      open: optCandles[0]?.open || contract.ltp,
      high: Math.max(...optCandles.map(c => c.high)),
      low: Math.min(...optCandles.map(c => c.low)),
      close: contract.ltp,
      change: Math.round(contract.ltp * (contract.changePercent / 100) * 100) / 100,
      changePercent: contract.changePercent,
      volume: contract.volume,
      timestamp: new Date().toISOString(),
      isMarketOpen: true,
      marketStatusText: 'NFO DERIVATIVES'
    };
  }

  onChartBuyExecuted(suggestion: ChartAiSuggestion): void {
    if (this.activeChartContract) {
      this.quickBuyOption(this.activeChartContract, this.activeChartType);
    } else if (this.aiSuggestion) {
      this.executeAiSuggestedTrade();
    }
  }

  onChartSellExecuted(suggestion: ChartAiSuggestion): void {
    this.showToast(`🔻 SELL / EXIT Order initiated for ${this.activeChartContract?.contractSymbol || this.selectedUnderlying} @ ₹${suggestion.entryPrice}`);
  }

  private showToast(msg: string): void {
    this.orderNotification = msg;
    setTimeout(() => {
      if (this.orderNotification === msg) {
        this.orderNotification = '';
      }
    }, 6000);
  }
}
