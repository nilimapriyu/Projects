export enum OrderSide {
  Buy = 1,
  Sell = 2
}

export enum OrderType {
  Market = 1,
  Limit = 2,
  StopLoss = 3
}

export enum OrderStatus {
  Pending = 1,
  Executed = 2,
  Cancelled = 3,
  Rejected = 4,
  Failed = 5
}

export enum SignalType {
  Buy = 1,
  Sell = 2,
  Exit = 3
}

export enum TradingMode {
  Paper = 1,
  AngelOne = 2
}

export enum CandleInterval {
  OneMinute = 1,
  FiveMinutes = 5,
  FifteenMinutes = 15,
  OneHour = 60,
  OneDay = 1440
}

export interface WatchlistItem {
  id: number;
  symbol: string;
  exchange: string;
  instrumentToken: string;
  isActive: boolean;
  interval: CandleInterval;
  addedAt: string;
}

export interface Candle {
  time?: string | number;
  timestamp?: string;
  open: number;
  high: number;
  low: number;
  close: number;
  volume: number;
}

export interface MarketQuote {
  symbol: string;
  token: string;
  lastPrice: number;
  open: number;
  high: number;
  low: number;
  close: number;
  change: number;
  changePercent: number;
  volume: number;
  timestamp: string;
  isMarketOpen?: boolean;
  marketStatusText?: string;
}

export interface TradingSignal {
  id: number;
  symbol: string;
  signalType: SignalType;
  strategyName: string;
  price: number;
  timestamp: string;
  triggerReason: string;
  isExecuted: boolean;
  executedOrderId?: number;
}

export interface Order {
  id: number;
  symbol: string;
  exchange: string;
  side: OrderSide;
  type: OrderType;
  quantity: number;
  price: number;
  stopLossPrice?: number;
  targetPrice?: number;
  status: OrderStatus;
  mode: TradingMode;
  brokerOrderId?: string;
  createdAt: string;
  executedAt?: string;
  rejectReason?: string;
}

export interface Position {
  id: number;
  symbol: string;
  side: OrderSide;
  quantity: number;
  averageEntryPrice: number;
  currentPrice: number;
  unrealizedPnL: number;
  realizedPnL: number;
  stopLossPrice?: number;
  targetPrice?: number;
  mode: TradingMode;
  openedAt: string;
  closedAt?: string;
  isOpen: boolean;
}

export interface BotConfig {
  id: number;
  isBotActive: boolean;
  mode: TradingMode;
  maxTotalCapitalLimit?: number;
  virtualStartingBalance: number;
  currentBalance: number;
  maxCapitalPerTrade: number;
  maxDailyLossLimit: number;
  maxOpenPositions: number;
  defaultStopLossPercent: number;
  defaultTargetPercent: number;
  angelOneApiKey?: string;
  angelOneClientCode?: string;
  angelOnePin?: string;
  angelOneTotpSecret?: string;
  lastUpdated: string;
}

export interface BotStatus {
  isActive: boolean;
  mode: TradingMode;
  totalBalance: number;
  maxTotalCapitalLimit?: number;
  deployedCapital?: number;
  availableCapital?: number;
  dayPnL: number;
  activePositionsCount: number;
  totalTradesToday: number;
  winRate: number;
  maxDailyLossLimit: number;
  circuitBreakerTriggered: boolean;
  isMarketOpen?: boolean;
  marketStatusText?: string;
  lastUpdated: string;
}

export interface MarketSearchItem {
  symbol: string;
  name: string;
  exchange: string;
  instrumentType: string;
  instrumentToken: string;
  lastPrice: number;
  changePercent: number;
  lotSize: number;
}

export interface OptionContract {
  contractSymbol: string;
  optionType: 'CE' | 'PE';
  strikePrice: number;
  ltp: number;
  changePercent: number;
  iv: number;
  openInterest: number;
  changeInOpenInterest: number;
  volume: number;
  delta: number;
  theta: number;
  gamma: number;
  vega: number;
  isInTheMoney: boolean;
}

export interface OptionStrikeRow {
  strikePrice: number;
  isAtm: boolean;
  call: OptionContract;
  put: OptionContract;
}

export interface OptionChainData {
  underlyingSymbol: string;
  underlyingSpotPrice: number;
  atmStrike: number;
  lotSize: number;
  expiryDate: string;
  availableExpiries: string[];
  pcrRatio: number;
  maxPainStrike: number;
  indiaVix: number;
  strikes: OptionStrikeRow[];
}

export interface BacktestRequest {
  symbol: string;
  interval: string;
  startDate?: string;
  endDate?: string;
  initialCapital: number;
}

export interface BacktestTrade {
  entryTime: string;
  exitTime: string;
  suitableBuyTime?: string;
  suitableSellTime?: string;
  durationMinutes?: number;
  durationFormatted?: string;
  side: string;
  action?: string;
  instrumentType?: string;
  contractOrSymbol?: string;
  entryPrice: number;
  exitPrice: number;
  targetPrice?: number;
  stopLossPrice?: number;
  quantity: number;
  profitLoss: number;
  profitLossPercent: number;
  strategy: string;
  buyTriggerRationale?: string;
  exitReason: string;
}

export interface OptimalTimingAnalytics {
  bestBuyTimeWindow: string;
  bestSellTimeGuidance: string;
  recommendedActionStance: string;
  averageWinningHoldMinutes: number;
  averageHoldDurationFormatted: string;
  morningSessionWinRate: number;
  middaySessionWinRate: number;
  afternoonSessionWinRate: number;
  totalCeTrades: number;
  totalPeTrades: number;
  ceWinRate: number;
  peWinRate: number;
  strategyAdvice: string;
}

export interface BacktestResult {
  symbol: string;
  interval: string;
  startDate: string;
  endDate: string;
  totalCandles: number;
  totalTrades: number;
  winningTrades: number;
  losingTrades: number;
  winRate: number;
  initialCapital: number;
  finalCapital: number;
  netProfitLoss: number;
  netProfitLossPercent: number;
  maxDrawdownPercent: number;
  candles: Candle[];
  trades: BacktestTrade[];
  timingAnalytics?: OptimalTimingAnalytics;
}

export interface FnoSignal {
  underlying: string;
  spotPrice: number;
  action: 'BUY_CE' | 'BUY_PE' | 'WAIT';
  recommendedContract: string;
  strikePrice: number;
  optionType: 'CE' | 'PE';
  expiry: string;
  recommendedEntryPrice: number;
  stopLoss: number;
  target1: number;
  target2: number;
  riskRewardRatio: string;
  lotSize: number;
  recommendedLots: number;
  totalQuantity: number;
  totalCapitalRequired: number;
  userCapitalLimit: number;
  remainingCapitalBuffer: number;
  confidenceScore: number;
  reasoning: string;
  spotTrend: string;
  pcr: number;
  indiaVix: number;
  delta: number;
  thetaRisk: string;
  oiAnalysis: string;
  generatedAt: string;
}

export interface FnoBacktestRequest {
  underlying: string;
  interval: string;
  startDate?: string;
  endDate?: string;
  capitalLimit: number;
  strategyType?: string;
}

export interface EmulatorAlert {
  action: 'BUY_CE' | 'BUY_PE' | 'BUY_STOCK';
  contractOrSymbol: string;
  underlyingOrStock: string;
  isFno: boolean;
  entryPrice: number;
  stopLossPrice: number; // 5% SL
  targetPrice: number;
  stopLossPercent: number; // 5.0
  targetProfitPercent: number;
  expectedLossAmount: number;
  expectedProfitAmount: number;
  quantity: number;
  lots: number;
  lotSize: number;
  candleTime: string;
  rationale: string;
  timestamp: string;
}

export interface EmulatorActiveTrade {
  action: 'BUY_CE' | 'BUY_PE' | 'BUY_STOCK';
  contractOrSymbol: string;
  underlyingOrStock: string;
  isFno: boolean;
  entryPrice: number;
  spotEntryPrice: number;
  currentPrice: number;
  stopLossPrice: number; // 5% SL
  targetPrice: number;
  quantity: number;
  lots: number;
  entryTime: string;
  currentPnl: number;
  currentPnlPercent: number;
  mode?: 'TEST' | 'LIVE';
}

export interface ChartAiSuggestion {
  action: 'BUY' | 'SELL' | 'HOLD';
  contractOrSymbol: string;
  confidence: number;
  currentPrice: number;
  entryPrice: number;
  targetPrice: number;
  targetPercent: number;
  stopLossPrice: number;
  stopLossPercent: number;
  riskReward: string;
  rationale: string;
  triggerTime?: string;
}

export interface AiMarketOutlook {
  marketStance: 'BULLISH' | 'BEARISH' | 'BYPASS';
  stanceConfidence: number;
  stanceSummary: string;
  keyRecommendation: string;
  niftyPrice: number;
  niftyChange: number;
  niftyChangePercent: number;
  niftyTrend: string;
  bankNiftyPrice: number;
  bankNiftyChange: number;
  bankNiftyChangePercent: number;
  bankNiftyTrend: string;
  indiaVix: number;
  vixRiskLevel: 'LOW' | 'MODERATE' | 'HIGH';
  pcrRatio: number;
  isMarketOpen: boolean;
  marketStatusText: string;
  timestamp: string;
}

export interface AiContextTradeAlert {
  contextType: 'FNO' | 'STOCK';
  symbolOrContract: string;
  underlying: string;
  action: 'BUY_CE' | 'BUY_PE' | 'BUY_STOCK' | 'SELL_STOCK' | 'HOLD';
  actionLabel: string;
  strikePrice: number;
  optionType: 'CE' | 'PE' | 'EQUITY';
  entryPrice: number;
  stopLossPrice: number;
  targetPrice: number;
  stopLossPercent: number;
  targetPercent: number;
  expectedProfit: number;
  expectedLoss: number;
  riskRewardRatio: string;
  riskLevel: 'LOW' | 'MODERATE' | 'HIGH';
  recommendedQuantity: number;
  totalCapitalRequired: number;
  confidenceScore: number;
  technicalRationale: string;
  autoExitRule: string;
  generatedAt: string;
}

export interface AiChatRequest {
  message: string;
  activeTab: string;
  currentSymbol: string;
  exchange: string;
  currentPrice: number;
  capitalLimit: number;
}

export interface AiChatResponse {
  reply: string;
  marketOutlook?: AiMarketOutlook;
  suggestedTrade?: AiContextTradeAlert;
  suggestedFollowups: string[];
  timestamp: string;
}

export interface AiChatMessage {
  sender: 'ai' | 'user';
  text: string;
  timestamp: Date;
  tradeAlert?: AiContextTradeAlert;
  followups?: string[];
}



