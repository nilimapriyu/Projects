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

export interface BotStatus {
  isActive: boolean;
  mode: TradingMode;
  totalBalance: number;
  dayPnL: number;
  activePositionsCount: number;
  totalTradesToday: number;
  winRate: number;
  maxDailyLossLimit: number;
  circuitBreakerTriggered: boolean;
  lastUpdated: string;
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
  brokerOrderId: string;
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
  placedAt: string;
  executedAt?: string;
  errorMessage?: string;
}

export interface Position {
  id: number;
  symbol: string;
  exchange: string;
  side: OrderSide;
  quantity: number;
  averagePrice: number;
  currentPrice: number;
  unrealizedPnL: number;
  realizedPnL: number;
  stopLossPrice?: number;
  targetPrice?: number;
  trailingStopLoss?: number;
  mode: TradingMode;
  isOpen: boolean;
  openedAt: string;
  closedAt?: string;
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
}

export interface Candle {
  time: string;
  open: number;
  high: number;
  low: number;
  close: number;
  volume: number;
}

export interface WatchlistItem {
  id: number;
  symbol: string;
  exchange: string;
  instrumentToken: string;
  isActive: boolean;
  interval: number;
  addedAt: string;
}

export interface BotConfig {
  id: number;
  isBotActive: boolean;
  mode: TradingMode;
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
}
