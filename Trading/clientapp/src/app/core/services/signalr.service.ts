import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject, Observable } from 'rxjs';
import { BotStatus, Candle, MarketQuote, Order, Position, TradingSignal } from '../models/trading.models';
import { THIRD_PARTY_APIS } from '../constants/third-party-api.constants';

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private hubConnection?: signalR.HubConnection;
  private readonly hubUrl = THIRD_PARTY_APIS.BACKEND_API.SIGNALR_HUB;

  public quote$ = new Subject<MarketQuote>();
  public signal$ = new Subject<TradingSignal>();
  public order$ = new Subject<Order>();
  public position$ = new Subject<Position>();
  public botStatus$ = new Subject<BotStatus>();
  public candle$ = new Subject<{ candle: Candle; symbol: string }>();
  public connectionStatus$ = new Subject<boolean>();

  public startConnection(): void {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      return;
    }

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(this.hubUrl)
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    this.hubConnection
      .start()
      .then(() => {
        this.connectionStatus$.next(true);
        this.registerHandlers();
      })
      .catch(() => {
        this.connectionStatus$.next(false);
        setTimeout(() => this.startConnection(), 4000);
      });

    this.hubConnection.onclose(() => this.connectionStatus$.next(false));
    this.hubConnection.onreconnecting(() => this.connectionStatus$.next(false));
    this.hubConnection.onreconnected(() => this.connectionStatus$.next(true));
  }

  private registerHandlers(): void {
    if (!this.hubConnection) return;

    this.hubConnection.on('ReceiveQuote', (quote: MarketQuote) => this.quote$.next(quote));
    this.hubConnection.on('ReceiveSignal', (sig: TradingSignal) => this.signal$.next(sig));
    this.hubConnection.on('ReceiveOrderUpdate', (order: Order) => this.order$.next(order));
    this.hubConnection.on('ReceivePositionUpdate', (pos: Position) => this.position$.next(pos));
    this.hubConnection.on('ReceiveBotStatus', (status: BotStatus) => this.botStatus$.next(status));
    this.hubConnection.on('ReceiveCandle', (candle: Candle, symbol: string) => this.candle$.next({ candle, symbol }));
  }

  public stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop();
    }
  }
}
