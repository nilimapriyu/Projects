import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BacktestRequest, BacktestResult, BotConfig, BotStatus, Candle, FnoBacktestRequest, FnoSignal, MarketQuote, MarketSearchItem, OptionChainData, Order, Position, TradingSignal, WatchlistItem, AiMarketOutlook, AiContextTradeAlert, AiChatRequest, AiChatResponse } from '../models/trading.models';
import { THIRD_PARTY_APIS } from '../constants/third-party-api.constants';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private readonly baseUrl = THIRD_PARTY_APIS.BACKEND_API.BASE_URL;

  constructor(private http: HttpClient) { }

  getBotStatus(): Observable<BotStatus> {
    return this.http.get<BotStatus>(`${this.baseUrl}/bot/status`);
  }

  getBotConfig(): Observable<BotConfig> {
    return this.http.get<BotConfig>(`${this.baseUrl}/bot/config`);
  }

  updateBotConfig(config: Partial<BotConfig>): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/bot/config`, config);
  }

  squareOffAll(reason: string = 'User Manual Panic Button'): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/bot/square-off-all?reason=${encodeURIComponent(reason)}`, {});
  }

  getWatchlist(): Observable<WatchlistItem[]> {
    return this.http.get<WatchlistItem[]>(`${this.baseUrl}/watchlist`);
  }

  addWatchlistStock(stock: Partial<WatchlistItem>): Observable<WatchlistItem> {
    return this.http.post<WatchlistItem>(`${this.baseUrl}/watchlist`, stock);
  }

  getSignals(limit: number = 50): Observable<TradingSignal[]> {
    return this.http.get<TradingSignal[]>(`${this.baseUrl}/signals?limit=${limit}`);
  }

  getOrders(limit: number = 50): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.baseUrl}/orders?limit=${limit}`);
  }

  placeOrder(order: any): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/orders`, order);
  }

  getPositions(): Observable<Position[]> {
    return this.http.get<Position[]>(`${this.baseUrl}/positions`);
  }

  closePosition(id: number): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/positions/${id}/close`, {});
  }

  getCandles(symbol: string, interval: string = '5m', count: number = 2000, exchange: string = 'NSE'): Observable<Candle[]> {
    return this.http.get<Candle[]>(`${this.baseUrl}/market/candles?symbol=${encodeURIComponent(symbol)}&interval=${interval}&count=${count}&exchange=${exchange}`);
  }

  getOlderCandles(symbol: string, interval: string, beforeTimestamp: number, count: number = 500, exchange: string = 'NSE'): Observable<Candle[]> {
    return this.http.get<Candle[]>(`${this.baseUrl}/market/candles/older?symbol=${encodeURIComponent(symbol)}&interval=${interval}&beforeTimestamp=${beforeTimestamp}&count=${count}&exchange=${exchange}`);
  }

  getCandlesDateRange(symbol: string, interval: string, startDate: string, endDate: string, exchange: string = 'NSE'): Observable<Candle[]> {
    return this.http.get<Candle[]>(`${this.baseUrl}/market/candles?symbol=${encodeURIComponent(symbol)}&interval=${interval}&startDate=${encodeURIComponent(startDate)}&endDate=${encodeURIComponent(endDate)}&exchange=${exchange}`);
  }

  getQuote(symbol: string, exchange: string = 'NSE'): Observable<MarketQuote> {
    return this.http.get<MarketQuote>(`${this.baseUrl}/market/quote?symbol=${encodeURIComponent(symbol)}&exchange=${exchange}`);
  }

  getMarketStatus(): Observable<{ isMarketOpen: boolean; marketStatusText: string }> {
    return this.http.get<{ isMarketOpen: boolean; marketStatusText: string }>(`${this.baseUrl}/market/status`);
  }

  searchInstruments(query: string = '', exchange: string = 'ALL'): Observable<MarketSearchItem[]> {
    return this.http.get<MarketSearchItem[]>(`${this.baseUrl}/market/search?query=${encodeURIComponent(query)}&exchange=${exchange}`);
  }

  getOptionChain(underlying: string = 'NIFTY', expiry?: string): Observable<OptionChainData> {
    const url = expiry 
      ? `${this.baseUrl}/market/option-chain?underlying=${encodeURIComponent(underlying)}&expiry=${encodeURIComponent(expiry)}`
      : `${this.baseUrl}/market/option-chain?underlying=${encodeURIComponent(underlying)}`;
    return this.http.get<OptionChainData>(url);
  }

  runBacktest(request: BacktestRequest): Observable<BacktestResult> {
    return this.http.post<BacktestResult>(`${this.baseUrl}/market/backtest`, request);
  }

  getFnoSuggestion(underlying: string = 'NIFTY', capitalLimit: number = 100000): Observable<FnoSignal> {
    return this.http.get<FnoSignal>(`${this.baseUrl}/market/fno/suggestion?underlying=${encodeURIComponent(underlying)}&capitalLimit=${capitalLimit}`);
  }

  runFnoBacktest(request: FnoBacktestRequest): Observable<BacktestResult> {
    return this.http.post<BacktestResult>(`${this.baseUrl}/market/fno/backtest`, request);
  }

  getAiMarketOutlook(): Observable<AiMarketOutlook> {
    return this.http.get<AiMarketOutlook>(`${this.baseUrl}/market/ai/outlook`);
  }

  getAiContextTradeAlert(symbol: string = 'NIFTY', isFno: boolean = false, exchange: string = 'NSE', capitalLimit: number = 100000): Observable<AiContextTradeAlert> {
    return this.http.get<AiContextTradeAlert>(`${this.baseUrl}/market/ai/alert?symbol=${encodeURIComponent(symbol)}&isFno=${isFno}&exchange=${encodeURIComponent(exchange)}&capitalLimit=${capitalLimit}`);
  }

  sendAiChatMessage(request: AiChatRequest): Observable<AiChatResponse> {
    return this.http.post<AiChatResponse>(`${this.baseUrl}/market/ai/chat`, request);
  }
}
