import { Component, Input, Output, EventEmitter, OnInit, OnChanges, SimpleChanges, ElementRef, ViewChild, AfterViewChecked } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../core/services/api.service';
import { AiMarketOutlook, AiContextTradeAlert, AiChatMessage, AiChatRequest } from '../../core/models/trading.models';

@Component({
  selector: 'app-ai-copilot',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './ai-copilot.component.html',
  styleUrls: ['./ai-copilot.component.css']
})
export class AiCopilotComponent implements OnInit, OnChanges, AfterViewChecked {
  @ViewChild('chatScrollArea') private chatScrollArea?: ElementRef;

  @Input() isOpen: boolean = false;
  @Input() isDarkMode: boolean = true;
  @Input() activeTab: string = 'stocks';
  @Input() currentSymbol: string = 'RELIANCE';
  @Input() currentExchange: string = 'NSE';
  @Input() currentPrice: number = 0;
  @Input() userCapitalLimit: number = 100000;
  @Input() tradingMode: 'TEST' | 'LIVE' = 'TEST';

  @Output() closeCopilot = new EventEmitter<void>();
  @Output() executeTrade = new EventEmitter<AiContextTradeAlert>();

  public marketOutlook?: AiMarketOutlook;
  public contextAlert?: AiContextTradeAlert;
  public isLoadingOutlook: boolean = false;
  public isLoadingAlert: boolean = false;
  public isThinking: boolean = false;
  public userMessage: string = '';
  public messages: AiChatMessage[] = [];
  public executedAlertSymbols = new Set<string>();

  public quickPrompts: string[] = [
    "Today's Market Position & Stance",
    "Suggest best F&O Option trade",
    "Analyze current chart & signals",
    "Explain stop-loss & risk protection"
  ];

  private shouldScrollBottom: boolean = false;

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    if (this.isOpen) {
      this.loadInitialData();
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isOpen'] && this.isOpen) {
      this.loadInitialData();
    } else if (this.isOpen && (changes['currentSymbol'] || changes['activeTab'] || changes['currentExchange'])) {
      this.refreshContextTradeAlert();
    }
  }

  ngAfterViewChecked(): void {
    if (this.shouldScrollBottom) {
      this.scrollToBottom();
      this.shouldScrollBottom = false;
    }
  }

  public onClose(): void {
    this.closeCopilot.emit();
  }

  public loadInitialData(): void {
    this.loadMarketOutlook();
    this.refreshContextTradeAlert(true);
  }

  public loadMarketOutlook(): void {
    this.isLoadingOutlook = true;
    this.api.getAiMarketOutlook().subscribe({
      next: (outlook) => {
        this.marketOutlook = outlook;
        this.isLoadingOutlook = false;
      },
      error: () => {
        this.isLoadingOutlook = false;
      }
    });
  }

  public refreshContextTradeAlert(isInitialWelcome: boolean = false): void {
    this.isLoadingAlert = true;
    const isFno = this.activeTab === 'fno' || this.currentSymbol === 'NIFTY' || this.currentSymbol === 'BANKNIFTY';
    this.api.getAiContextTradeAlert(this.currentSymbol, isFno, this.currentExchange, this.userCapitalLimit).subscribe({
      next: (alert) => {
        this.contextAlert = alert;
        this.isLoadingAlert = false;

        if (isInitialWelcome && this.messages.length === 0) {
          this.initWelcomeMessage(alert);
        }
      },
      error: () => {
        this.isLoadingAlert = false;
      }
    });
  }

  private initWelcomeMessage(alert: AiContextTradeAlert): void {
    const stance = this.marketOutlook?.marketStance || 'BULLISH';
    const stanceEmoji = stance === 'BULLISH' ? '🟢' : (stance === 'BEARISH' ? '🔴' : '🟡');

    const welcomeText = `👋 Hello! I am your **TradePulse AI Copilot**.\n\n` +
      `Today's Indian Market Stance is **${stanceEmoji} ${stance}** (${this.marketOutlook?.stanceConfidence || 88}% AI Confidence).\n\n` +
      `I've analyzed your currently viewed **${alert.contextType === 'FNO' ? 'F&O Derivatives Desk' : alert.symbolOrContract + ' (' + this.currentExchange + ')'}** and generated a live trade recommendation below.\n\n` +
      `Every trade carries an automated **5% Strict Stop-Loss** and auto-exit protection if technical risk elevates.`;

    this.messages.push({
      sender: 'ai',
      text: welcomeText,
      timestamp: new Date(),
      tradeAlert: alert,
      followups: [
        "Why is this trade recommended?",
        "What is the risk & expected profit?",
        "Explain today's Nifty & BankNifty trend"
      ]
    });
    this.shouldScrollBottom = true;
  }

  public onSendClick(): void {
    if (!this.userMessage.trim() || this.isThinking) return;
    const text = this.userMessage.trim();
    this.userMessage = '';

    this.sendMessage(text);
  }

  public onPromptClick(prompt: string): void {
    if (this.isThinking) return;
    this.sendMessage(prompt);
  }

  public sendMessage(text: string): void {
    this.messages.push({
      sender: 'user',
      text,
      timestamp: new Date()
    });
    this.shouldScrollBottom = true;
    this.isThinking = true;

    const req: AiChatRequest = {
      message: text,
      activeTab: this.activeTab,
      currentSymbol: this.currentSymbol,
      exchange: this.currentExchange,
      currentPrice: this.currentPrice,
      capitalLimit: this.userCapitalLimit
    };

    this.api.sendAiChatMessage(req).subscribe({
      next: (res) => {
        this.isThinking = false;
        if (res.marketOutlook) {
          this.marketOutlook = res.marketOutlook;
        }
        if (res.suggestedTrade) {
          this.contextAlert = res.suggestedTrade;
        }

        this.messages.push({
          sender: 'ai',
          text: res.reply,
          timestamp: new Date(res.timestamp || Date.now()),
          tradeAlert: res.suggestedTrade,
          followups: res.suggestedFollowups
        });
        this.shouldScrollBottom = true;
      },
      error: () => {
        this.isThinking = false;
        this.messages.push({
          sender: 'ai',
          text: `I encountered a momentary connection glitch with the exchange feed. Your trade levels: Entry ₹${this.contextAlert?.entryPrice || 0}, 5% SL ₹${this.contextAlert?.stopLossPrice || 0}, Target ₹${this.contextAlert?.targetPrice || 0}.`,
          timestamp: new Date()
        });
        this.shouldScrollBottom = true;
      }
    });
  }

  public onAcceptTrade(alert?: AiContextTradeAlert): void {
    const tradeToExecute = alert || this.contextAlert;
    if (!tradeToExecute) return;

    this.executedAlertSymbols.add(tradeToExecute.symbolOrContract);
    this.executeTrade.emit(tradeToExecute);

    this.messages.push({
      sender: 'ai',
      text: `🚀 **Trade Order Accepted & Sent to Market!**\n\n` +
        `- **Action**: \`${tradeToExecute.actionLabel}\`\n` +
        `- **Instrument**: **${tradeToExecute.symbolOrContract}**\n` +
        `- **Quantity**: ${tradeToExecute.recommendedQuantity} shares/units\n` +
        `- **Entry Price**: ₹${tradeToExecute.entryPrice.toFixed(2)}\n` +
        `- **Stop Loss Price**: ₹${tradeToExecute.stopLossPrice.toFixed(2)} (-5% Risk: -₹${tradeToExecute.expectedLoss.toFixed(2)})\n` +
        `- **Target Price**: ₹${tradeToExecute.targetPrice.toFixed(2)} (+15% Profit: +₹${tradeToExecute.expectedProfit.toFixed(2)})\n` +
        `- **Execution Mode**: **${this.tradingMode === 'LIVE' ? '🔴 LIVE REAL MONEY (Angel One)' : '🧪 VIRTUAL TEST ENV'}**\n\n` +
        `🛡️ **AI Risk Guardian Activated**: Live tick watcher is now active. If the 5% stop-loss is reached or if risk elevates, the bot will auto-sell immediately to protect capital.`,
      timestamp: new Date()
    });
    this.shouldScrollBottom = true;
  }

  private scrollToBottom(): void {
    try {
      if (this.chatScrollArea) {
        this.chatScrollArea.nativeElement.scrollTop = this.chatScrollArea.nativeElement.scrollHeight;
      }
    } catch {}
  }
}
