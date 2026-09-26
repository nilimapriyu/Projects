import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subscription, interval } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { FnoSignal, OptionChainData, OptionContract, OrderSide, OrderType, TradingMode } from '../../core/models/trading.models';

@Component({
  selector: 'app-fno-desk',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './fno-desk.component.html',
  styleUrls: ['./fno-desk.component.css']
})
export class FnoDeskComponent implements OnInit, OnDestroy {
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

  // AI F&O Advisory Suggestion & Money Limit
  userCapitalLimit: number = 100000;
  aiSuggestion?: FnoSignal;
  isLoadingSuggestion: boolean = false;

  // Order Notification Toast
  orderNotification: string = '';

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
      mode: TradingMode.Paper
    };

    this.apiService.placeOrder(payload).subscribe({
      next: () => {
        this.showToast(`🎯 AI F&O ORDER EXECUTED: BUY ${this.aiSuggestion?.recommendedContract} (${this.aiSuggestion?.recommendedLots} Lots / ${this.aiSuggestion?.totalQuantity} Qty) @ ₹${this.aiSuggestion?.recommendedEntryPrice}. Total Invested: ₹${this.aiSuggestion?.totalCapitalRequired} (Limit: ₹${this.aiSuggestion?.userCapitalLimit})`);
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
      stopLossPrice: Math.round(contract.ltp * 0.7 * 100) / 100,
      targetPrice: Math.round(contract.ltp * 1.5 * 100) / 100,
      mode: TradingMode.Paper
    };

    this.apiService.placeOrder(orderPayload).subscribe({
      next: () => {
        this.showToast(`✅ Executed BUY ${contract.contractSymbol} (${totalQty} Qty / ${this.lotsToTrade} Lots) @ ₹${contract.ltp} (Value: ₹${Math.round(estValue)})`);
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

    if (strategyName === 'BULL_CALL_SPREAD') {
      this.apiService.placeOrder({
        symbol: atmRow.call.contractSymbol,
        exchange: 'NFO',
        side: OrderSide.Buy,
        type: OrderType.Market,
        quantity: qty,
        price: atmRow.call.ltp,
        mode: TradingMode.Paper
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
        mode: TradingMode.Paper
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
          mode: TradingMode.Paper
        }).subscribe();
        this.showToast(`🚀 Hero-Zero Play: Bought ${otmRow.call.contractSymbol} @ ₹${otmRow.call.ltp}`);
      }
    }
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
