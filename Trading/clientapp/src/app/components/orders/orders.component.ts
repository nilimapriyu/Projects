import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Order, OrderSide, OrderStatus, TradingMode } from '../../core/models/trading.models';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './orders.component.html',
  styleUrls: ['./orders.component.css']
})
export class OrdersComponent {
  @Input() orders: Order[] = [];

  OrderSide = OrderSide;
  OrderStatus = OrderStatus;
  TradingMode = TradingMode;
}
