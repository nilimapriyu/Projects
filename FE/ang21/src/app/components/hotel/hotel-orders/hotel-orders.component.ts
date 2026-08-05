import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../../services/order.service';
import { DataTableComponent } from '../../shared/data-table/data-table.component';
import { ColumnConfig, ActionConfig } from '../../../models/table-config.model';
import { Order } from '../../../models/order.model';

@Component({
  selector: 'app-hotel-orders',
  standalone: true,
  imports: [CommonModule, DataTableComponent],
  templateUrl: './hotel-orders.component.html',
  styleUrls: ['./hotel-orders.component.scss']
})
export class HotelOrdersComponent implements OnInit {
  private orderService = inject(OrderService);

  public incomingOrders: Order[] = [];

  public orderColumns: ColumnConfig[] = [
    { header: 'Order ID', field: 'id' },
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

  public orderActions: ActionConfig[] = [
    { 
      label: 'Accept & Prepare', 
      name: 'prepare', 
      class: 'btn-success', 
      showIf: (order) => order.status === 'Placed' 
    }
  ];

  ngOnInit(): void {
    this.loadIncomingOrders();
  }

  private loadIncomingOrders(): void {
    this.orderService.getMyOrders().subscribe({
      next: (list) => this.incomingOrders = list
    });
  }

  public handleOrderAction(event: { action: string; item: any }): void {
    if (event.action === 'prepare') {
      this.orderService.updateOrderStatus(event.item.id, 'Preparing').subscribe({
        next: () => this.loadIncomingOrders()
      });
    }
  }
}
