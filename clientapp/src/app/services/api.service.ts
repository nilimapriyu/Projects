import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  BotConfig,
  BotStatus,
  Candle,
  Order,
  Position,
  TradingMode,
  TradingSignal,
  WatchlistItem
} from '../models/trading.models';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private readonly baseUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) {}

  getBotStatus(): Observable<BotStatus> {
    return this.http.get<BotStatus>(`${this.baseUrl}/bot/status`);
  }

  toggleBot(): Observable<{ isBotActive: boolean }> {
    return this.http.post<{ isBotActive: boolean }>(`${this.baseUrl}/bot/toggle`, {});
  }

  changeMode(mode: TradingMode): Observable<{ mode: TradingMode }> {
    return this.http.post<{ mode: TradingMode }>(`${this.baseUrl}/bot/mode?mode=${mode}`, {});
  }

  getBotConfig(): Observable<BotConfig> {
    return this.http.get<BotConfig>(`${this.baseUrl}/bot/config`);
  }

  updateConfig(config: Partial<BotConfig>): Observable<BotConfig> {
    return this.http.post<BotConfig>(`${this.baseUrl}/bot/config`, config);
  }

  squareOffAll(): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.baseUrl}/bot/square-off-all`, {});
  }

  getSignals(limit: number = 50): Observable<TradingSignal[]> {
    return this.http.get<TradingSignal[]>(`${this.baseUrl}/signals?limit=${limit}`);
  }

  getOrders(limit: number = 50): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.baseUrl}/orders?limit=${limit}`);
  }

  getPositions(onlyOpen: boolean = true): Observable<Position[]> {
    return this.http.get<Position[]>(`${this.baseUrl}/positions?onlyOpen=${onlyOpen}`);
  }

  getWatchlist(): Observable<WatchlistItem[]> {
    return this.http.get<WatchlistItem[]>(`${this.baseUrl}/watchlist`);
  }

  addWatchlistItem(item: { symbol: string; exchange?: string; instrumentToken?: string }): Observable<WatchlistItem> {
    return this.http.post<WatchlistItem>(`${this.baseUrl}/watchlist`, item);
  }

  toggleWatchlistItem(id: number): Observable<WatchlistItem> {
    return this.http.post<WatchlistItem>(`${this.baseUrl}/watchlist/${id}/toggle`, {});
  }

  removeWatchlistItem(id: number): Observable<{ success: boolean }> {
    return this.http.delete<{ success: boolean }>(`${this.baseUrl}/watchlist/${id}`);
  }

  getCandles(symbol: string, count: number = 100): Observable<Candle[]> {
    return this.http.get<Candle[]>(`${this.baseUrl}/market/candles/${symbol}?count=${count}`);
  }
}
