import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../../services/order.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig } from '../../../models/table-config.model';
import { Order } from '../../../models/order.model';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule, DataTableComponent],
  templateUrl: './admin-orders.component.html',
  styleUrls: ['./admin-orders.component.scss']
})
export class AdminOrdersComponent implements OnInit {
  private orderService = inject(OrderService);

  public ordersList: Order[] = [];

  public columns: ColumnConfig[] = [
    { header: 'Order ID', field: 'id' },
    { header: 'Restaurant', field: 'restaurantName' },
    { header: 'Customer', field: 'customerName' },
    { header: 'Drop Address', field: 'deliveryAddress' },
    { header: 'Total Price', field: 'totalAmount', type: 'currency' },
    { 
      header: 'Status', 
      field: 'status', 
      type: 'badge',
      badgeMapping: {
        'Placed': 'status-placed',
        'Preparing': 'status-preparing',
        'OutForDelivery': 'status-out',
        'Delivered': 'status-delivered',
        'Cancelled': 'status-cancelled'
      }
    }
  ];

  ngOnInit(): void {
    this.loadOrders();
  }

  private loadOrders(): void {
    this.orderService.getMyOrders().subscribe({
      next: (list) => this.ordersList = list
    });
  }
}
