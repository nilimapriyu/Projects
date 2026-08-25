import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { BehaviorSubject, Subject } from 'rxjs';

export interface OrderEvent {
  eventType: string;
  orderId: string;
  status: string;
  timestamp: string;
  orderDetails: any;
}

export interface ConnectionStatus {
  Status: string;
  Message: string;
  Timestamp: string;
}

@Injectable({ providedIn: 'root' })
export class OrderEventsSignalRService {
  private hubConnection!: signalR.HubConnection;

  // Observable streams — Angular components subscribe to these
  private orderEvents$ = new Subject<OrderEvent>();
  private connectionState$ = new BehaviorSubject<string>('Disconnected');

  readonly orderEvents = this.orderEvents$.asObservable();
  readonly connectionState = this.connectionState$.asObservable();

  startConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('http://localhost:5198/hubs/order-events')
      .withAutomaticReconnect([0, 2000, 5000, 10000]) // retry intervals in ms
      .configureLogging(signalR.LogLevel.Information)
      .build();

    this.hubConnection.onreconnecting(() => {
      this.connectionState$.next('Reconnecting...');
    });

    this.hubConnection.onreconnected(() => {
      this.connectionState$.next('Connected');
    });

    this.hubConnection.onclose(() => {
      this.connectionState$.next('Disconnected');
    });

    // Listen for Kafka order events pushed by the .NET consumer
    this.hubConnection.on('ReceiveOrderEvent', (event: OrderEvent) => {
      this.orderEvents$.next(event);
    });

    // Listen for initial connection confirmation
    this.hubConnection.on('ReceiveConnectionStatus', (status: ConnectionStatus) => {
      this.connectionState$.next(status.Status);
    });

    this.hubConnection
      .start()
      .then(() => {
        this.connectionState$.next('Connected');
        console.log('[SignalR] Connected to Zwigy Order Events hub');
      })
      .catch(err => {
        this.connectionState$.next('Error');
        console.error('[SignalR] Connection error:', err);
      });
  }

  stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop();
    }
  }
}
