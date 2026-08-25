import { Component, OnInit, OnDestroy, ViewChild, ElementRef, AfterViewChecked } from '@angular/core';
import { CommonModule, AsyncPipe, KeyValuePipe, DatePipe, JsonPipe } from '@angular/common';
import { Subscription } from 'rxjs';
import { OrderEventsSignalRService, OrderEvent } from '../../services/order-events-signalr.service';

@Component({
  selector: 'app-kafka-dashboard',
  standalone: true,
  imports: [CommonModule, AsyncPipe, KeyValuePipe, DatePipe, JsonPipe],
  templateUrl: './kafka-dashboard.component.html',
  styleUrl: './kafka-dashboard.component.scss'
})
export class KafkaDashboardComponent implements OnInit, OnDestroy, AfterViewChecked {

  @ViewChild('scrollContainer') scrollContainer!: ElementRef;

  events: OrderEvent[] = [];
  totalEvents = 0;
  eventTypeCounts: Record<string, number> = {};
  connectionState;
  connectionClass = 'disconnected';

  private sub!: Subscription;
  private stateSub!: Subscription;
  private shouldScroll = false;

  constructor(private signalRService: OrderEventsSignalRService) {
    this.connectionState = this.signalRService.connectionState;
  }

  ngOnInit(): void {
    // Start the SignalR WebSocket connection to the .NET hub
    this.signalRService.startConnection();

    // Subscribe to incoming Kafka events — prepend so newest is on top
    this.sub = this.signalRService.orderEvents.subscribe((event: OrderEvent) => {
      this.events.unshift(event);
      this.totalEvents++;
      this.eventTypeCounts[event.eventType] = (this.eventTypeCounts[event.eventType] || 0) + 1;
      this.shouldScroll = true;
    });

    // Map connection state string to CSS class for badge styling
    this.stateSub = this.signalRService.connectionState.subscribe(state => {
      this.connectionClass = state.toLowerCase().replace(/\.\.\./g, '').trim()
        .replace('reconnecting', 'reconnecting');
    });
  }

  ngAfterViewChecked(): void {
    if (this.shouldScroll && this.scrollContainer) {
      this.scrollContainer.nativeElement.scrollTop = 0;
      this.shouldScroll = false;
    }
  }

  getEventClass(eventType: string): string {
    if (eventType.includes('Placed'))  return 'placed';
    if (eventType.includes('Claimed')) return 'claimed';
    if (eventType.includes('Status'))  return 'status';
    if (eventType.includes('Updated')) return 'updated';
    if (eventType.includes('Dlq') || eventType.includes('DLQ')) return 'dlq';
    return '';
  }

  clearEvents(): void {
    this.events = [];
    this.totalEvents = 0;
    this.eventTypeCounts = {};
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
    this.stateSub?.unsubscribe();
    this.signalRService.stopConnection();
  }
}
