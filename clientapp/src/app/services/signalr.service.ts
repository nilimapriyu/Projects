import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Subject } from 'rxjs';
import {
  BotStatus,
  MarketQuote,
  Order,
  Position,
  TradingSignal
} from '../models/trading.models';

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private hubConnection?: signalR.HubConnection;
  private readonly hubUrl = 'http://localhost:5000/hubs/trading';

  public isConnected$ = new BehaviorSubject<boolean>(false);
  public botStatus$ = new Subject<BotStatus>();
  public marketQuote$ = new Subject<MarketQuote>();
  public signal$ = new Subject<TradingSignal>();
  public order$ = new Subject<Order>();
  public positions$ = new Subject<Position[]>();

  constructor() {}

  public startConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(this.hubUrl, {
        skipNegotiation: false,
        transport: signalR.HttpTransportType.WebSockets | signalR.HttpTransportType.LongPolling
      })
      .withAutomaticReconnect([0, 2000, 5000, 10000])
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('✅ SignalR connected to TradingHub at', this.hubUrl);
        this.isConnected$.next(true);
        this.registerHandlers();
      })
      .catch((err) => {
        console.warn('⚠️ SignalR connection error (Backend may still be starting):', err);
        this.isConnected$.next(false);
      });

    this.hubConnection.onreconnecting(() => this.isConnected$.next(false));
    this.hubConnection.onreconnected(() => this.isConnected$.next(true));
    this.hubConnection.onclose(() => this.isConnected$.next(false));
  }

  private registerHandlers(): void {
    if (!this.hubConnection) return;

    this.hubConnection.on('ReceiveBotStatus', (status: BotStatus) => {
      this.botStatus$.next(status);
    });

    this.hubConnection.on('ReceiveMarketQuote', (quote: MarketQuote) => {
      this.marketQuote$.next(quote);
    });

    this.hubConnection.on('ReceiveSignal', (signal: TradingSignal) => {
      this.signal$.next(signal);
    });

    this.hubConnection.on('ReceiveOrder', (order: Order) => {
      this.order$.next(order);
    });

    this.hubConnection.on('ReceivePositions', (positions: Position[]) => {
      this.positions$.next(positions);
    });
  }

  public stopConnection(): void {
    this.hubConnection?.stop();
    this.isConnected$.next(false);
  }
}
